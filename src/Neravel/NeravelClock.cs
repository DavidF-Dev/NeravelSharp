namespace Neravel;

/// <summary>Reads the current Neravel date and time in a time zone.</summary>
/// <remarks>Built on <see cref="TimeProvider"/>, so tests can supply a fake clock.</remarks>
public sealed class NeravelClock
{
    private readonly TimeProvider _timeProvider;

    /// <summary>Creates a clock that reads the given time provider in the given zone.</summary>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public NeravelClock(TimeProvider timeProvider, TimeZoneInfo zone)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        ArgumentNullException.ThrowIfNull(zone);
        _timeProvider = timeProvider;
        Zone = zone;
    }

    /// <summary>Gets a clock that reads the system time in the local time zone.</summary>
    /// <remarks>The local zone is captured when this clock is first used.</remarks>
    public static NeravelClock System { get; } = new(TimeProvider.System, TimeZoneInfo.Local);

    /// <summary>Gets the time zone of the readings.</summary>
    public TimeZoneInfo Zone { get; }

    /// <summary>Gets the current local date and time, floored to the tick.</summary>
    public NeravelDateTime Now => NeravelDateTime.FromInstant(_timeProvider.GetUtcNow(), Zone);

    /// <summary>Gets the current local date.</summary>
    /// <remarks>Each property reads the clock afresh. To get a date and time from the same moment, read <see cref="Now"/> once.</remarks>
    public NeravelDate Today => Now.Date;

    /// <summary>Gets the current local time of day, floored to the tick.</summary>
    public NeravelTime TimeOfDay => Now.Time;
}
