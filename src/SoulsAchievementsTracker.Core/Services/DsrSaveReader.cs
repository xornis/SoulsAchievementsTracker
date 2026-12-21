using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace SoulsAchievementsTracker.Services;

/// <summary>Reads the little-endian BND4 layout used by DSR .sl2 save files.</summary>
public sealed class DsrSaveArchive
{
    private const int HeaderSize = 64;
    private const int EntryHeaderSize = 32;
    private const int EntryCountOffset = 12;
    private readonly byte[] data;
    private readonly IReadOnlyDictionary<string, Entry> entries;

    private DsrSaveArchive(byte[] data, IReadOnlyDictionary<string, Entry> entries)
    {
        this.data = data;
        this.entries = entries;
    }

    public static DsrSaveArchive Read(string path) => Read(File.ReadAllBytes(path));

    public static DsrSaveArchive Read(byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.Length < HeaderSize || !data.AsSpan(0, 4).SequenceEqual("BND4"u8))
            throw new InvalidDataException("Not a complete BND4 archive.");
        if (data[6] != 0)
            throw new InvalidDataException("Only little-endian DSR BND4 archives are supported.");

        var count = ReadUInt32(data, EntryCountOffset);
        if (count is 0 or > 64)
            throw new InvalidDataException($"Invalid BND4 entry count: {count}.");
        var tableEnd = checked(HeaderSize + (int)count * EntryHeaderSize);
        if (tableEnd > data.Length)
            throw new InvalidDataException("Truncated BND4 entry table.");

        var records = new List<Entry>((int)count);
        var firstDataOffset = int.MaxValue;
        for (var i = 0; i < count; i++)
        {
            var header = HeaderSize + (int)i * EntryHeaderSize;
            var offset = ReadUInt32(data, header + 16);
            if (offset > data.Length)
                throw new InvalidDataException($"BND4 entry {i} has an invalid data offset.");
            firstDataOffset = Math.Min(firstDataOffset, (int)offset);
        }

        for (var i = 0; i < count; i++)
        {
            var header = HeaderSize + (int)i * EntryHeaderSize;
            var size = ReadUInt64(data, header + 8);
            var offset = ReadUInt32(data, header + 16);
            var nameOffset = ReadUInt32(data, header + 20);
            if (size == 0 || size > int.MaxValue || offset > data.Length || size > (ulong)(data.Length - offset))
                throw new InvalidDataException($"BND4 entry {i} has an invalid data boundary.");
            if (nameOffset < tableEnd || nameOffset >= firstDataOffset || (nameOffset & 1) != 0)
                throw new InvalidDataException($"BND4 entry {i} has an invalid name offset.");
            records.Add(new Entry(ReadName(data, (int)nameOffset, firstDataOffset), (int)offset, (int)size));
        }

        var sorted = records.OrderBy(entry => entry.Offset).ToArray();
        var dataStart = sorted[0].Offset;
        if (dataStart < tableEnd)
            throw new InvalidDataException("BND4 entry data overlaps its header table.");
        foreach (var entry in records)
        {
            if (entry.Offset < dataStart)
                throw new InvalidDataException("BND4 entry data overlaps its header table.");
        }
        for (var i = 0; i < sorted.Length - 1; i++)
        {
            if ((long)sorted[i].Offset + sorted[i].Size > sorted[i + 1].Offset)
                throw new InvalidDataException("BND4 entry data ranges overlap.");
        }

        var names = new Dictionary<string, Entry>(StringComparer.Ordinal);
        foreach (var entry in records)
        {
            if (!IsDsrUserDataName(entry.Name))
                throw new InvalidDataException($"Unexpected DSR save entry name: '{entry.Name}'.");
            if (!names.TryAdd(entry.Name, entry))
                throw new InvalidDataException($"Duplicate BND4 entry name: '{entry.Name}'.");
        }
        return new DsrSaveArchive(data, names);
    }

    public IReadOnlyCollection<string> EntryNames => entries.Keys.ToArray();

    public byte[] ReadEntry(string name)
    {
        if (!entries.TryGetValue(name, out var entry))
            throw new KeyNotFoundException($"Save entry '{name}' was not found.");
        return data.AsSpan(entry.Offset, entry.Size).ToArray();
    }

    private static string ReadName(byte[] data, int offset, int limit)
    {
        var end = offset;
        while (end + 1 < limit && (data[end] != 0 || data[end + 1] != 0))
            end += 2;
        if (end + 1 >= limit)
            throw new InvalidDataException("Unterminated BND4 entry name.");
        var name = Encoding.Unicode.GetString(data, offset, end - offset);
        if (name.Length == 0 || name.Any(character => character > 0x7F))
            throw new InvalidDataException("Invalid DSR BND4 entry name.");
        return name;
    }

    private static bool IsDsrUserDataName(string name) =>
        name.Length == 12 && name.StartsWith("USER_DATA", StringComparison.Ordinal) &&
        name.AsSpan(9).IndexOfAnyExceptInRange('0', '9') < 0;

    private static uint ReadUInt32(byte[] data, int offset) => BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(offset, 4));
    private static ulong ReadUInt64(byte[] data, int offset) => BinaryPrimitives.ReadUInt64LittleEndian(data.AsSpan(offset, 8));

    private sealed record Entry(string Name, int Offset, int Size);
}

/// <summary>Validates, decrypts, and normalizes one DSR USER_DATA entry.</summary>
public static class DsrUserData
{
    private static readonly byte[] Key =
    {
        0x01, 0x23, 0x45, 0x67, 0x89, 0xAB, 0xCD, 0xEF,
        0xFE, 0xDC, 0xBA, 0x98, 0x76, 0x54, 0x32, 0x10
    };

    public static byte[] DecryptAndNormalize(byte[] entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        if (entry.Length < 48 || (entry.Length - 16) % 16 != 0)
            throw new InvalidDataException("DSR USER_DATA entry has an invalid length.");
        var checksum = MD5.HashData(entry.AsSpan(16));
        if (!CryptographicOperations.FixedTimeEquals(checksum, entry.AsSpan(0, 16)))
            throw new InvalidDataException("DSR USER_DATA checksum does not match.");

        using var aes = Aes.Create();
        aes.Key = Key;
        aes.IV = entry.AsSpan(16, 16).ToArray();
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.None;
        using var decryptor = aes.CreateDecryptor();
        var plaintext = decryptor.TransformFinalBlock(entry, 16, entry.Length - 16);
        var length = BinaryPrimitives.ReadUInt32LittleEndian(plaintext.AsSpan(16, 4));
        if (length == 0 || length > plaintext.Length - 20)
            throw new InvalidDataException("DSR USER_DATA payload length is invalid.");
        return plaintext.AsSpan(20, (int)length).ToArray();
    }
}
