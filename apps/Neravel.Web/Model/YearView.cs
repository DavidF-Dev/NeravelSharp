using System.Globalization;

namespace Neravel.Web.Model;

/// <summary>A month in the year overview.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="IsCurrent">Whether today falls in this month.</param>
public sealed record MonthTile(int Year, NeravelMonth Month, bool IsCurrent)
{
    /// <summary>"A · Aren".</summary>
    public string Label => MonthText.Label(Month);

    /// <summary>"1 – 14 Jan".</summary>
    public string CivilRange => CivilText.ShortRange(
        new NeravelDate(Year, Month, 1).ToDateOnly(),
        new NeravelDate(Year, Month, 14).ToDateOnly());
}

/// <summary>A pair of months in the year overview.</summary>
/// <param name="Number">1 to 13.</param>
/// <param name="First">The first month: A, C … Y.</param>
/// <param name="Second">The second month: B, D … Z.</param>
public sealed record PairRow(int Number, MonthTile First, MonthTile Second)
{
    /// <summary>"Pair 1".</summary>
    public string Label => string.Create(CultureInfo.InvariantCulture, $"Pair {Number}");
}

/// <summary>The whole year: 13 pairs of months and the threshold days.</summary>
public sealed class YearView
{
    private YearView(int year, NeravelDate today)
    {
        Year = year;
        ThresholdDayCount = NeravelDate.ThresholdDays(year);
        IsLeapYear = ThresholdDayCount == 2;

        Pairs = Enumerable.Range(1, NeravelMonthPair.PairsPerYear)
            .Select(number =>
            {
                var pair = new NeravelMonthPair(year, number);
                return new PairRow(number, Tile(year, pair.FirstMonth, today), Tile(year, pair.SecondMonth, today));
            })
            .ToArray();

        ThresholdDays = Enumerable.Range(15, ThresholdDayCount)
            .Select(day => new NeravelDate(year, NeravelMonth.Z, day))
            .Select(date => new CalendarCell(date, date == today))
            .ToArray();
    }

    /// <summary>The year shown.</summary>
    public int Year { get; }

    /// <summary>Whether the year has a 29 February, and so two threshold days.</summary>
    public bool IsLeapYear { get; }

    /// <summary>1 or 2.</summary>
    public int ThresholdDayCount { get; }

    /// <summary>"26 months of 14 days, plus 1 threshold day".</summary>
    public string Intro => ThresholdDayCount == 1
        ? "26 months of 14 days, plus 1 threshold day"
        : "26 months of 14 days, plus 2 threshold days";

    /// <summary>"Threshold day" or "Threshold days".</summary>
    public string ThresholdTitle => ThresholdDayCount == 1 ? "Threshold day" : "Threshold days";

    /// <summary>The 13 pairs, A+B to Y+Z.</summary>
    public IReadOnlyList<PairRow> Pairs { get; }

    /// <summary>Z15 and, in a leap year, Z16.</summary>
    public IReadOnlyList<CalendarCell> ThresholdDays { get; }

    /// <summary>Lays out <paramref name="year"/>, marking the month that holds <paramref name="today"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The year is outside 1 to 9999.</exception>
    public static YearView Create(int year, NeravelDate today) => new(year, today);

    private static MonthTile Tile(int year, NeravelMonth month, NeravelDate today) =>
        new(year, month, today.Year == year && today.Month == month && !today.IsThreshold);
}
