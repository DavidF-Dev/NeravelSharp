using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Neravel.Serialization;

// Converts a Neravel value to and from its G format, for configuration binding and designers.
internal sealed class NeravelTypeConverter<T> : TypeConverter
    where T : struct, ISpanParsable<T>, ISpanFormattable
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override bool CanConvertTo(ITypeDescriptorContext? context, [NotNullWhen(true)] Type? destinationType) =>
        destinationType == typeof(string) || base.CanConvertTo(context, destinationType);

    // Surrounding whitespace is ignored, as the framework's own converters do.
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value) =>
        value is string text ? T.Parse(text.AsSpan().Trim(), null) : base.ConvertFrom(context, culture, value);

    public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType) =>
        destinationType == typeof(string) && value is T neravelValue
            ? neravelValue.ToString(null, null)
            : base.ConvertTo(context, culture, value, destinationType);
}
