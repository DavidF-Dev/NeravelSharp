using System.Globalization;

namespace Neravel.Web.Model;

/// <summary>An example length of time to convert.</summary>
/// <param name="Name">"a 90-minute film".</param>
/// <param name="Length">The civil length.</param>
public sealed record DurationPreset(string Name, TimeSpan Length)
{
    /// <summary>The examples offered on the Convert page.</summary>
    public static IReadOnlyList<DurationPreset> All { get; } =
    [
        new("a 90-minute film", TimeSpan.FromMinutes(90)),
        new("an 8-hour working day", TimeSpan.FromHours(8)),
        new("a 30-minute lunch", TimeSpan.FromMinutes(30)),
    ];
}

/// <summary>
/// Two-way converter between a civil length (hours and minutes) and Neravel hours.
/// Holds the text of each field and a plain message for bad input.
/// </summary>
public sealed class DurationConverter
{
    /// <summary>The longest length accepted: 1000 days.</summary>
    public const int MaxCivilHours = 24_000;

    /// <summary>The longest length accepted in Neravel hours: 1000 days.</summary>
    public const int MaxNeravelHours = 100_000;

    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private TimeSpan _civil;

    /// <summary>Starts on <paramref name="initial"/>.</summary>
    public DurationConverter(TimeSpan initial)
    {
        HoursText = MinutesText = NeravelHoursText = string.Empty;
        SetCivil(initial);
    }

    /// <summary>Civil hours as typed.</summary>
    public string HoursText { get; private set; }

    /// <summary>Civil minutes as typed, 0 to 59.</summary>
    public string MinutesText { get; private set; }

    /// <summary>Neravel hours as typed, a decimal such as "6.25".</summary>
    public string NeravelHoursText { get; private set; }

    /// <summary>A plain message when the civil hours cannot be read; otherwise null.</summary>
    public string? HoursError { get; private set; }

    /// <summary>A plain message when the civil minutes cannot be read; otherwise null.</summary>
    public string? MinutesError { get; private set; }

    /// <summary>A plain message when the Neravel hours cannot be read; otherwise null.</summary>
    public string? NeravelHoursError { get; private set; }

    /// <summary>The last valid length.</summary>
    public NeravelDuration Result { get; private set; }

    /// <summary>Whether the civil length is not a whole number of ticks, so the result was rounded down to one.</summary>
    public bool IsRounded => Result.ToTimeSpan() != _civil;

    /// <summary>"6.25".</summary>
    public string NeravelHours => CivilText.Number(Result.TotalHours);

    /// <summary>"625".</summary>
    public string NeravelMinutes => CivilText.Number(Result.TotalMinutes);

    /// <summary>"62 500".</summary>
    public string Ticks => CivilText.GroupDigits(Result.TotalTicks);

    /// <summary>"6.25%".</summary>
    public string PercentOfDay => Result.ToString("P", Invariant);

    /// <summary>"1 h 30 min": the civil length of the result.</summary>
    public string CivilLength => CivilText.Duration(Result.ToTimeSpan());

    /// <summary>Sets the civil length, as a preset does.</summary>
    public void SetCivil(TimeSpan length)
    {
        long hours = (long)length.TotalHours;
        HoursText = hours.ToString(Invariant);
        MinutesText = length.Minutes.ToString(Invariant);
        HoursError = MinutesError = null;
        Update(length);
    }

    /// <summary>Reads civil hours and updates the Neravel side.</summary>
    public void SetHours(string? text)
    {
        HoursText = text ?? string.Empty;
        ComposeCivil();
    }

    /// <summary>Reads civil minutes and updates the Neravel side.</summary>
    public void SetMinutes(string? text)
    {
        MinutesText = text ?? string.Empty;
        ComposeCivil();
    }

    /// <summary>Reads Neravel hours and updates the civil side.</summary>
    public void SetNeravelHours(string? text)
    {
        NeravelHoursText = text ?? string.Empty;
        string trimmed = NeravelHoursText.Trim().Replace(',', '.');
        if (trimmed.Length == 0)
        {
            NeravelHoursError = "Enter a number of Neravel hours, such as 6.25.";
            return;
        }

        if (!decimal.TryParse(trimmed, NumberStyles.AllowDecimalPoint, Invariant, out decimal hours))
        {
            NeravelHoursError = "Enter a number of Neravel hours, such as 6.25.";
            return;
        }

        if (hours > MaxNeravelHours)
        {
            NeravelHoursError = string.Create(Invariant, $"Enter at most {MaxNeravelHours} Neravel hours (1000 days).");
            return;
        }

        if (decimal.Round(hours, 4) != hours)
        {
            NeravelHoursError = "Use at most four decimal places: a tick is 0.0001 Neravel hours.";
            return;
        }

        NeravelHoursError = null;
        Result = NeravelDuration.FromHours(hours);
        _civil = Result.ToTimeSpan();
        HoursText = ((long)_civil.TotalHours).ToString(Invariant);
        MinutesText = _civil.Minutes.ToString(Invariant);
        HoursError = MinutesError = null;
    }

    private void ComposeCivil()
    {
        bool hoursValid = int.TryParse(HoursText.Trim(), NumberStyles.None, Invariant, out int hours) && hours <= MaxCivilHours;
        bool minutesValid = int.TryParse(MinutesText.Trim(), NumberStyles.None, Invariant, out int minutes) && minutes <= 59;
        HoursError = hoursValid ? null : string.Create(Invariant, $"Enter whole hours from 0 to {MaxCivilHours}.");
        MinutesError = minutesValid ? null : "Enter whole minutes from 0 to 59.";

        if (hoursValid && minutesValid)
        {
            Update(new TimeSpan(hours, minutes, 0));
        }
    }

    private void Update(TimeSpan civil)
    {
        _civil = civil;
        Result = NeravelDuration.FromTimeSpan(civil);
        NeravelHoursText = NeravelHours;
        NeravelHoursError = null;
    }
}
