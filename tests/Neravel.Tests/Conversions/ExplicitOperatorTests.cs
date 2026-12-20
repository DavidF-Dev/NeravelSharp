namespace Neravel.Tests.Conversions;

public class ExplicitOperatorTests
{
    [Fact]
    public void NeravelDate_FromDateOnly_MatchesFactory()
    {
        var date = new DateOnly(2028, 12, 31);

        Assert.Equal(new NeravelDate(2028, NeravelMonth.Z, 16), (NeravelDate)date);
    }

    [Fact]
    public void NeravelDate_ToDateOnly_RoundTrips()
    {
        for (int dayNumber = new DateOnly(2000, 1, 1).DayNumber; dayNumber < new DateOnly(2400, 1, 1).DayNumber; dayNumber++)
        {
            DateOnly date = DateOnly.FromDayNumber(dayNumber);

            Assert.Equal(date, (DateOnly)(NeravelDate)date);
        }
    }

    [Fact]
    public void NeravelTime_FromTimeOnly_FloorsToTick()
    {
        Assert.Equal(NeravelTime.FromTickOfDay(627_083), (NeravelTime)new TimeOnly(15, 3));
    }

    [Fact]
    public void NeravelTime_ToTimeOnly_IsStartOfTick()
    {
        Assert.Equal(new TimeOnly(12, 0), (TimeOnly)NeravelTime.FromTickOfDay(500_000));
        Assert.Equal(new TimeOnly(NeravelDuration.BclTicksPerTick), (TimeOnly)NeravelTime.FromTickOfDay(1));
    }

    [Fact]
    public void NeravelTime_EveryTick_RoundTripsThroughTimeOnly()
    {
        for (int tick = 0; tick < NeravelDuration.TicksPerDay; tick++)
        {
            NeravelTime time = NeravelTime.FromTickOfDay(tick);

            Assert.Equal(time, (NeravelTime)(TimeOnly)time);
        }
    }

    [Fact]
    public void NeravelDateTime_FromDateTime_UsesReadingWhateverKind()
    {
        var expected = new NeravelDateTime(new NeravelDate(2027, NeravelMonth.B, 1), new NeravelTime(50, 0, 0));

        Assert.Equal(expected, (NeravelDateTime)new DateTime(2027, 1, 15, 12, 0, 0, DateTimeKind.Utc));
        Assert.Equal(expected, (NeravelDateTime)new DateTime(2027, 1, 15, 12, 0, 0, DateTimeKind.Local));
        Assert.Equal(expected, (NeravelDateTime)new DateTime(2027, 1, 15, 12, 0, 0, DateTimeKind.Unspecified));
    }

    [Fact]
    public void NeravelDateTime_FromDateTime_FloorsToTick()
    {
        var dateTime = new DateTime(2027, 1, 15, 12, 0, 0).AddTicks(NeravelDuration.BclTicksPerTick - 1);

        Assert.Equal(500_000, ((NeravelDateTime)dateTime).TickOfDay);
    }

    [Fact]
    public void NeravelDateTime_ToDateTime_IsUnspecifiedStartOfTick()
    {
        var value = new NeravelDateTime(new NeravelDate(2027, NeravelMonth.B, 1), new NeravelTime(50, 0, 0));

        var dateTime = (DateTime)value;

        Assert.Equal(new DateTime(2027, 1, 15, 12, 0, 0), dateTime);
        Assert.Equal(DateTimeKind.Unspecified, dateTime.Kind);
        Assert.Equal(value, (NeravelDateTime)dateTime);
    }

    [Fact]
    public void NeravelDateTime_Extremes_RoundTrip()
    {
        Assert.Equal(NeravelDateTime.MinValue, (NeravelDateTime)(DateTime)NeravelDateTime.MinValue);
        Assert.Equal(NeravelDateTime.MaxValue, (NeravelDateTime)(DateTime)NeravelDateTime.MaxValue);
        Assert.Equal(NeravelDateTime.MaxValue, (NeravelDateTime)DateTime.MaxValue);
    }

    [Fact]
    public void NeravelDuration_FromTimeSpan_TruncatesTowardZero()
    {
        TimeSpan almostTwoTicks = TimeSpan.FromTicks((2 * NeravelDuration.BclTicksPerTick) - 1);

        Assert.Equal(NeravelDuration.FromTicks(1), (NeravelDuration)almostTwoTicks);
        Assert.Equal(NeravelDuration.FromTicks(-1), (NeravelDuration)(-almostTwoTicks));
    }

    [Fact]
    public void NeravelDuration_ToTimeSpan_IsExact()
    {
        Assert.Equal(TimeSpan.FromHours(1.5), (TimeSpan)NeravelDuration.FromHours(6.25m));
        Assert.Equal(NeravelDuration.FromHours(6.25m), (NeravelDuration)(TimeSpan)NeravelDuration.FromHours(6.25m));
    }

    [Fact]
    public void NeravelDuration_ToTimeSpan_BeyondRange_Throws()
    {
        Assert.Throws<OverflowException>(() => (TimeSpan)NeravelDuration.MaxValue);
    }
}
