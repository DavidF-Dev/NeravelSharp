using System.Globalization;

namespace Neravel.Cli.Text;

/// <summary>Civil dates, times and durations as the tool prints them, the same on every culture.</summary>
internal static class CivilText
{
    private static readonly CultureInfo s_invariant = CultureInfo.InvariantCulture;

    /// <summary>15 Jan 2027.</summary>
    public static string ShortDate(DateOnly date) => date.ToString("d MMM yyyy", s_invariant);

    /// <summary>15 Jan.</summary>
    public static string DayAndMonth(DateOnly date) => date.ToString("d MMM", s_invariant);

    /// <summary>Friday, 15 January 2027.</summary>
    public static string LongDate(DateOnly date) => date.ToString("dddd, d MMMM yyyy", s_invariant);

    /// <summary>2027-01-15.</summary>
    public static string IsoDate(DateOnly date) => date.ToString("yyyy-MM-dd", s_invariant);

    /// <summary>15:02:59.971, leaving out the milliseconds when they are zero.</summary>
    public static string Time(TimeOnly time) =>
        time.ToString(time.Millisecond == 0 ? "HH:mm:ss" : "HH:mm:ss.fff", s_invariant);

    /// <summary>Fri.</summary>
    public static string ShortWeekday(DayOfWeek day) => day.ToString()[..3];

    /// <summary>1 h 30 min 52.8 s, giving whole hours however long the span.</summary>
    public static string Duration(TimeSpan span)
    {
        string sign = span < TimeSpan.Zero ? "-" : "";
        TimeSpan size = span.Duration();
        long hours = (long)size.TotalHours;
        int minutes = size.Minutes;
        decimal seconds = (size.Ticks % TimeSpan.TicksPerMinute) / (decimal)TimeSpan.TicksPerSecond;

        List<string> parts = [];
        if (hours != 0)
        {
            parts.Add(hours.ToString(s_invariant) + " h");
        }

        if (minutes != 0)
        {
            parts.Add(minutes.ToString(s_invariant) + " min");
        }

        if (seconds != 0 || parts.Count == 0)
        {
            parts.Add(seconds.ToString("0.#######", s_invariant) + " s");
        }

        return sign + string.Join(' ', parts);
    }
}
