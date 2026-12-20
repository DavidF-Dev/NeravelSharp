using System.Numerics;

namespace Neravel;

/// <summary>
/// An amount of time in Neravel ticks. A tick is a millionth of a day (86.4 ms);
/// 100 ticks make a Neravel minute (nmin) and 100 minutes a Neravel hour (nh), which is 1% of a day.
/// </summary>
/// <remarks>Holds whole ticks only, and may be negative. The default value is zero.</remarks>
public readonly partial struct NeravelDuration :
    IEquatable<NeravelDuration>,
    IComparable<NeravelDuration>,
    IComparable,
    IMinMaxValue<NeravelDuration>
{
    /// <summary>The number of ticks in a Neravel minute: 100.</summary>
    public const long TicksPerMinute = 100;

    /// <summary>The number of ticks in a Neravel hour: 10,000.</summary>
    public const long TicksPerHour = 10_000;

    /// <summary>The number of ticks in a day: 1,000,000.</summary>
    public const long TicksPerDay = 1_000_000;

    /// <summary>The number of .NET ticks (100 ns) in one Neravel tick: 864,000.</summary>
    public const long BclTicksPerTick = 864_000;

    private readonly long _ticks;

    private NeravelDuration(long ticks) => _ticks = ticks;

    /// <summary>Gets a duration of zero.</summary>
    public static NeravelDuration Zero => default;

    /// <summary>Gets the most negative duration.</summary>
    public static NeravelDuration MinValue => new(long.MinValue);

    /// <summary>Gets the largest duration.</summary>
    public static NeravelDuration MaxValue => new(long.MaxValue);

    /// <summary>Gets the duration in ticks.</summary>
    public long TotalTicks => _ticks;

    /// <summary>Gets the duration in Neravel minutes (nmin).</summary>
    public decimal TotalMinutes => _ticks / (decimal)TicksPerMinute;

    /// <summary>Gets the duration in Neravel hours (nh). This is also the duration as a percentage of a day.</summary>
    public decimal TotalHours => _ticks / (decimal)TicksPerHour;

    /// <summary>Gets the duration in days.</summary>
    public decimal TotalDays => _ticks / (decimal)TicksPerDay;

    /// <summary>Creates a duration from a number of ticks.</summary>
    public static NeravelDuration FromTicks(long ticks) => new(ticks);

    /// <summary>Creates a duration from Neravel minutes.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="minutes"/> is not a whole number of ticks.</exception>
    /// <exception cref="OverflowException">The result is outside the supported range.</exception>
    public static NeravelDuration FromMinutes(decimal minutes) => FromUnits(minutes, TicksPerMinute, nameof(minutes));

    /// <summary>Creates a duration from Neravel hours.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="hours"/> is not a whole number of ticks.</exception>
    /// <exception cref="OverflowException">The result is outside the supported range.</exception>
    public static NeravelDuration FromHours(decimal hours) => FromUnits(hours, TicksPerHour, nameof(hours));

    /// <summary>Creates a duration from days.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="days"/> is not a whole number of ticks.</exception>
    /// <exception cref="OverflowException">The result is outside the supported range.</exception>
    public static NeravelDuration FromDays(decimal days) => FromUnits(days, TicksPerDay, nameof(days));

    /// <summary>Converts a <see cref="TimeSpan"/>, truncating toward zero to whole ticks.</summary>
    public static NeravelDuration FromTimeSpan(TimeSpan timeSpan) => new(timeSpan.Ticks / BclTicksPerTick);

    /// <summary>Converts to a <see cref="TimeSpan"/>. The conversion is exact.</summary>
    /// <exception cref="OverflowException">The duration is too long for a <see cref="TimeSpan"/>.</exception>
    public TimeSpan ToTimeSpan() => new(checked(_ticks * BclTicksPerTick));

    /// <summary>Returns the absolute value of this duration.</summary>
    /// <exception cref="OverflowException">The duration is <see cref="MinValue"/>.</exception>
    public NeravelDuration Abs() => new(Math.Abs(_ticks));

    /// <inheritdoc/>
    public bool Equals(NeravelDuration other) => _ticks == other._ticks;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is NeravelDuration other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _ticks.GetHashCode();

    /// <inheritdoc/>
    public int CompareTo(NeravelDuration other) => _ticks.CompareTo(other._ticks);

    /// <inheritdoc/>
    public int CompareTo(object? obj)
    {
        if (obj is null)
        {
            return 1;
        }

        if (obj is not NeravelDuration other)
        {
            ThrowHelper.ThrowNotComparable(nameof(NeravelDuration), nameof(obj));
            return 0;
        }

        return CompareTo(other);
    }

    /// <summary>Adds two durations.</summary>
    /// <exception cref="OverflowException">The result is outside the supported range.</exception>
    public static NeravelDuration operator +(NeravelDuration left, NeravelDuration right) => new(checked(left._ticks + right._ticks));

    /// <summary>Subtracts one duration from another.</summary>
    /// <exception cref="OverflowException">The result is outside the supported range.</exception>
    public static NeravelDuration operator -(NeravelDuration left, NeravelDuration right) => new(checked(left._ticks - right._ticks));

    /// <summary>Negates a duration.</summary>
    /// <exception cref="OverflowException">The duration is <see cref="MinValue"/>.</exception>
    public static NeravelDuration operator -(NeravelDuration duration) => new(checked(-duration._ticks));

    /// <summary>Multiplies a duration by a whole number.</summary>
    /// <exception cref="OverflowException">The result is outside the supported range.</exception>
    public static NeravelDuration operator *(NeravelDuration duration, long factor) => new(checked(duration._ticks * factor));

    /// <summary>Multiplies a duration by a whole number.</summary>
    /// <exception cref="OverflowException">The result is outside the supported range.</exception>
    public static NeravelDuration operator *(long factor, NeravelDuration duration) => new(checked(duration._ticks * factor));

    /// <summary>Divides a duration by a whole number, truncating toward zero to whole ticks.</summary>
    /// <exception cref="DivideByZeroException"><paramref name="divisor"/> is zero.</exception>
    /// <exception cref="OverflowException">The result is outside the supported range.</exception>
    public static NeravelDuration operator /(NeravelDuration duration, long divisor) => new(checked(duration._ticks / divisor));

    /// <summary>Gets the ratio of two durations.</summary>
    /// <exception cref="DivideByZeroException"><paramref name="divisor"/> is zero.</exception>
    public static decimal operator /(NeravelDuration duration, NeravelDuration divisor) => duration._ticks / (decimal)divisor._ticks;

    /// <summary>Returns whether two durations are equal.</summary>
    public static bool operator ==(NeravelDuration left, NeravelDuration right) => left._ticks == right._ticks;

    /// <summary>Returns whether two durations differ.</summary>
    public static bool operator !=(NeravelDuration left, NeravelDuration right) => left._ticks != right._ticks;

    /// <summary>Returns whether <paramref name="left"/> is shorter than <paramref name="right"/>.</summary>
    public static bool operator <(NeravelDuration left, NeravelDuration right) => left._ticks < right._ticks;

    /// <summary>Returns whether <paramref name="left"/> is shorter than or equal to <paramref name="right"/>.</summary>
    public static bool operator <=(NeravelDuration left, NeravelDuration right) => left._ticks <= right._ticks;

    /// <summary>Returns whether <paramref name="left"/> is longer than <paramref name="right"/>.</summary>
    public static bool operator >(NeravelDuration left, NeravelDuration right) => left._ticks > right._ticks;

    /// <summary>Returns whether <paramref name="left"/> is longer than or equal to <paramref name="right"/>.</summary>
    public static bool operator >=(NeravelDuration left, NeravelDuration right) => left._ticks >= right._ticks;

    private static NeravelDuration FromUnits(decimal value, long ticksPerUnit, string paramName)
    {
        decimal ticks = value * ticksPerUnit;
        if (ticks != decimal.Truncate(ticks))
        {
            ThrowHelper.ThrowOutOfRange(paramName, value, "The value must be a whole number of ticks.");
        }

        return new NeravelDuration(decimal.ToInt64(ticks));
    }
}
