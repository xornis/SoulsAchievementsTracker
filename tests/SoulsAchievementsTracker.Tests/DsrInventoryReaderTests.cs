using System.Buffers.Binary;
using SoulsAchievementsTracker.Services;
using Xunit;

namespace SoulsAchievementsTracker.Tests;

public sealed class DsrInventoryReaderTests
{
    [Fact]
    public void ReadsOccupiedSlotsAndKnownCategories()
    {
        var payload = CreatePayload(
            (0x00000000, 900000, 3),
            (0x10000000, 1000, 1),
            (0x20000000, 2000, 2),
            (0x40000000, 4000, 5));

        Assert.Equal(0u, BinaryPrimitives.ReadUInt32LittleEndian(payload.AsSpan(0x378)));
        Assert.Equal(900000u, BinaryPrimitives.ReadUInt32LittleEndian(payload.AsSpan(0x378 + 4)));
        Assert.Equal(3u, BinaryPrimitives.ReadUInt32LittleEndian(payload.AsSpan(0x378 + 8)));
        Assert.Equal(1u, BinaryPrimitives.ReadUInt32LittleEndian(payload.AsSpan(0x378 + 0x10)));

        var result = DsrInventoryReader.ReadDetailed(payload);

        Assert.True(result.IsComplete);
        Assert.Equal(2048, result.InspectedSlotCount);
        Assert.Equal(4, result.OccupiedSlotCount);
        Assert.Equal(2044, result.EmptySlotCount);
        Assert.Collection(result.Entries,
            entry => AssertEntry(entry, 900000, 0x00000000, DsrInventoryCategory.Weapon, 3),
            entry => AssertEntry(entry, 1000, 0x10000000, DsrInventoryCategory.Armor, 1),
            entry => AssertEntry(entry, 2000, 0x20000000, DsrInventoryCategory.Ring, 2),
            entry => AssertEntry(entry, 4000, 0x40000000, DsrInventoryCategory.Goods, 5));
    }

    [Fact]
    public void ContinuesAfterEmptySlotsAndExcludesThem()
    {
        var payload = CreatePayload(
            (0, 900000, 1),
            (0, 0, 0),
            (0x10000000, 1000, 1));
        BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(0x378 + 28 + 4), uint.MaxValue);
        BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(0x378 + 28 + 8), uint.MaxValue);
        BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(0x378 + 28 + 12), uint.MaxValue);
        BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(0x378 + 28 + 0x10), 0);

        var result = DsrInventoryReader.ReadDetailed(payload);

        Assert.True(result.IsComplete);
        Assert.Equal(new uint[] { 900000, 1000 }, result.Entries.Select(entry => entry.ItemId));
        Assert.Equal(2, result.OccupiedSlotCount);
        Assert.Equal(2046, result.EmptySlotCount);
    }

    [Fact]
    public void RetainsUnknownItemIdsAndCategories()
    {
        const uint unknownId = 0xDEADBEEF;
        const uint unknownType = 0x30001234;
        var entry = DsrInventoryReader.Read(CreatePayload((unknownType, unknownId, 7))).Single();

        Assert.Equal(unknownId, entry.ItemId);
        Assert.Equal(unknownType, entry.RawType);
        Assert.Equal(DsrInventoryCategory.Unknown, entry.Category);
        Assert.Equal(7u, entry.Quantity);
    }

    [Fact]
    public void RejectsTruncatedTableAndDoesNotReturnPartialTryReadInventory()
    {
        var payload = CreatePayload((0, 900000, 1))[..^1];

        var result = DsrInventoryReader.ReadDetailed(payload);

        Assert.False(result.IsComplete);
        Assert.Equal("InventoryTableTruncated", result.Status);
        Assert.Equal(2047, result.InspectedSlotCount);
        Assert.Single(result.Entries);
        Assert.False(DsrInventoryReader.TryRead(payload, out var entries));
        Assert.Empty(entries);
    }

    [Fact]
    public void RejectsInvalidExistsValues()
    {
        var payload = CreatePayload((0, 900000, 1));
        BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(0x378 + 2 * 28 + 0x10), 2);

        var result = DsrInventoryReader.ReadDetailed(payload);

        Assert.False(result.IsComplete);
        Assert.Equal("InvalidExistsValue", result.Status);
        Assert.Equal(2048, result.InspectedSlotCount);
        Assert.Equal(1, result.OccupiedSlotCount);
        Assert.Equal(2046, result.EmptySlotCount);
    }

    [Fact]
    public void DetailedReadReportsTableOffsetCountsCategoriesAndFailures()
    {
        var complete = DsrInventoryReader.ReadDetailed(CreatePayload(
            (0, 900000, 1),
            (0x10000000, 1000, 1)));
        var incomplete = DsrInventoryReader.ReadDetailed(new byte[0x1000]);

        Assert.True(complete.IsComplete);
        Assert.Equal("Complete", complete.Status);
        Assert.Equal(0x378, complete.TableOffset);
        Assert.Equal(2048, complete.InspectedSlotCount);
        Assert.Equal(2, complete.OccupiedSlotCount);
        Assert.Equal(2046, complete.EmptySlotCount);
        Assert.Equal(1, complete.CategoryCounts[DsrInventoryCategory.Weapon]);
        Assert.Equal(1, complete.CategoryCounts[DsrInventoryCategory.Armor]);
        Assert.False(incomplete.IsComplete);
        Assert.Equal("InventoryTableTruncated", incomplete.Status);
        Assert.Equal(114, incomplete.InspectedSlotCount);
        Assert.Equal(0x378, incomplete.TableOffset);
    }

    private static void AssertEntry(DsrInventoryEntry entry, uint itemId, uint rawType, DsrInventoryCategory category, uint quantity)
    {
        Assert.Equal(itemId, entry.ItemId);
        Assert.Equal(rawType, entry.RawType);
        Assert.Equal(category, entry.Category);
        Assert.Equal(quantity, entry.Quantity);
    }

    private static byte[] CreatePayload(params (uint RawType, uint ItemId, uint Quantity)[] entries)
    {
        const int tableOffset = 0x378;
        const int stride = 28;
        var payload = new byte[tableOffset + 2048 * stride];
        for (var i = 0; i < entries.Length; i++)
        {
            var offset = tableOffset + i * stride;
            BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(offset), entries[i].RawType);
            BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(offset + 4), entries[i].ItemId);
            BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(offset + 8), entries[i].Quantity);
            BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(offset + 0x10), 1);
        }
        return payload;
    }
}
