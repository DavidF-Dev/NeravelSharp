namespace Neravel.Tests.Core;

// Exhaustive checks over the 400-year Gregorian cycle 2000–2399 and the whole supported range.
public class NeravelDateCycleTests
{
    private static readonly DateOnly CycleStart = new(2000, 1, 1);
    private static readonly DateOnly CycleEnd = new(2399, 12, 31);

    [Fact]
    public void Cycle_HasExpectedLength()
    {
        Assert.Equal(146_097, CycleEnd.DayNumber - CycleStart.DayNumber + 1);
    }

    [Fact]
    public void EveryDayOfCycle_MatchesCivilDateAndRule()
    {
        for (int n = CycleStart.DayNumber; n <= CycleEnd.DayNumber; n++)
        {
            DateOnly civil = DateOnly.FromDayNumber(n);
            NeravelDate date = NeravelDate.FromDateOnly(civil);

            int i = civil.DayOfYear - 1;
            int monthIndex = Math.Min(25, i / 14);
            int day = i - (14 * monthIndex) + 1;

            Assert.Equal(n, date.DayNumber);
            Assert.Equal(civil.Year, date.Year);
            Assert.Equal(civil.DayOfYear, date.DayOfYear);
            Assert.Equal(civil.DayOfWeek, date.DayOfWeek);
            Assert.Equal((NeravelMonth)monthIndex, date.Month);
            Assert.Equal(day, date.Day);
            Assert.Equal(i >= 364, date.IsThreshold);

            (int y, NeravelMonth m, int d) = date;
            Assert.Equal((civil.Year, (NeravelMonth)monthIndex, day), (y, m, d));

            Assert.Equal(date, new NeravelDate(civil.Year, (NeravelMonth)monthIndex, day));
            Assert.Equal(date, NeravelDate.FromDayOfYear(civil.Year, civil.DayOfYear));
            Assert.Equal(date, NeravelDate.FromDayNumber(n));
            Assert.Equal(date, NeravelDate.FromDateTime(civil.ToDateTime(TimeOnly.MaxValue)));
            Assert.Equal(civil, date.ToDateOnly());
        }
    }

    [Fact]
    public void Cycle_Has10400RegularMonthsWithTwoOfEachWeekday()
    {
        int months = 0;
        for (int year = 2000; year <= 2399; year++)
        {
            foreach (NeravelMonth month in Enum.GetValues<NeravelMonth>())
            {
                int[] weekdays = new int[7];
                for (int day = 1; day <= NeravelDate.DaysInMonth(year, month); day++)
                {
                    NeravelDate date = new(year, month, day);
                    Assert.False(date.IsThreshold);
                    weekdays[(int)date.DayOfWeek]++;
                }

                Assert.All(weekdays, count => Assert.Equal(2, count));
                months++;
            }
        }

        Assert.Equal(10_400, months);
    }

    [Fact]
    public void Cycle_Has497ThresholdDaysWith355OnWeekdays()
    {
        int threshold = 0;
        int weekdays = 0;
        for (int n = CycleStart.DayNumber; n <= CycleEnd.DayNumber; n++)
        {
            NeravelDate date = NeravelDate.FromDayNumber(n);
            if (date.IsThreshold)
            {
                threshold++;
                if (date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
                {
                    weekdays++;
                }
            }
        }

        Assert.Equal(497, threshold);
        Assert.Equal(355, weekdays);
    }

    [Fact]
    public void Cycle_ThresholdDaysPerYearMatchLeapRule()
    {
        int total = 0;
        for (int year = 2000; year <= 2399; year++)
        {
            int expected = DateTime.IsLeapYear(year) ? 2 : 1;
            Assert.Equal(expected, NeravelDate.ThresholdDays(year));
            total += expected;
        }

        Assert.Equal(497, total);
    }

    [Fact]
    public void EveryYear_AllMonthsStartOnSameWeekday()
    {
        for (int year = 2000; year <= 2399; year++)
        {
            DayOfWeek first = new NeravelDate(year, NeravelMonth.A, 1).DayOfWeek;
            Assert.Equal(new DateOnly(year, 1, 1).DayOfWeek, first);
            foreach (NeravelMonth month in Enum.GetValues<NeravelMonth>())
            {
                Assert.Equal(first, new NeravelDate(year, month, 1).DayOfWeek);
            }
        }
    }

    [Fact]
    public void EveryYear_ZDayToNextYearsSameADay_Is15DaysOr16AfterLeapYear()
    {
        for (int year = 2000; year <= 2399; year++)
        {
            int expected = DateTime.IsLeapYear(year) ? 16 : 15;
            for (int day = 1; day <= 14; day++)
            {
                NeravelDate z = new(year, NeravelMonth.Z, day);
                NeravelDate a = new(year + 1, NeravelMonth.A, day);
                Assert.Equal(expected, NeravelDate.DaysBetween(z, a));
            }
        }
    }

    [Fact]
    public void Cycle_NewYearFallsOnEachWeekday56To58Times()
    {
        int[] counts = new int[7];
        for (int year = 2000; year <= 2399; year++)
        {
            counts[(int)new NeravelDate(year, NeravelMonth.A, 1).DayOfWeek]++;
        }

        Assert.All(counts, count => Assert.InRange(count, 56, 58));
        Assert.Equal(400, counts.Sum());
    }

    [Fact]
    public void GetYearAndDayIndex_WholeSupportedRange_MatchesDateOnly()
    {
        int expectedYear = 1;
        int expectedIndex = 0;
        for (int n = 0; n <= DateOnly.MaxValue.DayNumber; n++)
        {
            NeravelDate.GetYearAndDayIndex(n, out int year, out int index);
            if (year != expectedYear || index != expectedIndex)
            {
                Assert.Fail($"Day number {n}: expected {expectedYear}/{expectedIndex}, got {year}/{index}.");
            }

            expectedIndex++;
            if (expectedIndex == (DateTime.IsLeapYear(expectedYear) ? 366 : 365))
            {
                expectedYear++;
                expectedIndex = 0;
            }
        }

        Assert.Equal(10_000, expectedYear);
    }

    [Fact]
    public void YearStart_EveryYear_MatchesDateOnly()
    {
        for (int year = 1; year <= 9999; year++)
        {
            Assert.Equal(new DateOnly(year, 1, 1).DayNumber, NeravelDate.YearStart(year));
        }
    }
}
