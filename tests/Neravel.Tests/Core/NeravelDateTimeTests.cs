namespace Neravel.Tests.Core;

public class NeravelDateTimeTests
{
    private const long TicksInRange = 3_652_059L * 1_000_000;

    private static NeravelDateTime At(int year, NeravelMonth month, int day, int tickOfDay) =>
        new(new NeravelDate(year, month, day), NeravelTime.FromTickOfDay(tickOfDay));

    [Fact]
    public void Default_IsMinValue()
    {
        NeravelDateTime value = default;

        Assert.Equal(NeravelDateTime.MinValue, value);
        Assert.Equal(NeravelDate.MinValue, value.Date);
        Assert.Equal(NeravelTime.Midnight, value.Time);
        Assert.Equal(DateTime.MinValue, value.ToDateTime());
    }

    [Fact]
    public void MaxValue_Is9999Z15LastTick()
    {
        NeravelDateTime max = NeravelDateTime.MaxValue;

        Assert.Equal(NeravelDate.MaxValue, max.Date);
        Assert.Equal(NeravelTime.MaxValue, max.Time);
        Assert.Equal(At(9999, NeravelMonth.Z, 15, 999_999), max);
    }

    [Fact]
    public void Constructor_PassesComponentsThrough()
    {
        NeravelDate date = new(2028, NeravelMonth.Z, 16);
        NeravelTime time = new(62, 70, 83);
        NeravelDateTime value = new(date, time);

        Assert.Equal(date, value.Date);
        Assert.Equal(time, value.Time);
        Assert.Equal(2028, value.Year);
        Assert.Equal(NeravelMonth.Z, value.Month);
        Assert.Equal(16, value.Day);
        Assert.Equal(date.DayOfWeek, value.DayOfWeek);
        Assert.True(value.IsThreshold);
        Assert.Equal(62, value.Hour);
        Assert.Equal(70, value.Minute);
        Assert.Equal(83, value.Tick);
        Assert.Equal(627_083, value.TickOfDay);

        (NeravelDate d, NeravelTime t) = value;
        Assert.Equal((date, time), (d, t));
    }

    [Theory]
    [InlineData(DateTimeKind.Unspecified)]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    public void FromDateTime_UsesReadingAsShownWhateverKind(DateTimeKind kind)
    {
        NeravelDateTime value = NeravelDateTime.FromDateTime(new DateTime(2027, 1, 15, 12, 0, 0, kind));

        Assert.Equal(At(2027, NeravelMonth.B, 1, 500_000), value);
    }

    [Fact]
    public void FromDateTime_FloorsToTick()
    {
        DateTime noon = new(2027, 1, 15, 12, 0, 0);

        Assert.Equal(500_000, NeravelDateTime.FromDateTime(noon.AddTicks(863_999)).TickOfDay);
        Assert.Equal(500_001, NeravelDateTime.FromDateTime(noon.AddTicks(864_000)).TickOfDay);
        Assert.Equal(499_999, NeravelDateTime.FromDateTime(noon.AddTicks(-1)).TickOfDay);
        Assert.Equal(627_083, NeravelDateTime.FromDateTime(new DateTime(2027, 1, 15, 15, 3, 0)).TickOfDay);
    }

    [Fact]
    public void FromDateTime_Extremes_GiveMinAndMaxValue()
    {
        Assert.Equal(NeravelDateTime.MinValue, NeravelDateTime.FromDateTime(DateTime.MinValue));
        Assert.Equal(NeravelDateTime.MaxValue, NeravelDateTime.FromDateTime(DateTime.MaxValue));
    }

    [Fact]
    public void ToDateTime_EveryDayOfCycle_RoundTripsAndMatchesDate()
    {
        for (int n = new DateOnly(2000, 1, 1).DayNumber; n <= new DateOnly(2399, 12, 31).DayNumber; n++)
        {
            NeravelDate date = NeravelDate.FromDayNumber(n);
            NeravelTime time = NeravelTime.FromTickOfDay((int)((n * 7_919L) % 1_000_000));
            NeravelDateTime value = new(date, time);
            DateTime civil = value.ToDateTime();
            if (civil != date.ToDateTime(time) || NeravelDateTime.FromDateTime(civil) != value
                || civil.Date != date.ToDateOnly().ToDateTime(TimeOnly.MinValue) || civil.TimeOfDay != time.ToTimeSpan())
            {
                Assert.Fail($"Day number {n} does not round-trip.");
            }
        }
    }

    [Theory]
    [InlineData(DateTimeKind.Unspecified)]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    public void ToDateTime_SetsKind(DateTimeKind kind)
    {
        DateTime result = At(2027, NeravelMonth.B, 1, 500_000).ToDateTime(kind);

        Assert.Equal(kind, result.Kind);
        Assert.Equal(new DateTime(2027, 1, 15, 12, 0, 0, kind), result);
    }

    [Fact]
    public void ToDateTime_MaxValue_IsStartOfLastTick()
    {
        Assert.Equal(DateTime.MaxValue.Ticks - 863_999, NeravelDateTime.MaxValue.ToDateTime().Ticks);
    }

    [Fact]
    public void Add_CrossesMidnightAndYearEnd()
    {
        NeravelDateTime value = At(2027, NeravelMonth.Z, 15, 900_000);
        NeravelDuration duration = NeravelDuration.FromTicks(200_000);

        Assert.Equal(At(2028, NeravelMonth.A, 1, 100_000), value.Add(duration));
        Assert.Equal(At(2028, NeravelMonth.A, 1, 100_000), value + duration);
        Assert.Equal(At(2027, NeravelMonth.Z, 15, 700_000), value - duration);
        Assert.Equal(value, value + NeravelDuration.Zero);
    }

    [Fact]
    public void Add_MatchesDateTimeArithmetic()
    {
        NeravelDateTime start = At(2028, NeravelMonth.Z, 16, 123_456);
        DateTime civil = start.ToDateTime();
        foreach (long ticks in new[] { 1L, -1L, 999_999L, 1_000_000L, -1_000_001L, 365_000_000_123L, -730_000_000_999L })
        {
            NeravelDateTime result = start + NeravelDuration.FromTicks(ticks);
            Assert.Equal(civil.AddTicks(ticks * 864_000), result.ToDateTime());
        }
    }

    [Fact]
    public void Add_FullRange_ReachesBounds()
    {
        NeravelDuration span = NeravelDuration.FromTicks(TicksInRange - 1);

        Assert.Equal(NeravelDateTime.MaxValue, NeravelDateTime.MinValue + span);
        Assert.Equal(NeravelDateTime.MinValue, NeravelDateTime.MaxValue - span);
    }

    [Fact]
    public void Add_PastMaxValue_ThrowsArgumentOutOfRange()
    {
        NeravelDuration oneTick = NeravelDuration.FromTicks(1);

        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MaxValue + oneTick);
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MaxValue.Add(oneTick));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MinValue.Add(NeravelDuration.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MaxValue.Add(NeravelDuration.MaxValue));
    }

    [Fact]
    public void Add_BeforeMinValue_ThrowsArgumentOutOfRange()
    {
        NeravelDuration oneTick = NeravelDuration.FromTicks(1);

        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MinValue - oneTick);
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MinValue.Add(-oneTick));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MaxValue.Add(NeravelDuration.MinValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MinValue.Add(NeravelDuration.MinValue));
    }

    [Fact]
    public void Subtract_MinValueDuration_ThrowsArgumentOutOfRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MaxValue - NeravelDuration.MinValue);
    }

    [Fact]
    public void Difference_IsSignedWallClockTicks()
    {
        NeravelDateTime a = At(2027, NeravelMonth.Z, 15, 900_000);
        NeravelDateTime b = At(2028, NeravelMonth.A, 1, 100_000);

        Assert.Equal(NeravelDuration.FromTicks(200_000), b - a);
        Assert.Equal(NeravelDuration.FromTicks(-200_000), a - b);
        Assert.Equal(NeravelDuration.Zero, a - a);
        Assert.Equal(b, a + (b - a));
        Assert.Equal(TicksInRange - 1, (NeravelDateTime.MaxValue - NeravelDateTime.MinValue).TotalTicks);
    }

    [Fact]
    public void AddDaysMonthsYears_KeepTimeOfDay()
    {
        NeravelDateTime value = At(2028, NeravelMonth.Z, 16, 627_083);

        Assert.Equal(At(2029, NeravelMonth.A, 1, 627_083), value.AddDays(1));
        Assert.Equal(At(2028, NeravelMonth.Z, 15, 627_083), value.AddDays(-1));
        Assert.Equal(At(2029, NeravelMonth.A, 14, 627_083), value.AddMonths(1));
        Assert.Equal(At(2029, NeravelMonth.Z, 15, 627_083), value.AddYears(1));
        Assert.Equal(At(2032, NeravelMonth.Z, 16, 627_083), value.AddYears(4));
        Assert.Equal(value, value.AddMonths(0));
    }

    [Fact]
    public void AddDaysMonthsYears_OutOfRange_Throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MaxValue.AddDays(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MinValue.AddDays(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MaxValue.AddMonths(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MinValue.AddMonths(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MaxValue.AddYears(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDateTime.MinValue.AddYears(-1));
    }

    [Fact]
    public void DayOfYear_PassesThroughFromDate()
    {
        var value = new NeravelDateTime(new NeravelDate(2028, NeravelMonth.Z, 16), NeravelTime.MaxValue);

        Assert.Equal(366, value.DayOfYear);
    }
}
