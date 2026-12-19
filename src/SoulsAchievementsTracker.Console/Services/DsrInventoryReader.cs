using System.Buffers.Binary;

namespace SoulsAchievementsTracker.Services;

public enum DsrInventoryCategory
{
    Weapon,
    Armor,
    Ring,
    Goods,
    Unknown
}

/// <param name="ItemId">The raw 32-bit item ID stored in the character data.</param>
/// <param name="RawType">The complete raw 32-bit inventory type field.</param>
/// <param name="Category">Category decoded from the high nibble of <paramref name="RawType"/>.</param>
/// <param name="Quantity">The raw 32-bit quantity stored in the entry.</param>
public sealed record DsrInventoryEntry(uint ItemId, uint RawType, DsrInventoryCategory Category, uint Quantity);

public sealed record DsrInventoryReadResult(
    bool HasAlignedEndMarker,
    string Status,
    int? AnchorOffset,
    int? EndMarkerOffset,
    int RecordCount,
    int EmptyRecordCount,
    IReadOnlyList<DsrInventoryEntry> Entries,
    IReadOnlyDictionary<DsrInventoryCategory, int> CategoryCounts);

/// <summary>Reads current inventory entries from a normalized DSR character payload.</summary>
public static class DsrInventoryReader
{
    private const int InventorySearchStart = 0x988;
    private const int EntryStride = 28;
    private static readonly byte[] InventoryAnchor =
    {
        0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xA0, 0xBB, 0x0D, 0x00
    };
    private static readonly byte[] EndMarker =
    {
        0x00, 0x00, 0x00, 0x00, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF
    };

    public static IReadOnlyList<DsrInventoryEntry> Read(byte[] normalizedCharacterData)
    {
        ArgumentNullException.ThrowIfNull(normalizedCharacterData);
        return ReadDetailed(normalizedCharacterData).Entries;
    }

    /// <summary>Reads a complete inventory, returning false when its anchor or aligned end marker is absent.</summary>
    public static bool TryRead(byte[] normalizedCharacterData, out IReadOnlyList<DsrInventoryEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(normalizedCharacterData);
        var result = ReadDetailed(normalizedCharacterData);
        entries = result.HasAlignedEndMarker ? result.Entries : Array.Empty<DsrInventoryEntry>();
        return result.HasAlignedEndMarker;
    }

    public static DsrInventoryReadResult ReadDetailed(byte[] normalizedCharacterData)
    {
        ArgumentNullException.ThrowIfNull(normalizedCharacterData);
        if (normalizedCharacterData.Length <= InventorySearchStart)
            return Failure("PayloadTooShort");

        var data = normalizedCharacterData.AsSpan();
        var anchorOffset = data[InventorySearchStart..].IndexOf(InventoryAnchor);
        if (anchorOffset < 0)
            return Failure("AnchorNotFound");
        var start = InventorySearchStart + anchorOffset;

        var markerOffset = data[start..].IndexOf(EndMarker);
        var absoluteMarkerOffset = markerOffset < 0 ? (int?)null : start + markerOffset;
        var end = absoluteMarkerOffset ?? data.Length;
        var recordCount = Math.Max(0, (end - start) / EntryStride);
        var complete = markerOffset >= 0 && markerOffset % EntryStride == 0;
        var entries = new List<DsrInventoryEntry>();
        var emptyRecordCount = 0;

        for (var index = 0; index < recordCount; index++)
        {
            var offset = start + index * EntryStride;
            var rawType = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + 4, 4));
            var itemId = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + 8, 4));
            var quantity = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + 12, 4));
            if (itemId == 0)
            {
                emptyRecordCount++;
                continue;
            }

            var category = (rawType & 0xF0000000) switch
            {
                0x00000000 => DsrInventoryCategory.Weapon,
                0x10000000 => DsrInventoryCategory.Armor,
                0x20000000 => DsrInventoryCategory.Ring,
                0x40000000 => DsrInventoryCategory.Goods,
                _ => DsrInventoryCategory.Unknown
            };
            entries.Add(new DsrInventoryEntry(itemId, rawType, category, quantity));
        }

        var categoryCounts = Enum.GetValues<DsrInventoryCategory>()
            .ToDictionary(category => category, category => entries.Count(entry => entry.Category == category));
        var status = markerOffset < 0
            ? "EndMarkerNotFound"
            : complete
                ? "EndMarkerAlignedCompletenessUnknown"
                : "EndMarkerMisaligned";
        return new DsrInventoryReadResult(complete, status, start, absoluteMarkerOffset, recordCount, emptyRecordCount, entries, categoryCounts);
    }

    private static DsrInventoryReadResult Failure(string status) =>
        new(false, status, null, null, 0, 0, Array.Empty<DsrInventoryEntry>(),
            Enum.GetValues<DsrInventoryCategory>().ToDictionary(category => category, _ => 0));
}
