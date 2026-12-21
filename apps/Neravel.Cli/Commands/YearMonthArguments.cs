using System.Globalization;
using Neravel.Cli.Text;

namespace Neravel.Cli.Commands;

/// <summary>Reads the optional year and month a calendar command was given, in either order.</summary>
internal static class YearMonthArguments
{
    public static (int? Year, NeravelMonth? Month) Read(IEnumerable<string?> values)
    {
        int? year = null;
        NeravelMonth? month = null;
        foreach (string? value in values)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            if (int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int number))
            {
                if (year is not null)
                {
                    throw new CliException($"Two years given: {year} and {value}.");
                }

                year = number is >= 1 and <= 9999
                    ? number
                    : throw new CliException($"Year {value} is out of range. Use a year from 1 to 9999.");
            }
            else if (NeravelMonth.TryParseName(value.Trim(), out NeravelMonth parsed))
            {
                if (month is not null)
                {
                    throw new CliException($"Two months given: {month} and {value}.");
                }

                month = parsed;
            }
            else
            {
                throw new CliException($"'{value}' is not a year or a month. Use a year such as 2027 and a month letter (B) or name (Bernal).");
            }
        }

        return (year, month);
    }
}
