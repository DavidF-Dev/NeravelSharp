namespace Neravel;

public readonly partial struct NeravelDate
{
    /// <summary>Converts a <see cref="DateOnly"/>. The conversion is exact.</summary>
    public static explicit operator NeravelDate(DateOnly date) => FromDateOnly(date);

    /// <summary>Converts to a <see cref="DateOnly"/>. The conversion is exact.</summary>
    public static explicit operator DateOnly(NeravelDate date) => date.ToDateOnly();
}
