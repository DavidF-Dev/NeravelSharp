namespace Neravel;

/// <summary>
/// A month of the Neravel calendar, lettered A to Z. Each month has 14 days.
/// Threshold days (Z15 and Z16) also carry the letter Z.
/// </summary>
/// <remarks>Values run from <see cref="A"/> = 0 to <see cref="Z"/> = 25.</remarks>
public enum NeravelMonth
{
    /// <summary>Month A, Aren.</summary>
    A,
    /// <summary>Month B, Bernal.</summary>
    B,
    /// <summary>Month C, Ciren.</summary>
    C,
    /// <summary>Month D, Doria.</summary>
    D,
    /// <summary>Month E, Elen.</summary>
    E,
    /// <summary>Month F, Faron.</summary>
    F,
    /// <summary>Month G, Galen.</summary>
    G,
    /// <summary>Month H, Havor.</summary>
    H,
    /// <summary>Month I, Ivara.</summary>
    I,
    /// <summary>Month J, Jorin.</summary>
    J,
    /// <summary>Month K, Kalen.</summary>
    K,
    /// <summary>Month L, Lyris.</summary>
    L,
    /// <summary>Month M, Meran.</summary>
    M,
    /// <summary>Month N, Nover.</summary>
    N,
    /// <summary>Month O, Orin.</summary>
    O,
    /// <summary>Month P, Peren.</summary>
    P,
    /// <summary>Month Q, Quorin.</summary>
    Q,
    /// <summary>Month R, Ravel.</summary>
    R,
    /// <summary>Month S, Seren.</summary>
    S,
    /// <summary>Month T, Taryn.</summary>
    T,
    /// <summary>Month U, Ulen.</summary>
    U,
    /// <summary>Month V, Verin.</summary>
    V,
    /// <summary>Month W, Wexel.</summary>
    W,
    /// <summary>Month X, Xyra.</summary>
    X,
    /// <summary>Month Y, Yorin.</summary>
    Y,
    /// <summary>Month Z, Zyra. Also the month of the threshold days.</summary>
    Z,
}
