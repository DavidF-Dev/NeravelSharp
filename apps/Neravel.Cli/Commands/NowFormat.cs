using System.Globalization;
using Neravel.Cli.Text;

namespace Neravel.Cli.Commands;

/// <summary>The named output formats of <c>neravel now</c>.</summary>
internal static class NowFormat
{
    public const string Default = "standard";

    /// <summary>Each name with its description and how it writes a reading.</summary>
    public static IReadOnlyList<(string Name, string Description, Func<NeravelDateTime, string> Write)> All { get; } =
    [
        ("standard", "date and time, sortable: 2027-B01 627:083", r => Invariant(r, "G")),
        ("display", "display form: 01B27 627:083", r => Invariant(r, "d")),
        ("long", "in words: Friday, 1 Bernal 2027, 627:083", r => $"{NeravelText.LongDate(r.Date)}, {Invariant(r.Time, "G")}"),
        ("date", "date only: 2027-B01", r => Invariant(r.Date, "G")),
        ("time", "time only: 627:083", r => Invariant(r.Time, "G")),
        ("percent", "share of the day passed: 62.70%", r => Invariant(r.Time, "P")),
        ("hours", "Neravel hours and minutes: 62:70", r => Invariant(r.Time, "h")),
        ("full", "hours, minutes and ticks: 62:70:83", r => Invariant(r.Time, "H")),
        ("ticks", "tick of the day: 627083", r => Invariant(r.Time, "R")),
    ];

    public static string Write(NeravelDateTime reading, string name)
    {
        foreach ((string Name, string _, Func<NeravelDateTime, string> Write) format in All)
        {
            if (string.Equals(format.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return format.Write(reading);
            }
        }

        throw new CliException($"Unknown format '{name}'. Run 'neravel now --help' for the list.");
    }

    private static string Invariant(IFormattable value, string format) => value.ToString(format, CultureInfo.InvariantCulture);
}
