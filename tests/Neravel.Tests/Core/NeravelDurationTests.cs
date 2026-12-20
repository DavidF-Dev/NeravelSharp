namespace Neravel.Tests.Core;

public class NeravelDurationTests
{
    [Fact]
    public void Constants_HaveSpecifiedValues()
    {
        Assert.Equal(100, NeravelDuration.TicksPerMinute);
        Assert.Equal(10_000, NeravelDuration.TicksPerHour);
        Assert.Equal(1_000_000, NeravelDuration.TicksPerDay);
        Assert.Equal(864_000, NeravelDuration.BclTicksPerTick);
        Assert.Equal(TimeSpan.TicksPerDay, NeravelDuration.TicksPerDay * NeravelDuration.BclTicksPerTick);
    }

    [Fact]
    public void ZeroMinMax_HaveExpectedTicks()
    {
        Assert.Equal(0, default(NeravelDuration).TotalTicks);
        Assert.Equal(NeravelDuration.Zero, default);
        Assert.Equal(long.MinValue, NeravelDuration.MinValue.TotalTicks);
        Assert.Equal(long.MaxValue, NeravelDuration.MaxValue.TotalTicks);
    }

    [Theory]
    [InlineData("20", 2_000)]
    [InlineData("625", 62_500)]
    [InlineData("0.01", 1)]
    [InlineData("-1.5", -150)]
    [InlineData("0", 0)]
    public void FromMinutes_IsExact(string minutes, long ticks)
    {
        Assert.Equal(ticks, NeravelDuration.FromMinutes(Dec(minutes)).TotalTicks);
    }

    [Theory]
    [InlineData("6.25", 62_500)]
    [InlineData("10.5", 105_000)]
    [InlineData("0.0001", 1)]
    [InlineData("-100", -1_000_000)]
    public void FromHours_IsExact(string hours, long ticks)
    {
        Assert.Equal(ticks, NeravelDuration.FromHours(Dec(hours)).TotalTicks);
    }

    [Theory]
    [InlineData("1", 1_000_000)]
    [InlineData("0.000001", 1)]
    [InlineData("-2.5", -2_500_000)]
    [InlineData("9223372036854.775807", long.MaxValue)]
    [InlineData("-9223372036854.775808", long.MinValue)]
    public void FromDays_IsExact(string days, long ticks)
    {
        Assert.Equal(ticks, NeravelDuration.FromDays(Dec(days)).TotalTicks);
    }

    [Fact]
    public void FromUnits_FractionalTick_ThrowsArgumentException()
    {
        Assert.Equal("minutes", Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDuration.FromMinutes(0.001m)).ParamName);
        Assert.Equal("hours", Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDuration.FromHours(0.00001m)).ParamName);
        Assert.Equal("days", Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDuration.FromDays(0.0000005m)).ParamName);
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDuration.FromDays(-0.0000001m));
    }

    [Fact]
    public void FromUnits_Overflow_ThrowsOverflowException()
    {
        Assert.Throws<OverflowException>(() => NeravelDuration.FromDays(9_223_372_036_855m));
        Assert.Throws<OverflowException>(() => NeravelDuration.FromDays(-9_223_372_036_855m));
        Assert.Throws<OverflowException>(() => NeravelDuration.FromMinutes(decimal.MaxValue));
        Assert.Throws<OverflowException>(() => NeravelDuration.FromHours(decimal.MinValue));
    }

    [Fact]
    public void Totals_AreExactDecimals()
    {
        NeravelDuration film = NeravelDuration.FromMinutes(625);
        Assert.Equal(625m, film.TotalMinutes);
        Assert.Equal(6.25m, film.TotalHours);
        Assert.Equal(0.0625m, film.TotalDays);

        NeravelDuration run = NeravelDuration.FromMinutes(25) * 42;
        Assert.Equal(1_050m, run.TotalMinutes);
        Assert.Equal(10.5m, run.TotalHours);

        NeravelDuration song = NeravelDuration.FromMinutes(20);
        Assert.Equal(0.2m, song.TotalHours);

        NeravelDuration tick = NeravelDuration.FromTicks(-1);
        Assert.Equal(-0.01m, tick.TotalMinutes);
        Assert.Equal(-0.0001m, tick.TotalHours);
        Assert.Equal(-0.000001m, tick.TotalDays);

        Assert.Equal(9_223_372_036_854.775807m, NeravelDuration.MaxValue.TotalDays);
        Assert.Equal(-92_233_720_368_547_758.08m, NeravelDuration.MinValue.TotalMinutes);
    }

    [Fact]
    public void FromTimeSpan_TruncatesTowardZero()
    {
        Assert.Equal(0, NeravelDuration.FromTimeSpan(TimeSpan.FromTicks(863_999)).TotalTicks);
        Assert.Equal(1, NeravelDuration.FromTimeSpan(TimeSpan.FromTicks(864_000)).TotalTicks);
        Assert.Equal(1, NeravelDuration.FromTimeSpan(TimeSpan.FromTicks(1_727_999)).TotalTicks);
        Assert.Equal(0, NeravelDuration.FromTimeSpan(TimeSpan.FromTicks(-863_999)).TotalTicks);
        Assert.Equal(-1, NeravelDuration.FromTimeSpan(TimeSpan.FromTicks(-1_727_999)).TotalTicks);
        Assert.Equal(1_000_000, NeravelDuration.FromTimeSpan(TimeSpan.FromDays(1)).TotalTicks);
        Assert.Equal(41_666, NeravelDuration.FromTimeSpan(TimeSpan.FromHours(1)).TotalTicks);
    }

    [Fact]
    public void FromTimeSpan_NegativeMirrorsPositive()
    {
        foreach (long bcl in new[] { 1L, 863_999L, 864_000L, 864_001L, 123_456_789_012L, TimeSpan.MaxValue.Ticks })
        {
            Assert.Equal(-NeravelDuration.FromTimeSpan(TimeSpan.FromTicks(bcl)), NeravelDuration.FromTimeSpan(TimeSpan.FromTicks(-bcl)));
        }
    }

    [Fact]
    public void FromTimeSpan_Extremes_DoNotThrow()
    {
        Assert.Equal(TimeSpan.MaxValue.Ticks / 864_000, NeravelDuration.FromTimeSpan(TimeSpan.MaxValue).TotalTicks);
        Assert.Equal(TimeSpan.MinValue.Ticks / 864_000, NeravelDuration.FromTimeSpan(TimeSpan.MinValue).TotalTicks);
    }

    [Fact]
    public void ToTimeSpan_IsExactAndRoundTrips()
    {
        long maxTicks = long.MaxValue / 864_000;
        foreach (long ticks in new[] { 0L, 1L, -1L, 62_500L, 1_000_000L, maxTicks, -maxTicks })
        {
            NeravelDuration duration = NeravelDuration.FromTicks(ticks);
            TimeSpan span = duration.ToTimeSpan();
            Assert.Equal(ticks * 864_000, span.Ticks);
            Assert.Equal(duration, NeravelDuration.FromTimeSpan(span));
        }
    }

    [Fact]
    public void ToTimeSpan_TooLong_ThrowsOverflow()
    {
        long maxTicks = long.MaxValue / 864_000;

        Assert.Throws<OverflowException>(() => NeravelDuration.FromTicks(maxTicks + 1).ToTimeSpan());
        Assert.Throws<OverflowException>(() => NeravelDuration.FromTicks(-maxTicks - 1).ToTimeSpan());
        Assert.Throws<OverflowException>(() => NeravelDuration.MaxValue.ToTimeSpan());
        Assert.Throws<OverflowException>(() => NeravelDuration.MinValue.ToTimeSpan());
    }

    [Fact]
    public void Operators_ComputeInTicks()
    {
        NeravelDuration a = NeravelDuration.FromTicks(700);
        NeravelDuration b = NeravelDuration.FromTicks(-300);

        Assert.Equal(400, (a + b).TotalTicks);
        Assert.Equal(1_000, (a - b).TotalTicks);
        Assert.Equal(-700, (-a).TotalTicks);
        Assert.Equal(2_100, (a * 3).TotalTicks);
        Assert.Equal(2_100, (3 * a).TotalTicks);
        Assert.Equal(233, (a / 3).TotalTicks);
        Assert.Equal(-233, (-a / 3).TotalTicks);
        Assert.Equal(-7m / 3m, a / b);
        Assert.Equal(0.25m, NeravelDuration.FromTicks(25) / NeravelDuration.FromTicks(100));
        Assert.Equal(300, b.Abs().TotalTicks);
        Assert.Equal(700, a.Abs().TotalTicks);
        Assert.Equal(long.MaxValue, (-NeravelDuration.MaxValue).Abs().TotalTicks);
    }

    [Fact]
    public void Operators_Overflow_ThrowOverflowException()
    {
        NeravelDuration one = NeravelDuration.FromTicks(1);

        Assert.Throws<OverflowException>(() => NeravelDuration.MaxValue + one);
        Assert.Throws<OverflowException>(() => NeravelDuration.MinValue - one);
        Assert.Throws<OverflowException>(() => -NeravelDuration.MinValue);
        Assert.Throws<OverflowException>(() => NeravelDuration.MaxValue * 2);
        Assert.Throws<OverflowException>(() => 2 * NeravelDuration.MinValue);
        Assert.Throws<OverflowException>(() => NeravelDuration.MinValue / -1);
        Assert.Throws<OverflowException>(() => NeravelDuration.MinValue.Abs());
    }

    [Fact]
    public void Division_ByZero_ThrowsDivideByZero()
    {
        NeravelDuration one = NeravelDuration.FromTicks(1);

        Assert.Throws<DivideByZeroException>(() => one / 0);
        Assert.Throws<DivideByZeroException>(() => one / NeravelDuration.Zero);
    }

    private static decimal Dec(string value) => decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
}
