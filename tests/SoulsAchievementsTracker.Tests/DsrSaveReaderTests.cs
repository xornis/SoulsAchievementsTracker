using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using SoulsAchievementsTracker.Services;
using Xunit;

namespace SoulsAchievementsTracker.Tests;

public sealed class DsrSaveReaderTests
{
    [Fact]
    public void ReadsNamedEntriesFromDsrBnd4()
    {
        var archive = DsrSaveArchive.Read(CreateArchive(("USER_DATA000", new byte[] { 1, 2 }), ("USER_DATA001", new byte[] { 3, 4, 5 })));
        Assert.Equal(new byte[] { 1, 2 }, archive.ReadEntry("USER_DATA000"));
        Assert.Equal(new byte[] { 3, 4, 5 }, archive.ReadEntry("USER_DATA001"));
        Assert.Equal(2, archive.EntryNames.Count);
    }

    [Fact]
    public void RejectsInvalidMagicAndEntryBoundary()
    {
        var invalidMagic = CreateArchive(("USER_DATA000", new byte[] { 1 }));
        invalidMagic[0] = 0;
        Assert.Throws<InvalidDataException>(() => DsrSaveArchive.Read(invalidMagic));

        var invalidBoundary = CreateArchive(("USER_DATA000", new byte[] { 1 }));
        BinaryPrimitives.WriteUInt32LittleEndian(invalidBoundary.AsSpan(64 + 16), uint.MaxValue);
        Assert.Throws<InvalidDataException>(() => DsrSaveArchive.Read(invalidBoundary));
    }

    [Fact]
    public void RejectsOverlappingEntriesAndOutOfRangeNames()
    {
        var overlapping = CreateArchive(("USER_DATA000", new byte[] { 1, 2 }), ("USER_DATA001", new byte[] { 3, 4 }));
        var firstOffset = BinaryPrimitives.ReadUInt32LittleEndian(overlapping.AsSpan(64 + 16));
        BinaryPrimitives.WriteUInt32LittleEndian(overlapping.AsSpan(64 + 32 + 16), firstOffset);
        Assert.Throws<InvalidDataException>(() => DsrSaveArchive.Read(overlapping));

        var invalidName = CreateArchive(("USER_DATA000", new byte[] { 1 }));
        BinaryPrimitives.WriteUInt32LittleEndian(invalidName.AsSpan(64 + 20), uint.MaxValue);
        Assert.Throws<InvalidDataException>(() => DsrSaveArchive.Read(invalidName));
    }

    [Fact]
    public void RejectsUnexpectedAndDuplicateNames()
    {
        Assert.Throws<InvalidDataException>(() => DsrSaveArchive.Read(CreateArchive(("OTHER", new byte[] { 1 }))));
        Assert.Throws<InvalidDataException>(() => DsrSaveArchive.Read(CreateArchive(("USER_DATA000", new byte[] { 1 }), ("USER_DATA000", new byte[] { 2 }))));
    }

    [Fact]
    public void ValidatesAndNormalizesDsrPayload()
    {
        var expected = Enumerable.Range(0, 40).Select(value => (byte)value).ToArray();
        var entry = CreateEncryptedEntry(expected);
        Assert.Equal(expected, DsrUserData.DecryptAndNormalize(entry));

        entry[0] ^= 1;
        Assert.Throws<InvalidDataException>(() => DsrUserData.DecryptAndNormalize(entry));
    }

    [Fact]
    public void RejectsInvalidEmbeddedPayloadLength()
    {
        var entry = CreateEncryptedEntry(new byte[] { 9, 8, 7, 6 });
        var iv = entry.AsSpan(16, 16).ToArray();
        var badBlock = new byte[16];
        BinaryPrimitives.WriteUInt32LittleEndian(badBlock, uint.MaxValue);
        var encryptedBlock = EncryptBlock(badBlock, iv);
        encryptedBlock.CopyTo(entry, 32);
        MD5.HashData(entry.AsSpan(16)).CopyTo(entry, 0);
        Assert.Throws<InvalidDataException>(() => DsrUserData.DecryptAndNormalize(entry));
    }

    private static byte[] CreateArchive(params (string Name, byte[] Data)[] entries)
    {
        var names = entries.Select(entry => Encoding.Unicode.GetBytes(entry.Name + "\0")).ToArray();
        var tableEnd = 64 + 32 * entries.Length;
        var nameOffsets = new int[entries.Length];
        var cursor = tableEnd;
        for (var i = 0; i < entries.Length; i++)
        {
            nameOffsets[i] = cursor;
            cursor += names[i].Length;
        }
        var dataOffsets = new int[entries.Length];
        cursor = (cursor + 15) & ~15;
        for (var i = 0; i < entries.Length; i++)
        {
            dataOffsets[i] = cursor;
            cursor += entries[i].Data.Length;
        }

        var result = new byte[cursor];
        "BND4"u8.CopyTo(result);
        BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(12), (uint)entries.Length);
        for (var i = 0; i < entries.Length; i++)
        {
            var header = 64 + 32 * i;
            BinaryPrimitives.WriteUInt64LittleEndian(result.AsSpan(header + 8), (ulong)entries[i].Data.Length);
            BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(header + 16), (uint)dataOffsets[i]);
            BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(header + 20), (uint)nameOffsets[i]);
            names[i].CopyTo(result, nameOffsets[i]);
            entries[i].Data.CopyTo(result, dataOffsets[i]);
        }
        return result;
    }

    private static byte[] CreateEncryptedEntry(byte[] payload)
    {
        var key = Convert.FromHexString("0123456789ABCDEFFEDCBA9876543210");
        var iv = Enumerable.Range(0, 16).Select(value => (byte)(0xA0 + value)).ToArray();
        var plaintext = new byte[((20 + payload.Length + 15) / 16) * 16];
        BinaryPrimitives.WriteUInt32LittleEndian(plaintext.AsSpan(16), (uint)payload.Length);
        payload.CopyTo(plaintext, 20);
        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.None;
        var cipherFromLengthBlock = aes.CreateEncryptor().TransformFinalBlock(plaintext, 16, plaintext.Length - 16);
        var result = new byte[16 + 16 + cipherFromLengthBlock.Length];
        iv.CopyTo(result, 16);
        cipherFromLengthBlock.CopyTo(result, 32);
        MD5.HashData(result.AsSpan(16)).CopyTo(result, 0);
        return result;
    }

    private static byte[] EncryptBlock(byte[] plaintext, byte[] iv)
    {
        using var aes = Aes.Create();
        aes.Key = Convert.FromHexString("0123456789ABCDEFFEDCBA9876543210");
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.None;
        return aes.CreateEncryptor().TransformFinalBlock(plaintext, 0, plaintext.Length);
    }
}
