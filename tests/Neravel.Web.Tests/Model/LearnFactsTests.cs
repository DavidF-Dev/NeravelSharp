using Neravel.Web.Model;

namespace Neravel.Web.Tests.Model;

public class LearnFactsTests
{
    [Fact]
    public void Units_GiveTheEverydayLengths() =>
        Assert.Equal(
            [
                new UnitComparison("1 Neravel hour", "14.4 minutes"),
                new UnitComparison("1 Neravel minute", "8.64 seconds"),
                new UnitComparison("1 tick", "86.4 milliseconds"),
            ],
            LearnFacts.Units);

    [Fact]
    public void Landmarks_MatchTheClock() =>
        Assert.Equal(
            [
                new Landmark("06:00", "25:00"),
                new Landmark("12:00", "50:00"),
                new Landmark("15:03", "62:70"),
                new Landmark("18:00", "75:00"),
            ],
            LearnFacts.Landmarks);

    [Fact]
    public void FilmInNeravelHours_Is6Point25() => Assert.Equal("6.25", LearnFacts.FilmInNeravelHours);

    [Fact]
    public void ExampleDateAndTime_AreBernal01AndHour62()
    {
        Assert.Equal("2027-B01", LearnFacts.ExampleDate.ToString());
        Assert.Equal("625:000", LearnFacts.ExampleTime.ToString());
    }

    [Fact]
    public void YearEnds_AreZ15ThenZ16() =>
        Assert.Equal(["2027-Z15", "2028-Z16"], LearnFacts.YearEnds.Select(end => end.Sortable));

    [Fact]
    public void NewYears_StartingWeekdayMovesOnByTheThresholdDays() =>
        Assert.Equal(
            [
                new NewYearExample(2027, "Friday", 1),
                new NewYearExample(2028, "Saturday", 2),
                new NewYearExample(2029, "Monday", 1),
            ],
            LearnFacts.NewYears);

    [Fact]
    public void ZoneExamples_NoonUtc_ReadsDifferentlyInEachCity() =>
        Assert.Equal(
            [
                new ZoneExample("London", "500:000", "12:00"),
                new ZoneExample("New York", "291:666", "07:00"),
                new ZoneExample("Tokyo", "875:000", "21:00"),
            ],
            LearnFacts.ZoneExamples());
}
