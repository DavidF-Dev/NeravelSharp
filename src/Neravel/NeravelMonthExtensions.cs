using System.Diagnostics.CodeAnalysis;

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

    // Named ParseName rather than Parse: Enum.Parse and Enum.TryParse would hide extension members of those names.
    extension(NeravelMonth)
    {
        /// <summary>Reads a month from its letter ("B") or spoken name ("Bernal"), ignoring ASCII case.</summary>
        /// <exception cref="ArgumentNullException"><paramref name="s"/> is null.</exception>
        /// <exception cref="FormatException"><paramref name="s"/> is not a month letter or name.</exception>
        public static NeravelMonth ParseName(string s)
        {
            ArgumentNullException.ThrowIfNull(s);
            return ParseName(s.AsSpan());
        }

        /// <summary>Reads a month from its letter ("B") or spoken name ("Bernal"), ignoring ASCII case.</summary>
        /// <exception cref="FormatException"><paramref name="s"/> is not a month letter or name.</exception>
        public static NeravelMonth ParseName(ReadOnlySpan<char> s)
        {
            if (!TryParseMonth(s, out NeravelMonth month))
            {
                throw new FormatException("The text is not a Neravel month letter (A to Z) or name (Aren to Zyra).");
            }

            return month;
        }

        /// <summary>Tries to read a month from its letter ("B") or spoken name ("Bernal"), ignoring ASCII case.</summary>
        /// <returns><see langword="true"/> if <paramref name="s"/> is a month letter or name.</returns>
        public static bool TryParseName([NotNullWhen(true)] string? s, out NeravelMonth result) =>
            TryParseMonth(s.AsSpan(), out result);

        /// <summary>Tries to read a month from its letter ("B") or spoken name ("Bernal"), ignoring ASCII case.</summary>
        /// <returns><see langword="true"/> if <paramref name="s"/> is a month letter or name.</returns>
        public static bool TryParseName(ReadOnlySpan<char> s, out NeravelMonth result) => TryParseMonth(s, out result);
    }

    private static bool TryParseMonth(ReadOnlySpan<char> s, out NeravelMonth month)
    {
        // Every letter and name starts with a distinct letter, so the first character picks the only candidate.
        int index = s.IsEmpty ? -1 : (s[0] | 0x20) - 'a';
        if ((uint)index < 26 && (s.Length == 1 || System.Text.Ascii.EqualsIgnoreCase(s, SpokenNames[index])))
        {
            month = (NeravelMonth)index;
            return true;
        }

        month = default;
        return false;
    }
}
