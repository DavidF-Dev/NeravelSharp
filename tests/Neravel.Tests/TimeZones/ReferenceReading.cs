using System.Globalization;

namespace Neravel.Tests.TimeZones;

internal sealed record ReferenceReading(DateTimeOffset Instant, string Zone, int Year, NeravelMonth Month, int Day, int TickOfDay)
{
    private static readonly Lazy<IReadOnlyList<ReferenceReading>> s_all = new(Load);

    public static IReadOnlyList<ReferenceReading> All => s_all.Value;

    public override string ToString() => $"{Instant:O} {Zone}";

    private static List<ReferenceReading> Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Data", "reference-readings.csv");
        var readings = new List<ReferenceReading>();
        foreach (string line in File.ReadLines(path).Skip(1))
        {
            if (line.Length == 0)
            {
                continue;
            }

            // instant,zone,date,time,tick,civil — date is the year-first form, e.g. 2027-B01.
            string[] fields = line.Split(',');
            string date = fields[2];
            readings.Add(new ReferenceReading(
                DateTimeOffset.Parse(fields[0], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                fields[1],
                int.Parse(date.AsSpan(0, 4), CultureInfo.InvariantCulture),
                (NeravelMonth)(date[5] - 'A'),
                int.Parse(date.AsSpan(6, 2), CultureInfo.InvariantCulture),
                int.Parse(fields[4], CultureInfo.InvariantCulture)));
        }

        return readings;
    }
}
