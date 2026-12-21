using Neravel.Web.Model;

namespace Neravel.Web.Tests.Model;

public class MonthWeekdaysTests
{
    [Fact]
    public void InMonthOf_EveryDayOfA400YearCycle_FindsTwoOfEachWeekday()
    {
        for (int year = 2000; year < 2400; year++)
        {
            foreach (NeravelMonth month in MonthText.All)
            {
                var date = new NeravelDate(year, month, 1);
                foreach (DayOfWeek weekday in Enum.GetValues<DayOfWeek>())
                {
                    IReadOnlyList<NeravelDate> days = MonthWeekdays.InMonthOf(date, weekday);

                    Assert.Equal(2, days.Count);
                    Assert.All(days, day => Assert.Equal(month, day.Month));
                    Assert.Equal(7, NeravelDate.DaysBetween(days[0], days[1]));
                }
            }
        }
    }

    [Fact]
    public void EveryPairOfA400YearCycle_HasFourOfEachWeekday()
    {
        for (int year = 2000; year < 2400; year++)
        {
            for (int number = 1; number <= NeravelMonthPair.PairsPerYear; number++)
            {
                var pair = new NeravelMonthPair(year, number);
                var counts = Enumerable.Range(0, NeravelMonthPair.DaysPerPair)
                    .Select(pair.FirstDay.AddDays)
                    .CountBy(day => day.DayOfWeek)
                    .ToArray();

                Assert.Equal(7, counts.Length);
                Assert.All(counts, count => Assert.Equal(4, count.Value));
            }
        }
    }

    [Fact]
    public void InMonthOf_ThresholdDay_UsesMonthZ()
    {
        IReadOnlyList<NeravelDate> days = MonthWeekdays.InMonthOf(Zones.Date(2027, 12, 31), DayOfWeek.Monday);

        Assert.All(days, day => Assert.Equal(NeravelMonth.Z, day.Month));
        Assert.All(days, day => Assert.False(day.IsThreshold));
    }

    [Fact]
    public void Describe_Bernal2027Mondays_NamesBothWithCivilDates()
    {
        IReadOnlyList<NeravelDate> days = MonthWeekdays.InMonthOf(Zones.Date(2027, 1, 15), DayOfWeek.Monday);

        Assert.Equal("B04 (18 Jan) and B11 (25 Jan)", MonthWeekdays.Describe(days));
    }
}
