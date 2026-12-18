using SoulsAchievementsTracker.Models;
using Xunit;

namespace SoulsAchievementsTracker.Tests;

public sealed class DSRCharacterTests
{
    [Fact]
    public void ReadsHumanityByteAtNormalizedOffsetD0InsteadOfTheEarlierEightByteRange()
    {
        var payload = new byte[0x200];
        payload[0xCC] = 7;
        payload[0xD0] = 1;
        payload[0xD4] = 15;

        var character = new DSRCharacter(payload);

        Assert.Equal(1L, character.Humanity);
    }
}
