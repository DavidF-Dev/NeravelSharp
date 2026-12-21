using Neravel.Web.Model;

namespace Neravel.Web.Tests.Model;

public class CityTests
{
    public static TheoryData<string> CuratedZoneIds => [.. City.All.Select(city => city.ZoneId)];

    [Theory]
    [MemberData(nameof(CuratedZoneIds))]
    public void All_EveryCity_ResolvesToAZone(string zoneId) => Assert.NotNull(City.TryFindZone(zoneId));

    [Fact]
    public void All_HasAboutTwentyCitiesWithUniqueZones()
    {
        Assert.InRange(City.All.Count, 18, 24);
        Assert.Equal(City.All.Count, City.All.Select(city => city.ZoneId).Distinct().Count());
    }

    [Fact]
    public void DefaultWorldZoneIds_AreLondonNewYorkAndTokyo()
    {
        Assert.Equal(["Europe/London", "America/New_York", "Asia/Tokyo"], City.DefaultWorldZoneIds);
        Assert.All(City.DefaultWorldZoneIds, id => Assert.NotNull(City.Find(id)));
    }

    [Theory]
    [InlineData("Asia/Kolkata", "Mumbai")]
    [InlineData("America/Argentina/Buenos_Aires", "Buenos Aires")]
    [InlineData("UTC", "UTC")]
    public void DisplayName_UsesCityNameOrLastPartOfId(string zoneId, string expected) =>
        Assert.Equal(expected, City.DisplayName(zoneId));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Not/AZone")]
    public void TryFindZone_UnknownId_ReturnsNull(string? zoneId) => Assert.Null(City.TryFindZone(zoneId));
}
