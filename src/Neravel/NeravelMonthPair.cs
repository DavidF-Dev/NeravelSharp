using System.Numerics;

namespace Neravel;

/// <summary>
/// Two adjacent Neravel months, A+B to Y+Z: a 28-day reporting period. A year has 13 pairs.
/// Threshold days (Z15 and Z16) belong to no pair.
/// </summary>
/// <remarks>Supports years 1 to 9999. The default value is 0001-A+B.</remarks>
public readonly partial struct NeravelMonthPair :
    IEquatable<NeravelMonthPair>,
    IComparable<NeravelMonthPair>,
    IComparable,
    IMinMaxValue<NeravelMonthPair>
{
    /// <summary>The number of days in a pair: 28.</summary>
    public const int DaysPerPair = NeravelDate.DaysPerMonth * 2;

    /// <summary>The number of pairs in a year: 13.</summary>
    public const int PairsPerYear = NeravelDate.MonthsPerYear / 2;

    private const int MaxIndex = (9999 * PairsPerYear) - 1;

    // Pairs since 0001-A+B.
    private readonly int _index;

    private NeravelMonthPair(int index) => _index = index;

    /// <summary>Creates a pair from a year and a pair number.</summary>
    /// <param name="year">The year, 1 to 9999.</param>
    /// <param name="number">The pair number, 1 (A+B) to 13 (Y+Z).</param>
    /// <exception cref="ArgumentOutOfRangeException">A component is out of range.</exception>
    public NeravelMonthPair(int year, int number)
    {
        ThrowHelper.ThrowIfYearInvalid(year);
        if (number is < 1 or > PairsPerYear)
        {
            ThrowHelper.ThrowOutOfRange(nameof(number), number, "The pair number must be from 1 to 13.");
        }

        _index = ((year - 1) * PairsPerYear) + number - 1;
    }

    /// <summary>Gets the earliest supported pair, 0001-A+B.</summary>
    public static NeravelMonthPair MinValue => default;

    /// <summary>Gets the latest supported pair, 9999-Y+Z.</summary>
    public static NeravelMonthPair MaxValue => new(MaxIndex);

    /// <summary>Gets the year, 1 to 9999.</summary>
    public int Year => (_index / PairsPerYear) + 1;

    /// <summary>Gets the pair number within the year, 1 (A+B) to 13 (Y+Z).</summary>
    public int Number => (_index % PairsPerYear) + 1;

    /// <summary>Gets the first month of the pair: A, C, E … Y.</summary>
    public NeravelMonth FirstMonth => (NeravelMonth)(_index % PairsPerYear * 2);

    /// <summary>Gets the second month of the pair: B, D, F … Z.</summary>
    public NeravelMonth SecondMonth => (NeravelMonth)((_index % PairsPerYear * 2) + 1);

    /// <summary>Gets the first day of the pair, day 1 of <see cref="FirstMonth"/>.</summary>
    public NeravelDate FirstDay => NeravelDate.FromDayNumberUnchecked(FirstDayNumber);

    /// <summary>Gets the last day of the pair, day 14 of <see cref="SecondMonth"/>. Threshold days are not included.</summary>
    public NeravelDate LastDay => NeravelDate.FromDayNumberUnchecked(FirstDayNumber + DaysPerPair - 1);

    private int FirstDayNumber => NeravelDate.YearStart(Year) + (_index % PairsPerYear * DaysPerPair);

    /// <summary>Gets the pair that contains a month.</summary>
    /// <param name="year">The year, 1 to 9999.</param>
    /// <param name="month">The month, A to Z.</param>
    /// <exception cref="ArgumentOutOfRangeException">A component is out of range.</exception>
    public static NeravelMonthPair FromMonth(int year, NeravelMonth month)
    {
        ThrowHelper.ThrowIfYearInvalid(year);
        ThrowHelper.ThrowIfInvalid(month);
        return new NeravelMonthPair(((year - 1) * PairsPerYear) + ((int)month / 2));
    }

    /// <summary>Gets whether a date falls in this pair. Threshold days never do.</summary>
    public bool Contains(NeravelDate date)
    {
        int offset = date.DayNumber - FirstDayNumber;
        return (uint)offset < DaysPerPair;
    }

    /// <summary>Returns the pair a number of pairs later, or earlier if negative. Pairs run on across years.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The result is outside the supported range.</exception>
    public NeravelMonthPair AddPairs(int pairs)
    {
        long result = (long)_index + pairs;
        if ((ulong)result > MaxIndex)
        {
            ThrowHelper.ThrowResultOutOfRange(nameof(pairs));
        }

        return new NeravelMonthPair((int)result);
    }

    /// <summary>Deconstructs the pair into its year and pair number.</summary>
    public void Deconstruct(out int year, out int number)
    {
        year = Year;
        number = Number;
    }

    /// <inheritdoc/>
    public bool Equals(NeravelMonthPair other) => _index == other._index;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is NeravelMonthPair other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _index;

    /// <inheritdoc/>
    public int CompareTo(NeravelMonthPair other) => _index.CompareTo(other._index);

    /// <inheritdoc/>
    public int CompareTo(object? obj)
    {
        if (obj is null)
        {
            return 1;
        }

        if (obj is not NeravelMonthPair other)
        {
            ThrowHelper.ThrowNotComparable(nameof(NeravelMonthPair), nameof(obj));
            return 0;
        }

        return CompareTo(other);
    }

    /// <summary>Returns whether two pairs are equal.</summary>
    public static bool operator ==(NeravelMonthPair left, NeravelMonthPair right) => left._index == right._index;

    /// <summary>Returns whether two pairs differ.</summary>
    public static bool operator !=(NeravelMonthPair left, NeravelMonthPair right) => left._index != right._index;

    /// <summary>Returns whether <paramref name="left"/> is earlier than <paramref name="right"/>.</summary>
    public static bool operator <(NeravelMonthPair left, NeravelMonthPair right) => left._index < right._index;

    /// <summary>Returns whether <paramref name="left"/> is earlier than or equal to <paramref name="right"/>.</summary>
    public static bool operator <=(NeravelMonthPair left, NeravelMonthPair right) => left._index <= right._index;

    /// <summary>Returns whether <paramref name="left"/> is later than <paramref name="right"/>.</summary>
    public static bool operator >(NeravelMonthPair left, NeravelMonthPair right) => left._index > right._index;

    /// <summary>Returns whether <paramref name="left"/> is later than or equal to <paramref name="right"/>.</summary>
    public static bool operator >=(NeravelMonthPair left, NeravelMonthPair right) => left._index >= right._index;

    internal static NeravelMonthPair FromIndexUnchecked(int index) => new(index);

    internal static NeravelMonthPair FromYearAndDayIndexUnchecked(int year, int dayIndex) =>
        new(((year - 1) * PairsPerYear) + (dayIndex / DaysPerPair));
}
