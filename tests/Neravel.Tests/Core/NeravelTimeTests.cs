namespace Neravel.Tests.Core;

public class NeravelTimeTests
{
    [Fact]
    public void Default_IsMidnight()
    {
        NeravelTime time = default;

        Assert.Equal(0, time.TickOfDay);
        Assert.Equal(NeravelTime.Midnight, time);
        Assert.Equal(NeravelTime.MinValue, time);
        Assert.Equal(TimeOnly.MinValue, time.ToTimeOnly());
    }

    [Fact]
    public void MaxValue_IsLastTickOfDay()
    {
        NeravelTime max = NeravelTime.MaxValue;

        Assert.Equal(999_999, max.TickOfDay);
        Assert.Equal((99, 99, 99), (max.Hour, max.Minute, max.Tick));
        Assert.Equal(99.9999m, max.Percent);
    }

    [Theory]
    [InlineData(0, 0, 0, 0)]
    [InlineData(62, 50, 0, 625_000)]
    [InlineData(62, 70, 83, 627_083)]
    [InlineData(0, 0, 1, 1)]
    [InlineData(0, 1, 0, 100)]
    [InlineData(1, 0, 0, 10_000)]
    [InlineData(99, 99, 99, 999_999)]
    public void Constructor_Components_GiveTickOfDay(int hour, int minute, int tick, int tickOfDay)
    {
        NeravelTime time = new(hour, minute, tick);

        Assert.Equal(tickOfDay, time.TickOfDay);
        Assert.Equal(hour, time.Hour);
        Assert.Equal(minute, time.Minute);
        Assert.Equal(tick, time.Tick);
        Assert.Equal(time, NeravelTime.FromTickOfDay(tickOfDay));
    }

    [Theory]
    [InlineData(-1, 0, 0, "hour")]
    [InlineData(100, 0, 0, "hour")]
    [InlineData(0, -1, 0, "minute")]
    [InlineData(0, 100, 0, "minute")]
    [InlineData(0, 0, -1, "tick")]
    [InlineData(0, 0, 100, "tick")]
    [InlineData(int.MinValue, 0, 0, "hour")]
    public void Constructor_ComponentOutOfRange_Throws(int hour, int minute, int tick, string paramName)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new NeravelTime(hour, minute, tick));
        Assert.Equal(paramName, ex.ParamName);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1_000_000)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void FromTickOfDay_OutOfRange_Throws(int tickOfDay)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => NeravelTime.FromTickOfDay(tickOfDay));
        Assert.Equal("tickOfDay", ex.ParamName);
    }

    [Fact]
    public void Components_EveryTick_RecombineToTickOfDay()
    {
        for (int t = 0; t < 1_000_000; t++)
        {
            NeravelTime time = NeravelTime.FromTickOfDay(t);
            (int hour, int minute, int tick) = time;
            if (hour != t / 10_000 || minute != t / 100 % 100 || tick != t % 100 || time.Percent != t / 10_000m)
            {
                Assert.Fail($"Tick {t} decomposes incorrectly.");
            }

            if (new NeravelTime(hour, minute, tick).TickOfDay != t)
            {
                Assert.Fail($"Tick {t} does not recombine.");
            }
        }
    }

    [Theory]
    [InlineData(0, "0")]
    [InlineData(1, "0.0001")]
    [InlineData(625_000, "62.5")]
    [InlineData(627_083, "62.7083")]
    [InlineData(500_000, "50")]
    [InlineData(999_999, "99.9999")]
    public void Percent_IsExactDecimal(int tickOfDay, string expected)
    {
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), NeravelTime.FromTickOfDay(tickOfDay).Percent);
    }

    [Theory]
    [InlineData(15, 3, 627_083)]
    [InlineData(12, 0, 500_000)]
    [InlineData(0, 0, 0)]
    [InlineData(23, 59, 999_305)]
    public void FromTimeOnly_CivilMinute_GivesExpectedTick(int hour, int minute, int expected)
    {
        Assert.Equal(expected, NeravelTime.FromTimeOnly(new TimeOnly(hour, minute)).TickOfDay);
        Assert.Equal(expected, NeravelTime.FromTimeSpan(new TimeSpan(hour, minute, 0)).TickOfDay);
    }

    [Fact]
    public void FromTimeOnly_Noon_Is500000()
    {
        NeravelTime noon = NeravelTime.FromTimeOnly(new TimeOnly(12, 0));

        Assert.Equal((50, 0, 0), (noon.Hour, noon.Minute, noon.Tick));
    }

    [Fact]
    public void FromTimeOnly_LastBclTick_IsMaxValue()
    {
        Assert.Equal(NeravelTime.MaxValue, NeravelTime.FromTimeOnly(TimeOnly.MaxValue));
        Assert.Equal(NeravelTime.MaxValue, NeravelTime.FromTimeSpan(TimeSpan.FromDays(1) - TimeSpan.FromTicks(1)));
    }

    [Fact]
    public void FromTimeSpan_OutsideOneDay_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelTime.FromTimeSpan(TimeSpan.FromTicks(-1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelTime.FromTimeSpan(TimeSpan.FromDays(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelTime.FromTimeSpan(TimeSpan.MinValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelTime.FromTimeSpan(TimeSpan.MaxValue));
    }

    [Fact]
    public void ToTimeOnlyAndToTimeSpan_EveryTick_RoundTripExactly()
    {
        for (int t = 0; t < 1_000_000; t++)
        {
            NeravelTime time = NeravelTime.FromTickOfDay(t);
            long bcl = t * 864_000L;
            TimeOnly timeOnly = time.ToTimeOnly();
            TimeSpan timeSpan = time.ToTimeSpan();
            if (timeOnly.Ticks != bcl || timeSpan.Ticks != bcl)
            {
                Assert.Fail($"Tick {t} converts to the wrong .NET value.");
            }

            if (NeravelTime.FromTimeOnly(timeOnly) != time || NeravelTime.FromTimeSpan(timeSpan) != time)
            {
                Assert.Fail($"Tick {t} does not round-trip.");
            }

            // The last .NET tick of the interval still floors to it; the one before belongs to the previous tick.
            if (NeravelTime.FromTimeSpan(new TimeSpan(bcl + 863_999)).TickOfDay != t
                || (t > 0 && NeravelTime.FromTimeSpan(new TimeSpan(bcl - 1)).TickOfDay != t - 1))
            {
                Assert.Fail($"Tick {t} floors incorrectly at its boundaries.");
            }
        }
    }

    [Fact]
    public void FromTimeSpan_EveryMillisecond_FloorsAndBinsAs86Or87()
    {
        int[] widths = new int[1_000_000];
        int mismatches = 0;
        for (long ms = 0; ms < 86_400_000; ms++)
        {
            int expected = (int)(ms * 5 / 432);
            int actual = NeravelTime.FromTimeSpan(new TimeSpan(ms * TimeSpan.TicksPerMillisecond)).TickOfDay;
            if (actual != expected || (ms * TimeSpan.TicksPerMillisecond / 864_000) != expected)
            {
                mismatches++;
            }

            widths[actual]++;
        }

        Assert.Equal(0, mismatches);
        Assert.Equal(600_000, widths.Count(w => w == 86));
        Assert.Equal(400_000, widths.Count(w => w == 87));
    }

    [Fact]
    public void FromTimeOnly_EveryCivilMinute_MatchesGridFacts()
    {
        int exact = 0;
        long maxError = 0;
        for (int minute = 0; minute < 1440; minute++)
        {
            TimeOnly civil = TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(minute));
            long start = NeravelTime.FromTimeOnly(civil).ToTimeOnly().Ticks;
            long error = civil.Ticks - start;
            Assert.InRange(error, 0, 863_999);
            if (error == 0)
            {
                exact++;
            }

            maxError = Math.Max(maxError, error);

            long nearestMinute = (start + (TimeSpan.TicksPerMinute / 2)) / TimeSpan.TicksPerMinute;
            Assert.Equal(minute, nearestMinute);
        }

        Assert.Equal(160, exact);
        Assert.Equal(768_000, maxError);
    }

    [Theory]
    [InlineData(900_000, 200_000, 100_000, 1)]
    [InlineData(100_000, -200_000, 900_000, -1)]
    [InlineData(0, 999_999, 999_999, 0)]
    [InlineData(999_999, 1, 0, 1)]
    [InlineData(0, -1, 999_999, -1)]
    [InlineData(250_000, 1_000_000, 250_000, 1)]
    [InlineData(250_000, -1_000_000, 250_000, -1)]
    [InlineData(250_000, 0, 250_000, 0)]
    [InlineData(0, 5_000_003, 3, 5)]
    [InlineData(0, -5_000_003, 999_997, -6)]
    [InlineData(999_999, 2_000_001, 0, 3)]
    public void Add_WrapsAroundMidnightAndCountsDays(int start, long ticks, int expected, int expectedDays)
    {
        NeravelTime time = NeravelTime.FromTickOfDay(start);
        NeravelDuration duration = NeravelDuration.FromTicks(ticks);

        NeravelTime result = time.Add(duration, out int wrappedDays);

        Assert.Equal(expected, result.TickOfDay);
        Assert.Equal(expectedDays, wrappedDays);
        Assert.Equal(result, time.Add(duration));
    }

    [Fact]
    public void Add_WrappedDaysAtIntLimits_DoesNotThrow()
    {
        NeravelTime result = NeravelTime.Midnight.Add(NeravelDuration.FromTicks(int.MaxValue * 1_000_000L), out int forward);
        Assert.Equal(NeravelTime.Midnight, result);
        Assert.Equal(int.MaxValue, forward);

        result = NeravelTime.Midnight.Add(NeravelDuration.FromTicks(int.MinValue * 1_000_000L), out int backward);
        Assert.Equal(NeravelTime.Midnight, result);
        Assert.Equal(int.MinValue, backward);
    }

    [Fact]
    public void Add_WrappedDaysBeyondInt_ThrowsOverflow()
    {
        Assert.Throws<OverflowException>(() => NeravelTime.Midnight.Add(NeravelDuration.MaxValue, out _));
        Assert.Throws<OverflowException>(() => NeravelTime.Midnight.Add(NeravelDuration.MinValue, out _));
    }

    [Fact]
    public void Add_WithoutWrappedDays_HandlesExtremeDurations()
    {
        // long.MaxValue = 9,223,372,036,854,775,807 and long.MinValue ends in 775,808.
        Assert.Equal(775_807, NeravelTime.Midnight.Add(NeravelDuration.MaxValue).TickOfDay);
        Assert.Equal(224_192, NeravelTime.Midnight.Add(NeravelDuration.MinValue).TickOfDay);
        Assert.Equal(775_806, NeravelTime.MaxValue.Add(NeravelDuration.MaxValue).TickOfDay);
    }

    [Fact]
    public void Deconstruct_GivesHourMinuteTick()
    {
        (int hour, int minute, int tick) = NeravelTime.FromTickOfDay(627_083);

        Assert.Equal((62, 70, 83), (hour, minute, tick));
    }

    [Fact]
    public void FromPercent_EveryTickOfDay_RoundTripsPercent()
    {
        for (int t = 0; t < 1_000_000; t++)
        {
            NeravelTime time = NeravelTime.FromTickOfDay(t);
            if (NeravelTime.FromPercent(time.Percent) != time)
            {
                Assert.Fail($"Tick {t} did not round-trip through its percentage.");
            }
        }
    }

    [Theory]
    [InlineData("62.5", 625_000)]
    [InlineData("62.50429", 625_042)]
    [InlineData("0", 0)]
    [InlineData("0.00009", 0)]
    [InlineData("99.99999", 999_999)]
    public void FromPercent_FloorsToTheTick(string percent, int expectedTickOfDay)
    {
        decimal value = decimal.Parse(percent, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(expectedTickOfDay, NeravelTime.FromPercent(value).TickOfDay);
    }

    [Theory]
    [InlineData("-0.0001")]
    [InlineData("100")]
    [InlineData("250")]
    public void FromPercent_OutOfRange_Throws(string percent)
    {
        decimal value = decimal.Parse(percent, System.Globalization.CultureInfo.InvariantCulture);

        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => NeravelTime.FromPercent(value));
        Assert.Equal("percent", ex.ParamName);
    }
}
