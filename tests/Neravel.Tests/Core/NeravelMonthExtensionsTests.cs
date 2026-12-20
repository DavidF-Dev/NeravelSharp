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
}
