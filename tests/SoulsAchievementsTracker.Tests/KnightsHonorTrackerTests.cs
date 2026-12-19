using SoulsAchievementsTracker.Services;
using Xunit;

namespace SoulsAchievementsTracker.Tests;

public sealed class KnightsHonorTrackerTests
{
    [Fact]
    public void DefinesAllFortySevenRequirementsSeparatelyAsWeapons()
    {
        Assert.Equal(47, KnightsHonorTracker.AllRequirements.Count);
        Assert.Equal(47, KnightsHonorTracker.AllRequirements.Select(requirement => requirement.Name).Distinct().Count());
        Assert.All(KnightsHonorTracker.AllRequirements, requirement => Assert.Equal(DsrInventoryCategory.Weapon, requirement.Category));
    }

    [Fact]
    public void MatchesEveryConfirmedVariantRootUsingTheEncodedRoot()
    {
        foreach (var requirement in KnightsHonorTracker.AllRequirements)
        foreach (var root in requirement.VariantRoots.Where(root => root.IsConfirmed))
        {
            var inventory = new[] { new DsrInventoryEntry(root.ItemIdRoot + 907, 0, DsrInventoryCategory.Weapon, 1) };
            var result = KnightsHonorTracker.Evaluate(inventory).Requirements.Single(item => item.Requirement == requirement);
            Assert.Equal(KnightsHonorState.Collected, result.State);
        }
    }

    [Fact]
    public void KeepsCategoryAsPartOfItemIdentity()
    {
        var requirement = KnightsHonorTracker.AllRequirements.Single(item => item.Name == "Drake Sword");
        var inventory = new[] { new DsrInventoryEntry(211907, 0x10000000, DsrInventoryCategory.Armor, 1) };

        var result = KnightsHonorTracker.Evaluate(inventory).Requirements.Single(item => item.Requirement == requirement);

        Assert.Equal(KnightsHonorState.Missing, result.State);
    }

    [Fact]
    public void ExposesMatchedRawItemIdsForRequirementDiagnostics()
    {
        var inventory = new[] { new DsrInventoryEntry(211907, 0, DsrInventoryCategory.Weapon, 1) };

        var result = KnightsHonorTracker.Evaluate(inventory).Requirements
            .Single(item => item.Requirement.Name == "Drake Sword");

        Assert.Equal(KnightsHonorState.Collected, result.State);
        Assert.Equal(new uint[] { 211907 }, result.MatchingItemIds);
    }

    [Fact]
    public void ReportsUnknownWhenInventoryWasNotReadAndExcludesUnknownFromProgress()
    {
        var progress = KnightsHonorTracker.Evaluate(null);

        Assert.Equal(47, progress.UnknownCount);
        Assert.Equal(0, progress.ConfirmedCount);
        Assert.Equal(0, progress.Percentage);
    }

    [Fact]
    public void EmptySuccessfullyReadInventoryIsMissingExceptForUnconfirmedCursedRootMapping()
    {
        var progress = KnightsHonorTracker.Evaluate(Array.Empty<DsrInventoryEntry>());
        var cursed = progress.Requirements.Single(result => result.Requirement.Name == "Greatsword of Artorias (Cursed)");

        Assert.Equal(46, progress.MissingCount);
        Assert.Equal(1, progress.UnknownCount);
        Assert.Equal(KnightsHonorState.Unknown, cursed.State);
    }

    [Fact]
    public void ProgressUsesOnlyCollectedAndMissingRequirementsAsItsDenominator()
    {
        var inventory = new[] { new DsrInventoryEntry(211907, 0, DsrInventoryCategory.Weapon, 1) };
        var progress = KnightsHonorTracker.Evaluate(inventory);

        Assert.Equal(1, progress.CollectedCount);
        Assert.Equal(45, progress.MissingCount);
        Assert.Equal(1, progress.UnknownCount);
        Assert.Equal(46, progress.ConfirmedCount);
        Assert.Equal(100d / 46, progress.Percentage, precision: 10);
    }

    [Fact]
    public void KeepsDisputedItemsOutsideTheFortySevenRequirements()
    {
        Assert.Equal(3, KnightsHonorTracker.DisputedItems.Count);
        Assert.DoesNotContain(KnightsHonorTracker.AllRequirements,
            requirement => KnightsHonorTracker.DisputedItems.Any(item => item.Name == requirement.Name));
    }

    [Fact]
    public void DoesNotConfirmCursedRequirementFromItsUnverifiedAlternativeRoot()
    {
        var inventory = new[] { new DsrInventoryEntry(312907, 0, DsrInventoryCategory.Weapon, 1) };
        var result = KnightsHonorTracker.Evaluate(inventory).Requirements.Single(item => item.Requirement.Name == "Greatsword of Artorias (Cursed)");

        Assert.Equal(KnightsHonorState.Unknown, result.State);
    }
}
