namespace Neravel.Web.Model;

/// <summary>Describes the days of a month that fall on a weekday.</summary>
public static class MonthWeekdays
{
    /// <summary>"B04 (18 Jan) and B11 (25 Jan)", for the days that <see cref="NeravelDate.WeekdaysInMonth"/> returns.</summary>
    public static string Describe((NeravelDate First, NeravelDate Second) days) =>
        Describe(days.First) + " and " + Describe(days.Second);

    private static string Describe(NeravelDate day) =>
        day.Month.GetLetter() + day.Day.ToString("00", System.Globalization.CultureInfo.InvariantCulture)
        + " (" + CivilText.ShortDate(day.ToDateOnly()) + ")";
}
