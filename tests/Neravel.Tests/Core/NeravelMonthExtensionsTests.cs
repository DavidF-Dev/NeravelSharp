namespace Neravel.Tests.Core;

public class NeravelMonthExtensionsTests
{
    private static readonly string[] ExpectedNames =
    [
        "Aren", "Bernal", "Ciren", "Doria", "Elen", "Faron", "Galen", "Havor", "Ivara",
        "Jorin", "Kalen", "Lyris", "Meran", "Nover", "Orin", "Peren", "Quorin", "Ravel",
        "Seren", "Taryn", "Ulen", "Verin", "Wexel", "Xyra", "Yorin", "Zyra",
    ];

    [Fact]
    public void Enum_HasTwentySixMonthsFromAToZ()
    {
        NeravelMonth[] values = Enum.GetValues<NeravelMonth>();

        Assert.Equal(26, values.Length);
        Assert.Equal(0, (int)NeravelMonth.A);
        Assert.Equal(25, (int)NeravelMonth.Z);
    }

    [Fact]
    public void GetLetter_EveryMonth_ReturnsLetterMatchingName()
    {
        foreach (NeravelMonth month in Enum.GetValues<NeravelMonth>())
        {
            Assert.Equal(month.ToString()[0], month.GetLetter());
            Assert.Equal((char)('A' + (int)month), month.GetLetter());
        }
    }

    [Fact]
    public void GetSpokenName_EveryMonth_ReturnsNameFromSpecification()
    {
        foreach (NeravelMonth month in Enum.GetValues<NeravelMonth>())
        {
            string name = month.GetSpokenName();
            Assert.Equal(ExpectedNames[(int)month], name);
            Assert.Equal(month.GetLetter(), name[0]);
        }
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(26)]
    [InlineData(int.MaxValue)]
    [InlineData(int.MinValue)]
    public void GetLetter_UndefinedMonth_Throws(int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ((NeravelMonth)value).GetLetter());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(26)]
    public void GetSpokenName_UndefinedMonth_Throws(int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ((NeravelMonth)value).GetSpokenName());
    }

    [Fact]
    public void ParseName_EveryLetterAndNameInAnyCase_ReturnsMonth()
    {
        foreach (NeravelMonth month in Enum.GetValues<NeravelMonth>())
        {
            string name = ExpectedNames[(int)month];
            foreach (string text in new[] { month.ToString(), month.ToString().ToLowerInvariant(), name, name.ToUpperInvariant(), name.ToLowerInvariant() })
            {
                Assert.Equal(month, NeravelMonth.ParseName(text));
                Assert.Equal(month, NeravelMonth.ParseName(text.AsSpan()));
                Assert.True(NeravelMonth.TryParseName(text, out NeravelMonth parsed));
                Assert.Equal(month, parsed);
            }
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData(" B")]
    [InlineData("B ")]
    [InlineData("Bern")]
    [InlineData("Bernals")]
    [InlineData("Aren1")]
    [InlineData("1")]
    [InlineData("@")]
    [InlineData("[")]
    [InlineData("AA")]
    [InlineData("C\u0131ren")]
    public void TryParseName_NotALetterOrName_ReturnsFalse(string text)
    {
        text = System.Text.RegularExpressions.Regex.Unescape(text);

        Assert.False(NeravelMonth.TryParseName(text, out NeravelMonth month));
        Assert.Equal(default, month);
        Assert.False(NeravelMonth.TryParseName(text.AsSpan(), out _));
        Assert.Throws<FormatException>(() => NeravelMonth.ParseName(text));
    }

    [Fact]
    public void TryParseName_Null_ReturnsFalse()
    {
        Assert.False(NeravelMonth.TryParseName((string?)null, out _));
        Assert.Throws<ArgumentNullException>(() => NeravelMonth.ParseName((string)null!));
    }
}
