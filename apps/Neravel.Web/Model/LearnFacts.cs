namespace Neravel.Web.Model;

/// <summary>A Neravel unit beside its everyday length.</summary>
/// <param name="Unit">"1 Neravel hour".</param>
/// <param name="Civil">"14.4 minutes".</param>
public sealed record UnitComparison(string Unit, string Civil);

/// <summary>A familiar clock time beside its Neravel reading.</summary>
/// <param name="Civil">"06:00".</param>
/// <param name="Neravel">"25:00".</param>
public sealed record Landmark(string Civil, string Neravel);

/// <summary>One instant read in one city.</summary>
/// <param name="City">"New York".</param>
/// <param name="Reading">"291:666".</param>
/// <param name="Civil">"07:00".</param>
public sealed record ZoneExample(string City, string Reading, string Civil);

/// <summary>A year's first day and its weekday.</summary>
/// <param name="Year">2027.</param>
/// <param name="Weekday">"Friday".</param>
/// <param name="ThresholdDays">How many threshold days end the year.</param>
public sealed record NewYearExample(int Year, string Weekday, int ThresholdDays);

/// <summary>The worked examples on the Learn page, all computed by the library.</summary>
public static class LearnFacts
{
    private static readonly string[] ZoneExampleIds = ["Europe/London", "America/New_York", "Asia/Tokyo"];

    /// <summary>The example date used throughout: 15 January 2027, which is 2027-B01.</summary>
    public static NeravelDate ExampleDate { get; } = NeravelDate.FromDateOnly(new DateOnly(2027, 1, 15));

    /// <summary>The example time used throughout: 15:00, which is 62:50.</summary>
    public static NeravelTime ExampleTime { get; } = NeravelTime.FromTimeOnly(new TimeOnly(15, 0));

    /// <summary>The 31 December of a common and a leap year: 2027-Z15 and 2028-Z16.</summary>
    public static IReadOnlyList<DateDescription> YearEnds { get; } =
    [
        DateDescription.For(NeravelDate.FromDateOnly(new DateOnly(2027, 12, 31))),
        DateDescription.For(NeravelDate.FromDateOnly(new DateOnly(2028, 12, 31))),
    ];

    /// <summary>One of each Neravel unit beside its civil length.</summary>
    public static IReadOnlyList<UnitComparison> Units { get; } =
    [
        new("1 Neravel hour", Length(NeravelDuration.FromHours(1), TimeSpan.TicksPerMinute, "minutes")),
        new("1 Neravel minute", Length(NeravelDuration.FromMinutes(1), TimeSpan.TicksPerSecond, "seconds")),
        new("1 tick", Length(NeravelDuration.FromTicks(1), TimeSpan.TicksPerMillisecond, "milliseconds")),
    ];

    /// <summary>Familiar times of day and their Neravel readings: 06:00 is 25:00, and so on.</summary>
    public static IReadOnlyList<Landmark> Landmarks { get; } =
        new[] { new TimeOnly(6, 0), new TimeOnly(12, 0), new TimeOnly(15, 3), new TimeOnly(18, 0) }
            .Select(time => new Landmark(
                CivilText.ShortTime(time),
                NeravelTime.FromTimeOnly(time).ToString("h", System.Globalization.CultureInfo.InvariantCulture)))
            .ToArray();

    /// <summary>A 90-minute film in Neravel hours: "6.25".</summary>
    public static string FilmInNeravelHours { get; } =
        CivilText.Number(NeravelDuration.FromTimeSpan(TimeSpan.FromMinutes(90)).TotalHours);

    /// <summary>How the weekday of A01 moves on from 2027 to 2029.</summary>
    public static IReadOnlyList<NewYearExample> NewYears { get; } =
        Enumerable.Range(2027, 3)
            .Select(year => new NewYearExample(
                year,
                CivilText.Weekday(new NeravelDate(year, NeravelMonth.A, 1).DayOfWeek),
                NeravelDate.ThresholdDays(year)))
            .ToArray();

    /// <summary>The instant used for the time zone example: noon UTC on 15 January 2027.</summary>
    public static DateTimeOffset ZoneInstant { get; } = new(2027, 1, 15, 12, 0, 0, TimeSpan.Zero);

    /// <summary>Noon UTC on 15 January 2027 read in London, New York and Tokyo.</summary>
    public static IReadOnlyList<ZoneExample> ZoneExamples() =>
        ZoneExampleIds
            .Select(id => (Id: id, Zone: City.TryFindZone(id)))
            .Where(pair => pair.Zone is not null)
            .Select(pair =>
            {
                var row = WorldClockRow.For(ZoneInstant, pair.Zone!, City.DisplayName(pair.Id));
                return new ZoneExample(
                    row.Name,
                    row.Reading.Time.ToString("G", System.Globalization.CultureInfo.InvariantCulture),
                    CivilText.ShortTime(TimeOnly.FromDateTime(row.Civil.DateTime)));
            })
            .ToArray();

    private static string Length(NeravelDuration duration, long ticksPerUnit, string unit) =>
        CivilText.Number(duration.ToTimeSpan().Ticks / (decimal)ticksPerUnit) + " " + unit;
}
