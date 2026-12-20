using System.Numerics;

namespace Neravel;

/// <summary>A Neravel date and time of day, with no time zone: a wall-clock reading.</summary>
/// <remarks>
/// Holds whole ticks only. Arithmetic is on the wall clock, so differences across a clock change
/// are not elapsed time; use instants for that. The default value is 0001-A01 000:000.
/// </remarks>
public readonly partial struct NeravelDateTime :
    IEquatable<NeravelDateTime>,
    IComparable<NeravelDateTime>,
    IComparable,
    IMinMaxValue<NeravelDateTime>
{
    private const long MaxValueTicks = ((NeravelDate.MaxDayNumber + 1L) * NeravelDuration.TicksPerDay) - 1;

    // Ticks since 0001-A01 000:000.
    private readonly long _value;

    private NeravelDateTime(long value) => _value = value;

    /// <summary>Combines a date and a time of day.</summary>
    public NeravelDateTime(NeravelDate date, NeravelTime time) =>
        _value = (date.DayNumber * NeravelDuration.TicksPerDay) + time.TickOfDay;

    /// <summary>Gets the earliest supported value, 0001-A01 000:000.</summary>
    public static NeravelDateTime MinValue => default;

    /// <summary>Gets the latest supported value, 9999-Z15 999:999.</summary>
    public static NeravelDateTime MaxValue => new(MaxValueTicks);

    /// <summary>Gets the date.</summary>
    public NeravelDate Date => NeravelDate.FromDayNumberUnchecked((int)(_value / NeravelDuration.TicksPerDay));

    /// <summary>Gets the time of day.</summary>
    public NeravelTime Time => NeravelTime.FromTickOfDayUnchecked((int)(_value % NeravelDuration.TicksPerDay));

    /// <summary>Gets the year, 1 to 9999.</summary>
    public int Year => Date.Year;

    /// <summary>Gets the month. Threshold days are in month Z.</summary>
    public NeravelMonth Month => Date.Month;

    /// <summary>Gets the day of the month, 1 to 14, or 15 to 16 for threshold days.</summary>
    public int Day => Date.Day;

    /// <summary>Gets the day of the year, 1 to 365, or 366 in a leap year.</summary>
    public int DayOfYear => Date.DayOfYear;

    /// <summary>Gets the civil day of the week.</summary>
    public DayOfWeek DayOfWeek => Date.DayOfWeek;

    /// <summary>Gets whether the date is a threshold day (Z15 or Z16).</summary>
    public bool IsThreshold => Date.IsThreshold;

    /// <summary>Gets the pair of months that contains the date, or <see langword="null"/> for a threshold day.</summary>
    public NeravelMonthPair? MonthPair => Date.MonthPair;

    /// <summary>Gets the Neravel hour, 0 to 99.</summary>
    public int Hour => Time.Hour;

    /// <summary>Gets the Neravel minute, 0 to 99.</summary>
    public int Minute => Time.Minute;

    /// <summary>Gets the tick within the minute, 0 to 99.</summary>
    public int Tick => Time.Tick;

    /// <summary>Gets the tick of the day, 0 to 999,999.</summary>
    public int TickOfDay => (int)(_value % NeravelDuration.TicksPerDay);

    /// <summary>
    /// Converts a <see cref="DateTime"/> using its date and time as shown, whatever its <see cref="DateTime.Kind"/>.
    /// Floors to the tick.
    /// </summary>
    public static NeravelDateTime FromDateTime(DateTime dateTime) => new(dateTime.Ticks / NeravelDuration.BclTicksPerTick);

    /// <summary>Returns the value after adding a duration on the wall clock.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The result is outside the supported range.</exception>
    public NeravelDateTime Add(NeravelDuration duration)
    {
        long ticks = duration.TotalTicks;
        bool overflow = ticks >= 0 ? _value > MaxValueTicks - ticks : _value + ticks < 0;
        if (overflow)
        {
            ThrowHelper.ThrowResultOutOfRange(nameof(duration));
        }

        return new NeravelDateTime(_value + ticks);
    }

    /// <summary>Returns the value a number of days later, or earlier if negative, at the same time of day.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The result is outside the supported range.</exception>
    public NeravelDateTime AddDays(int days) => new(Date.AddDays(days), Time);

    /// <summary>Returns the value a number of months later, or earlier if negative. See <see cref="NeravelDate.AddMonths"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The result is outside the supported range.</exception>
    public NeravelDateTime AddMonths(int months) => new(Date.AddMonths(months), Time);

    /// <summary>Returns the value a number of years later, or earlier if negative. See <see cref="NeravelDate.AddYears"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The result is outside the supported range.</exception>
    public NeravelDateTime AddYears(int years) => new(Date.AddYears(years), Time);

    /// <summary>Converts to a <see cref="DateTime"/> at the start of the tick. The conversion is exact.</summary>
    public DateTime ToDateTime(DateTimeKind kind = DateTimeKind.Unspecified) => new(_value * NeravelDuration.BclTicksPerTick, kind);

    /// <summary>Deconstructs the value into its date and time of day.</summary>
    public void Deconstruct(out NeravelDate date, out NeravelTime time)
    {
        date = Date;
        time = Time;
    }

    /// <inheritdoc/>
    public bool Equals(NeravelDateTime other) => _value == other._value;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is NeravelDateTime other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value.GetHashCode();

    /// <inheritdoc/>
    public int CompareTo(NeravelDateTime other) => _value.CompareTo(other._value);

    /// <inheritdoc/>
    public int CompareTo(object? obj)
    {
        if (obj is null)
        {
            return 1;
        }

        if (obj is not NeravelDateTime other)
        {
            ThrowHelper.ThrowNotComparable(nameof(NeravelDateTime), nameof(obj));
            return 0;
        }

        return CompareTo(other);
    }

    /// <summary>Adds a duration on the wall clock.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The result is outside the supported range.</exception>
    public static NeravelDateTime operator +(NeravelDateTime value, NeravelDuration duration) => value.Add(duration);

    /// <summary>Subtracts a duration on the wall clock.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The result is outside the supported range.</exception>
    public static NeravelDateTime operator -(NeravelDateTime value, NeravelDuration duration)
    {
        long ticks = duration.TotalTicks;
        bool overflow = ticks >= 0 ? value._value < ticks : value._value > MaxValueTicks + ticks;
        if (overflow)
        {
            ThrowHelper.ThrowResultOutOfRange(nameof(duration));
        }

        return new NeravelDateTime(value._value - ticks);
    }

    /// <summary>Gets the wall-clock difference between two values. This is not elapsed time across a clock change.</summary>
    public static NeravelDuration operator -(NeravelDateTime left, NeravelDateTime right) => NeravelDuration.FromTicks(left._value - right._value);

    /// <summary>Returns whether two values are equal.</summary>
    public static bool operator ==(NeravelDateTime left, NeravelDateTime right) => left._value == right._value;

    /// <summary>Returns whether two values differ.</summary>
    public static bool operator !=(NeravelDateTime left, NeravelDateTime right) => left._value != right._value;

    /// <summary>Returns whether <paramref name="left"/> is earlier than <paramref name="right"/>.</summary>
    public static bool operator <(NeravelDateTime left, NeravelDateTime right) => left._value < right._value;

    /// <summary>Returns whether <paramref name="left"/> is earlier than or equal to <paramref name="right"/>.</summary>
    public static bool operator <=(NeravelDateTime left, NeravelDateTime right) => left._value <= right._value;

    /// <summary>Returns whether <paramref name="left"/> is later than <paramref name="right"/>.</summary>
    public static bool operator >(NeravelDateTime left, NeravelDateTime right) => left._value > right._value;

    /// <summary>Returns whether <paramref name="left"/> is later than or equal to <paramref name="right"/>.</summary>
    public static bool operator >=(NeravelDateTime left, NeravelDateTime right) => left._value >= right._value;
}
