namespace Neravel;

/// <summary>Letters and spoken names for <see cref="NeravelMonth"/>.</summary>
public static class NeravelMonthExtensions
{
    private static readonly string[] SpokenNames =
    [
        "Aren", "Bernal", "Ciren", "Doria", "Elen", "Faron", "Galen", "Havor", "Ivara",
        "Jorin", "Kalen", "Lyris", "Meran", "Nover", "Orin", "Peren", "Quorin", "Ravel",
        "Seren", "Taryn", "Ulen", "Verin", "Wexel", "Xyra", "Yorin", "Zyra",
    ];

    /// <summary>Gets the month's letter, 'A' to 'Z'.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="month"/> is not a defined month.</exception>
    public static char GetLetter(this NeravelMonth month)
    {
        ThrowHelper.ThrowIfInvalid(month);
        return (char)('A' + (int)month);
    }

    /// <summary>Gets the month's spoken name, "Aren" to "Zyra".</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="month"/> is not a defined month.</exception>
    public static string GetSpokenName(this NeravelMonth month)
    {
        ThrowHelper.ThrowIfInvalid(month);
        return SpokenNames[(int)month];
    }

    internal static string GetSpokenNameUnchecked(NeravelMonth month) => SpokenNames[(int)month];
}
