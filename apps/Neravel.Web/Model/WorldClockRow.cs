using System.Globalization;

namespace Neravel.Web.Model;

/// <summary>One row of the world clock: the same instant read in one zone.</summary>
public sealed record WorldClockRow
{
    private WorldClockRow(DateTimeOffset instant, TimeZoneInfo zone, string name, bool isHome)
    {
        Name = name;
        ZoneId = zone.Id;
        IsHome = isHome;
        Reading = NeravelDateTime.FromInstant(instant, zone);
        Civil = TimeZoneInfo.ConvertTime(instant, zone);
    }

    /// <summary>"Tokyo".</summary>
    public string Name { get; }

    /// <summary>"Asia/Tokyo".</summary>
    public string ZoneId { get; }

    /// <summary>Whether this row is the visitor's chosen zone.</summary>
    public bool IsHome { get; }

    /// <summary>The Neravel reading in the zone.</summary>
    public NeravelDateTime Reading { get; }

    /// <summary>The civil reading in the zone.</summary>
    public DateTimeOffset Civil { get; }

    /// <summary>"01B27".</summary>
    public string DateText => Reading.Date.ToString("d", CultureInfo.InvariantCulture);

    /// <summary>"87:50".</summary>
    public string TimeText => Reading.Time.ToString("h", CultureInfo.InvariantCulture);

    /// <summary>"Fri 15 Jan, 21:00".</summary>
    public string CivilReading =>
        Model.CivilText.ShortWeekday(Civil.DayOfWeek) + " " + Model.CivilText.ShortDate(DateOnly.FromDateTime(Civil.DateTime))
        + ", " + Model.CivilText.ShortTime(TimeOnly.FromDateTime(Civil.DateTime));

    /// <summary>Reads <paramref name="instant"/> in <paramref name="zone"/>.</summary>
    public static WorldClockRow For(DateTimeOffset instant, TimeZoneInfo zone, string name, bool isHome = false) =>
        new(instant, zone, name, isHome);
}
