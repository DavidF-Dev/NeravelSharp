using System.Globalization;
using Neravel.Cli.Text;

namespace Neravel.Cli.Commands;

/// <summary>Prints the 26 months of a year, grouped in their pairs, and the threshold days.</summary>
internal static class YearCommand
{
    private const string TodayMarker = "  <- today";

    public static int Run(CliContext context, string? yearText, string? zoneId)
    {
        TimeZoneInfo zone = ZoneLookup.Resolve(zoneId, context.LocalZone);
        NeravelDate today = new NeravelClock(context.Time, zone).Today;
        (int? year, NeravelMonth? month) = YearMonthArguments.Read([yearText]);
        if (month is not null)
        {
            throw new CliException($"'{yearText}' is not a year. For one month, use 'neravel cal'.");
        }

        Write(context.Out, year ?? today.Year, today);
        return 0;
    }

    public static void Write(TextWriter output, int year, NeravelDate today)
    {
        int thresholdDays = NeravelDate.ThresholdDays(year);
        DayOfWeek startDay = new NeravelDate(year, NeravelMonth.A, 1).DayOfWeek;

        output.WriteLine(year.ToString(CultureInfo.InvariantCulture));
        output.WriteLine(thresholdDays == 1
            ? "26 months of 14 days in 13 pairs, then 1 threshold day."
            : "26 months of 14 days in 13 pairs, then 2 threshold days.");
        output.WriteLine($"Every month starts on a {startDay}.");

        for (int number = 1; number <= NeravelMonthPair.PairsPerYear; number++)
        {
            NeravelMonthPair pair = new(year, number);
            string pairLabel = $"{pair.FirstMonth.GetLetter()}+{pair.SecondMonth.GetLetter()}";
            output.WriteLine();
            WriteMonth(output, pairLabel, year, pair.FirstMonth, today);
            WriteMonth(output, "", year, pair.SecondMonth, today);
        }

        output.WriteLine();
        output.WriteLine(thresholdDays == 1 ? "Threshold day" : "Threshold days");
        for (int day = 15; day < 15 + thresholdDays; day++)
        {
            NeravelDate date = new(year, NeravelMonth.Z, day);
            string line = $"     {"Z" + day.ToString(CultureInfo.InvariantCulture),-10}{CivilText.DayAndMonth(date.ToDateOnly()),6}";
            output.WriteLine(date == today ? line + TodayMarker : line);
        }
    }

    private static void WriteMonth(TextWriter output, string pairLabel, int year, NeravelMonth month, NeravelDate today)
    {
        NeravelDate first = new(year, month, 1);
        NeravelDate last = new(year, month, 14);
        string line = $"{pairLabel,-5}{month.GetLetter()}  {month.GetSpokenName(),-7}"
            + $"{CivilText.DayAndMonth(first.ToDateOnly()),6} to {CivilText.DayAndMonth(last.ToDateOnly()),6}";
        bool isCurrent = today.Year == year && today.Month == month && !today.IsThreshold;
        output.WriteLine(isCurrent ? line + TodayMarker : line);
    }
}
