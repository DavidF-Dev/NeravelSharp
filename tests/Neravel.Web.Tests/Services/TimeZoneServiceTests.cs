using Neravel.Web.Services;

namespace Neravel.Web.Tests.Services;

public class TimeZoneServiceTests
{
    private static TimeZoneService Create(MemorySettingsStore store) =>
        new(store, new FixedTimeProvider(Zones.ExampleInstant, TimeZoneInfo.Utc));

    [Fact]
    public async Task InitializeAsync_NothingStored_UsesBrowserZoneAndDefaultCities()
    {
        var service = Create(new MemorySettingsStore("Asia/Tokyo"));

        await service.InitializeAsync();

        Assert.True(service.IsReady);
        Assert.True(service.IsBrowserZone);
        Assert.Equal("Asia/Tokyo", service.Zone.Id);
        Assert.Equal(["Europe/London", "America/New_York", "Asia/Tokyo"], service.WorldZoneIds);
    }

    [Fact]
    public async Task InitializeAsync_UnknownBrowserZone_FallsBackToTheTimeProvidersZone()
    {
        var service = Create(new MemorySettingsStore("Not/AZone"));

        await service.InitializeAsync();

        Assert.Equal(TimeZoneInfo.Utc, service.Zone);
    }

    [Fact]
    public async Task InitializeAsync_StoredSettings_AreRestored()
    {
        var store = new MemorySettingsStore();
        store.Values[TimeZoneService.ZoneKey] = "America/New_York";
        store.Values[TimeZoneService.CitiesKey] = "Asia/Tokyo,Not/AZone,Asia/Tokyo,Asia/Kolkata";
        var service = Create(store);

        await service.InitializeAsync();

        Assert.False(service.IsBrowserZone);
        Assert.Equal("America/New_York", service.Zone.Id);
        Assert.Equal(["Asia/Tokyo", "Asia/Kolkata"], service.WorldZoneIds);
    }

    [Fact]
    public async Task Clock_ReadsTheChosenZone()
    {
        var service = Create(new MemorySettingsStore());
        await service.InitializeAsync();

        await service.SetZoneAsync("Asia/Tokyo");

        Assert.Equal("2027-B02 000:000", service.Clock.Now.ToString());
    }

    [Fact]
    public async Task SetZoneAsync_RemembersTheZoneAndRaisesChanged()
    {
        var store = new MemorySettingsStore();
        var service = Create(store);
        await service.InitializeAsync();
        int changes = 0;
        service.Changed += () => changes++;

        await service.SetZoneAsync("America/New_York");

        Assert.Equal("America/New_York", store.Values[TimeZoneService.ZoneKey]);
        Assert.Equal(1, changes);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Not/AZone")]
    public async Task SetZoneAsync_NoOrUnknownZone_ReturnsToTheBrowserZoneAndForgets(string? zoneId)
    {
        var store = new MemorySettingsStore("Europe/London");
        var service = Create(store);
        await service.InitializeAsync();
        await service.SetZoneAsync("Asia/Tokyo");

        await service.SetZoneAsync(zoneId);

        Assert.True(service.IsBrowserZone);
        Assert.Equal("Europe/London", service.Zone.Id);
        Assert.False(store.Values.ContainsKey(TimeZoneService.ZoneKey));
    }

    [Fact]
    public async Task AddWorldZoneAsync_NewKnownZone_IsAddedAndRemembered()
    {
        var store = new MemorySettingsStore();
        var service = Create(store);
        await service.InitializeAsync();

        await service.AddWorldZoneAsync("Asia/Kolkata");

        Assert.Equal("Asia/Kolkata", service.WorldZoneIds[^1]);
        Assert.Equal("Europe/London,America/New_York,Asia/Tokyo,Asia/Kolkata", store.Values[TimeZoneService.CitiesKey]);
    }

    [Theory]
    [InlineData("Asia/Tokyo")]
    [InlineData("Not/AZone")]
    public async Task AddWorldZoneAsync_DuplicateOrUnknown_IsIgnored(string zoneId)
    {
        var store = new MemorySettingsStore();
        var service = Create(store);
        await service.InitializeAsync();

        await service.AddWorldZoneAsync(zoneId);

        Assert.Equal(3, service.WorldZoneIds.Count);
        Assert.False(store.Values.ContainsKey(TimeZoneService.CitiesKey));
    }

    [Fact]
    public async Task RemoveWorldZoneAsync_RemovesAndRemembers()
    {
        var store = new MemorySettingsStore();
        var service = Create(store);
        await service.InitializeAsync();

        await service.RemoveWorldZoneAsync("America/New_York");

        Assert.Equal(["Europe/London", "Asia/Tokyo"], service.WorldZoneIds);
        Assert.Equal("Europe/London,Asia/Tokyo", store.Values[TimeZoneService.CitiesKey]);
    }

    [Fact]
    public async Task RemoveWorldZoneAsync_EveryCity_IsRememberedAsEmpty()
    {
        var store = new MemorySettingsStore();
        var service = Create(store);
        await service.InitializeAsync();
        foreach (string id in service.WorldZoneIds.ToArray())
        {
            await service.RemoveWorldZoneAsync(id);
        }

        var reloaded = Create(store);
        await reloaded.InitializeAsync();

        Assert.Empty(reloaded.WorldZoneIds);
    }

    [Fact]
    public async Task InitializeAsync_CalledTwice_LoadsOnce()
    {
        var service = Create(new MemorySettingsStore());
        int changes = 0;
        service.Changed += () => changes++;

        await service.InitializeAsync();
        await service.InitializeAsync();

        Assert.Equal(1, changes);
    }
}
