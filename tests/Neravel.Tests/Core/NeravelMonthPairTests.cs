namespace Neravel.Tests.Core;

public class NeravelMonthPairTests
{
    [Fact]
    public void MonthPair_AcrossCycle_ContainsEveryRegularDateAndNoThresholdDay()
    {
        var weekdayCounts = new Dictionary<NeravelMonthPair, int[]>();
        for (var day = new DateOnly(2000, 1, 1); day < new DateOnly(2400, 1, 1); day = day.AddDays(1))
        {
            NeravelDate date = NeravelDate.FromDateOnly(day);
            NeravelMonthPair? pair = date.MonthPair;
            if (date.IsThreshold)
            {
                Assert.Null(pair);
                Assert.False(new NeravelMonthPair(date.Year, 13).Contains(date));
                continue;
            }

            NeravelMonthPair value = Assert.NotNull(pair);
            Assert.Equal(date.Year, value.Year);
            Assert.Equal(((int)date.Month / 2) + 1, value.Number);
            Assert.True(date.Month == value.FirstMonth || date.Month == value.SecondMonth);
            Assert.True(value.Contains(date));
            Assert.InRange(date, value.FirstDay, value.LastDay);
            Assert.Equal(value, NeravelMonthPair.FromMonth(date.Year, date.Month));

            if (!weekdayCounts.TryGetValue(value, out int[]? counts))
            {
                weekdayCounts[value] = counts = new int[7];
            }

            counts[(int)date.DayOfWeek]++;
        }

        Assert.Equal(400 * NeravelMonthPair.PairsPerYear, weekdayCounts.Count);
        Assert.All(weekdayCounts.Values, counts => Assert.All(counts, count => Assert.Equal(4, count)));
    }

    [Theory]
    [InlineData(1, NeravelMonth.A, NeravelMonth.B)]
    [InlineData(2, NeravelMonth.C, NeravelMonth.D)]
    [InlineData(13, NeravelMonth.Y, NeravelMonth.Z)]
    public void Constructor_SetsMonthsAndDays(int number, NeravelMonth first, NeravelMonth second)
    {
        var pair = new NeravelMonthPair(2027, number);

        Assert.Equal(2027, pair.Year);
        Assert.Equal(number, pair.Number);
        Assert.Equal(first, pair.FirstMonth);
        Assert.Equal(second, pair.SecondMonth);
        Assert.Equal(new NeravelDate(2027, first, 1), pair.FirstDay);
        Assert.Equal(new NeravelDate(2027, second, 14), pair.LastDay);
        Assert.Equal(NeravelMonthPair.DaysPerPair - 1, NeravelDate.DaysBetween(pair.FirstDay, pair.LastDay));
    }

    [Fact]
    public void DocumentedExamples_Hold()
    {
        Assert.Equal("2027-A+B", new NeravelDate(2027, NeravelMonth.B, 1).MonthPair.ToString());
        Assert.Equal("2028-Z14", new NeravelMonthPair(2028, 13).LastDay.ToString());
        Assert.Null(NeravelDate.FromDateOnly(new DateOnly(2027, 12, 31)).MonthPair);
    }

    [Fact]
    public void LastPairOfYear_EndsBeforeThresholdDays()
    {
        var pair = new NeravelMonthPair(2028, 13);

        Assert.Equal(new DateOnly(2028, 12, 29), pair.LastDay.ToDateOnly());
        Assert.False(pair.Contains(new NeravelDate(2028, NeravelMonth.Z, 15)));
        Assert.False(pair.Contains(new NeravelDate(2028, NeravelMonth.Z, 16)));
        Assert.False(pair.Contains(new NeravelDate(2029, NeravelMonth.A, 1)));
    }

    [Theory]
    [InlineData(0, 1, "year")]
    [InlineData(10000, 1, "year")]
    [InlineData(2027, 0, "number")]
    [InlineData(2027, 14, "number")]
    public void Constructor_OutOfRange_Throws(int year, int number, string paramName)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new NeravelMonthPair(year, number));

        Assert.Equal(paramName, exception.ParamName);
    }

    [Fact]
    public void FromMonth_InvalidArguments_Throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelMonthPair.FromMonth(0, NeravelMonth.A));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelMonthPair.FromMonth(2027, (NeravelMonth)26));
    }

    [Fact]
    public void AddPairs_RunsOnAcrossYears()
    {
        var last = new NeravelMonthPair(2027, 13);

        Assert.Equal(new NeravelMonthPair(2028, 1), last.AddPairs(1));
        Assert.Equal(new NeravelMonthPair(2026, 13), new NeravelMonthPair(2027, 1).AddPairs(-1));
        Assert.Equal(new NeravelMonthPair(2029, 13), last.AddPairs(26));
        Assert.Equal(last, last.AddPairs(0));
    }

    [Fact]
    public void AddPairs_OutsideRange_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelMonthPair.MinValue.AddPairs(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelMonthPair.MaxValue.AddPairs(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelMonthPair.MinValue.AddPairs(int.MinValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelMonthPair.MaxValue.AddPairs(int.MaxValue));
    }

    [Fact]
    public void Extremes_CoverTheSupportedDates()
    {
        Assert.Equal(NeravelDate.MinValue, NeravelMonthPair.MinValue.FirstDay);
        Assert.Equal(new NeravelDate(9999, NeravelMonth.Z, 14), NeravelMonthPair.MaxValue.LastDay);
        Assert.Equal(NeravelMonthPair.MinValue, default);
    }

    [Fact]
    public void Deconstruct_GivesYearAndNumber()
    {
        (int year, int number) = new NeravelMonthPair(2027, 7);

        Assert.Equal(2027, year);
        Assert.Equal(7, number);
    }

    [Fact]
    public void NeravelDateTime_MonthPair_PassesThroughFromDate()
    {
        var regular = new NeravelDateTime(new NeravelDate(2027, NeravelMonth.D, 3), NeravelTime.Midnight);
        var threshold = new NeravelDateTime(new NeravelDate(2027, NeravelMonth.Z, 15), NeravelTime.Midnight);

        Assert.Equal(new NeravelMonthPair(2027, 2), regular.MonthPair);
        Assert.Null(threshold.MonthPair);
    }
}
