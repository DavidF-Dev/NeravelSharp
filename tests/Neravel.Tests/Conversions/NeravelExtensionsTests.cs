namespace Neravel.Tests.Conversions;

public class NeravelExtensionsTests
{
    private static readonly TimeZoneInfo s_newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
    private static readonly NeravelDate s_date = new(2027, NeravelMonth.B, 1);

    [Theory]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void DateTime_ToNeravel_UsesReadingWhateverKind(DateTimeKind kind)
    {
        var dateTime = new DateTime(2027, 1, 15, 12, 0, 0, kind);

        Assert.Equal(new NeravelDateTime(s_date, NeravelTime.FromTickOfDay(500_000)), dateTime.ToNeravel());
    }

    [Fact]
    public void DateTime_ToNeravelInZone_TreatsUtcAsInstant()
    {
        var dateTime = new DateTime(2027, 1, 15, 12, 0, 0, DateTimeKind.Utc);

        Assert.Equal(new NeravelDateTime(s_date, NeravelTime.FromTickOfDay(291_666)), dateTime.ToNeravel(s_newYork));
    }

    [Fact]
    public void DateTime_ToNeravelInZone_TreatsLocalAsInstant()
    {
        DateTime local = new DateTime(2027, 1, 15, 12, 0, 0, DateTimeKind.Utc).ToLocalTime();

        Assert.Equal(new NeravelDateTime(s_date, NeravelTime.FromTickOfDay(291_666)), local.ToNeravel(s_newYork));
    }

    [Fact]
    public void DateTime_ToNeravelInZone_UnspecifiedKind_Throws()
    {
        var dateTime = new DateTime(2027, 1, 15, 12, 0, 0, DateTimeKind.Unspecified);

        var ex = Assert.Throws<ArgumentException>(() => dateTime.ToNeravel(s_newYork));
        Assert.Equal("dateTime", ex.ParamName);
    }

    [Fact]
    public void DateTime_ToNeravelInZone_NullZone_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => DateTime.UtcNow.ToNeravel(null!));
    }

    [Fact]
    public void DateTimeOffset_ToNeravel_UsesReadingAtOwnOffset()
    {
        var value = new DateTimeOffset(2027, 1, 15, 7, 0, 0, TimeSpan.FromHours(-5));

        Assert.Equal(new NeravelDateTime(s_date, NeravelTime.FromTickOfDay(291_666)), value.ToNeravel());
    }

    [Fact]
    public void DateTimeOffset_ToNeravelInZone_ReadsInstantInZone()
    {
        var value = new DateTimeOffset(2027, 1, 15, 7, 0, 0, TimeSpan.FromHours(-5));
        TimeZoneInfo tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");

        Assert.Equal(new NeravelDateTime(s_date, NeravelTime.FromTickOfDay(875_000)), value.ToNeravel(tokyo));
    }

    [Fact]
    public void DateTimeOffset_ToNeravelInZone_NullZone_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => DateTimeOffset.UnixEpoch.ToNeravel(null!));
    }

    [Fact]
    public void DateOnly_ToNeravel_IsExact()
    {
        Assert.Equal(new NeravelDate(2027, NeravelMonth.Z, 15), new DateOnly(2027, 12, 31).ToNeravel());
    }

    [Fact]
    public void TimeOnly_ToNeravel_FloorsToTick()
    {
        Assert.Equal(NeravelTime.FromTickOfDay(627_083), new TimeOnly(15, 3).ToNeravel());
    }

    [Fact]
    public void TimeSpan_ToNeravelDuration_TruncatesTowardZero()
    {
        Assert.Equal(NeravelDuration.FromTicks(-694), TimeSpan.FromMinutes(-1).ToNeravelDuration());
        Assert.Equal(NeravelDuration.FromTicks(694), TimeSpan.FromMinutes(1).ToNeravelDuration());
    }
}
