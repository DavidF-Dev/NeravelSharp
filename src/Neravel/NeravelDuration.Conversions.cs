namespace Neravel;

public readonly partial struct NeravelDuration
{
    /// <summary>Converts a <see cref="TimeSpan"/>. Truncates toward zero to whole ticks, losing up to 86.4 ms.</summary>
    public static explicit operator NeravelDuration(TimeSpan timeSpan) => FromTimeSpan(timeSpan);

    /// <summary>Converts to a <see cref="TimeSpan"/>. The conversion is exact.</summary>
    /// <exception cref="OverflowException">The duration is outside the range of <see cref="TimeSpan"/>.</exception>
    public static explicit operator TimeSpan(NeravelDuration duration) => duration.ToTimeSpan();
}
