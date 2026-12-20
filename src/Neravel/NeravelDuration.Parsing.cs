using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Neravel.Text;

namespace Neravel;

public readonly partial struct NeravelDuration : ISpanParsable<NeravelDuration>, IUtf8SpanParsable<NeravelDuration>
{
    /// <summary>Parses a duration in the <c>G</c> format, for example <c>6.25 nh</c>.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is null.</exception>
    /// <exception cref="FormatException">The text is not a valid duration in the <c>G</c> format.</exception>
    public static NeravelDuration Parse(string s)
    {
        ArgumentNullException.ThrowIfNull(s);
        return ParseCore(s.AsSpan());
    }

    /// <summary>Parses a duration in the <c>G</c> format, for example <c>6.25 nh</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is null.</exception>
    /// <exception cref="FormatException">The text is not a valid duration in the <c>G</c> format.</exception>
    public static NeravelDuration Parse(string s, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(s);
        return ParseCore(s.AsSpan());
    }

    /// <summary>Parses a duration in the <c>G</c> format, for example <c>6.25 nh</c>.</summary>
    /// <exception cref="FormatException">The text is not a valid duration in the <c>G</c> format.</exception>
    public static NeravelDuration Parse(ReadOnlySpan<char> s) => ParseCore(s);

    /// <summary>Parses a duration in the <c>G</c> format, for example <c>6.25 nh</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <exception cref="FormatException">The text is not a valid duration in the <c>G</c> format.</exception>
    public static NeravelDuration Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => ParseCore(s);

    /// <summary>Parses UTF-8 text in the <c>G</c> format, for example <c>6.25 nh</c>.</summary>
    /// <exception cref="FormatException">The text is not a valid duration in the <c>G</c> format.</exception>
    public static NeravelDuration Parse(ReadOnlySpan<byte> utf8Text) => ParseCore(utf8Text);

    /// <summary>Parses UTF-8 text in the <c>G</c> format, for example <c>6.25 nh</c>.</summary>
    /// <param name="utf8Text">The UTF-8 text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <exception cref="FormatException">The text is not a valid duration in the <c>G</c> format.</exception>
    public static NeravelDuration Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) => ParseCore(utf8Text);

    /// <summary>Tries to parse a duration in the <c>G</c> format, for example <c>6.25 nh</c>.</summary>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NeravelDuration result)
    {
        if (s is null)
        {
            result = default;
            return false;
        }

        return TryParseCore(s.AsSpan(), out result);
    }

    /// <summary>Tries to parse a duration in the <c>G</c> format, for example <c>6.25 nh</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <param name="result">The parsed duration, or the default value on failure.</param>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NeravelDuration result)
    {
        if (s is null)
        {
            result = default;
            return false;
        }

        return TryParseCore(s.AsSpan(), out result);
    }

    /// <summary>Tries to parse a duration in the <c>G</c> format, for example <c>6.25 nh</c>.</summary>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, out NeravelDuration result) => TryParseCore(s, out result);

    /// <summary>Tries to parse a duration in the <c>G</c> format, for example <c>6.25 nh</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <param name="result">The parsed duration, or the default value on failure.</param>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out NeravelDuration result) => TryParseCore(s, out result);

    /// <summary>Tries to parse UTF-8 text in the <c>G</c> format, for example <c>6.25 nh</c>.</summary>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, out NeravelDuration result) => TryParseCore(utf8Text, out result);

    /// <summary>Tries to parse UTF-8 text in the <c>G</c> format, for example <c>6.25 nh</c>.</summary>
    /// <param name="utf8Text">The UTF-8 text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <param name="result">The parsed duration, or the default value on failure.</param>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out NeravelDuration result) => TryParseCore(utf8Text, out result);

    /// <summary>
    /// Parses a duration in a standard format, as described for <see cref="ToString(string?)"/>.
    /// An empty format means <c>G</c>.
    /// </summary>
    /// <remarks>
    /// The number may have an optional minus sign and no more decimal places than the unit holds whole ticks:
    /// four for <c>G</c> and <c>P</c>, two for <c>m</c> and none for <c>t</c>.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> or <paramref name="format"/> is null.</exception>
    /// <exception cref="FormatException">The format is not valid, or the text does not match it or is out of range.</exception>
    public static NeravelDuration ParseExact(string s, string format)
    {
        ArgumentNullException.ThrowIfNull(s);
        ArgumentNullException.ThrowIfNull(format);
        return ParseExact(s.AsSpan(), format.AsSpan());
    }

    /// <summary>Parses a duration in a standard format. See <see cref="ParseExact(string, string)"/>.</summary>
    /// <exception cref="FormatException">The format is not valid, or the text does not match it or is out of range.</exception>
    public static NeravelDuration ParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format)
    {
        ParseStatus status = ParseExactCore(s, format, out NeravelDuration result);
        return status == ParseStatus.Success ? result : throw TextErrors.FromStatus(status, nameof(NeravelDuration));
    }

    /// <summary>Tries to parse a duration in a standard format. See <see cref="ParseExact(string, string)"/>.</summary>
    /// <returns><see langword="false"/> if the format is not valid or the text does not match it.</returns>
    public static bool TryParseExact([NotNullWhen(true)] string? s, [NotNullWhen(true)] string? format, out NeravelDuration result)
    {
        if (s is null || format is null)
        {
            result = default;
            return false;
        }

        return TryParseExact(s.AsSpan(), format.AsSpan(), out result);
    }

    /// <summary>Tries to parse a duration in a standard format. See <see cref="ParseExact(string, string)"/>.</summary>
    /// <returns><see langword="false"/> if the format is not valid or the text does not match it.</returns>
    public static bool TryParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, out NeravelDuration result) =>
        ParseExactCore(s, format, out result) == ParseStatus.Success;

    private static NeravelDuration ParseCore<TChar>(ReadOnlySpan<TChar> s)
        where TChar : unmanaged, IBinaryInteger<TChar> =>
        TryParseCore(s, out NeravelDuration result) ? result : throw TextErrors.InvalidText(nameof(NeravelDuration));

    private static bool TryParseCore<TChar>(ReadOnlySpan<TChar> s, out NeravelDuration result)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        bool parsed = DurationText.TryParse(s, 'G', out long ticks);
        result = new NeravelDuration(ticks);
        return parsed;
    }

    private static ParseStatus ParseExactCore(ReadOnlySpan<char> s, ReadOnlySpan<char> format, out NeravelDuration result)
    {
        result = default;
        char standard = format.IsEmpty ? 'G' : format[0];
        if (format.Length > 1 || !DurationText.IsStandardFormat(standard))
        {
            return ParseStatus.InvalidFormat;
        }

        if (!DurationText.TryParse(s, standard, out long ticks))
        {
            return ParseStatus.InvalidText;
        }

        result = new NeravelDuration(ticks);
        return ParseStatus.Success;
    }
}
