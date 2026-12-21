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
    bool IsComplete,
    string Status,
    int TableOffset,
    int InspectedSlotCount,
    int OccupiedSlotCount,
    int EmptySlotCount,
    IReadOnlyList<DsrInventoryEntry> Entries,
    IReadOnlyDictionary<DsrInventoryCategory, int> CategoryCounts);

/// <summary>Reads current inventory entries from a normalized DSR character payload.</summary>
public static class DsrInventoryReader
{
    private const int InventoryTableOffset = 0x378;
    private const int EntryStride = 28;
    private const int SlotCount = 2048;
    private const int ExistsOffset = 0x10;

    public static IReadOnlyList<DsrInventoryEntry> Read(byte[] normalizedCharacterData)
    {
        ArgumentNullException.ThrowIfNull(normalizedCharacterData);
        return ReadDetailed(normalizedCharacterData).Entries;
    }

    /// <summary>Reads the inventory, returning false unless every slot is available and valid.</summary>
    public static bool TryRead(byte[] normalizedCharacterData, out IReadOnlyList<DsrInventoryEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(normalizedCharacterData);
        var result = ReadDetailed(normalizedCharacterData);
        entries = result.IsComplete ? result.Entries : Array.Empty<DsrInventoryEntry>();
        return result.IsComplete;
    }

    public static DsrInventoryReadResult ReadDetailed(byte[] normalizedCharacterData)
    {
        ArgumentNullException.ThrowIfNull(normalizedCharacterData);
        var availableBytes = Math.Max(0, normalizedCharacterData.Length - InventoryTableOffset);
        var inspectedSlotCount = Math.Min(SlotCount, availableBytes / EntryStride);
        var entries = new List<DsrInventoryEntry>();
        var occupiedSlotCount = 0;
        var emptySlotCount = 0;
        var hasInvalidExistsValue = false;
        var data = normalizedCharacterData.AsSpan();

        for (var index = 0; index < inspectedSlotCount; index++)
        {
            var offset = InventoryTableOffset + index * EntryStride;
            var exists = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + ExistsOffset, sizeof(uint)));
            if (exists == 0)
            {
                emptySlotCount++;
                continue;
            }
            if (exists != 1)
            {
                hasInvalidExistsValue = true;
                continue;
            }

            occupiedSlotCount++;
            var rawType = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset, sizeof(uint)));
            var itemId = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + 4, sizeof(uint)));
            var quantity = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(offset + 8, sizeof(uint)));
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

        var isComplete = inspectedSlotCount == SlotCount && !hasInvalidExistsValue;
        var status = inspectedSlotCount != SlotCount
            ? "InventoryTableTruncated"
            : hasInvalidExistsValue
                ? "InvalidExistsValue"
                : "Complete";
        var categoryCounts = Enum.GetValues<DsrInventoryCategory>()
            .ToDictionary(category => category, category => entries.Count(entry => entry.Category == category));
        return new DsrInventoryReadResult(isComplete, status, InventoryTableOffset, inspectedSlotCount,
            occupiedSlotCount, emptySlotCount, entries, categoryCounts);
    }
}
