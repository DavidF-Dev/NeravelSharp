using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text.Json.Serialization;
using Neravel.Serialization;
using Neravel.Text;

namespace Neravel;

[JsonConverter(typeof(NeravelTimeJsonConverter))]
[TypeConverter(typeof(NeravelTypeConverter<NeravelTime>))]
public readonly partial struct NeravelTime : ISpanFormattable, IUtf8SpanFormattable
{
    /// <summary>Returns the time in the <c>G</c> format, for example <c>625:000</c>.</summary>
    public override string ToString() => TextHelpers.ToString(this, default);

    /// <summary>Returns the time in a standard or custom format.</summary>
    /// <param name="format">
    /// A standard format, shown for tick 625,000: <c>G</c> (<c>625:000</c>; the default for null or empty),
    /// <c>P</c> (percent, truncated to two decimals, <c>62.50%</c>), <c>h</c> (hours and minutes, <c>62:50</c>),
    /// <c>H</c> (hours, minutes and ticks, <c>62:50:00</c>) or <c>R</c> (raw tick of the day, <c>625000</c>).
    /// Or a custom pattern built from <c>hh</c> (Neravel hours), <c>mm</c> (Neravel minutes) and <c>tt</c>
    /// (ticks within the minute), each two digits. Text in single quotes and a character after a backslash are
    /// copied as they are, as is any character that is not an ASCII letter. Any other run of letters is invalid.
    /// A one-character format is always a standard format.
    /// </param>
    /// <exception cref="FormatException">The format is not valid.</exception>
    public string ToString(string? format) => TextHelpers.ToString(this, format);

    /// <summary>Returns the time in a standard or custom format. See <see cref="ToString(string?)"/>.</summary>
    /// <param name="format">The format.</param>
    /// <param name="formatProvider">Ignored: formatting is culture-invariant.</param>
    /// <exception cref="FormatException">The format is not valid.</exception>
    public string ToString(string? format, IFormatProvider? formatProvider) => TextHelpers.ToString(this, format);

    /// <summary>Tries to format the time into a span of characters. See <see cref="ToString(string?)"/> for the formats.</summary>
    /// <returns><see langword="false"/> if <paramref name="destination"/> is too small.</returns>
    /// <exception cref="FormatException">The format is not valid.</exception>
    [SuppressMessage("ApiDesign", "RS0026:Do not add multiple public overloads with optional parameters", Justification = "Matches the ISpanFormattable and IUtf8SpanFormattable shape used by the BCL date and time types.")]
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) =>
        format.Length > 1
            ? CustomPattern.TryFormat(format, PatternFields.Time, nameof(NeravelTime), 1, NeravelMonth.A, 1, _tickOfDay, destination, out charsWritten)
            : TryFormatStandard(destination, out charsWritten, format);

    /// <summary>Tries to format the time as UTF-8. See <see cref="ToString(string?)"/> for the formats.</summary>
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
        if (!TimeText.IsStandardFormat(standard))
        {
            throw TextErrors.InvalidFormat(nameof(NeravelTime));
        }

        int length = TimeText.GetLength(standard);
        if (destination.Length < length)
        {
            written = 0;
            return false;
        }

        TimeText.Write(destination, _tickOfDay, standard);
        written = length;
        return true;
    }
}
