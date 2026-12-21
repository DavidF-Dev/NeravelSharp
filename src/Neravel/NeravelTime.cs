using System.Numerics;

namespace Neravel;

/// <summary>
/// A time of day on the Neravel clock: 100 Neravel hours of 100 Neravel minutes of 100 ticks.
/// A tick is a millionth of a day, 86.4 ms.
/// </summary>
/// <remarks>
/// Holds whole ticks only. Converting from .NET floors to the tick, so it can lose up to 86.4 ms;
/// converting back gives the start of the tick exactly. The default value is midnight.
/// </remarks>
public readonly partial struct NeravelTime :
    IEquatable<NeravelTime>,
    IComparable<NeravelTime>,
    IComparable,
    IMinMaxValue<NeravelTime>
{
    private readonly int _tickOfDay;

    private NeravelTime(int tickOfDay) => _tickOfDay = tickOfDay;

    /// <summary>Creates a time from Neravel hours, minutes and ticks.</summary>
    /// <param name="hour">Neravel hours, 0 to 99.</param>
    /// <param name="minute">Neravel minutes, 0 to 99.</param>
    /// <param name="tick">Ticks within the minute, 0 to 99.</param>
    /// <exception cref="ArgumentOutOfRangeException">A component is outside 0 to 99.</exception>
    public NeravelTime(int hour, int minute, int tick)
    {
        ThrowIfComponentInvalid(hour, nameof(hour));
        ThrowIfComponentInvalid(minute, nameof(minute));
        ThrowIfComponentInvalid(tick, nameof(tick));
        _tickOfDay = (hour * (int)NeravelDuration.TicksPerHour) + (minute * (int)NeravelDuration.TicksPerMinute) + tick;
    }

    /// <summary>Gets midnight, 000:000.</summary>
    public static NeravelTime Midnight => default;

    /// <summary>Gets the earliest time of day, 000:000.</summary>
    public static NeravelTime MinValue => default;

    /// <summary>Gets the latest time of day, 999:999.</summary>
    public static NeravelTime MaxValue => new((int)NeravelDuration.TicksPerDay - 1);

    /// <summary>Gets the Neravel hour, 0 to 99. This is also the whole percentage of the day that has passed.</summary>
    public int Hour => _tickOfDay / (int)NeravelDuration.TicksPerHour;

    /// <summary>Gets the Neravel minute within the hour, 0 to 99.</summary>
    public int Minute => _tickOfDay / (int)NeravelDuration.TicksPerMinute % 100;

    /// <summary>Gets the tick within the minute, 0 to 99.</summary>
    public int Tick => _tickOfDay % (int)NeravelDuration.TicksPerMinute;

    /// <summary>Gets the tick of the day, 0 to 999,999.</summary>
    public int TickOfDay => _tickOfDay;

    /// <summary>Gets the share of the day that has passed, as an exact percentage (for example 62.5042).</summary>
    public decimal Percent => _tickOfDay / 10_000m;

    /// <summary>Creates a time from the tick of the day.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tickOfDay"/> is outside 0 to 999,999.</exception>
    public static NeravelTime FromTickOfDay(int tickOfDay)
    {
        if ((uint)tickOfDay >= NeravelDuration.TicksPerDay)
        {
            ThrowHelper.ThrowOutOfRange(nameof(tickOfDay), tickOfDay, "The tick of the day must be from 0 to 999,999.");
        }

        return new NeravelTime(tickOfDay);
    }

    /// <summary>Creates a time from the share of the day that has passed, flooring to the tick.</summary>
    /// <param name="percent">A percentage of the day, at least 0 and less than 100. 62.5 is 625:000.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="percent"/> is negative or 100 or more.</exception>
    public static NeravelTime FromPercent(decimal percent)
    {
        if (percent is < 0m or >= 100m)
        {
            ThrowHelper.ThrowOutOfRange(nameof(percent), percent, "The percentage must be at least 0 and less than 100.");
        }

        return new NeravelTime((int)decimal.Floor(percent * 10_000m));
    }

    /// <summary>Converts a civil time of day, flooring to the tick.</summary>
    public static NeravelTime FromTimeOnly(TimeOnly time) => new((int)(time.Ticks / NeravelDuration.BclTicksPerTick));

    /// <summary>Converts a time since midnight, flooring to the tick.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeOfDay"/> is negative or one day or more.</exception>
    public static NeravelTime FromTimeSpan(TimeSpan timeOfDay)
    {
        if ((ulong)timeOfDay.Ticks >= TimeSpan.TicksPerDay)
        {
            ThrowHelper.ThrowOutOfRange(nameof(timeOfDay), timeOfDay, "The time of day must be at least zero and less than one day.");
        }

        return new NeravelTime((int)(timeOfDay.Ticks / NeravelDuration.BclTicksPerTick));
    }

    /// <summary>Returns the time after adding a duration, wrapping around midnight.</summary>
    public NeravelTime Add(NeravelDuration duration) =>
        new((int)(((duration.TotalTicks % NeravelDuration.TicksPerDay) + _tickOfDay + NeravelDuration.TicksPerDay) % NeravelDuration.TicksPerDay));

    /// <summary>Returns the time after adding a duration, wrapping around midnight.</summary>
    /// <param name="duration">The duration to add. May be negative.</param>
    /// <param name="wrappedDays">The number of whole days wrapped: positive forwards, negative backwards.</param>
    /// <exception cref="OverflowException"><paramref name="wrappedDays"/> does not fit in an <see cref="int"/>.</exception>
    public NeravelTime Add(NeravelDuration duration, out int wrappedDays)
    {
        long days = Math.DivRem(duration.TotalTicks, NeravelDuration.TicksPerDay, out long remainder);
        long tick = _tickOfDay + remainder;
        if (tick < 0)
        {
            tick += NeravelDuration.TicksPerDay;
            days--;
        }
        else if (tick >= NeravelDuration.TicksPerDay)
        {
            tick -= NeravelDuration.TicksPerDay;
            days++;
        }

        wrappedDays = checked((int)days);
        return new NeravelTime((int)tick);
    }

    /// <summary>Converts to a civil time of day at the start of the tick. The conversion is exact.</summary>
    public TimeOnly ToTimeOnly() => new(_tickOfDay * NeravelDuration.BclTicksPerTick);

    /// <summary>Converts to the time since midnight at the start of the tick. The conversion is exact.</summary>
    public TimeSpan ToTimeSpan() => new(_tickOfDay * NeravelDuration.BclTicksPerTick);

    /// <summary>Deconstructs the time into Neravel hours, minutes and ticks.</summary>
    public void Deconstruct(out int hour, out int minute, out int tick)
    {
        hour = Hour;
        minute = Minute;
        tick = Tick;
    }

    /// <inheritdoc/>
    public bool Equals(NeravelTime other) => _tickOfDay == other._tickOfDay;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is NeravelTime other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _tickOfDay;

    /// <inheritdoc/>
    public int CompareTo(NeravelTime other) => _tickOfDay.CompareTo(other._tickOfDay);

    /// <inheritdoc/>
    public int CompareTo(object? obj)
    {
        if (obj is null)
        {
            return 1;
        }

        if (obj is not NeravelTime other)
        {
            ThrowHelper.ThrowNotComparable(nameof(NeravelTime), nameof(obj));
            return 0;
        }

        return CompareTo(other);
    }

    /// <summary>Returns whether two times are equal.</summary>
    public static bool operator ==(NeravelTime left, NeravelTime right) => left._tickOfDay == right._tickOfDay;

    /// <summary>Returns whether two times differ.</summary>
    public static bool operator !=(NeravelTime left, NeravelTime right) => left._tickOfDay != right._tickOfDay;

    /// <summary>Returns whether <paramref name="left"/> is earlier than <paramref name="right"/>.</summary>
    public static bool operator <(NeravelTime left, NeravelTime right) => left._tickOfDay < right._tickOfDay;

    /// <summary>Returns whether <paramref name="left"/> is earlier than or equal to <paramref name="right"/>.</summary>
    public static bool operator <=(NeravelTime left, NeravelTime right) => left._tickOfDay <= right._tickOfDay;

    /// <summary>Returns whether <paramref name="left"/> is later than <paramref name="right"/>.</summary>
    public static bool operator >(NeravelTime left, NeravelTime right) => left._tickOfDay > right._tickOfDay;

    /// <summary>Returns whether <paramref name="left"/> is later than or equal to <paramref name="right"/>.</summary>
    public static bool operator >=(NeravelTime left, NeravelTime right) => left._tickOfDay >= right._tickOfDay;

    internal static NeravelTime FromTickOfDayUnchecked(int tickOfDay) => new(tickOfDay);

    private static void ThrowIfComponentInvalid(int value, string paramName)
    {
        if ((uint)value > 99)
        {
            ThrowHelper.ThrowOutOfRange(paramName, value, "The value must be from 0 to 99.");
        }
    }
}
