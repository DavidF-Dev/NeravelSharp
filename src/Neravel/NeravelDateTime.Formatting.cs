using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text.Json.Serialization;
using Neravel.Serialization;
using Neravel.Text;

namespace Neravel;

[JsonConverter(typeof(NeravelDateTimeJsonConverter))]
[TypeConverter(typeof(NeravelTypeConverter<NeravelDateTime>))]
public readonly partial struct NeravelDateTime : ISpanFormattable, IUtf8SpanFormattable
{
    private const int SortableLength = DateText.SortableLength + 1 + TimeText.GeneralLength;
    private const int DisplayLength = DateText.DisplayLength + 1 + TimeText.GeneralLength;

    /// <summary>Returns the value in the sortable <c>G</c> format, for example <c>2027-B01 500:000</c>.</summary>
    public override string ToString() => TextHelpers.ToString(this, default);

    /// <summary>Returns the value in a standard or custom format.</summary>
    /// <param name="format">
    /// A standard format: <c>G</c> or <c>s</c> (sortable, <c>2027-B01 500:000</c>; the default for null or empty)
    /// or <c>d</c> (display date, <c>01B27 500:000</c>).
    /// Or a custom pattern built from the date tokens <c>yyyy</c>, <c>yy</c>, <c>M</c>, <c>MMMM</c>, <c>dd</c> and <c>d</c>
    /// (see <see cref="NeravelDate.ToString(string?)"/>) and the time tokens <c>hh</c>, <c>mm</c> and <c>tt</c>
    /// (see <see cref="NeravelTime.ToString(string?)"/>). A one-character format is always a standard format.
    /// </param>
    /// <exception cref="FormatException">The format is not valid.</exception>
    public string ToString(string? format) => TextHelpers.ToString(this, format);

    /// <summary>Returns the value in a standard or custom format. See <see cref="ToString(string?)"/>.</summary>
    /// <param name="format">The format.</param>
    /// <param name="formatProvider">Ignored: formatting is culture-invariant.</param>
    /// <exception cref="FormatException">The format is not valid.</exception>
    public string ToString(string? format, IFormatProvider? formatProvider) => TextHelpers.ToString(this, format);

    /// <summary>Tries to format the value into a span of characters. See <see cref="ToString(string?)"/> for the formats.</summary>
    /// <returns><see langword="false"/> if <paramref name="destination"/> is too small.</returns>
    /// <exception cref="FormatException">The format is not valid.</exception>
    [SuppressMessage("ApiDesign", "RS0026:Do not add multiple public overloads with optional parameters", Justification = "Matches the ISpanFormattable and IUtf8SpanFormattable shape used by the BCL date and time types.")]
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
    {
        if (format.Length > 1)
        {
            Date.Deconstruct(out int year, out NeravelMonth month, out int day);
            return CustomPattern.TryFormat(format, PatternFields.DateTime, nameof(NeravelDateTime), year, month, day, TickOfDay, destination, out charsWritten);
        }

        return TryFormatStandard(destination, out charsWritten, format);
    }

    /// <summary>Tries to format the value as UTF-8. See <see cref="ToString(string?)"/> for the formats.</summary>
    /// <returns><see langword="false"/> if <paramref name="utf8Destination"/> is too small.</returns>
    /// <exception cref="FormatException">The format is not valid.</exception>
    [SuppressMessage("ApiDesign", "RS0026:Do not add multiple public overloads with optional parameters", Justification = "Matches the ISpanFormattable and IUtf8SpanFormattable shape used by the BCL date and time types.")]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) =>
        format.Length > 1
            ? TextHelpers.TryFormatUtf8(this, utf8Destination, out bytesWritten, format)
            : TryFormatStandard(utf8Destination, out bytesWritten, format);

    private bool TryFormatStandard<TChar>(Span<TChar> destination, out int written, ReadOnlySpan<char> format)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        char standard = format.IsEmpty ? 'G' : format[0];
        int length = standard switch
        {
            'G' or 's' => SortableLength,
            'd' => DisplayLength,
            _ => throw TextErrors.InvalidFormat(nameof(NeravelDateTime)),
        };

        if (destination.Length < length)
        {
            written = 0;
            return false;
        }

        Date.Deconstruct(out int year, out NeravelMonth month, out int day);
        int dateLength;
        if (standard == 'd')
        {
            DateText.WriteDisplay(destination, year, month, day);
            dateLength = DateText.DisplayLength;
        }
        else
        {
            DateText.WriteSortable(destination, year, month, day);
            dateLength = DateText.SortableLength;
        }

        destination[dateLength] = TextHelpers.Ascii<TChar>(' ');
        TimeText.Write(destination[(dateLength + 1)..], TickOfDay, 'G');
        written = length;
        return true;
    }
}
