using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Neravel.Text;

namespace Neravel;

public readonly partial struct NeravelTime : ISpanParsable<NeravelTime>, IUtf8SpanParsable<NeravelTime>
{
    /// <summary>Parses a time in the <c>G</c> format, for example <c>625:000</c>.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is null.</exception>
    /// <exception cref="FormatException">The text is not a valid time in the <c>G</c> format.</exception>
    public static NeravelTime Parse(string s)
    {
        ArgumentNullException.ThrowIfNull(s);
        return ParseCore(s.AsSpan());
    }

    /// <summary>Parses a time in the <c>G</c> format, for example <c>625:000</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is null.</exception>
    /// <exception cref="FormatException">The text is not a valid time in the <c>G</c> format.</exception>
    public static NeravelTime Parse(string s, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(s);
        return ParseCore(s.AsSpan());
    }

    /// <summary>Parses a time in the <c>G</c> format, for example <c>625:000</c>.</summary>
    /// <exception cref="FormatException">The text is not a valid time in the <c>G</c> format.</exception>
    public static NeravelTime Parse(ReadOnlySpan<char> s) => ParseCore(s);

    /// <summary>Parses a time in the <c>G</c> format, for example <c>625:000</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <exception cref="FormatException">The text is not a valid time in the <c>G</c> format.</exception>
    public static NeravelTime Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => ParseCore(s);

    /// <summary>Parses UTF-8 text in the <c>G</c> format, for example <c>625:000</c>.</summary>
    /// <exception cref="FormatException">The text is not a valid time in the <c>G</c> format.</exception>
    public static NeravelTime Parse(ReadOnlySpan<byte> utf8Text) => ParseCore(utf8Text);

    /// <summary>Parses UTF-8 text in the <c>G</c> format, for example <c>625:000</c>.</summary>
    /// <param name="utf8Text">The UTF-8 text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <exception cref="FormatException">The text is not a valid time in the <c>G</c> format.</exception>
    public static NeravelTime Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) => ParseCore(utf8Text);

    /// <summary>Tries to parse a time in the <c>G</c> format, for example <c>625:000</c>.</summary>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NeravelTime result)
    {
        if (s is null)
        {
            result = default;
            return false;
        }

        return TryParseCore(s.AsSpan(), out result);
    }

    /// <summary>Tries to parse a time in the <c>G</c> format, for example <c>625:000</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <param name="result">The parsed time, or the default value on failure.</param>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NeravelTime result)
    {
        if (s is null)
        {
            result = default;
            return false;
        }

        return TryParseCore(s.AsSpan(), out result);
    }

    /// <summary>Tries to parse a time in the <c>G</c> format, for example <c>625:000</c>.</summary>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, out NeravelTime result) => TryParseCore(s, out result);

    /// <summary>Tries to parse a time in the <c>G</c> format, for example <c>625:000</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <param name="result">The parsed time, or the default value on failure.</param>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out NeravelTime result) => TryParseCore(s, out result);

    /// <summary>Tries to parse UTF-8 text in the <c>G</c> format, for example <c>625:000</c>.</summary>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, out NeravelTime result) => TryParseCore(utf8Text, out result);

    /// <summary>Tries to parse UTF-8 text in the <c>G</c> format, for example <c>625:000</c>.</summary>
    /// <param name="utf8Text">The UTF-8 text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <param name="result">The parsed time, or the default value on failure.</param>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out NeravelTime result) => TryParseCore(utf8Text, out result);

    /// <summary>
    /// Parses a time in a standard or custom format, as described for <see cref="ToString(string?)"/>.
    /// An empty format means <c>G</c>.
    /// </summary>
    /// <remarks>
    /// Formats without ticks (<c>P</c> and <c>h</c>) give the first tick of that Neravel minute: <c>62.50%</c> is 625,000.
    /// A custom pattern treats missing hours, minutes or ticks as zero.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> or <paramref name="format"/> is null.</exception>
    /// <exception cref="FormatException">The format is not valid, or the text does not match it.</exception>
    public static NeravelTime ParseExact(string s, string format)
    {
        ArgumentNullException.ThrowIfNull(s);
        ArgumentNullException.ThrowIfNull(format);
        return ParseExact(s.AsSpan(), format.AsSpan());
    }

    /// <summary>Parses a time in a standard or custom format. See <see cref="ParseExact(string, string)"/>.</summary>
    /// <exception cref="FormatException">The format is not valid, or the text does not match it.</exception>
    public static NeravelTime ParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format)
    {
        ParseStatus status = ParseExactCore(s, format, out NeravelTime result);
        return status == ParseStatus.Success ? result : throw TextErrors.FromStatus(status, nameof(NeravelTime));
    }

    /// <summary>Tries to parse a time in a standard or custom format. See <see cref="ParseExact(string, string)"/>.</summary>
    /// <returns><see langword="false"/> if the format is not valid or the text does not match it.</returns>
    public static bool TryParseExact([NotNullWhen(true)] string? s, [NotNullWhen(true)] string? format, out NeravelTime result)
    {
        if (s is null || format is null)
        {
            result = default;
            return false;
        }

        return TryParseExact(s.AsSpan(), format.AsSpan(), out result);
    }

    /// <summary>Tries to parse a time in a standard or custom format. See <see cref="ParseExact(string, string)"/>.</summary>
    /// <returns><see langword="false"/> if the format is not valid or the text does not match it.</returns>
    public static bool TryParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, out NeravelTime result) =>
        ParseExactCore(s, format, out result) == ParseStatus.Success;

    private static NeravelTime ParseCore<TChar>(ReadOnlySpan<TChar> s)
        where TChar : unmanaged, IBinaryInteger<TChar> =>
        TryParseCore(s, out NeravelTime result) ? result : throw TextErrors.InvalidText(nameof(NeravelTime));

    private static bool TryParseCore<TChar>(ReadOnlySpan<TChar> s, out NeravelTime result)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        bool parsed = TimeText.TryParse(s, 'G', out int tickOfDay);
        result = new NeravelTime(tickOfDay);
        return parsed;
    }

    private static ParseStatus ParseExactCore(ReadOnlySpan<char> s, ReadOnlySpan<char> format, out NeravelTime result)
    {
        result = default;
        int tickOfDay;
        if (format.Length <= 1)
        {
            char standard = format.IsEmpty ? 'G' : format[0];
            if (!TimeText.IsStandardFormat(standard))
            {
                return ParseStatus.InvalidFormat;
            }

            if (!TimeText.TryParse(s, standard, out tickOfDay))
            {
                return ParseStatus.InvalidText;
            }
        }
        else
        {
            ParseStatus status = CustomPattern.TryParse(s, format, PatternFields.Time, 0, out _, out _, out _, out tickOfDay);
            if (status != ParseStatus.Success)
            {
                return status;
            }
        }

        result = new NeravelTime(tickOfDay);
        return ParseStatus.Success;
    }
}
