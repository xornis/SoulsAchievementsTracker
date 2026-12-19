using System.Buffers.Binary;
using SoulsAchievementsTracker.Services;
using Xunit;

namespace SoulsAchievementsTracker.Tests;

public sealed class DsrInventoryReaderTests
{
    [Fact]
    public void ReadsRawIdsQuantitiesAndKnownCategories()
    {
        var payload = CreatePayload(
            (0x00000000, 900000, 3),
            (0x10000000, 1000, 1),
            (0x20000000, 2000, 2),
            (0x40000000, 4000, 5));

        var entries = DsrInventoryReader.Read(payload);

        Assert.Collection(entries,
            entry => AssertEntry(entry, 900000, 0x00000000, DsrInventoryCategory.Weapon, 3),
            entry => AssertEntry(entry, 1000, 0x10000000, DsrInventoryCategory.Armor, 1),
            entry => AssertEntry(entry, 2000, 0x20000000, DsrInventoryCategory.Ring, 2),
            entry => AssertEntry(entry, 4000, 0x40000000, DsrInventoryCategory.Goods, 5));
    }

    [Fact]
    public void StopsAtEndMarker()
    {
        var payload = CreatePayload(new[] { (0x00000000u, 900000u, 1u) }, includeEndMarker: false, trailingBytes: 40);
        var marker = 0x988 + 28;
        BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(marker + 4), uint.MaxValue);
        BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(marker + 8), uint.MaxValue);
        BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(marker + 16), 0x10000000);
        BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(marker + 20), 777);
        BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(marker + 24), 2);

        var entries = DsrInventoryReader.Read(payload);

        Assert.Single(entries);
        Assert.Equal(900000u, entries[0].ItemId);
    }

    [Fact]
    public void RetainsUnknownItemIdsAndCategories()
    {
        const uint unknownId = 0xDEADBEEF;
        const uint unknownType = 0x30001234;
        var entries = DsrInventoryReader.Read(CreatePayload((0, 900000, 1), (unknownType, unknownId, 7)));

        Assert.Equal(unknownId, entries[1].ItemId);
        Assert.Equal(unknownType, entries[1].RawType);
        Assert.Equal(DsrInventoryCategory.Unknown, entries[1].Category);
        Assert.Equal(7u, entries[1].Quantity);
    }

    [Fact]
    public void IgnoresEmptyAndIncompleteRecordsAndReturnsEmptyWithoutAnchor()
    {
        var payload = CreatePayload(new[] { (0u, 900000u, 1u), (0x10000000u, 0u, 0u), (0x20000000u, 2345u, 4u) }, includeEndMarker: false, trailingBytes: 7);
        var entries = DsrInventoryReader.Read(payload);

        Assert.Equal(new uint[] { 900000, 2345 }, entries.Select(entry => entry.ItemId));
        Assert.Empty(DsrInventoryReader.Read(new byte[0x1000]));
        Assert.Empty(DsrInventoryReader.Read(new byte[] { 1, 2, 3 }));
    }

    [Fact]
    public void TryReadReportsOnlyAnchoredInventoriesWithAlignedEndMarkerAsComplete()
    {
        var completePayload = CreatePayload((0, 900000, 1));
        var incompletePayload = CreatePayload(new[] { (0u, 900000u, 1u) }, includeEndMarker: false, trailingBytes: 0);
        var unalignedMarkerPayload = CreatePayload(
            new[] { (0u, 900000u, 1u) },
            includeEndMarker: true,
            trailingBytes: 0,
            paddingBeforeEndMarker: 1);

        Assert.True(DsrInventoryReader.TryRead(completePayload, out var entries));
        Assert.Single(entries);
        Assert.False(DsrInventoryReader.TryRead(incompletePayload, out _));
        Assert.False(DsrInventoryReader.TryRead(unalignedMarkerPayload, out _));
        Assert.False(DsrInventoryReader.TryRead(new byte[0x1000], out _));
    }

    [Fact]
    public void DetailedReadReportsOffsetsCountsCategoriesAndFailureStatus()
    {
        var complete = DsrInventoryReader.ReadDetailed(CreatePayload(
            (0, 900000, 1),
            (0x10000000, 1000, 1)));
        var incomplete = DsrInventoryReader.ReadDetailed(new byte[0x1000]);

        Assert.True(complete.HasAlignedEndMarker);
        Assert.Equal("EndMarkerAlignedCompletenessUnknown", complete.Status);
        Assert.Equal(0x988, complete.AnchorOffset);
        Assert.Equal(0x988 + 2 * 28, complete.EndMarkerOffset);
        Assert.Equal(2, complete.RecordCount);
        Assert.Equal(2, complete.Entries.Count);
        Assert.Equal(1, complete.CategoryCounts[DsrInventoryCategory.Weapon]);
        Assert.Equal(1, complete.CategoryCounts[DsrInventoryCategory.Armor]);
        Assert.False(incomplete.HasAlignedEndMarker);
        Assert.Equal("AnchorNotFound", incomplete.Status);
        Assert.Null(incomplete.AnchorOffset);
    }

    private static void AssertEntry(DsrInventoryEntry entry, uint itemId, uint rawType, DsrInventoryCategory category, uint quantity)
    {
        Assert.Equal(itemId, entry.ItemId);
        Assert.Equal(rawType, entry.RawType);
        Assert.Equal(category, entry.Category);
        Assert.Equal(quantity, entry.Quantity);
    }

    private static byte[] CreatePayload(params (uint RawType, uint ItemId, uint Quantity)[] entries) =>
        CreatePayload(entries, includeEndMarker: true, trailingBytes: 0);

    private static byte[] CreatePayload(
        (uint RawType, uint ItemId, uint Quantity)[] entries,
        bool includeEndMarker,
        int trailingBytes,
        int paddingBeforeEndMarker = 0)
    {
        const int start = 0x988;
        var endLength = includeEndMarker ? 12 : 0;
        var payload = new byte[start + entries.Length * 28 + paddingBeforeEndMarker + endLength + trailingBytes];
        for (var i = 0; i < entries.Length; i++)
        {
            var offset = start + i * 28;
            BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(offset + 4), entries[i].RawType);
            BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(offset + 8), entries[i].ItemId);
            BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(offset + 12), entries[i].Quantity);
        }

        if (includeEndMarker)
        {
            var marker = start + entries.Length * 28 + paddingBeforeEndMarker;
            BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(marker + 4), uint.MaxValue);
            BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(marker + 8), uint.MaxValue);
        }
        return payload;
    }
}
