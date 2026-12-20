using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Neravel.Text;

namespace Neravel;

public readonly partial struct NeravelDate : ISpanParsable<NeravelDate>, IUtf8SpanParsable<NeravelDate>
{
    /// <summary>Parses a date in the sortable <c>G</c> format, for example <c>2027-B01</c>.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is null.</exception>
    /// <exception cref="FormatException">The text is not a valid date in the <c>G</c> format.</exception>
    public static NeravelDate Parse(string s)
    {
        ArgumentNullException.ThrowIfNull(s);
        return ParseCore(s.AsSpan());
    }

    /// <summary>Parses a date in the sortable <c>G</c> format, for example <c>2027-B01</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is null.</exception>
    /// <exception cref="FormatException">The text is not a valid date in the <c>G</c> format.</exception>
    public static NeravelDate Parse(string s, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(s);
        return ParseCore(s.AsSpan());
    }

    /// <summary>Parses a date in the sortable <c>G</c> format, for example <c>2027-B01</c>.</summary>
    /// <exception cref="FormatException">The text is not a valid date in the <c>G</c> format.</exception>
    public static NeravelDate Parse(ReadOnlySpan<char> s) => ParseCore(s);

    /// <summary>Parses a date in the sortable <c>G</c> format, for example <c>2027-B01</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <exception cref="FormatException">The text is not a valid date in the <c>G</c> format.</exception>
    public static NeravelDate Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => ParseCore(s);

    /// <summary>Parses UTF-8 text in the sortable <c>G</c> format, for example <c>2027-B01</c>.</summary>
    /// <exception cref="FormatException">The text is not a valid date in the <c>G</c> format.</exception>
    public static NeravelDate Parse(ReadOnlySpan<byte> utf8Text) => ParseCore(utf8Text);

    /// <summary>Parses UTF-8 text in the sortable <c>G</c> format, for example <c>2027-B01</c>.</summary>
    /// <param name="utf8Text">The UTF-8 text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <exception cref="FormatException">The text is not a valid date in the <c>G</c> format.</exception>
    public static NeravelDate Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) => ParseCore(utf8Text);

    /// <summary>Tries to parse a date in the sortable <c>G</c> format, for example <c>2027-B01</c>.</summary>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out NeravelDate result)
    {
        if (s is null)
        {
            result = default;
            return false;
        }

        return TryParseCore(s.AsSpan(), out result);
    }

    /// <summary>Tries to parse a date in the sortable <c>G</c> format, for example <c>2027-B01</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <param name="result">The parsed date, or the default value on failure.</param>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out NeravelDate result)
    {
        if (s is null)
        {
            result = default;
            return false;
        }

        return TryParseCore(s.AsSpan(), out result);
    }

    /// <summary>Tries to parse a date in the sortable <c>G</c> format, for example <c>2027-B01</c>.</summary>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, out NeravelDate result) => TryParseCore(s, out result);

    /// <summary>Tries to parse a date in the sortable <c>G</c> format, for example <c>2027-B01</c>.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <param name="result">The parsed date, or the default value on failure.</param>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out NeravelDate result) => TryParseCore(s, out result);

    /// <summary>Tries to parse UTF-8 text in the sortable <c>G</c> format, for example <c>2027-B01</c>.</summary>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, out NeravelDate result) => TryParseCore(utf8Text, out result);

    /// <summary>Tries to parse UTF-8 text in the sortable <c>G</c> format, for example <c>2027-B01</c>.</summary>
    /// <param name="utf8Text">The UTF-8 text to parse.</param>
    /// <param name="provider">Ignored: parsing is culture-invariant.</param>
    /// <param name="result">The parsed date, or the default value on failure.</param>
    /// <returns><see langword="true"/> if the text was parsed.</returns>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out NeravelDate result) => TryParseCore(utf8Text, out result);

    /// <summary>
    /// Parses a date in a standard or custom format, as described for <see cref="ToString(string?)"/>.
    /// An empty format means <c>G</c>.
    /// </summary>
    /// <remarks>
    /// The <c>L</c> format cannot be parsed. A custom pattern must contain a year, a month and a day.
    /// For a format with a two-digit year and no four-digit year (including <c>d</c>), use
    /// <see cref="ParseExact(string, string, int)"/>.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> or <paramref name="format"/> is null.</exception>
    /// <exception cref="FormatException">The format is not valid, or the text does not match it.</exception>
    public static NeravelDate ParseExact(string s, string format)
    {
        ArgumentNullException.ThrowIfNull(s);
        ArgumentNullException.ThrowIfNull(format);
        return ParseExact(s.AsSpan(), format.AsSpan());
    }

    /// <summary>Parses a date in a standard or custom format. See <see cref="ParseExact(string, string)"/>.</summary>
    /// <exception cref="FormatException">The format is not valid, or the text does not match it.</exception>
    public static NeravelDate ParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format)
    {
        ParseStatus status = ParseExactCore(s, format, 0, out NeravelDate result);
        return status == ParseStatus.Success ? result : throw TextErrors.FromStatus(status, nameof(NeravelDate));
    }

    /// <summary>Parses a date in a standard or custom format that may have a two-digit year.</summary>
    /// <param name="s">The text to parse.</param>
    /// <param name="format">The format. See <see cref="ParseExact(string, string)"/>.</param>
    /// <param name="twoDigitYearMax">
    /// The last year of the hundred-year span that a two-digit year falls in. With 2049, <c>50</c> is 1950 and <c>49</c> is 2049.
    /// Ignored when the format has a four-digit year.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> or <paramref name="format"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="twoDigitYearMax"/> is outside 1 to 9999.</exception>
    /// <exception cref="FormatException">The format is not valid, or the text does not match it.</exception>
    public static NeravelDate ParseExact(string s, string format, int twoDigitYearMax)
    {
        ArgumentNullException.ThrowIfNull(s);
        ArgumentNullException.ThrowIfNull(format);
        return ParseExact(s.AsSpan(), format.AsSpan(), twoDigitYearMax);
    }

    /// <summary>Parses a date in a standard or custom format that may have a two-digit year. See <see cref="ParseExact(string, string, int)"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="twoDigitYearMax"/> is outside 1 to 9999.</exception>
    /// <exception cref="FormatException">The format is not valid, or the text does not match it.</exception>
    public static NeravelDate ParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, int twoDigitYearMax)
    {
        ThrowHelper.ThrowIfYearInvalid(twoDigitYearMax);
        ParseStatus status = ParseExactCore(s, format, twoDigitYearMax, out NeravelDate result);
        return status == ParseStatus.Success ? result : throw TextErrors.FromStatus(status, nameof(NeravelDate));
    }

    /// <summary>Tries to parse a date in a standard or custom format. See <see cref="ParseExact(string, string)"/>.</summary>
    /// <returns><see langword="false"/> if the format is not valid or the text does not match it.</returns>
    public static bool TryParseExact([NotNullWhen(true)] string? s, [NotNullWhen(true)] string? format, out NeravelDate result)
    {
        if (s is null || format is null)
        {
            result = default;
            return false;
        }

        return TryParseExact(s.AsSpan(), format.AsSpan(), out result);
    }

    /// <summary>Tries to parse a date in a standard or custom format. See <see cref="ParseExact(string, string)"/>.</summary>
    /// <returns><see langword="false"/> if the format is not valid or the text does not match it.</returns>
    public static bool TryParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, out NeravelDate result) =>
        ParseExactCore(s, format, 0, out result) == ParseStatus.Success;

    /// <summary>Tries to parse a date in a format that may have a two-digit year. See <see cref="ParseExact(string, string, int)"/>.</summary>
    /// <returns><see langword="false"/> if the format is not valid or the text does not match it.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="twoDigitYearMax"/> is outside 1 to 9999.</exception>
    public static bool TryParseExact([NotNullWhen(true)] string? s, [NotNullWhen(true)] string? format, int twoDigitYearMax, out NeravelDate result)
    {
        if (s is null || format is null)
        {
            ThrowHelper.ThrowIfYearInvalid(twoDigitYearMax);
            result = default;
            return false;
        }

        return TryParseExact(s.AsSpan(), format.AsSpan(), twoDigitYearMax, out result);
    }

    /// <summary>Tries to parse a date in a format that may have a two-digit year. See <see cref="ParseExact(string, string, int)"/>.</summary>
    /// <returns><see langword="false"/> if the format is not valid or the text does not match it.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="twoDigitYearMax"/> is outside 1 to 9999.</exception>
    public static bool TryParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, int twoDigitYearMax, out NeravelDate result)
    {
        ThrowHelper.ThrowIfYearInvalid(twoDigitYearMax);
        return ParseExactCore(s, format, twoDigitYearMax, out result) == ParseStatus.Success;
    }

    private static NeravelDate ParseCore<TChar>(ReadOnlySpan<TChar> s)
        where TChar : unmanaged, IBinaryInteger<TChar> =>
        TryParseCore(s, out NeravelDate result) ? result : throw TextErrors.InvalidText(nameof(NeravelDate));

    private static bool TryParseCore<TChar>(ReadOnlySpan<TChar> s, out NeravelDate result)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        bool parsed = DateText.TryParseSortable(s, out int dayNumber);
        result = new NeravelDate(dayNumber);
        return parsed;
    }

    // twoDigitYearMax is zero when the caller gave no century rule.
    private static ParseStatus ParseExactCore(ReadOnlySpan<char> s, ReadOnlySpan<char> format, int twoDigitYearMax, out NeravelDate result)
    {
        result = default;
        int dayNumber;
        if (format.Length <= 1)
        {
            switch (format.IsEmpty ? 'G' : format[0])
            {
                case 'G' or 's':
                    if (!DateText.TryParseSortable(s, out dayNumber))
                    {
                        return ParseStatus.InvalidText;
                    }

                    break;
                case 'd':
                    if (twoDigitYearMax == 0)
                    {
                        return ParseStatus.CenturyRequired;
                    }

                    if (!DateText.TryParseDisplay(s, twoDigitYearMax, out dayNumber))
                    {
                        return ParseStatus.InvalidText;
                    }

                    break;
                default:
                    return ParseStatus.InvalidFormat;
            }
        }
        else
        {
            ParseStatus status = CustomPattern.TryParse(s, format, PatternFields.Date, twoDigitYearMax, out int year, out int month, out int day, out _);
            if (status != ParseStatus.Success)
            {
                return status;
            }

            if (!DateText.TryGetDayNumber(year, month, day, out dayNumber))
            {
                return ParseStatus.InvalidText;
            }
        }

        result = new NeravelDate(dayNumber);
        return ParseStatus.Success;
    }
}
