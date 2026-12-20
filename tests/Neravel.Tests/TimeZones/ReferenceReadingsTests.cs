namespace Neravel.Tests.TimeZones;

public class ReferenceReadingsTests
{
    [Fact]
    public void ReferenceData_CoversEveryZone()
    {
        Assert.Equal(1854, ReferenceReading.All.Count);
        Assert.Equal(
            ["America/New_York", "Asia/Kolkata", "Asia/Tokyo", "Australia/Sydney", "Europe/Madrid", "UTC"],
            ReferenceReading.All.Select(r => r.Zone).Distinct().Order(StringComparer.Ordinal));
    }

    [Fact]
    public void FromInstant_EveryReferenceReading_MatchesDateAndTick()
    {
        var failures = new List<string>();
        foreach (ReferenceReading reading in ReferenceReading.All)
        {
            var actual = NeravelDateTime.FromInstant(reading.Instant, TimeZoneInfo.FindSystemTimeZoneById(reading.Zone));
            if (actual.Year != reading.Year || actual.Month != reading.Month || actual.Day != reading.Day || actual.TickOfDay != reading.TickOfDay)
            {
                failures.Add($"{reading}: expected {reading.Year}-{reading.Month}{reading.Day:00} {reading.TickOfDay}, got {actual.Year}-{actual.Month}{actual.Day:00} {actual.TickOfDay}");
            }
        }

        Assert.Empty(failures);
    }

    [Fact]
    public void ToInstant_EveryReferenceReading_ReturnsStartOfTickThatReadsTheSame()
    {
        var failures = new List<string>();
        foreach (ReferenceReading reading in ReferenceReading.All)
        {
            TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(reading.Zone);
            var local = NeravelDateTime.FromInstant(reading.Instant, zone);
            DateTimeOffset earlier = local.ToInstant(zone, AmbiguousTimeResolution.Earlier);
            DateTimeOffset later = local.ToInstant(zone, AmbiguousTimeResolution.Later);

            // The original instant lies in the tick that starts at one of the two occurrences.
            bool inEarlier = IsWithinTick(reading.Instant, earlier);
            bool inLater = IsWithinTick(reading.Instant, later);
            if (NeravelDateTime.FromInstant(earlier, zone) != local
                || NeravelDateTime.FromInstant(later, zone) != local
                || !(inEarlier || inLater))
            {
                failures.Add($"{reading}: resolved to {earlier:O} / {later:O}");
            }
        }

        Assert.Empty(failures);
    }

    private static bool IsWithinTick(DateTimeOffset instant, DateTimeOffset tickStart)
    {
        long elapsed = instant.UtcTicks - tickStart.UtcTicks;
        return elapsed >= 0 && elapsed < NeravelDuration.BclTicksPerTick;
    }
}
