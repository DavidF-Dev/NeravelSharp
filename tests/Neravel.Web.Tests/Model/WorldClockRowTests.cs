using Neravel.Web.Model;

namespace Neravel.Web.Tests.Model;

public class WorldClockRowTests
{
    private static readonly DateTimeOffset NoonUtc = new(2027, 1, 15, 12, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData("Europe/London", "500:000", "50:00", "Fri 15 Jan, 12:00")]
    [InlineData("America/New_York", "291:666", "29:16", "Fri 15 Jan, 07:00")]
    [InlineData("Asia/Tokyo", "875:000", "87:50", "Fri 15 Jan, 21:00")]
    public void For_NoonUtc_ReadsEachCitysOwnTime(string zoneId, string reading, string time, string civil)
    {
        var row = WorldClockRow.For(NoonUtc, City.TryFindZone(zoneId)!, City.DisplayName(zoneId));

        Assert.Equal(reading, row.Reading.Time.ToString());
        Assert.Equal(time, row.TimeText);
        Assert.Equal("01B27", row.DateText);
        Assert.Equal(civil, row.CivilReading);
    }

    [Fact]
    public void For_LateInTheDay_CanFallOnTheNextNeravelDay()
    {
        var instant = new DateTimeOffset(2027, 1, 15, 20, 0, 0, TimeSpan.Zero);

        var row = WorldClockRow.For(instant, Zones.Tokyo, "Tokyo");

        Assert.Equal("02B27", row.DateText);
        Assert.Equal("Sat 16 Jan, 05:00", row.CivilReading);
    }
}
