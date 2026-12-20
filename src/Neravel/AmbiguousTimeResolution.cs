namespace Neravel;

/// <summary>How to resolve a local reading that occurs twice because the clocks went back.</summary>
public enum AmbiguousTimeResolution
{
    /// <summary>Use the first occurrence, the earlier instant.</summary>
    Earlier,

    /// <summary>Use the second occurrence, the later instant.</summary>
    Later,

    /// <summary>Throw a <see cref="LocalTimeResolutionException"/>.</summary>
    Throw,
}
