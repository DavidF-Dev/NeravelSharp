using Neravel.Web.Model;

namespace Neravel.Web.Tests.Model;

public class CivilTextTests
{
    [Fact]
    public void Date_UsesDayShortMonthYear() => Assert.Equal("15 Jan 2027", CivilText.Date(new DateOnly(2027, 1, 15)));

    [Fact]
    public void Time_UsesTwentyFourHourClock() => Assert.Equal("15:03:00", CivilText.Time(new TimeOnly(15, 3)));

    [Fact]
    public void PreciseTime_WholeSecond_HasNoFraction() => Assert.Equal("15:03:00", CivilText.PreciseTime(new TimeOnly(15, 3)));

    [Fact]
    public void PreciseTime_TickStart_ShowsFractionWithoutTrailingZeros() =>
        Assert.Equal("15:02:59.9712", CivilText.PreciseTime(new NeravelTime(62, 70, 83).ToTimeOnly()));

    [Fact]
    public void Range_WithinOneMonth_NamesMonthOnce() =>
        Assert.Equal("15 – 28 January 2027", CivilText.Range(new DateOnly(2027, 1, 15), new DateOnly(2027, 1, 28)));

    [Fact]
    public void Range_AcrossMonths_NamesBothMonths() =>
        Assert.Equal("29 January – 11 February 2027", CivilText.Range(new DateOnly(2027, 1, 29), new DateOnly(2027, 2, 11)));

    [Fact]
    public void ShortRange_WithinOneMonth_IsCompact() =>
        Assert.Equal("1 – 14 Jan", CivilText.ShortRange(new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 14)));

    [Fact]
    public void ShortRange_AcrossMonths_NamesBothMonths() =>
        Assert.Equal("29 Jan – 11 Feb", CivilText.ShortRange(new DateOnly(2027, 1, 29), new DateOnly(2027, 2, 11)));

    [Theory]
    [InlineData(0, "0 min")]
    [InlineData(54_000_000_000, "1 h 30 min")]
    [InlineData(8_640_000_000, "14 min 24 s")]
    [InlineData(86_400_000, "8.64 s")]
    [InlineData(864_000, "86.4 ms")]
    public void Duration_ShowsNonZeroParts(long ticks, string expected) =>
        Assert.Equal(expected, CivilText.Duration(TimeSpan.FromTicks(ticks)));

    [Fact]
    public void GroupDigits_SeparatesThousandsWithSpaces() => Assert.Equal("1 000 000", CivilText.GroupDigits(1_000_000));
}
