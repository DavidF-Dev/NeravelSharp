using System.Globalization;

namespace Neravel.Web.Model;

/// <summary>
/// Three-way converter between a civil time, a Neravel time (hours, minutes, ticks) and a
/// percentage of the day. Holds the text of each field and a plain message for bad input.
/// </summary>
public sealed class TimeConverter
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    private static readonly string[] CivilFormats = ["HH:mm", "HH:mm:ss", "HH:mm:ss.FFFFFFF", "H:mm", "H:mm:ss"];

    /// <summary>Starts on <paramref name="initial"/>.</summary>
    public TimeConverter(NeravelTime initial)
    {
        CivilText = HourText = MinuteText = TickText = PercentText = string.Empty;
        Show(initial, updateCivil: true);
    }

    /// <summary>The civil time as the native time picker expects it: "15:03:00".</summary>
    public string CivilText { get; private set; }

    /// <summary>Neravel hours as typed, 0 to 99.</summary>
    public string HourText { get; private set; }

    /// <summary>Neravel minutes as typed, 0 to 99.</summary>
    public string MinuteText { get; private set; }

    /// <summary>Ticks within the minute as typed, 0 to 99.</summary>
    public string TickText { get; private set; }

    /// <summary>The share of the day for the slider, "62.5".</summary>
    public string PercentText { get; private set; }

    /// <summary>A plain message when the civil time cannot be read; otherwise null.</summary>
    public string? CivilError { get; private set; }

    /// <summary>A plain message when the Neravel hours cannot be read; otherwise null.</summary>
    public string? HourError { get; private set; }

    /// <summary>A plain message when the Neravel minutes cannot be read; otherwise null.</summary>
    public string? MinuteError { get; private set; }

    /// <summary>A plain message when the ticks cannot be read; otherwise null.</summary>
    public string? TickError { get; private set; }

    /// <summary>The last valid time.</summary>
    public NeravelTime Result { get; private set; }

    /// <summary>The last valid time in the clock's forms.</summary>
    public ClockFace Face => ClockFace.For(Result);

    /// <summary>The exact civil start of the result's tick, with any fraction of a second: "15:03:07.1712".</summary>
    public string CivilExact => Model.CivilText.PreciseTime(Result.ToTimeOnly());

    /// <summary>Reads a civil time and updates the Neravel time and percentage.</summary>
    public void SetCivil(string? text)
    {
        CivilText = text ?? string.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            CivilError = "Enter a time.";
            return;
        }

        if (!TimeOnly.TryParseExact(text.Trim(), CivilFormats, Invariant, DateTimeStyles.None, out TimeOnly civil))
        {
            CivilError = "Enter a time such as 15:03:00.";
            return;
        }

        CivilError = null;
        Show(NeravelTime.FromTimeOnly(civil), updateCivil: false);
    }

    /// <summary>Reads the Neravel hours and updates the other forms.</summary>
    public void SetHour(string? text)
    {
        HourText = text ?? string.Empty;
        ComposeNeravel();
    }

    /// <summary>Reads the Neravel minutes and updates the other forms.</summary>
    public void SetMinute(string? text)
    {
        MinuteText = text ?? string.Empty;
        ComposeNeravel();
    }

    /// <summary>Reads the ticks and updates the other forms.</summary>
    public void SetTick(string? text)
    {
        TickText = text ?? string.Empty;
        ComposeNeravel();
    }

    /// <summary>Reads a share of the day, 0 to 100, from the slider and updates the other forms.</summary>
    public void SetPercent(string? text)
    {
        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, Invariant, out decimal percent))
        {
            return;
        }

        // 100% is the end of the day, not a time within it: show its last tick.
        long tick = (long)decimal.Floor(Math.Min(percent, 100m) * (NeravelDuration.TicksPerDay / 100));
        Show(NeravelTime.FromTickOfDay((int)Math.Min(tick, NeravelDuration.TicksPerDay - 1)), updateCivil: true);
    }

    private static int? ReadPart(string text, string unit, out string? error)
    {
        if (int.TryParse(text.Trim(), NumberStyles.None, Invariant, out int value) && value <= 99)
        {
            error = null;
            return value;
        }

        error = string.IsNullOrWhiteSpace(text) ? $"Enter {unit} from 0 to 99." : $"{Capitalise(unit)} run from 0 to 99.";
        return null;
    }

    private static string Capitalise(string text) => char.ToUpperInvariant(text[0]) + text[1..];

    private void ComposeNeravel()
    {
        int? hour = ReadPart(HourText, "Neravel hours", out string? hourError);
        int? minute = ReadPart(MinuteText, "Neravel minutes", out string? minuteError);
        int? tick = ReadPart(TickText, "ticks", out string? tickError);
        HourError = hourError;
        MinuteError = minuteError;
        TickError = tickError;

        if (hour is { } h && minute is { } m && tick is { } t)
        {
            Result = new NeravelTime(h, m, t);
            CivilError = null;
            CivilText = Model.CivilText.Time(Result.ToTimeOnly());
            PercentText = Result.Percent.ToString(Invariant);
        }
    }

    private void Show(NeravelTime time, bool updateCivil)
    {
        Result = time;
        HourText = time.Hour.ToString("00", Invariant);
        MinuteText = time.Minute.ToString("00", Invariant);
        TickText = time.Tick.ToString("00", Invariant);
        PercentText = time.Percent.ToString(Invariant);
        HourError = MinuteError = TickError = null;
        if (updateCivil)
        {
            CivilError = null;
            CivilText = Model.CivilText.Time(time.ToTimeOnly());
        }
    }
}
