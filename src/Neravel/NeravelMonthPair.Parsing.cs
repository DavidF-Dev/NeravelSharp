using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Neravel.Text;

namespace Neravel;

public readonly partial struct NeravelMonthPair : ISpanParsable<NeravelMonthPair>, IUtf8SpanParsable<NeravelMonthPair>
{
    /// <summary>Parses a pair in the <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is null.</exception>
    /// <exception cref="FormatException">The text is not a valid pair in the <c>G</c> format.</exception>
    public static NeravelMonthPair Parse(string s)
    {
        ArgumentNullException.ThrowIfNull(s);
        return ParseCore(s.AsSpan());
    }

    /// <summary>Parses a pair in the <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is null.</exception>
    /// <exception cref="FormatException">The text is not a valid pair in the <c>G</c> format.</exception>
    public static NeravelMonthPair Parse(string s, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(s);
        return ParseCore(s.AsSpan());
    }

    /// <summary>Parses a pair in the <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    /// <exception cref="FormatException">The text is not a valid pair in the <c>G</c> format.</exception>
    public static NeravelMonthPair Parse(ReadOnlySpan<char> s) => ParseCore(s);

    /// <summary>Parses a pair in the <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <exception cref="FormatException">The text is not a valid pair in the <c>G</c> format.</exception>
    public static NeravelMonthPair Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => ParseCore(s);

    /// <summary>Parses UTF-8 text in the <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    /// <exception cref="FormatException">The text is not a valid pair in the <c>G</c> format.</exception>
    public static NeravelMonthPair Parse(ReadOnlySpan<byte> utf8Text) => ParseCore(utf8Text);

    /// <summary>Parses UTF-8 text in the <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    /// <param name="utf8Text">The UTF-8 text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <exception cref="FormatException">The text is not a valid pair in the <c>G</c> format.</exception>
    public static NeravelMonthPair Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) => ParseCore(utf8Text);

    /// <summary>Tries to parse a pair in the <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NeravelMonthPair result)
    {
        if (s is null)
        {
            result = default;
            return false;
        }

        return TryParseText(s.AsSpan(), out result);
    }

    /// <summary>Tries to parse a pair in the <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <param name="result">The parsed pair, or the default value on failure.</param>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NeravelMonthPair result) => TryParse(s, out result);

    /// <summary>Tries to parse a pair in the <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, out NeravelMonthPair result) => TryParseText(s, out result);

    /// <summary>Tries to parse a pair in the <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <param name="result">The parsed pair, or the default value on failure.</param>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out NeravelMonthPair result) => TryParseText(s, out result);

    /// <summary>Tries to parse UTF-8 text in the <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, out NeravelMonthPair result) => TryParseText(utf8Text, out result);

    /// <summary>Tries to parse UTF-8 text in the <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    /// <param name="utf8Text">The UTF-8 text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <param name="result">The parsed pair, or the default value on failure.</param>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out NeravelMonthPair result) => TryParseText(utf8Text, out result);

    private static NeravelMonthPair ParseCore<TChar>(ReadOnlySpan<TChar> s)
        where TChar : unmanaged, IBinaryInteger<TChar> =>
        TryParseText(s, out NeravelMonthPair result) ? result : throw TextErrors.InvalidText(nameof(NeravelMonthPair));
}
