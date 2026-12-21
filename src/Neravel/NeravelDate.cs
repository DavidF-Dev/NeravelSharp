using System.Numerics;

namespace Neravel;

/// <summary>
/// A date in the Neravel calendar: the Gregorian year divided into 26 months of 14 days,
/// A to Z, followed by one or two threshold days (Z15, and Z16 in a leap year).
/// </summary>
/// <remarks>Supports years 1 to 9999. The default value is 0001-A01.</remarks>
public readonly partial struct NeravelDate :
    IEquatable<NeravelDate>,
    IComparable<NeravelDate>,
    IComparable,
    IMinMaxValue<NeravelDate>
{
    internal const int DaysPerMonth = 14;
    internal const int MonthsPerYear = 26;
    internal const int RegularDaysPerYear = DaysPerMonth * MonthsPerYear;
    internal const int MaxDayNumber = 3_652_058;

    private const int DaysPer400Years = 146_097;
    private const int DaysPer4Years = 1_461;

    private readonly int _dayNumber;

    private NeravelDate(int dayNumber) => _dayNumber = dayNumber;

    /// <summary>Creates a date from a year, month and day.</summary>
    /// <param name="year">The year, 1 to 9999.</param>
    /// <param name="month">The month, A to Z.</param>
    /// <param name="day">The day, 1 to 14; or 15 (and 16 in a leap year) for month Z.</param>
    /// <exception cref="ArgumentOutOfRangeException">A component is out of range.</exception>
    public NeravelDate(int year, NeravelMonth month, int day)
    {
        ThrowHelper.ThrowIfYearInvalid(year);
        ThrowHelper.ThrowIfInvalid(month);
        if (day < 1 || day > MaxDay(year, month))
        {
            ThrowHelper.ThrowOutOfRange(nameof(day), day, "The day is not valid for this year and month.");
        }

        _dayNumber = YearStart(year) + ((int)month * DaysPerMonth) + day - 1;
    }

    /// <summary>Gets the earliest supported date, 0001-A01.</summary>
    public static NeravelDate MinValue => default;

    /// <summary>Gets the latest supported date, 9999-Z15.</summary>
    public static NeravelDate MaxValue => new(MaxDayNumber);

    /// <summary>Gets the year, 1 to 9999.</summary>
    public int Year
    {
        get
        {
            GetYearAndDayIndex(_dayNumber, out int year, out _);
            return year;
        }
    }

    /// <summary>Gets the month. Threshold days are in month Z.</summary>
    public NeravelMonth Month
    {
        get
        {
            GetYearAndDayIndex(_dayNumber, out _, out int index);
            return (NeravelMonth)Math.Min(MonthsPerYear - 1, index / DaysPerMonth);
        }
    }

    /// <summary>Gets the day of the month, 1 to 14, or 15 to 16 for threshold days.</summary>
    public int Day
    {
        get
        {
            GetYearAndDayIndex(_dayNumber, out _, out int index);
            return index - (Math.Min(MonthsPerYear - 1, index / DaysPerMonth) * DaysPerMonth) + 1;
        }
    }

    /// <summary>Gets the day of the year, 1 to 365, or 366 in a leap year.</summary>
    public int DayOfYear
    {
        get
        {
            GetYearAndDayIndex(_dayNumber, out _, out int index);
            return index + 1;
        }
    }

    /// <summary>Gets the civil day of the week.</summary>
    public DayOfWeek DayOfWeek => (DayOfWeek)((_dayNumber + 1) % 7);

    /// <summary>Gets the number of days since 0001-A01, numbered as <see cref="DateOnly.DayNumber"/>.</summary>
    public int DayNumber => _dayNumber;

    /// <summary>Gets the pair of months that contains this date, or <see langword="null"/> for a threshold day.</summary>
    public NeravelMonthPair? MonthPair
    {
        get
        {
            GetYearAndDayIndex(_dayNumber, out int year, out int index);
            return index < RegularDaysPerYear ? NeravelMonthPair.FromYearAndDayIndexUnchecked(year, index) : null;
        }
    }

    /// <summary>Gets whether this is a threshold day (Z15 or Z16), outside the 26 regular months.</summary>
    public bool IsThreshold
    {
        get
        {
            GetYearAndDayIndex(_dayNumber, out _, out int index);
            return index >= RegularDaysPerYear;
        }
    }

    /// <summary>Creates a date from a year and a day of the year.</summary>
    /// <param name="year">The year, 1 to 9999.</param>
    /// <param name="dayOfYear">The day of the year, 1 to 365, or 366 in a leap year.</param>
    /// <exception cref="ArgumentOutOfRangeException">A component is out of range.</exception>
    public static NeravelDate FromDayOfYear(int year, int dayOfYear)
    {
        ThrowHelper.ThrowIfYearInvalid(year);
        if (dayOfYear < 1 || dayOfYear > (DateTime.IsLeapYear(year) ? 366 : 365))
        {
            ThrowHelper.ThrowOutOfRange(nameof(dayOfYear), dayOfYear, "The day of the year is not valid for this year.");
        }

        return new NeravelDate(YearStart(year) + dayOfYear - 1);
    }

    /// <summary>Creates a date from a day number, as used by <see cref="DateOnly.DayNumber"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="dayNumber"/> is outside 0 to 3,652,058.</exception>
    public static NeravelDate FromDayNumber(int dayNumber)
    {
        if ((uint)dayNumber > MaxDayNumber)
        {
            ThrowHelper.ThrowOutOfRange(nameof(dayNumber), dayNumber, "The day number must be from 0 to 3,652,058.");
        }

        return new NeravelDate(dayNumber);
    }

    /// <summary>Converts a civil date. The conversion is exact.</summary>
    public static NeravelDate FromDateOnly(DateOnly date) => new(date.DayNumber);

    /// <summary>Converts the date part of a <see cref="DateTime"/>, as shown, whatever its <see cref="DateTime.Kind"/>.</summary>
    public static NeravelDate FromDateTime(DateTime dateTime) => new((int)(dateTime.Ticks / TimeSpan.TicksPerDay));

    /// <summary>Gets the number of days in a regular month. Always 14; threshold days are counted by <see cref="ThresholdDays"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The year or month is out of range.</exception>
    public static int DaysInMonth(int year, NeravelMonth month)
    {
        ThrowHelper.ThrowIfYearInvalid(year);
        ThrowHelper.ThrowIfInvalid(month);
        return DaysPerMonth;
    }

    /// <summary>Gets the number of threshold days at the end of a year: 1, or 2 in a leap year.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="year"/> is outside 1 to 9999.</exception>
    public static int ThresholdDays(int year)
    {
        ThrowHelper.ThrowIfYearInvalid(year);
        return DateTime.IsLeapYear(year) ? 2 : 1;
    }

    /// <summary>
    /// Gets the two days of a month that fall on a weekday, seven days apart. Every month has exactly two;
    /// threshold days are not counted.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The year, month or weekday is out of range.</exception>
    public static (NeravelDate First, NeravelDate Second) WeekdaysInMonth(int year, NeravelMonth month, DayOfWeek dayOfWeek)
    {
        ThrowHelper.ThrowIfYearInvalid(year);
        ThrowHelper.ThrowIfInvalid(month);
        if ((uint)dayOfWeek > (uint)DayOfWeek.Saturday)
        {
            ThrowHelper.ThrowOutOfRange(nameof(dayOfWeek), dayOfWeek, "The day of the week must be from Sunday to Saturday.");
        }

        int firstOfMonth = YearStart(year) + ((int)month * DaysPerMonth);
        int offset = ((int)dayOfWeek - ((firstOfMonth + 1) % 7) + 7) % 7;
        return (new NeravelDate(firstOfMonth + offset), new NeravelDate(firstOfMonth + offset + 7));
    }

    /// <summary>Gets the signed number of days from <paramref name="start"/> to <paramref name="end"/>.</summary>
    public static int DaysBetween(NeravelDate start, NeravelDate end) => end._dayNumber - start._dayNumber;

    /// <summary>Returns the date a number of days later, or earlier if negative.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The result is outside the supported range.</exception>
    public NeravelDate AddDays(int days)
    {
        long result = (long)_dayNumber + days;
        if ((ulong)result > MaxDayNumber)
        {
            ThrowHelper.ThrowResultOutOfRange(nameof(days));
        }

        return new NeravelDate((int)result);
    }

    /// <summary>
    /// Returns the date a number of months later, or earlier if negative, keeping the day of the month.
    /// The day is capped at 14, so a threshold day moves to day 14 of the target month.
    /// </summary>
    /// <remarks>Adding zero months returns this date unchanged.</remarks>
    /// <exception cref="ArgumentOutOfRangeException">The result is outside the supported range.</exception>
    public NeravelDate AddMonths(int months)
    {
        if (months == 0)
        {
            return this;
        }

        GetYearAndDayIndex(_dayNumber, out int year, out int index);
        int monthIndex = Math.Min(MonthsPerYear - 1, index / DaysPerMonth);
        int day = Math.Min(DaysPerMonth, index - (monthIndex * DaysPerMonth) + 1);

        long address = ((long)year * MonthsPerYear) + monthIndex + months;
        long newYear = address / MonthsPerYear;
        if (address < 0 || newYear is < 1 or > 9999)
        {
            ThrowHelper.ThrowResultOutOfRange(nameof(months));
        }

        int newMonth = (int)(address % MonthsPerYear);
        return new NeravelDate(YearStart((int)newYear) + (newMonth * DaysPerMonth) + day - 1);
    }

    /// <summary>
    /// Returns the date a number of years later, or earlier if negative, keeping the month and day.
    /// Z16 becomes Z15 when the target year is not a leap year.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The result is outside the supported range.</exception>
    public NeravelDate AddYears(int years)
    {
        GetYearAndDayIndex(_dayNumber, out int year, out int index);
        long newYear = (long)year + years;
        if (newYear is < 1 or > 9999)
        {
            ThrowHelper.ThrowResultOutOfRange(nameof(years));
        }

        if (index == 365 && !DateTime.IsLeapYear((int)newYear))
        {
            index = 364;
        }

        return new NeravelDate(YearStart((int)newYear) + index);
    }

    /// <summary>Returns day 1 of this date's month. For a threshold day, returns Z01.</summary>
    public NeravelDate ToFirstOfMonth()
    {
        GetYearAndDayIndex(_dayNumber, out _, out int index);
        int monthIndex = Math.Min(MonthsPerYear - 1, index / DaysPerMonth);
        return new NeravelDate(_dayNumber - index + (monthIndex * DaysPerMonth));
    }

    /// <summary>Converts to a civil date. The conversion is exact.</summary>
    public DateOnly ToDateOnly() => DateOnly.FromDayNumber(_dayNumber);

    /// <summary>Combines this date with a time of day as a <see cref="DateTime"/>. The conversion is exact.</summary>
    public DateTime ToDateTime(NeravelTime time, DateTimeKind kind = DateTimeKind.Unspecified) =>
        new((_dayNumber * TimeSpan.TicksPerDay) + time.ToTimeSpan().Ticks, kind);

    /// <summary>Deconstructs the date into its year, month and day.</summary>
    public void Deconstruct(out int year, out NeravelMonth month, out int day)
    {
        GetYearAndDayIndex(_dayNumber, out year, out int index);
        int monthIndex = Math.Min(MonthsPerYear - 1, index / DaysPerMonth);
        month = (NeravelMonth)monthIndex;
        day = index - (monthIndex * DaysPerMonth) + 1;
    }

    /// <inheritdoc/>
    public bool Equals(NeravelDate other) => _dayNumber == other._dayNumber;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is NeravelDate other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _dayNumber;

    /// <inheritdoc/>
    public int CompareTo(NeravelDate other) => _dayNumber.CompareTo(other._dayNumber);

    /// <inheritdoc/>
    public int CompareTo(object? obj)
    {
        if (obj is null)
        {
            return 1;
        }

        if (obj is not NeravelDate other)
        {
            ThrowHelper.ThrowNotComparable(nameof(NeravelDate), nameof(obj));
            return 0;
        }

        return CompareTo(other);
    }

    /// <summary>Returns whether two dates are equal.</summary>
    public static bool operator ==(NeravelDate left, NeravelDate right) => left._dayNumber == right._dayNumber;

    /// <summary>Returns whether two dates differ.</summary>
    public static bool operator !=(NeravelDate left, NeravelDate right) => left._dayNumber != right._dayNumber;

    /// <summary>Returns whether <paramref name="left"/> is earlier than <paramref name="right"/>.</summary>
    public static bool operator <(NeravelDate left, NeravelDate right) => left._dayNumber < right._dayNumber;

    /// <summary>Returns whether <paramref name="left"/> is earlier than or equal to <paramref name="right"/>.</summary>
    public static bool operator <=(NeravelDate left, NeravelDate right) => left._dayNumber <= right._dayNumber;

    /// <summary>Returns whether <paramref name="left"/> is later than <paramref name="right"/>.</summary>
    public static bool operator >(NeravelDate left, NeravelDate right) => left._dayNumber > right._dayNumber;

    /// <summary>Returns whether <paramref name="left"/> is later than or equal to <paramref name="right"/>.</summary>
    public static bool operator >=(NeravelDate left, NeravelDate right) => left._dayNumber >= right._dayNumber;

    internal static NeravelDate FromDayNumberUnchecked(int dayNumber) => new(dayNumber);

    internal static int MaxDay(int year, NeravelMonth month) =>
        month != NeravelMonth.Z ? DaysPerMonth : DateTime.IsLeapYear(year) ? 16 : 15;

    internal static int YearStart(int year)
    {
        int y = year - 1;
        return (y * 365) + (y / 4) - (y / 100) + (y / 400);
    }

    // Splits a day number into year and zero-based day of the year, as DateTime does.
    // Counting in quarter days makes the century and four-year cycles exact divisions,
    // so no correction is needed for the last day of a cycle.
    internal static void GetYearAndDayIndex(int dayNumber, out int year, out int dayIndex)
    {
        (uint centuries, uint quarterDays) = Math.DivRem(((uint)dayNumber * 4) | 3, DaysPer400Years);
        quarterDays |= 3;
        year = (int)((centuries * 100) + (quarterDays / DaysPer4Years)) + 1;
        dayIndex = (int)(quarterDays % DaysPer4Years / 4);
    }
}
