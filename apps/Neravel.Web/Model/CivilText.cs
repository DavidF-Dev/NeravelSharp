using System.Globalization;
using System.Text;

namespace Neravel.Web.Model;

/// <summary>
/// Everyday (civil) dates, times and durations in one fixed, readable style, so the
/// app reads the same in every browser culture.
/// </summary>
public static class CivilText
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    /// <summary>"15 Jan 2027".</summary>
    public static string Date(DateOnly date) => date.ToString("d MMM yyyy", Invariant);

    /// <summary>"15 January 2027".</summary>
    public static string LongDate(DateOnly date) => date.ToString("d MMMM yyyy", Invariant);

    /// <summary>"15 Jan".</summary>
    public static string ShortDate(DateOnly date) => date.ToString("d MMM", Invariant);

    /// <summary>"15:03:00".</summary>
    public static string Time(TimeOnly time) => time.ToString("HH:mm:ss", Invariant);

    /// <summary>"15:03".</summary>
    public static string ShortTime(TimeOnly time) => time.ToString("HH:mm", Invariant);

    /// <summary>"15:03:07.1712": seconds with any fraction, trailing zeros removed.</summary>
    public static string PreciseTime(TimeOnly time)
    {
        string whole = Time(time);
        long fraction = time.Ticks % TimeSpan.TicksPerSecond;
        if (fraction == 0)
        {
            return whole;
        }

        return whole + "." + fraction.ToString("0000000", Invariant).TrimEnd('0');
    }

    /// <summary>"Friday".</summary>
    public static string Weekday(DayOfWeek day) => Invariant.DateTimeFormat.GetDayName(day);

    /// <summary>"Fri".</summary>
    public static string ShortWeekday(DayOfWeek day) => Invariant.DateTimeFormat.GetAbbreviatedDayName(day);

    /// <summary>"15 – 28 January 2027", or "29 January – 11 February 2027" across months.</summary>
    public static string Range(DateOnly first, DateOnly last)
    {
        if (first.Year != last.Year)
        {
            return LongDate(first) + " – " + LongDate(last);
        }

        if (first.Month != last.Month)
        {
            return first.ToString("d MMMM", Invariant) + " – " + LongDate(last);
        }

        return first.Day.ToString(Invariant) + " – " + LongDate(last);
    }

    /// <summary>"15 – 28 Jan", or "29 Jan – 11 Feb" across months.</summary>
    public static string ShortRange(DateOnly first, DateOnly last)
    {
        if (first.Month != last.Month || first.Year != last.Year)
        {
            return ShortDate(first) + " – " + ShortDate(last);
        }

        return first.Day.ToString(Invariant) + " – " + ShortDate(last);
    }

    /// <summary>"1 h 30 min", "14 min 24 s", "86.4 ms": the parts that are not zero.</summary>
    public static string Duration(TimeSpan span)
    {
        if (span == TimeSpan.Zero)
        {
            return "0 min";
        }

        var text = new StringBuilder();
        if (span < TimeSpan.Zero)
        {
            text.Append('-');
            span = span.Duration();
        }

        long hours = (long)span.TotalHours;
        AppendPart(text, hours, "h");
        AppendPart(text, span.Minutes, "min");

        long subMinuteTicks = span.Ticks % TimeSpan.TicksPerMinute;
        if (hours == 0 && span.Minutes == 0 && subMinuteTicks < TimeSpan.TicksPerSecond)
        {
            AppendPart(text, Trim(subMinuteTicks / (decimal)TimeSpan.TicksPerMillisecond), "ms");
        }
        else if (subMinuteTicks != 0)
        {
            AppendPart(text, Trim(subMinuteTicks / (decimal)TimeSpan.TicksPerSecond), "s");
        }

        return text.ToString();
    }

    /// <summary>"625 000": digits grouped in threes with spaces.</summary>
    public static string GroupDigits(long value)
    {
        var format = (NumberFormatInfo)Invariant.NumberFormat.Clone();
        format.NumberGroupSeparator = " ";
        return value.ToString("#,0", format);
    }

    /// <summary>A decimal without trailing zeros: 14.4, 8.64, 6.25.</summary>
    public static string Number(decimal value) => value.ToString("0.############", Invariant);

    private static string Trim(decimal value) => Number(value);

    private static void AppendPart(StringBuilder text, long value, string unit)
    {
        if (value != 0)
        {
            AppendPart(text, value.ToString(Invariant), unit);
        }
    }

    private static void AppendPart(StringBuilder text, string value, string unit)
    {
        if (text.Length > 0 && text[^1] != '-')
        {
            text.Append(' ');
        }

        text.Append(value).Append(' ').Append(unit);
    }
}
