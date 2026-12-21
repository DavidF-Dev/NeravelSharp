namespace Neravel.Tests.Core;

public class NeravelDateTests
{
    [Fact]
    public void Default_IsYearOneA01()
    {
        NeravelDate date = default;

        Assert.Equal(1, date.Year);
        Assert.Equal(NeravelMonth.A, date.Month);
        Assert.Equal(1, date.Day);
        Assert.Equal(0, date.DayNumber);
        Assert.Equal(DayOfWeek.Monday, date.DayOfWeek);
        Assert.Equal(NeravelDate.MinValue, date);
    }

    [Fact]
    public void MinValue_IsYearOneA01()
    {
        Assert.Equal(new NeravelDate(1, NeravelMonth.A, 1), NeravelDate.MinValue);
        Assert.Equal(DateOnly.MinValue, NeravelDate.MinValue.ToDateOnly());
    }

    [Fact]
    public void MaxValue_Is9999Z15()
    {
        NeravelDate max = NeravelDate.MaxValue;

        Assert.Equal(new NeravelDate(9999, NeravelMonth.Z, 15), max);
        Assert.Equal(DateOnly.MaxValue, max.ToDateOnly());
        Assert.Equal(DateOnly.MaxValue.DayNumber, max.DayNumber);
        Assert.True(max.IsThreshold);
        Assert.Equal(365, max.DayOfYear);
    }

    [Theory]
    [InlineData(2027, 1, 1, NeravelMonth.A, 1)]
    [InlineData(2027, 1, 15, NeravelMonth.B, 1)]
    [InlineData(2027, 12, 29, NeravelMonth.Z, 13)]
    [InlineData(2027, 12, 30, NeravelMonth.Z, 14)]
    [InlineData(2027, 12, 31, NeravelMonth.Z, 15)]
    [InlineData(2028, 12, 29, NeravelMonth.Z, 14)]
    [InlineData(2028, 12, 30, NeravelMonth.Z, 15)]
    [InlineData(2028, 12, 31, NeravelMonth.Z, 16)]
    public void FromDateOnly_SpecificationExamples_GiveExpectedMonthAndDay(int year, int civilMonth, int civilDay, NeravelMonth month, int day)
    {
        NeravelDate date = NeravelDate.FromDateOnly(new DateOnly(year, civilMonth, civilDay));

        Assert.Equal(year, date.Year);
        Assert.Equal(month, date.Month);
        Assert.Equal(day, date.Day);
        Assert.Equal(day > 14, date.IsThreshold);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10000)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void Constructor_YearOutOfRange_Throws(int year)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new NeravelDate(year, NeravelMonth.A, 1));
        Assert.Equal("year", ex.ParamName);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(26)]
    public void Constructor_UndefinedMonth_Throws(int month)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new NeravelDate(2027, (NeravelMonth)month, 1));
        Assert.Equal("month", ex.ParamName);
    }

    [Fact]
    public void Constructor_DayZero_ThrowsForEveryMonth()
    {
        foreach (NeravelMonth month in Enum.GetValues<NeravelMonth>())
        {
            var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new NeravelDate(2027, month, 0));
            Assert.Equal("day", ex.ParamName);
        }
    }

    [Fact]
    public void Constructor_Day15_ThrowsForEveryMonthExceptZ()
    {
        foreach (NeravelMonth month in Enum.GetValues<NeravelMonth>())
        {
            if (month == NeravelMonth.Z)
            {
                continue;
            }

            Assert.Throws<ArgumentOutOfRangeException>(() => new NeravelDate(2028, month, 15));
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(1900)]
    [InlineData(2000)]
    [InlineData(2027)]
    [InlineData(2028)]
    [InlineData(9999)]
    public void Constructor_Z15_IsValidInEveryYear(int year)
    {
        NeravelDate date = new(year, NeravelMonth.Z, 15);

        Assert.True(date.IsThreshold);
        Assert.Equal(365, date.DayOfYear);
    }

    [Theory]
    [InlineData(2028, true)]
    [InlineData(2027, false)]
    [InlineData(1900, false)]
    [InlineData(2000, true)]
    [InlineData(2100, false)]
    [InlineData(4, true)]
    [InlineData(9999, false)]
    public void Constructor_Z16_IsValidOnlyInLeapYears(int year, bool valid)
    {
        if (valid)
        {
            NeravelDate date = new(year, NeravelMonth.Z, 16);
            Assert.Equal(366, date.DayOfYear);
            Assert.Equal(new DateOnly(year, 12, 31), date.ToDateOnly());
        }
        else
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new NeravelDate(year, NeravelMonth.Z, 16));
        }
    }

    [Fact]
    public void Constructor_Z17_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new NeravelDate(2028, NeravelMonth.Z, 17));
    }

    [Theory]
    [InlineData(2027, 0)]
    [InlineData(2027, 366)]
    [InlineData(2028, 367)]
    [InlineData(2028, -1)]
    public void FromDayOfYear_DayOutOfRange_Throws(int year, int dayOfYear)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.FromDayOfYear(year, dayOfYear));
        Assert.Equal("dayOfYear", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10000)]
    public void FromDayOfYear_YearOutOfRange_Throws(int year)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.FromDayOfYear(year, 1));
    }

    [Fact]
    public void FromDayOfYear_Day366InLeapYear_IsZ16()
    {
        Assert.Equal(new NeravelDate(2028, NeravelMonth.Z, 16), NeravelDate.FromDayOfYear(2028, 366));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3_652_059)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void FromDayNumber_OutOfRange_Throws(int dayNumber)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.FromDayNumber(dayNumber));
        Assert.Equal("dayNumber", ex.ParamName);
    }

    [Fact]
    public void FromDayNumber_Bounds_GiveMinAndMax()
    {
        Assert.Equal(NeravelDate.MinValue, NeravelDate.FromDayNumber(0));
        Assert.Equal(NeravelDate.MaxValue, NeravelDate.FromDayNumber(3_652_058));
    }

    [Theory]
    [InlineData(DateTimeKind.Unspecified)]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    public void FromDateTime_IgnoresKindAndTimeOfDay(DateTimeKind kind)
    {
        DateTime value = new(2027, 1, 15, 23, 59, 59, 999, kind);

        Assert.Equal(new NeravelDate(2027, NeravelMonth.B, 1), NeravelDate.FromDateTime(value));
    }

    [Fact]
    public void FromDateTime_Extremes_GiveMinAndMax()
    {
        Assert.Equal(NeravelDate.MinValue, NeravelDate.FromDateTime(DateTime.MinValue));
        Assert.Equal(NeravelDate.MaxValue, NeravelDate.FromDateTime(DateTime.MaxValue));
    }

    [Theory]
    [InlineData(DateTimeKind.Unspecified)]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    public void ToDateTime_CombinesDateAndTimeExactly(DateTimeKind kind)
    {
        NeravelDate date = new(2027, NeravelMonth.B, 1);
        DateTime result = date.ToDateTime(NeravelTime.FromTickOfDay(500_000), kind);

        Assert.Equal(new DateTime(2027, 1, 15, 12, 0, 0, kind), result);
        Assert.Equal(kind, result.Kind);
    }

    [Fact]
    public void ToDateTime_DefaultKind_IsUnspecified()
    {
        Assert.Equal(DateTimeKind.Unspecified, default(NeravelDate).ToDateTime(NeravelTime.Midnight).Kind);
    }

    [Fact]
    public void ToDateTime_MaxValueAtLastTick_IsStartOfLastTick()
    {
        DateTime result = NeravelDate.MaxValue.ToDateTime(NeravelTime.MaxValue);

        Assert.Equal(DateTime.MaxValue.Ticks - 863_999, result.Ticks);
    }

    [Fact]
    public void DaysInMonth_IsAlways14()
    {
        foreach (int year in new[] { 1, 2027, 2028, 9999 })
        {
            foreach (NeravelMonth month in Enum.GetValues<NeravelMonth>())
            {
                Assert.Equal(14, NeravelDate.DaysInMonth(year, month));
            }
        }
    }

    [Fact]
    public void DaysInMonth_InvalidArguments_Throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.DaysInMonth(0, NeravelMonth.A));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.DaysInMonth(10000, NeravelMonth.A));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.DaysInMonth(2027, (NeravelMonth)26));
    }

    [Theory]
    [InlineData(2027, 1)]
    [InlineData(2028, 2)]
    [InlineData(1900, 1)]
    [InlineData(2000, 2)]
    public void ThresholdDays_DependsOnLeapYear(int year, int expected)
    {
        Assert.Equal(expected, NeravelDate.ThresholdDays(year));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10000)]
    public void ThresholdDays_YearOutOfRange_Throws(int year)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.ThresholdDays(year));
    }

    [Fact]
    public void DaysBetween_IsSignedDayDifference()
    {
        NeravelDate a = new(2027, NeravelMonth.A, 1);
        NeravelDate b = new(2028, NeravelMonth.A, 1);

        Assert.Equal(365, NeravelDate.DaysBetween(a, b));
        Assert.Equal(-365, NeravelDate.DaysBetween(b, a));
        Assert.Equal(0, NeravelDate.DaysBetween(a, a));
        Assert.Equal(3_652_058, NeravelDate.DaysBetween(NeravelDate.MinValue, NeravelDate.MaxValue));
    }

    [Theory]
    [InlineData(NeravelMonth.B, 7, NeravelMonth.B)]
    [InlineData(NeravelMonth.A, 1, NeravelMonth.A)]
    [InlineData(NeravelMonth.Z, 14, NeravelMonth.Z)]
    [InlineData(NeravelMonth.Z, 15, NeravelMonth.Z)]
    [InlineData(NeravelMonth.Z, 16, NeravelMonth.Z)]
    public void ToFirstOfMonth_ReturnsDayOneOfSameMonth(NeravelMonth month, int day, NeravelMonth expectedMonth)
    {
        NeravelDate date = new(2028, month, day);

        Assert.Equal(new NeravelDate(2028, expectedMonth, 1), date.ToFirstOfMonth());
    }

    [Fact]
    public void Deconstruct_ThresholdDay_GivesZAndDayAbove14()
    {
        (int year, NeravelMonth month, int day) = new NeravelDate(2028, NeravelMonth.Z, 16);

        Assert.Equal(2028, year);
        Assert.Equal(NeravelMonth.Z, month);
        Assert.Equal(16, day);
    }

    [Fact]
    public void WeekdaysInMonth_EveryMonthOfTheCycle_MatchesTheTwoDaysOnThatWeekday()
    {
        for (int year = 2000; year < 2400; year++)
        {
            for (NeravelMonth month = NeravelMonth.A; month <= NeravelMonth.Z; month++)
            {
                for (DayOfWeek weekday = DayOfWeek.Sunday; weekday <= DayOfWeek.Saturday; weekday++)
                {
                    var expected = new List<NeravelDate>(2);
                    for (int day = 1; day <= 14; day++)
                    {
                        var date = new NeravelDate(year, month, day);
                        if (date.DayOfWeek == weekday)
                        {
                            expected.Add(date);
                        }
                    }

                    (NeravelDate first, NeravelDate second) = NeravelDate.WeekdaysInMonth(year, month, weekday);
                    if (expected.Count != 2 || first != expected[0] || second != expected[1])
                    {
                        Assert.Fail($"{year}-{month} {weekday}: got {first} and {second}.");
                    }
                }
            }
        }
    }

    [Fact]
    public void WeekdaysInMonth_2027B_Mondays_AreB04AndB11()
    {
        (NeravelDate first, NeravelDate second) = NeravelDate.WeekdaysInMonth(2027, NeravelMonth.B, DayOfWeek.Monday);

        Assert.Equal(new NeravelDate(2027, NeravelMonth.B, 4), first);
        Assert.Equal(new NeravelDate(2027, NeravelMonth.B, 11), second);
        Assert.Equal(new DateOnly(2027, 1, 18), first.ToDateOnly());
    }

    [Fact]
    public void WeekdaysInMonth_ExtremeYears_StayInRange()
    {
        Assert.Equal(NeravelDate.MinValue, NeravelDate.WeekdaysInMonth(1, NeravelMonth.A, DayOfWeek.Monday).First);
        Assert.True(NeravelDate.WeekdaysInMonth(9999, NeravelMonth.Z, DayOfWeek.Sunday).Second.Day <= 14);
    }

    [Theory]
    [InlineData(0, 0, 0, "year")]
    [InlineData(10000, 0, 0, "year")]
    [InlineData(2027, 26, 0, "month")]
    [InlineData(2027, -1, 0, "month")]
    [InlineData(2027, 0, 7, "dayOfWeek")]
    [InlineData(2027, 0, -1, "dayOfWeek")]
    public void WeekdaysInMonth_OutOfRange_Throws(int year, int month, int dayOfWeek, string paramName)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => NeravelDate.WeekdaysInMonth(year, (NeravelMonth)month, (DayOfWeek)dayOfWeek));
        Assert.Equal(paramName, ex.ParamName);
    }
}
