namespace Neravel.Web.Model;

/// <summary>A city offered in the time zone and world clock pickers.</summary>
/// <param name="Name">"New York".</param>
/// <param name="ZoneId">The IANA time zone ID: "America/New_York".</param>
public sealed record City(string Name, string ZoneId)
{
    /// <summary>The curated cities, roughly west to east.</summary>
    public static IReadOnlyList<City> All { get; } =
    [
        new("Honolulu", "Pacific/Honolulu"),
        new("Los Angeles", "America/Los_Angeles"),
        new("Denver", "America/Denver"),
        new("Chicago", "America/Chicago"),
        new("New York", "America/New_York"),
        new("São Paulo", "America/Sao_Paulo"),
        new("Reykjavík", "Atlantic/Reykjavik"),
        new("UTC", "Etc/UTC"),
        new("London", "Europe/London"),
        new("Lagos", "Africa/Lagos"),
        new("Paris", "Europe/Paris"),
        new("Berlin", "Europe/Berlin"),
        new("Cairo", "Africa/Cairo"),
        new("Johannesburg", "Africa/Johannesburg"),
        new("Moscow", "Europe/Moscow"),
        new("Dubai", "Asia/Dubai"),
        new("Mumbai", "Asia/Kolkata"),
        new("Singapore", "Asia/Singapore"),
        new("Shanghai", "Asia/Shanghai"),
        new("Tokyo", "Asia/Tokyo"),
        new("Sydney", "Australia/Sydney"),
        new("Auckland", "Pacific/Auckland"),
    ];

    /// <summary>The cities the world clock shows before the visitor changes it.</summary>
    public static IReadOnlyList<string> DefaultWorldZoneIds { get; } = ["Europe/London", "America/New_York", "Asia/Tokyo"];

    /// <summary>The curated city for <paramref name="zoneId"/>, or null.</summary>
    public static City? Find(string? zoneId) =>
        All.FirstOrDefault(city => string.Equals(city.ZoneId, zoneId, StringComparison.Ordinal));

    /// <summary>
    /// A readable name for a zone: the city name if curated, otherwise the last part of the ID
    /// with underscores as spaces ("America/Argentina/Buenos_Aires" gives "Buenos Aires").
    /// </summary>
    public static string DisplayName(string zoneId)
    {
        if (Find(zoneId) is { } city)
        {
            return city.Name;
        }

        int slash = zoneId.LastIndexOf('/');
        return zoneId[(slash + 1)..].Replace('_', ' ');
    }

    /// <summary>Finds a zone by ID without throwing; null if the platform does not know it.</summary>
    public static TimeZoneInfo? TryFindZone(string? zoneId)
    {
        if (string.IsNullOrWhiteSpace(zoneId))
        {
            return null;
        }

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(zoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            return null;
        }
        catch (InvalidTimeZoneException)
        {
            return null;
        }
    }
}
