namespace Neravel.Tests.TimeZones;

public class NeravelClockTests
{
    private static readonly TimeZoneInfo s_tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");

    [Fact]
    public void Now_ReadsProviderInZone()
    {
        var clock = new NeravelClock(new FixedTimeProvider(new DateTimeOffset(2027, 1, 15, 12, 0, 0, TimeSpan.Zero)), s_tokyo);

        Assert.Equal(new NeravelDateTime(new NeravelDate(2027, NeravelMonth.B, 1), NeravelTime.FromTickOfDay(875_000)), clock.Now);
        Assert.Equal(new NeravelDate(2027, NeravelMonth.B, 1), clock.Today);
        Assert.Equal(NeravelTime.FromTickOfDay(875_000), clock.TimeOfDay);
        Assert.Same(s_tokyo, clock.Zone);
    }

    [Fact]
    public void Today_LocalDateDiffersFromUtcDate()
    {
        // 20:00 UTC on 15 January is already 16 January in Tokyo.
        var clock = new NeravelClock(new FixedTimeProvider(new DateTimeOffset(2027, 1, 15, 20, 0, 0, TimeSpan.Zero)), s_tokyo);

        Assert.Equal(new NeravelDate(2027, NeravelMonth.B, 2), clock.Today);
    }

    [Fact]
    public void Now_FollowsProvider()
    {
        var provider = new FixedTimeProvider(new DateTimeOffset(2027, 1, 15, 12, 0, 0, TimeSpan.Zero));
        var clock = new NeravelClock(provider, TimeZoneInfo.Utc);

        provider.UtcNow = provider.UtcNow.AddTicks(NeravelDuration.BclTicksPerTick);

        Assert.Equal(500_001, clock.TimeOfDay.TickOfDay);
    }

    [Fact]
    public void System_UsesLocalZone()
    {
        Assert.Equal(TimeZoneInfo.Local.Id, NeravelClock.System.Zone.Id);
        Assert.Same(NeravelClock.System, NeravelClock.System);
    }

    [Fact]
    public void System_NowIsCurrentLocalReading()
    {
        NeravelDateTime before = NeravelDateTime.FromDateTime(DateTime.Now);
        NeravelDateTime now = NeravelClock.System.Now;
        NeravelDateTime after = NeravelDateTime.FromDateTime(DateTime.Now);

        Assert.InRange(now, before, after);
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new NeravelClock(null!, TimeZoneInfo.Utc));
        Assert.Throws<ArgumentNullException>(() => new NeravelClock(TimeProvider.System, null!));
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public DateTimeOffset UtcNow { get; set; } = utcNow;

        public override DateTimeOffset GetUtcNow() => UtcNow;
    }
}
