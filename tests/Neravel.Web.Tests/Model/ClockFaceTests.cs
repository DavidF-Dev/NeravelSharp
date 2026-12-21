using Neravel.Web.Model;

namespace Neravel.Web.Tests.Model;

public class ClockFaceTests
{
    [Fact]
    public void For_1500_ReadsHour62()
    {
        var face = ClockFace.For(NeravelTime.FromTimeOnly(new TimeOnly(15, 0)));

        Assert.Equal("62:50", face.HoursAndMinutes);
        Assert.Equal(":00", face.TickSuffix);
        Assert.Equal("625:000", face.Standard);
        Assert.Equal("62.50%", face.PercentText);
        Assert.Equal(62.5, face.PercentValue);
        Assert.Equal("625 000", face.TickOfDayText);
        Assert.Equal("It is 62.50% of the way through the day, so it is hour 62.", face.HourIdea);
        Assert.Equal("Neravel time 62:50, 62.50% of the day.", face.Summary);
    }

    [Theory]
    [InlineData(6, 0, "25:00", "250:000")]
    [InlineData(12, 0, "50:00", "500:000")]
    [InlineData(15, 3, "62:70", "627:083")]
    [InlineData(18, 0, "75:00", "750:000")]
    public void For_Landmark_MatchesLibrary(int hour, int minute, string hoursAndMinutes, string standard)
    {
        var face = ClockFace.For(NeravelTime.FromTimeOnly(new TimeOnly(hour, minute)));

        Assert.Equal(hoursAndMinutes, face.HoursAndMinutes);
        Assert.Equal(standard, face.Standard);
    }

    [Fact]
    public void For_1503_ShowsTickWithinMinute()
    {
        var face = ClockFace.For(NeravelTime.FromTimeOnly(new TimeOnly(15, 3)));

        Assert.Equal(":83", face.TickSuffix);
        Assert.Equal("62.70%", face.PercentText);
    }
}
