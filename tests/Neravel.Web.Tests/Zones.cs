namespace Neravel.Web.Tests;

internal static class Zones
{
    public static TimeZoneInfo London { get; } = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

    public static TimeZoneInfo NewYork { get; } = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

    public static TimeZoneInfo Tokyo { get; } = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");

    /// <summary>15:00 on 15 January 2027 in London, which is UTC in winter: 2027-B01 625:000.</summary>
    public static DateTimeOffset ExampleInstant { get; } = new(2027, 1, 15, 15, 0, 0, TimeSpan.Zero);

    public static NeravelDate Date(int year, int month, int day) => NeravelDate.FromDateOnly(new DateOnly(year, month, day));
}
