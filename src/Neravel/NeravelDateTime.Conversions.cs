namespace Neravel;

public readonly partial struct NeravelDateTime
{
    /// <summary>
    /// Converts a <see cref="DateTime"/> using its date and time as shown, whatever its <see cref="DateTime.Kind"/>.
    /// Floors to the tick, losing up to 86.4 ms.
    /// </summary>
    public static explicit operator NeravelDateTime(DateTime dateTime) => FromDateTime(dateTime);

    /// <summary>
    /// Converts to a <see cref="DateTime"/> of kind <see cref="DateTimeKind.Unspecified"/> at the start of the tick.
    /// The conversion is exact.
    /// </summary>
    public static explicit operator DateTime(NeravelDateTime dateTime) => dateTime.ToDateTime();
}
