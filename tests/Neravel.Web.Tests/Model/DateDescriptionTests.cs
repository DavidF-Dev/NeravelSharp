using Neravel.Web.Model;

namespace Neravel.Web.Tests.Model;

public class DateDescriptionTests
{
    [Fact]
    public void For_15January2027_DescribesBernal01()
    {
        var date = DateDescription.For(Zones.Date(2027, 1, 15));

        Assert.Equal("Bernal 01, 2027", date.InWords);
        Assert.Equal("2027-B01", date.Sortable);
        Assert.Equal("01B27", date.Display);
        Assert.Equal("B · Bernal", date.MonthLabel);
        Assert.Equal("Friday", date.Weekday);
        Assert.Equal("Day 1 of 14", date.PositionLabel);
        Assert.Equal("Pair 1: A+B", date.PairLabel);
        Assert.Equal("15 Jan 2027", date.CivilDate);
        Assert.Equal("Day 15 of 365", date.DayOfYearLabel);
        Assert.False(date.IsThreshold);
    }

    [Fact]
    public void For_1January2027_IsAren01()
    {
        var date = DateDescription.For(Zones.Date(2027, 1, 1));

        Assert.Equal("2027-A01", date.Sortable);
        Assert.Equal("Aren 01, 2027", date.InWords);
    }

    [Fact]
    public void For_31December2027_IsTheOnlyThresholdDay()
    {
        var date = DateDescription.For(Zones.Date(2027, 12, 31));

        Assert.Equal("2027-Z15", date.Sortable);
        Assert.True(date.IsThreshold);
        Assert.Equal("Threshold day 1 of 1", date.PositionLabel);
        Assert.Null(date.PairLabel);
    }

    [Fact]
    public void For_31December2028_IsTheSecondThresholdDayOfALeapYear()
    {
        var date = DateDescription.For(Zones.Date(2028, 12, 31));

        Assert.Equal("2028-Z16", date.Sortable);
        Assert.Equal("Threshold day 2 of 2", date.PositionLabel);
        Assert.Equal("Day 366 of 366", date.DayOfYearLabel);
    }

    [Fact]
    public void Position_EveryDayOfA400YearCycle_IsWithinCount()
    {
        var first = new NeravelDate(2000, NeravelMonth.A, 1);
        var last = new NeravelDate(2399, NeravelMonth.Z, NeravelDate.ThresholdDays(2399) + 14);

        for (NeravelDate date = first; date <= last; date = date.AddDays(1))
        {
            var description = DateDescription.For(date);
            Assert.InRange(description.Position, 1, description.Count);
            Assert.Equal(description.IsThreshold, description.PairLabel is null);
        }
    }
}
