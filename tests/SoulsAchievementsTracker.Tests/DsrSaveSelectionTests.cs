using SoulsAchievementsTracker.Services;
using Xunit;

namespace SoulsAchievementsTracker.Tests;

public sealed class DsrSaveSelectionTests
{
    [Fact]
    public void ReportsAvailableFormatsAndSelectsNewestFileWithinChosenFormat()
    {
        var files = new[]
        {
            new DsrSaveFile("older.sl2", ".sl2", DateTime.UnixEpoch),
            new DsrSaveFile("newer.sl2", ".sl2", DateTime.UnixEpoch.AddDays(1)),
            new DsrSaveFile("active.co2", ".co2", DateTime.UnixEpoch.AddHours(1))
        };

        Assert.Equal(new[] { ".co2", ".sl2" }, DsrSaveSelection.AvailableFormats(files));
        Assert.Equal("newer.sl2", DsrSaveSelection.SelectNewest(files, ".sl2")?.Path);
        Assert.Equal("active.co2", DsrSaveSelection.SelectNewest(files, ".co2")?.Path);
    }

    [Fact]
    public void SelectsSingleAvailableFormatWithoutAmbiguousChoice()
    {
        var files = new[] { new DsrSaveFile("latest.co2", ".co2", DateTime.UnixEpoch) };

        Assert.Equal(new[] { ".co2" }, DsrSaveSelection.AvailableFormats(files));
        Assert.Equal("latest.co2", DsrSaveSelection.SelectNewest(files, ".co2")?.Path);
    }
}
