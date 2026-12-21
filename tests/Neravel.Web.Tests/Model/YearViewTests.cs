using Neravel.Web.Model;

namespace Neravel.Web.Tests.Model;

public class YearViewTests
{
    private static readonly NeravelDate Today = Zones.Date(2027, 1, 15);

    [Fact]
    public void Create_2027_HasThirteenPairsInLetterOrder()
    {
        var view = YearView.Create(2027, Today);

        Assert.Equal(13, view.Pairs.Count);
        Assert.Equal(
            MonthText.All,
            view.Pairs.SelectMany(pair => new[] { pair.First.Month, pair.Second.Month }));
        Assert.Equal("Pair 1", view.Pairs[0].Label);
    }

    [Fact]
    public void Create_2027_ShowsCivilRanges()
    {
        var view = YearView.Create(2027, Today);

        Assert.Equal("A · Aren", view.Pairs[0].First.Label);
        Assert.Equal("1 – 14 Jan", view.Pairs[0].First.CivilRange);
        Assert.Equal("15 – 28 Jan", view.Pairs[0].Second.CivilRange);
        Assert.Equal("29 Jan – 11 Feb", view.Pairs[1].First.CivilRange);
    }

    [Fact]
    public void Create_CommonYear_HasOneThresholdDay()
    {
        var view = YearView.Create(2027, Today);

        Assert.False(view.IsLeapYear);
        Assert.Equal("26 months of 14 days, plus 1 threshold day", view.Intro);
        Assert.Equal("Threshold day", view.ThresholdTitle);
        Assert.Equal(["Z15"], view.ThresholdDays.Select(cell => cell.Code));
    }

    [Fact]
    public void Create_LeapYear_HasTwoThresholdDays()
    {
        var view = YearView.Create(2028, Today);

        Assert.True(view.IsLeapYear);
        Assert.Equal("26 months of 14 days, plus 2 threshold days", view.Intro);
        Assert.Equal("Threshold days", view.ThresholdTitle);
        Assert.Equal(["Z15", "Z16"], view.ThresholdDays.Select(cell => cell.Code));
    }

    [Fact]
    public void Create_MarksOnlyTheCurrentMonth()
    {
        var view = YearView.Create(2027, Today);
        var tiles = view.Pairs.SelectMany(pair => new[] { pair.First, pair.Second }).ToArray();

        MonthTile current = Assert.Single(tiles, tile => tile.IsCurrent);
        Assert.Equal(NeravelMonth.B, current.Month);
    }

    [Fact]
    public void Create_OtherYear_MarksNoMonth()
    {
        var view = YearView.Create(2028, Today);

        Assert.DoesNotContain(view.Pairs, pair => pair.First.IsCurrent || pair.Second.IsCurrent);
    }

    [Fact]
    public void Create_OnAThresholdDay_MarksTheDayButNoMonth()
    {
        NeravelDate threshold = Zones.Date(2027, 12, 31);
        var view = YearView.Create(2027, threshold);

        Assert.DoesNotContain(view.Pairs, pair => pair.First.IsCurrent || pair.Second.IsCurrent);
        Assert.True(view.ThresholdDays[0].IsToday);
    }

    [Fact]
    public void Create_EveryYearOfA400YearCycle_TilesCoverTheYearWithoutGaps()
    {
        for (int year = 2000; year < 2400; year++)
        {
            var view = YearView.Create(year, Today);
            var expected = new DateOnly(year, 1, 1);
            foreach (MonthTile tile in view.Pairs.SelectMany(pair => new[] { pair.First, pair.Second }))
            {
                Assert.Equal(expected, new NeravelDate(year, tile.Month, 1).ToDateOnly());
                expected = expected.AddDays(14);
            }

            Assert.Equal(expected, view.ThresholdDays[0].Date.ToDateOnly());
            Assert.Equal(new DateOnly(year, 12, 31), view.ThresholdDays[^1].Date.ToDateOnly());
        }
    }
}
