namespace Neravel.Web.Model;

/// <summary>Finds the days of a month that fall on a given weekday.</summary>
public static class MonthWeekdays
{
    /// <summary>
    /// The days of the month holding <paramref name="date"/> that fall on <paramref name="weekday"/>:
    /// always exactly two. A threshold day uses month Z.
    /// </summary>
    public static IReadOnlyList<NeravelDate> InMonthOf(NeravelDate date, DayOfWeek weekday)
    {
        NeravelDate first = date.ToFirstOfMonth();
        return Enumerable.Range(0, 14)
            .Select(first.AddDays)
            .Where(day => day.DayOfWeek == weekday)
            .ToArray();
    }

    /// <summary>"B03 (17 Jan) and B10 (24 Jan)".</summary>
    public static string Describe(IReadOnlyList<NeravelDate> days) => string.Join(
        " and ",
        days.Select(day => day.Month.GetLetter() + day.Day.ToString("00", System.Globalization.CultureInfo.InvariantCulture)
            + " (" + CivilText.ShortDate(day.ToDateOnly()) + ")"));
}
