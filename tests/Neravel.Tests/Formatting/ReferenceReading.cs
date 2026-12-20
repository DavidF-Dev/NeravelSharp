namespace Neravel.Tests.Formatting;

// A row of Data/reference-readings.csv, produced by the website's reference implementation.
internal sealed record ReferenceReading(string Date, string Time, int Tick, string Civil)
{
    private const string FileName = "reference-readings.csv";

    public static IEnumerable<ReferenceReading> Load()
    {
        foreach (string line in File.ReadLines(FindFile()).Skip(1))
        {
            if (line.Length == 0)
            {
                continue;
            }

            string[] fields = line.Split(',');
            yield return new ReferenceReading(fields[2], fields[3], int.Parse(fields[4], System.Globalization.CultureInfo.InvariantCulture), fields[5]);
        }
    }

    // The data file is not copied to the output, so look for it in the source tree above the test binaries.
    private static string FindFile()
    {
        for (DirectoryInfo? directory = new(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            string candidate = Path.Combine(directory.FullName, "tests", "Neravel.Tests", "Data", FileName);
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new FileNotFoundException("The reference readings file was not found.", FileName);
    }
}
