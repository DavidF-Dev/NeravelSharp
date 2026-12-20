using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text.Json.Serialization;
using Neravel.Serialization;
using Neravel.Text;

namespace Neravel;

[JsonConverter(typeof(NeravelDurationJsonConverter))]
[TypeConverter(typeof(NeravelTypeConverter<NeravelDuration>))]
public readonly partial struct NeravelDuration : ISpanFormattable, IUtf8SpanFormattable
{
    /// <summary>Returns the duration in Neravel hours, in the <c>G</c> format, for example <c>6.25 nh</c>.</summary>
    public override string ToString() => TextHelpers.ToString(this, default);

    /// <summary>Returns the duration in a standard format.</summary>
    /// <param name="format">
    /// One of the standard formats, shown for 62,500 ticks: <c>G</c> (Neravel hours, <c>6.25 nh</c>; the default for null or empty),
    /// <c>m</c> (Neravel minutes, <c>625 nmin</c>), <c>t</c> (ticks, <c>62500 ticks</c>) or <c>P</c> (share of a day, <c>6.25%</c>).
    /// Each is the shortest exact decimal, with a leading minus sign when negative. Durations have no custom patterns.
    /// </param>
    /// <exception cref="FormatException">The format is not valid.</exception>
    public string ToString(string? format) => TextHelpers.ToString(this, format);

    /// <summary>Returns the duration in a standard format. See <see cref="ToString(string?)"/>.</summary>
    /// <param name="format">The format.</param>
    /// <param name="formatProvider">Ignored: formatting is culture-invariant.</param>
    /// <exception cref="FormatException">The format is not valid.</exception>
    public string ToString(string? format, IFormatProvider? formatProvider) => TextHelpers.ToString(this, format);

    /// <summary>Tries to format the duration into a span of characters. See <see cref="ToString(string?)"/> for the formats.</summary>
    /// <returns><see langword="false"/> if <paramref name="destination"/> is too small.</returns>
    /// <exception cref="FormatException">The format is not valid.</exception>
    [SuppressMessage("ApiDesign", "RS0026:Do not add multiple public overloads with optional parameters", Justification = "Matches the ISpanFormattable and IUtf8SpanFormattable shape used by the BCL date and time types.")]
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) =>
        TryFormatCore(destination, out charsWritten, format);

    /// <summary>Tries to format the duration as UTF-8. See <see cref="ToString(string?)"/> for the formats.</summary>
    /// <returns><see langword="false"/> if <paramref name="utf8Destination"/> is too small.</returns>
    /// <exception cref="FormatException">The format is not valid.</exception>
    [SuppressMessage("ApiDesign", "RS0026:Do not add multiple public overloads with optional parameters", Justification = "Matches the ISpanFormattable and IUtf8SpanFormattable shape used by the BCL date and time types.")]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) =>
        TryFormatCore(utf8Destination, out bytesWritten, format);

    private bool TryFormatCore<TChar>(Span<TChar> destination, out int written, ReadOnlySpan<char> format)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        char standard = format.IsEmpty ? 'G' : format[0];
        if (format.Length > 1 || !DurationText.IsStandardFormat(standard))
        {
            throw TextErrors.InvalidFormat(nameof(NeravelDuration));
        }

        return DurationText.TryFormat(destination, out written, _ticks, standard);
    }
}
