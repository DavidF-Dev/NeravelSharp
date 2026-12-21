using Neravel.Web.Model;

namespace Neravel.Web.Tests.Model;

public class CalendarMonthViewTests
{
    private static readonly NeravelDate Today = Zones.Date(2027, 1, 15);

    [Fact]
    public void Create_Bernal2027_DescribesHeader()
    {
        var view = CalendarMonthView.Create(2027, NeravelMonth.B, Today);

        Assert.Equal("B · Bernal", view.Title);
        Assert.Equal("15 – 28 January 2027", view.CivilRange);
        Assert.Equal("Pair 1 with A · Aren", view.PairLabel);
    }

    [Fact]
    public void Create_Bernal2027_StartsColumnsOnFriday()
    {
        var view = CalendarMonthView.Create(2027, NeravelMonth.B, Today);

        Assert.Equal(["Fri", "Sat", "Sun", "Mon", "Tue", "Wed", "Thu"], view.WeekdayHeadings);
    }

    [Fact]
    public void Create_Bernal2027_MarksTodayAndCivilDates()
    {
        var view = CalendarMonthView.Create(2027, NeravelMonth.B, Today);
        CalendarCell first = view.Rows[0][0];

        Assert.True(first.IsToday);
        Assert.Equal("01", first.DayText);
        Assert.Equal("15 Jan", first.CivilText);
        Assert.Single(view.Rows.SelectMany(row => row), cell => cell.IsToday);
    }

    [Fact]
    public void Create_EveryMonthOfA400YearCycle_HasTwoOfEachWeekdayInItsColumn()
    {
        for (int year = 2000; year < 2400; year++)
        {
            foreach (NeravelMonth month in MonthText.All)
            {
                var view = CalendarMonthView.Create(year, month, Today);

                Assert.Equal(2, view.Rows.Count);
                for (int column = 0; column < 7; column++)
                {
                    Assert.Equal(view.Rows[0][column].Date.DayOfWeek, view.Rows[1][column].Date.DayOfWeek);
                }

                Assert.Equal(7, view.Rows[0].Select(cell => cell.Date.DayOfWeek).Distinct().Count());
            }
        }
    }

    [Fact]
    public void Create_EveryMonthOfA400YearCycle_ShowsThresholdDaysOnlyForZ()
    {
        for (int year = 2000; year < 2400; year++)
        {
            foreach (NeravelMonth month in MonthText.All)
            {
                var view = CalendarMonthView.Create(year, month, Today);
                int expected = month == NeravelMonth.Z ? NeravelDate.ThresholdDays(year) : 0;

                Assert.Equal(expected, view.ThresholdDays.Count);
                Assert.All(view.ThresholdDays, cell => Assert.True(cell.Date.IsThreshold));
            }
        }
    }

    [Theory]
    [InlineData(2027, new[] { "Z15" })]
    [InlineData(2028, new[] { "Z15", "Z16" })]
    public void Create_Z_ListsThresholdDays(int year, string[] codes)
    {
        var view = CalendarMonthView.Create(year, NeravelMonth.Z, Today);

        Assert.Equal(codes, view.ThresholdDays.Select(cell => cell.Code));
    }

    [Fact]
    public void Create_Z2028_ThresholdDaysEndOnNewYearsEve()
    {
        var view = CalendarMonthView.Create(2028, NeravelMonth.Z, Today);

        Assert.Equal(new DateOnly(2028, 12, 31), view.ThresholdDays[^1].Date.ToDateOnly());
    }

    [Fact]
    public void Next_FromZ_MovesToANextYear()
    {
        var view = CalendarMonthView.Create(2027, NeravelMonth.Z, Today);

        Assert.Equal((2028, NeravelMonth.A), view.Next);
    }

    [Fact]
    public void Previous_FromA_MovesToZOfThePreviousYear()
    {
        var view = CalendarMonthView.Create(2027, NeravelMonth.A, Today);

        Assert.Equal((2026, NeravelMonth.Z), view.Previous);
    }

    [Fact]
    public void HasPreviousAndNext_AtTheEndsOfTheRange_AreFalse()
    {
        Assert.False(CalendarMonthView.Create(1, NeravelMonth.A, Today).HasPrevious);
        Assert.False(CalendarMonthView.Create(9999, NeravelMonth.Z, Today).HasNext);
        Assert.True(CalendarMonthView.Create(1, NeravelMonth.A, Today).HasNext);
    }

    [Fact]
    public void Cell_Weekend_IsSaturdayOrSunday()
    {
        var view = CalendarMonthView.Create(2027, NeravelMonth.B, Today);

        Assert.All(view.Rows.SelectMany(row => row), cell =>
            Assert.Equal(cell.Date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday, cell.IsWeekend));
    }
}
