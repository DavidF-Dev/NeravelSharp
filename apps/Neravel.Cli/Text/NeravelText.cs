using System.Globalization;

namespace Neravel.Cli.Text;

/// <summary>Neravel values in words, for the context lines the tool prints.</summary>
internal static class NeravelText
{
    /// <summary>Friday, 1 Bernal 2027; or Friday, threshold day Z15 of 2027.</summary>
    public static string LongDate(NeravelDate date) => date.IsThreshold
        ? string.Create(CultureInfo.InvariantCulture, $"{date.DayOfWeek}, threshold day Z{date.Day} of {date.Year}")
        : $"{date.DayOfWeek}, {date.ToString("d MMMM yyyy", CultureInfo.InvariantCulture)}";

    /// <summary>62.70% of the day.</summary>
    public static string ShareOfDay(NeravelTime time) => $"{time.ToString("P", CultureInfo.InvariantCulture)} of the day";
}
