using System.Globalization;

namespace Neravel.Web.Model;

/// <summary>A Neravel date in every form the app shows: words, short forms, weekday, pair and civil date.</summary>
public sealed record DateDescription
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private DateDescription(NeravelDate date)
    {
        Date = date;
        Civil = date.ToDateOnly();
    }

    /// <summary>The date described.</summary>
    public NeravelDate Date { get; }

    /// <summary>The same day on the everyday calendar.</summary>
    public DateOnly Civil { get; }

    /// <summary>"Bernal 01, 2027".</summary>
    public string InWords => Date.ToString("MMMM dd, yyyy", Invariant);

    /// <summary>"2027-B01": the form that sorts in order.</summary>
    public string Sortable => Date.ToString("G", Invariant);

    /// <summary>"01B27": the short display form.</summary>
    public string Display => Date.ToString("d", Invariant);

    /// <summary>"B · Bernal".</summary>
    public string MonthLabel => Date.ToString("L", Invariant);

    /// <summary>"Bernal".</summary>
    public string MonthName => Date.Month.GetSpokenName();

    /// <summary>"B".</summary>
    public string MonthLetter => Date.Month.GetLetter().ToString();

    /// <summary>"01".</summary>
    public string DayText => Date.Day.ToString("00", Invariant);

    /// <summary>"Friday".</summary>
    public string Weekday => CivilText.Weekday(Date.DayOfWeek);

    /// <summary>"15 Jan 2027".</summary>
    public string CivilDate => CivilText.Date(Civil);

    /// <summary>Whether this is one of the year's leftover days, Z15 or Z16.</summary>
    public bool IsThreshold => Date.IsThreshold;

    /// <summary>Position among the month's 14 days, or among the year's threshold days.</summary>
    public int Position => IsThreshold ? Date.Day - 14 : Date.Day;

    /// <summary>14 for a month day; 1 or 2 for a threshold day.</summary>
    public int Count => IsThreshold ? NeravelDate.ThresholdDays(Date.Year) : 14;

    /// <summary>"Day 1 of 14", or "Threshold day 1 of 1".</summary>
    public string PositionLabel => IsThreshold
        ? string.Create(Invariant, $"Threshold day {Position} of {Count}")
        : string.Create(Invariant, $"Day {Position} of {Count}");

    /// <summary>"Day 15 of 365".</summary>
    public string DayOfYearLabel => string.Create(
        Invariant, $"Day {Date.DayOfYear} of {(DateTime.IsLeapYear(Date.Year) ? 366 : 365)}");

    /// <summary>"Pair 1: A+B", or null for a threshold day.</summary>
    public string? PairLabel => Date.MonthPair is { } pair ? PairText.Label(pair) : null;

    /// <summary>Describes <paramref name="date"/>.</summary>
    public static DateDescription For(NeravelDate date) => new(date);
}
