namespace Neravel;

/// <summary>Extension methods that convert .NET date and time values to Neravel values.</summary>
public static class NeravelExtensions
{
    /// <summary>
    /// Converts a <see cref="DateTime"/> using its date and time as shown, whatever its <see cref="DateTime.Kind"/>.
    /// Floors to the tick.
    /// </summary>
    public static NeravelDateTime ToNeravel(this DateTime dateTime) => NeravelDateTime.FromDateTime(dateTime);

    /// <summary>
    /// Treats a <see cref="DateTime"/> as an instant and gets its local reading in a time zone. Floors to the tick.
    /// </summary>
    /// <exception cref="ArgumentException">The <see cref="DateTime.Kind"/> is <see cref="DateTimeKind.Unspecified"/>.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="zone"/> is <see langword="null"/>.</exception>
    public static NeravelDateTime ToNeravel(this DateTime dateTime, TimeZoneInfo zone)
    {
        if (dateTime.Kind == DateTimeKind.Unspecified)
        {
            throw new ArgumentException(
                "The DateTime must have a Kind of Utc or Local to be treated as an instant.",
                nameof(dateTime));
        }

        ArgumentNullException.ThrowIfNull(zone);
        return NeravelDateTime.FromInstant(new DateTimeOffset(dateTime), zone);
    }

    /// <summary>Converts a <see cref="DateTimeOffset"/> using its date and time as shown at its own offset. Floors to the tick.</summary>
    public static NeravelDateTime ToNeravel(this DateTimeOffset dateTimeOffset) =>
        NeravelDateTime.FromDateTime(dateTimeOffset.DateTime);

    /// <summary>Gets the local reading of an instant in a time zone. Floors to the tick.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="zone"/> is <see langword="null"/>.</exception>
    public static NeravelDateTime ToNeravel(this DateTimeOffset dateTimeOffset, TimeZoneInfo zone) =>
        NeravelDateTime.FromInstant(dateTimeOffset, zone);

    /// <summary>Converts a <see cref="DateOnly"/>. The conversion is exact.</summary>
    public static NeravelDate ToNeravel(this DateOnly date) => NeravelDate.FromDateOnly(date);

    /// <summary>Converts a <see cref="TimeOnly"/>. Floors to the tick.</summary>
    public static NeravelTime ToNeravel(this TimeOnly time) => NeravelTime.FromTimeOnly(time);

    /// <summary>Converts a <see cref="TimeSpan"/>. Truncates toward zero to whole ticks.</summary>
    public static NeravelDuration ToNeravelDuration(this TimeSpan timeSpan) => NeravelDuration.FromTimeSpan(timeSpan);
}
