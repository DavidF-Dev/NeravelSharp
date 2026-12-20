using System.Globalization;

namespace Neravel;

/// <summary>
/// The exception thrown when a local reading cannot be resolved to a single instant in a time zone,
/// because the clocks skipped it or repeated it.
/// </summary>
public class LocalTimeResolutionException : Exception
{
    /// <summary>Initializes a new instance with a default message.</summary>
    public LocalTimeResolutionException()
        : base("The local time cannot be resolved to a single instant.")
    {
    }

    /// <summary>Initializes a new instance with the given message.</summary>
    public LocalTimeResolutionException(string? message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance with the given message and inner exception.</summary>
    public LocalTimeResolutionException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance for a reading that is skipped or repeated in a zone.</summary>
    /// <param name="localDateTime">The local reading.</param>
    /// <param name="zone">The time zone.</param>
    /// <param name="isSkippedTime"><see langword="true"/> if the reading is skipped; <see langword="false"/> if it is repeated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="zone"/> is <see langword="null"/>.</exception>
    public LocalTimeResolutionException(NeravelDateTime localDateTime, TimeZoneInfo zone, bool isSkippedTime)
        : base(CreateMessage(localDateTime, zone, isSkippedTime))
    {
        LocalDateTime = localDateTime;
        Zone = zone;
        IsSkippedTime = isSkippedTime;
    }

    /// <summary>Gets the local reading that could not be resolved.</summary>
    public NeravelDateTime LocalDateTime { get; }

    /// <summary>Gets the time zone, or <see langword="null"/> if none was given.</summary>
    public TimeZoneInfo? Zone { get; }

    /// <summary>
    /// Gets whether the reading was skipped (a gap, clocks forward) rather than repeated
    /// (a fold, clocks back).
    /// </summary>
    public bool IsSkippedTime { get; }

    private static string CreateMessage(NeravelDateTime localDateTime, TimeZoneInfo zone, bool isSkippedTime)
    {
        ArgumentNullException.ThrowIfNull(zone);
        string civil = localDateTime.ToDateTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff", CultureInfo.InvariantCulture);
        return isSkippedTime
            ? $"The local time {civil} does not occur in time zone '{zone.Id}' because the clocks went forward."
            : $"The local time {civil} occurs twice in time zone '{zone.Id}' because the clocks went back.";
    }
}
