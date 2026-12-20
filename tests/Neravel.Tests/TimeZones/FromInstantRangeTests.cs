namespace Neravel.Tests.TimeZones;

public class FromInstantRangeTests
{
    private static readonly TimeZoneInfo s_tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");
    private static readonly TimeZoneInfo s_newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

    [Fact]
    public void FromInstant_ReadingAfterYear9999_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.FromInstant(DateTimeOffset.MaxValue, s_tokyo));
        Assert.Throws<ArgumentOutOfRangeException>(() => DateTimeOffset.MaxValue.ToNeravel(s_tokyo));
        Assert.Throws<ArgumentOutOfRangeException>(() => DateTime.SpecifyKind(DateTime.MaxValue, DateTimeKind.Utc).ToNeravel(s_tokyo));
    }

    [Fact]
    public void FromInstant_ReadingBeforeYear1_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.FromInstant(DateTimeOffset.MinValue, s_newYork));
    }

    [Fact]
    public void FromInstant_AtRangeLimitsInUtc_ReadsExtremes()
    {
        Assert.Equal(NeravelDateTime.MinValue, NeravelDateTime.FromInstant(DateTimeOffset.MinValue, TimeZoneInfo.Utc));
        Assert.Equal(NeravelDateTime.MaxValue, NeravelDateTime.FromInstant(DateTimeOffset.MaxValue, TimeZoneInfo.Utc));
    }

    [Fact]
    public void FromInstant_JustInsideRange_ReadsLastTick()
    {
        DateTimeOffset instant = new DateTimeOffset(DateTime.MaxValue.Ticks, TimeSpan.Zero).AddHours(-9);

        Assert.Equal(NeravelDateTime.MaxValue, NeravelDateTime.FromInstant(instant, s_tokyo));
    }
}
