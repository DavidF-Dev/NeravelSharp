using Neravel.Web.Model;

namespace Neravel.Web.Tests.Model;

public class MonthWeekdaysTests
{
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
    public void Describe_Bernal2027Mondays_NamesBothWithCivilDates()
    {
        var days = NeravelDate.WeekdaysInMonth(2027, NeravelMonth.B, DayOfWeek.Monday);

        Assert.Equal("B04 (18 Jan) and B11 (25 Jan)", MonthWeekdays.Describe(days));
    }
}
