using System.Text;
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

    [Fact]
    public void StopsCharacterNameAtFirstUtf16NullBeforeTrailingControlCharacters()
    {
        var payload = new byte[0x200];
        var storedName = Encoding.Unicode.GetBytes("*******\0鄨∣\0\0의\r");
        storedName.CopyTo(payload, 0x108 - 20);

        var character = new DSRCharacter(payload);

        Assert.Equal("*******", character.Name);
        Assert.DoesNotContain('\r', character.Name);
        Assert.All(character.Name, character => Assert.InRange(character, ' ', '~'));
    }

    [Theory]
    [InlineData("A", "hidden")]
    [InlineData("Knight", "\rX")]
    [InlineData("Longer", "\u001B[2J")]
    public void StopsNameAtFirstUtf16NullForDifferentNamesAndTrailingData(string name, string trailingData)
    {
        var payload = new byte[0x200];
        Encoding.Unicode.GetBytes(name + "\0" + trailingData).CopyTo(payload, 0x108 - 20);

        var character = new DSRCharacter(payload);

        Assert.Equal(name, character.Name);
    }

    [Fact]
    public void ReadsTheFullFixedLengthNameFieldWhenNullTerminatorIsAbsent()
    {
        const string name = "ABCDEFGHIJKLMNOP";
        var payload = new byte[0x200];
        Encoding.Unicode.GetBytes(name).CopyTo(payload, 0x108 - 20);

        var character = new DSRCharacter(payload);

        Assert.Equal(name, character.Name);
    }
}
