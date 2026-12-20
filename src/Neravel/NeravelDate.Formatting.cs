using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text.Json.Serialization;
using Neravel.Serialization;
using Neravel.Text;

namespace Neravel;

[JsonConverter(typeof(NeravelDateJsonConverter))]
[TypeConverter(typeof(NeravelTypeConverter<NeravelDate>))]
public readonly partial struct NeravelDate : ISpanFormattable, IUtf8SpanFormattable
{
    /// <summary>Returns the date in the sortable <c>G</c> format, for example <c>2027-B01</c>.</summary>
    public override string ToString() => TextHelpers.ToString(this, default);

    /// <summary>Returns the date in a standard or custom format.</summary>
    /// <param name="format">
    /// A standard format: <c>G</c> or <c>s</c> (sortable, <c>2027-B01</c>; the default for null or empty),
    /// <c>d</c> (display, <c>01B27</c>) or <c>L</c> (month letter and name, <c>B · Bernal</c>).
    /// Or a custom pattern built from <c>yyyy</c> (four-digit year), <c>yy</c> (two-digit year), <c>M</c> (month letter),
    /// <c>MMMM</c> (spoken month name), <c>dd</c> (two-digit day) and <c>d</c> (day without padding).
    /// Text in single quotes and a character after a backslash are copied as they are, as is any character that is not
    /// an ASCII letter. Any other run of letters is invalid. A one-character format is always a standard format.
    /// </param>
    /// <exception cref="FormatException">The format is not valid.</exception>
    public string ToString(string? format) => TextHelpers.ToString(this, format);

    /// <summary>Returns the date in a standard or custom format. See <see cref="ToString(string?)"/>.</summary>
    /// <param name="format">The format.</param>
    /// <param name="formatProvider">Ignored: formatting is culture-invariant.</param>
    /// <exception cref="FormatException">The format is not valid.</exception>
    public string ToString(string? format, IFormatProvider? formatProvider) => TextHelpers.ToString(this, format);

    /// <summary>Tries to format the date into a span of characters. See <see cref="ToString(string?)"/> for the formats.</summary>
    /// <returns><see langword="false"/> if <paramref name="destination"/> is too small.</returns>
    /// <exception cref="FormatException">The format is not valid.</exception>
    [SuppressMessage("ApiDesign", "RS0026:Do not add multiple public overloads with optional parameters", Justification = "Matches the ISpanFormattable and IUtf8SpanFormattable shape used by the BCL date and time types.")]
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
    {
        if (format.Length > 1)
        {
            Deconstruct(out int year, out NeravelMonth month, out int day);
            return CustomPattern.TryFormat(format, PatternFields.Date, nameof(NeravelDate), year, month, day, 0, destination, out charsWritten);
        }

        return format is ['L']
            ? TryFormatMonthName(destination, out charsWritten)
            : TryFormatStandard(destination, out charsWritten, format);
    }

    /// <summary>Tries to format the date as UTF-8. See <see cref="ToString(string?)"/> for the formats.</summary>
    /// <returns><see langword="false"/> if <paramref name="utf8Destination"/> is too small.</returns>
    /// <exception cref="FormatException">The format is not valid.</exception>
    [SuppressMessage("ApiDesign", "RS0026:Do not add multiple public overloads with optional parameters", Justification = "Matches the ISpanFormattable and IUtf8SpanFormattable shape used by the BCL date and time types.")]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) =>
        format.Length > 1 || format is ['L']
            ? TextHelpers.TryFormatUtf8(this, utf8Destination, out bytesWritten, format)
            : TryFormatStandard(utf8Destination, out bytesWritten, format);

    private bool TryFormatStandard<TChar>(Span<TChar> destination, out int written, ReadOnlySpan<char> format)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        char standard = format.IsEmpty ? 'G' : format[0];
        int length = standard switch
        {
            'G' or 's' => DateText.SortableLength,
            'd' => DateText.DisplayLength,
            _ => throw TextErrors.InvalidFormat(nameof(NeravelDate)),
        };

        if (destination.Length < length)
        {
            written = 0;
            return false;
        }

        Deconstruct(out int year, out NeravelMonth month, out int day);
        if (standard == 'd')
        {
            DateText.WriteDisplay(destination, year, month, day);
        }
        else
        {
            DateText.WriteSortable(destination, year, month, day);
        }

        written = length;
        return true;
    }

    private bool TryFormatMonthName(Span<char> destination, out int charsWritten)
    {
        NeravelMonth month = Month;
        string name = NeravelMonthExtensions.GetSpokenNameUnchecked(month);
        int length = name.Length + 4;
        if (destination.Length < length)
        {
            charsWritten = 0;
            return false;
        }

        destination[0] = (char)('A' + (int)month);
        " \u00B7 ".CopyTo(destination[1..]);
        name.CopyTo(destination[4..]);
        charsWritten = length;
        return true;
    }
}
