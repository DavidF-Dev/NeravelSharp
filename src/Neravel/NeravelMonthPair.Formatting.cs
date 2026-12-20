using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text.Json.Serialization;
using Neravel.Serialization;
using Neravel.Text;

namespace Neravel;

[JsonConverter(typeof(NeravelMonthPairJsonConverter))]
[TypeConverter(typeof(NeravelTypeConverter<NeravelMonthPair>))]
public readonly partial struct NeravelMonthPair : ISpanFormattable, IUtf8SpanFormattable
{
    private const int TextLength = 8;

    /// <summary>Returns the pair in the sortable <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    public override string ToString() => TextHelpers.ToString(this, default);

    /// <summary>Returns the pair in the <c>G</c> format, for example <c>2027-A+B</c>.</summary>
    /// <param name="format"><c>G</c>, or null or empty. Pairs have no other formats.</param>
    /// <exception cref="FormatException">The format is not valid.</exception>
    public string ToString(string? format) => TextHelpers.ToString(this, format);

    /// <summary>Returns the pair in the <c>G</c> format. See <see cref="ToString(string?)"/>.</summary>
    /// <param name="format">The format.</param>
    /// <param name="formatProvider">Ignored: formatting is culture-invariant.</param>
    /// <exception cref="FormatException">The format is not valid.</exception>
    public string ToString(string? format, IFormatProvider? formatProvider) => TextHelpers.ToString(this, format);

    /// <summary>Tries to format the pair into a span of characters. See <see cref="ToString(string?)"/>.</summary>
    /// <returns><see langword="false"/> if <paramref name="destination"/> is too small.</returns>
    /// <exception cref="FormatException">The format is not valid.</exception>
    [SuppressMessage("ApiDesign", "RS0026:Do not add multiple public overloads with optional parameters", Justification = "Matches the ISpanFormattable and IUtf8SpanFormattable shape used by the BCL date and time types.")]
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) =>
        TryFormatCore(destination, out charsWritten, format);

    /// <summary>Tries to format the pair as UTF-8. See <see cref="ToString(string?)"/>.</summary>
    /// <returns><see langword="false"/> if <paramref name="utf8Destination"/> is too small.</returns>
    /// <exception cref="FormatException">The format is not valid.</exception>
    [SuppressMessage("ApiDesign", "RS0026:Do not add multiple public overloads with optional parameters", Justification = "Matches the ISpanFormattable and IUtf8SpanFormattable shape used by the BCL date and time types.")]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) =>
        TryFormatCore(utf8Destination, out bytesWritten, format);

    private bool TryFormatCore<TChar>(Span<TChar> destination, out int written, ReadOnlySpan<char> format)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        if (!format.IsEmpty && format is not ['G'])
        {
            throw TextErrors.InvalidFormat(nameof(NeravelMonthPair));
        }

        if (destination.Length < TextLength)
        {
            written = 0;
            return false;
        }

        TextHelpers.WriteDigits(destination, Year, 4);
        destination[4] = TextHelpers.Ascii<TChar>('-');
        destination[5] = TextHelpers.MonthLetter<TChar>(FirstMonth);
        destination[6] = TextHelpers.Ascii<TChar>('+');
        destination[7] = TextHelpers.MonthLetter<TChar>(SecondMonth);
        written = TextLength;
        return true;
    }

    // Reads yyyy-X+Y, where X is the first month of a pair and Y the month after it.
    private static bool TryParseText<TChar>(ReadOnlySpan<TChar> text, out NeravelMonthPair result)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        result = default;
        if (text.Length != TextLength
            || !TextHelpers.TryReadDigits(text[..4], out int year)
            || year is < 1 or > 9999
            || !TextHelpers.IsAscii(text[4], '-')
            || !TextHelpers.IsAscii(text[6], '+'))
        {
            return false;
        }

        int first = TextHelpers.ReadMonthLetter(text[5]);
        int second = TextHelpers.ReadMonthLetter(text[7]);
        if (first < 0 || first % 2 != 0 || second != first + 1)
        {
            return false;
        }

        result = FromIndexUnchecked(((year - 1) * PairsPerYear) + (first / 2));
        return true;
    }
}
