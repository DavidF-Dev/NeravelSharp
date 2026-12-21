using System.Globalization;
using System.Text.RegularExpressions;
using Neravel.Cli.Text;

namespace Neravel.Cli.Commands;

/// <summary>Converts a date, time or date-time between Neravel and civil.</summary>
internal static partial class ConvertCommand
{
    private const string Examples =
        "Examples: 2027-B01, \"2027-B01 500:000\", 625:000, 2027-01-15, 2027-01-15T15:03, 15:03.";

    private static readonly CultureInfo s_invariant = CultureInfo.InvariantCulture;

    private static readonly string[] s_civilTimeFormats = ["H:mm", "H:mm:ss", "H:mm:ss.FFFFFFF"];

    private static readonly string[] s_civilDateTimeFormats =
    [
        "yyyy-MM-dd'T'H:mm", "yyyy-MM-dd'T'H:mm:ss", "yyyy-MM-dd'T'H:mm:ss.FFFFFFF",
        "yyyy-MM-dd H:mm", "yyyy-MM-dd H:mm:ss", "yyyy-MM-dd H:mm:ss.FFFFFFF",
    ];

    public static int Run(CliContext context, IEnumerable<string> values, string? zoneId)
    {
        string text = string.Join(' ', values).Trim();
        TextWriter output = context.Out;

        // The library parses upper-case letters only; the tool is lenient about case.
        string upper = text.ToUpperInvariant();

        if (NeravelDatePattern().IsMatch(upper))
        {
            NeravelDate date = NeravelDate.TryParse(upper, out NeravelDate d)
                ? d
                : throw new CliException($"'{text}' is not a valid Neravel date. Days run from 01 to 14, plus Z15 (and Z16 in a leap year).");
            DateOnly civil = date.ToDateOnly();
            output.WriteLine(CivilText.IsoDate(civil));
            output.WriteLine(CivilText.LongDate(civil));
            return 0;
        }

        if (NeravelDateTimePattern().IsMatch(upper))
        {
            NeravelDateTime reading = NeravelDateTime.TryParse(upper, out NeravelDateTime r)
                ? r
                : throw new CliException($"'{text}' is not a valid Neravel date and time.");
            DateTime civil = reading.ToDateTime();
            output.WriteLine($"{CivilText.IsoDate(DateOnly.FromDateTime(civil))} {CivilText.Time(TimeOnly.FromDateTime(civil))}");
            output.WriteLine(CivilText.LongDate(DateOnly.FromDateTime(civil)));
            return 0;
        }

        if (NeravelTimePattern().IsMatch(upper))
        {
            NeravelTime time = NeravelTime.Parse(upper, s_invariant);
            output.WriteLine(CivilText.Time(time.ToTimeOnly()));
            output.WriteLine(NeravelText.ShareOfDay(time));
            return 0;
        }

        if (DateOnly.TryParseExact(upper, "yyyy-MM-dd", s_invariant, DateTimeStyles.None, out DateOnly civilDate))
        {
            NeravelDate date = NeravelDate.FromDateOnly(civilDate);
            output.WriteLine(date.ToString(null, s_invariant));
            output.WriteLine(NeravelText.LongDate(date));
            return 0;
        }

        if (TimeOnly.TryParseExact(upper, s_civilTimeFormats, s_invariant, DateTimeStyles.None, out TimeOnly civilTime))
        {
            NeravelTime time = NeravelTime.FromTimeOnly(civilTime);
            output.WriteLine(time.ToString(null, s_invariant));
            output.WriteLine(NeravelText.ShareOfDay(time));
            return 0;
        }

        if (TryReadInstant(upper, out DateTimeOffset instant))
        {
            TimeZoneInfo zone = ZoneLookup.Resolve(zoneId, context.LocalZone);
            NeravelDateTime reading = instant.ToNeravel(zone);
            WriteReading(output, reading);
            output.WriteLine($"Read in time zone {zone.Id}.");
            return 0;
        }

        if (DateTime.TryParseExact(upper, s_civilDateTimeFormats, s_invariant, DateTimeStyles.None, out DateTime civilDateTime))
        {
            WriteReading(output, NeravelDateTime.FromDateTime(civilDateTime));
            return 0;
        }

        throw new CliException($"Cannot read '{text}' as a date or time. {Examples}");
    }

    private static void WriteReading(TextWriter output, NeravelDateTime reading)
    {
        output.WriteLine(reading.ToString(null, s_invariant));
        output.WriteLine($"{NeravelText.LongDate(reading.Date)}, {NeravelText.ShareOfDay(reading.Time)}");
    }

    /// <summary>Reads a civil date-time that ends in Z or an offset such as +09:00.</summary>
    private static bool TryReadInstant(string text, out DateTimeOffset instant)
    {
        instant = default;
        Match match = OffsetSuffix().Match(text);
        if (!match.Success)
        {
            return false;
        }

        string local = text[..match.Index];
        if (!DateTime.TryParseExact(local, s_civilDateTimeFormats, s_invariant, DateTimeStyles.None, out DateTime dateTime))
        {
            return false;
        }

        TimeSpan offset = TimeSpan.Zero;
        if (match.Value != "Z")
        {
            int hours = int.Parse(match.Groups["h"].Value, s_invariant);
            int minutes = int.Parse(match.Groups["m"].Value, s_invariant);
            if (hours > 14 || minutes > 59)
            {
                return false;
            }

            offset = new TimeSpan(hours, minutes, 0);
            if (match.Groups["sign"].Value == "-")
            {
                offset = -offset;
            }
        }

        instant = new DateTimeOffset(dateTime, offset);
        return true;
    }

    [GeneratedRegex(@"^\d{4}-[A-Z]\d{2}$")]
    private static partial Regex NeravelDatePattern();

    [GeneratedRegex(@"^\d{4}-[A-Z]\d{2} \d{3}:\d{3}$")]
    private static partial Regex NeravelDateTimePattern();

    [GeneratedRegex(@"^\d{3}:\d{3}$")]
    private static partial Regex NeravelTimePattern();

    [GeneratedRegex(@"(Z|(?<sign>[+-])(?<h>\d{2}):(?<m>\d{2}))$")]
    private static partial Regex OffsetSuffix();
}
