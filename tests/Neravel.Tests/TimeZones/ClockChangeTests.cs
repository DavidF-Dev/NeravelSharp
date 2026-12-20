namespace Neravel.Tests.TimeZones;

public class ClockChangeTests
{
    private static readonly TimeZoneInfo s_madrid = TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid");

    // 26 October 2025: Madrid clocks go back from 03:00 CEST to 02:00 CET.
    private static readonly NeravelDateTime s_repeated = new(new NeravelDate(2025, NeravelMonth.V, 5), NeravelTime.FromTickOfDay(104_166));

    // 30 March 2025: Madrid clocks go forward from 02:00 CET to 03:00 CEST.
    private static readonly NeravelDateTime s_skipped = new(new NeravelDate(2025, NeravelMonth.G, 5), NeravelTime.FromTickOfDay(104_166));

    [Theory]
    [InlineData("2025-10-26T00:30:00Z")]
    [InlineData("2025-10-26T01:30:00Z")]
    public void FromInstant_DuringFold_BothOccurrencesReadTheSame(string instant)
    {
        var reading = NeravelDateTime.FromInstant(DateTimeOffset.Parse(instant, System.Globalization.CultureInfo.InvariantCulture), s_madrid);

        Assert.Equal(s_repeated, reading);
    }

    [Fact]
    public void ToInstant_FoldEarlier_ReturnsFirstOccurrence()
    {
        DateTimeOffset instant = s_repeated.ToInstant(s_madrid, AmbiguousTimeResolution.Earlier);

        Assert.Equal(TimeSpan.FromHours(2), instant.Offset);
        Assert.Equal(s_repeated.ToDateTime(), instant.DateTime);
        Assert.Equal(new DateTime(2025, 10, 26, 0, 30, 0), instant.UtcDateTime, TimeSpan.FromMilliseconds(86.4));
    }

    [Fact]
    public void ToInstant_Default_ResolvesFoldToFirstOccurrence()
    {
        Assert.Equal(s_repeated.ToInstant(s_madrid, AmbiguousTimeResolution.Earlier), s_repeated.ToInstant(s_madrid));
    }

    [Fact]
    public void ToInstant_FoldLater_ReturnsSecondOccurrence()
    {
        DateTimeOffset instant = s_repeated.ToInstant(s_madrid, AmbiguousTimeResolution.Later);

        Assert.Equal(TimeSpan.FromHours(1), instant.Offset);
        Assert.Equal(s_repeated.ToDateTime(), instant.DateTime);
        Assert.Equal(new DateTime(2025, 10, 26, 1, 30, 0), instant.UtcDateTime, TimeSpan.FromMilliseconds(86.4));
    }

    [Fact]
    public void ToInstant_FoldThrow_ThrowsWithFoldDetails()
    {
        var ex = Assert.Throws<LocalTimeResolutionException>(() => s_repeated.ToInstant(s_madrid, AmbiguousTimeResolution.Throw));

        Assert.False(ex.IsSkippedTime);
        Assert.Equal(s_repeated, ex.LocalDateTime);
        Assert.Same(s_madrid, ex.Zone);
        Assert.Contains(s_madrid.Id, ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ToInstant_GapShiftForward_MovesReadingForwardByGap()
    {
        DateTimeOffset instant = s_skipped.ToInstant(s_madrid, skipped: SkippedTimeResolution.ShiftForward);

        Assert.Equal(TimeSpan.FromHours(2), instant.Offset);
        Assert.Equal(s_skipped.ToDateTime().AddHours(1), instant.DateTime);
        Assert.Equal(new DateTime(2025, 3, 30, 1, 30, 0), instant.UtcDateTime, TimeSpan.FromMilliseconds(86.4));
    }

    [Fact]
    public void ToInstant_Default_ShiftsGapForward()
    {
        Assert.Equal(s_skipped.ToInstant(s_madrid, skipped: SkippedTimeResolution.ShiftForward), s_skipped.ToInstant(s_madrid));
    }

    [Fact]
    public void ToInstant_GapThrow_ThrowsWithGapDetails()
    {
        var ex = Assert.Throws<LocalTimeResolutionException>(() => s_skipped.ToInstant(s_madrid, skipped: SkippedTimeResolution.Throw));

        Assert.True(ex.IsSkippedTime);
        Assert.Equal(s_skipped, ex.LocalDateTime);
        Assert.Same(s_madrid, ex.Zone);
    }

    [Fact]
    public void ToInstant_ThrowOptions_IgnoredForOrdinaryReading()
    {
        var reading = new NeravelDateTime(new NeravelDate(2025, NeravelMonth.V, 5), new NeravelTime(50, 0, 0));

        DateTimeOffset instant = reading.ToInstant(s_madrid, AmbiguousTimeResolution.Throw, SkippedTimeResolution.Throw);

        Assert.Equal(new DateTimeOffset(2025, 10, 26, 12, 0, 0, TimeSpan.FromHours(1)), instant);
    }

    [Fact]
    public void ToInstant_EndOfFold_IsNotAmbiguous()
    {
        // 03:00 local is tick 125,000 exactly and occurs only after the clocks went back.
        var reading = new NeravelDateTime(new NeravelDate(2025, NeravelMonth.V, 5), NeravelTime.FromTickOfDay(125_000));

        DateTimeOffset instant = reading.ToInstant(s_madrid, AmbiguousTimeResolution.Throw);

        Assert.Equal(new DateTimeOffset(2025, 10, 26, 3, 0, 0, TimeSpan.FromHours(1)), instant);
    }

    [Fact]
    public void ToInstant_EndOfGap_IsNotSkipped()
    {
        var reading = new NeravelDateTime(new NeravelDate(2025, NeravelMonth.G, 5), NeravelTime.FromTickOfDay(125_000));

        DateTimeOffset instant = reading.ToInstant(s_madrid, skipped: SkippedTimeResolution.Throw);

        Assert.Equal(new DateTimeOffset(2025, 3, 30, 3, 0, 0, TimeSpan.FromHours(2)), instant);
    }

    [Fact]
    public void ToInstant_LastTickBeforeGap_IsNotSkipped()
    {
        var reading = new NeravelDateTime(new NeravelDate(2025, NeravelMonth.G, 5), NeravelTime.FromTickOfDay(83_333));

        DateTimeOffset instant = reading.ToInstant(s_madrid, skipped: SkippedTimeResolution.Throw);

        Assert.Equal(TimeSpan.FromHours(1), instant.Offset);
        Assert.Equal(reading.ToDateTime(), instant.DateTime);
    }

    [Fact]
    public void ToInstant_EveryTickOfGapDay_ReadsBackOrShiftsByOneHour()
    {
        NeravelDate date = s_skipped.Date;
        for (int tick = 0; tick < NeravelDuration.TicksPerDay; tick++)
        {
            var reading = new NeravelDateTime(date, NeravelTime.FromTickOfDay(tick));
            var readBack = NeravelDateTime.FromInstant(reading.ToInstant(s_madrid), s_madrid);
            bool skipped = s_madrid.IsInvalidTime(reading.ToDateTime());

            Assert.Equal(skipped ? reading.ToDateTime().AddHours(1) : reading.ToDateTime(), readBack.ToDateTime(), TimeSpan.FromMilliseconds(86.4));
        }
    }

    [Fact]
    public void ToInstant_UtcZone_UsesZeroOffset()
    {
        var reading = new NeravelDateTime(new NeravelDate(2027, NeravelMonth.B, 1), new NeravelTime(50, 0, 0));

        Assert.Equal(new DateTimeOffset(2027, 1, 15, 12, 0, 0, TimeSpan.Zero), reading.ToInstant(TimeZoneInfo.Utc));
    }

    [Fact]
    public void ToInstant_NullZone_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => NeravelDateTime.MinValue.ToInstant(null!));
    }

    [Fact]
    public void ToInstant_UndefinedOption_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => s_repeated.ToInstant(s_madrid, (AmbiguousTimeResolution)3));
        Assert.Throws<ArgumentOutOfRangeException>(() => s_repeated.ToInstant(s_madrid, skipped: (SkippedTimeResolution)2));
    }

    [Fact]
    public void FromInstant_NullZone_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => NeravelDateTime.FromInstant(DateTimeOffset.UnixEpoch, null!));
    }

    [Fact]
    public void FromInstant_FloorsToTick()
    {
        // 12:00 + 86.3 ms is still in tick 500,000.
        var instant = new DateTimeOffset(2027, 1, 15, 12, 0, 0, TimeSpan.Zero).AddTicks(NeravelDuration.BclTicksPerTick - 1);

        Assert.Equal(500_000, NeravelDateTime.FromInstant(instant, TimeZoneInfo.Utc).TickOfDay);
    }
}
