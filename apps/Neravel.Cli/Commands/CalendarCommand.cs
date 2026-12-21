using System.Text;
using Neravel.Cli.Text;

namespace Neravel.Cli.Commands;

/// <summary>Prints one month as a grid of two weeks.</summary>
internal static class CalendarCommand
{
    private const int CellWidth = 8;

    public static int Run(CliContext context, string? first, string? second, string? zoneId)
    {
        TimeZoneInfo zone = ZoneLookup.Resolve(zoneId, context.LocalZone);
        NeravelDate today = new NeravelClock(context.Time, zone).Today;
        (int? year, NeravelMonth? month) = YearMonthArguments.Read([first, second]);

        Write(context.Out, year ?? today.Year, month ?? today.Month, today);
        return 0;
    }

    public static void Write(TextWriter output, int year, NeravelMonth month, NeravelDate today)
    {
        NeravelDate first = new(year, month, 1);
        NeravelDate last = new(year, month, 14);

        output.WriteLine($"{month.GetLetter()} {month.GetSpokenName()} {year}");
        output.WriteLine($"{CivilText.ShortDate(first.ToDateOnly())} to {CivilText.ShortDate(last.ToDateOnly())}");
        output.WriteLine();

        StringBuilder line = new();
        for (int column = 0; column < 7; column++)
        {
            line.Append(CivilText.ShortWeekday(first.AddDays(column).DayOfWeek).PadLeft(CellWidth - 1)).Append(' ');
        }

        output.WriteLine(line.ToString().TrimEnd());

        bool todayShown = false;
        for (int week = 0; week < 2; week++)
        {
            StringBuilder days = new();
            StringBuilder civil = new();
            for (int column = 0; column < 7; column++)
            {
                NeravelDate date = first.AddDays((week * 7) + column);
                bool isToday = date == today;
                todayShown |= isToday;
                days.Append(DayLabel(date, isToday).PadLeft(CellWidth));
                civil.Append(CivilText.DayAndMonth(date.ToDateOnly()).PadLeft(CellWidth - 1)).Append(' ');
            }

            if (week > 0)
            {
                output.WriteLine();
            }

            output.WriteLine(days.ToString().TrimEnd());
            output.WriteLine(civil.ToString().TrimEnd());
        }

        if (month == NeravelMonth.Z)
        {
            todayShown |= WriteThresholdDays(output, year, today);
        }

        if (todayShown)
        {
            output.WriteLine();
            output.WriteLine($"Today is {today}.");
        }
    }

    private static string DayLabel(NeravelDate date, bool isToday)
    {
        string label = $"{date.Month.GetLetter()}{date.Day:00}";
        return isToday ? $"[{label}]" : label + " ";
    }

    private static bool WriteThresholdDays(TextWriter output, int year, NeravelDate today)
    {
        int count = NeravelDate.ThresholdDays(year);
        output.WriteLine();
        output.WriteLine(count == 1 ? "Threshold day, after month Z:" : "Threshold days, after month Z:");

        bool todayShown = false;
        for (int day = 15; day < 15 + count; day++)
        {
            NeravelDate date = new(year, NeravelMonth.Z, day);
            bool isToday = date == today;
            todayShown |= isToday;
            DateOnly civil = date.ToDateOnly();
            output.WriteLine($"  {DayLabel(date, isToday).PadLeft(5)} {CivilText.ShortWeekday(civil.DayOfWeek)} {CivilText.ShortDate(civil)}");
        }

        return todayShown;
    }
}
