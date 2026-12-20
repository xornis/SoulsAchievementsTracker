using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using SoulsAchievementsTracker.Services;
using Xunit;

namespace SoulsAchievementsTracker.Tests;

public sealed class DsrCharacterDiscoveryTests
{
    [Fact]
    public void DiscoversOnlySlotsWithNameAndPositiveLevel()
    {
        var archive = CreateArchive(
            ("USER_DATA000", CreateEntry("Chosen One", 42)),
            ("USER_DATA001", CreateEntry("", 10)),
            ("USER_DATA002", CreateEntry("No Level", 0)));

        var result = DsrCharacterDiscovery.Discover(archive);

        var character = Assert.Single(result.Characters);
        Assert.Equal("USER_DATA000", character.SlotName);
        Assert.Equal("Chosen One", character.Name);
        Assert.Equal(42, character.Level);
        Assert.Empty(result.Failures);
        Assert.Equal(2, result.EmptySlotCount);
    }

    [Fact]
    public void ReportsUnreadableEntriesAndDoesNotTreatThemAsEmpty()
    {
        var corruptEntry = CreateEntry("Corrupt", 10);
        corruptEntry[0] ^= 0xFF;
        var archive = CreateArchive(
            ("USER_DATA000", CreateEntry("Occupied", 1)),
            ("USER_DATA001", corruptEntry));

        var result = DsrCharacterDiscovery.Discover(archive);

        Assert.Single(result.Characters);
        var failure = Assert.Single(result.Failures);
        Assert.Equal("USER_DATA001", failure.SlotName);
        Assert.Contains("checksum", failure.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, result.EmptySlotCount);
    }

    [Fact]
    public void FindsRequestedOccupiedSlotAndReturnsNullForUnavailableSlot()
    {
        var character = new DsrCharacterSlot("USER_DATA003", "Chosen", 8, 1, Array.Empty<byte>());

        Assert.Same(character, DsrCharacterDiscovery.FindBySlot(new[] { character }, "USER_DATA003"));
        Assert.Null(DsrCharacterDiscovery.FindBySlot(new[] { character }, "USER_DATA000"));
    }

    private static byte[] CreateEntry(string name, int level)
    {
        var payload = new byte[0x200];
        Encoding.Unicode.GetBytes(name).CopyTo(payload, 0x108 - 20);
        BinaryPrimitives.WriteInt32LittleEndian(payload.AsSpan(0xF0 - 20), level);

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
        var ciphertext = aes.CreateEncryptor().TransformFinalBlock(plaintext, 16, plaintext.Length - 16);
        var entry = new byte[32 + ciphertext.Length];
        iv.CopyTo(entry, 16);
        ciphertext.CopyTo(entry, 32);
        MD5.HashData(entry.AsSpan(16)).CopyTo(entry, 0);
        return entry;
    }

    private static DsrSaveArchive CreateArchive(params (string Name, byte[] Data)[] entries)
    {
        var encodedNames = entries.Select(entry => Encoding.Unicode.GetBytes(entry.Name + "\0")).ToArray();
        var tableEnd = 64 + entries.Length * 32;
        var nameOffsets = new int[entries.Length];
        var cursor = tableEnd;
        for (var i = 0; i < entries.Length; i++)
        {
            nameOffsets[i] = cursor;
            cursor += encodedNames[i].Length;
        }
        cursor = (cursor + 15) & ~15;
        var dataOffsets = new int[entries.Length];
        for (var i = 0; i < entries.Length; i++)
        {
            dataOffsets[i] = cursor;
            cursor += entries[i].Data.Length;
        }

        var archive = new byte[cursor];
        "BND4"u8.CopyTo(archive);
        BinaryPrimitives.WriteUInt32LittleEndian(archive.AsSpan(12), (uint)entries.Length);
        for (var i = 0; i < entries.Length; i++)
        {
            var header = 64 + i * 32;
            BinaryPrimitives.WriteUInt64LittleEndian(archive.AsSpan(header + 8), (ulong)entries[i].Data.Length);
            BinaryPrimitives.WriteUInt32LittleEndian(archive.AsSpan(header + 16), (uint)dataOffsets[i]);
            BinaryPrimitives.WriteUInt32LittleEndian(archive.AsSpan(header + 20), (uint)nameOffsets[i]);
            encodedNames[i].CopyTo(archive, nameOffsets[i]);
            entries[i].Data.CopyTo(archive, dataOffsets[i]);
        }
        return DsrSaveArchive.Read(archive);
    }
}
