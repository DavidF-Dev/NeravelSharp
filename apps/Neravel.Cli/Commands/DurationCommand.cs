using System.Globalization;
using System.Text.RegularExpressions;
using Neravel.Cli.Text;

namespace Neravel.Cli.Commands;

/// <summary>Converts a duration between civil units and Neravel units.</summary>
internal static partial class DurationCommand
{
    private const string Examples = "Examples: 6.25nh, 625nmin, 62500ticks, 6.25%, 1:30, 90m, 1h30m, 8h, 45s.";

    private static readonly CultureInfo s_invariant = CultureInfo.InvariantCulture;

    /// <summary>The Neravel units, each with the format that writes a duration in that unit.</summary>
    private static readonly (string Unit, string Format)[] s_neravelForms =
    [
        ("nh", "G"),
        ("nmin", "m"),
        ("ticks", "t"),
        ("%", "P"),
    ];

    public static int Run(CliContext context, IEnumerable<string> values)
    {
        string raw = string.Join(' ', values).Trim();
        string text = raw.Replace(" ", "", StringComparison.Ordinal).ToLowerInvariant();

        Match neravel = NeravelPattern().Match(text);
        if (neravel.Success)
        {
            NeravelDuration duration = ReadNeravel(raw, neravel.Groups["number"].Value, neravel.Groups["unit"].Value, out string inputFormat);
            List<string> results = [CivilText.Duration(duration.ToTimeSpan())];
            results.AddRange(OtherNeravelForms(duration, inputFormat));
            WriteEquation(context.Out, duration.ToString(inputFormat, s_invariant), results);
            return 0;
        }

        if (TryReadCivil(text, out TimeSpan span))
        {
            NeravelDuration duration = ToNeravel(raw, span);
            List<string> results = [.. OtherNeravelForms(duration, null)];
            if (duration.ToTimeSpan() != span)
            {
                results.Add("(cut to a whole tick: a tick is 86.4 ms)");
            }

            WriteEquation(context.Out, CivilText.Duration(span), results);
            return 0;
        }

        throw new CliException($"Cannot read '{raw}' as a duration. {Examples}");
    }

    private static NeravelDuration ReadNeravel(string raw, string number, string unit, out string format)
    {
        decimal value = decimal.Parse(number, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, s_invariant);
        try
        {
            switch (unit)
            {
                case "nh":
                    format = "G";
                    return NeravelDuration.FromHours(value);
                case "%":
                    format = "P";
                    return NeravelDuration.FromHours(value);
                case "nmin":
                    format = "m";
                    return NeravelDuration.FromMinutes(value);
                default:
                    format = "t";
                    return NeravelDuration.FromMinutes(value / NeravelDuration.TicksPerMinute);
            }
        }
        catch (ArgumentOutOfRangeException ex)
        {
            throw new CliException($"'{raw}' is not a whole number of ticks. A tick is 0.0001 nh, 0.01 nmin or 0.0001%.", ex);
        }
        catch (OverflowException ex)
        {
            throw new CliException($"'{raw}' is too long for a duration.", ex);
        }
    }

    private static NeravelDuration ToNeravel(string raw, TimeSpan span)
    {
        try
        {
            return NeravelDuration.FromTimeSpan(span);
        }
        catch (OverflowException ex)
        {
            throw new CliException($"'{raw}' is too long for a duration.", ex);
        }
    }

    private static IEnumerable<string> OtherNeravelForms(NeravelDuration duration, string? skipFormat)
    {
        foreach ((string unit, string format) in s_neravelForms)
        {
            if (format == skipFormat)
            {
                continue;
            }

            string text = duration.ToString(format, s_invariant);
            yield return unit == "%" ? text + " of a day" : text;
        }
    }

    private static void WriteEquation(TextWriter output, string left, List<string> results)
    {
        string indent = new(' ', left.Length);
        for (int i = 0; i < results.Count; i++)
        {
            bool isNote = results[i].StartsWith('(');
            output.WriteLine(isNote ? $"{indent}   {results[i]}" : $"{(i == 0 ? left : indent)} = {results[i]}");
        }
    }

    /// <summary>Reads h:mm[:ss], or a run of numbers with units such as 1h30m.</summary>
    private static bool TryReadCivil(string text, out TimeSpan span)
    {
        span = default;
        bool negative = text.StartsWith('-');
        string body = negative ? text[1..] : text;
        decimal ticks;

        Match clock = ClockPattern().Match(body);
        if (clock.Success)
        {
            decimal minutes = decimal.Parse(clock.Groups["m"].Value, s_invariant);
            decimal seconds = clock.Groups["s"].Success ? decimal.Parse(clock.Groups["s"].Value, s_invariant) : 0;
            if (minutes >= 60 || seconds >= 60)
            {
                return false;
            }

            ticks = (decimal.Parse(clock.Groups["h"].Value, s_invariant) * TimeSpan.TicksPerHour)
                + (minutes * TimeSpan.TicksPerMinute)
                + (seconds * TimeSpan.TicksPerSecond);
        }
        else if (UnitsPattern().IsMatch(body))
        {
            ticks = 0;
            foreach (Match part in UnitPart().Matches(body))
            {
                decimal value = decimal.Parse(part.Groups["number"].Value, s_invariant);
                ticks += value * part.Groups["unit"].Value switch
                {
                    "d" => TimeSpan.TicksPerDay,
                    "h" => TimeSpan.TicksPerHour,
                    "m" or "min" => TimeSpan.TicksPerMinute,
                    "s" => TimeSpan.TicksPerSecond,
                    _ => TimeSpan.TicksPerMillisecond,
                };
            }
        }
        else
        {
            return false;
        }

        if (ticks > TimeSpan.MaxValue.Ticks)
        {
            return false;
        }

        span = TimeSpan.FromTicks((long)decimal.Round(ticks));
        if (negative)
        {
            span = -span;
        }

        return true;
    }

    [GeneratedRegex(@"^(?<number>-?\d+(\.\d+)?)(?<unit>nh|nmin|ticks?|%)$")]
    private static partial Regex NeravelPattern();

    [GeneratedRegex(@"^(?<h>\d+):(?<m>\d{2})(:(?<s>\d{2}(\.\d+)?))?$")]
    private static partial Regex ClockPattern();

    [GeneratedRegex(@"^(\d+(\.\d+)?(ms|min|d|h|m|s))+$")]
    private static partial Regex UnitsPattern();

    [GeneratedRegex(@"(?<number>\d+(\.\d+)?)(?<unit>ms|min|d|h|m|s)")]
    private static partial Regex UnitPart();
}
