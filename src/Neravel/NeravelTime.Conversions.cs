namespace Neravel;

public readonly partial struct NeravelTime
{
    /// <summary>Converts a <see cref="TimeOnly"/>. Floors to the tick, losing up to 86.4 ms.</summary>
    public static explicit operator NeravelTime(TimeOnly time) => FromTimeOnly(time);

    /// <summary>Converts to a <see cref="TimeOnly"/> at the start of the tick. The conversion is exact.</summary>
    public static explicit operator TimeOnly(NeravelTime time) => time.ToTimeOnly();
}
