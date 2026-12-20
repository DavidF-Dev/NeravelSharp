namespace Neravel;

/// <summary>How to resolve a local reading that never occurs because the clocks went forward.</summary>
public enum SkippedTimeResolution
{
    /// <summary>
    /// Interpret the reading with the offset in force before the gap, so the result reads
    /// later by the length of the gap.
    /// </summary>
    ShiftForward,

    /// <summary>Throw a <see cref="LocalTimeResolutionException"/>.</summary>
    Throw,
}
