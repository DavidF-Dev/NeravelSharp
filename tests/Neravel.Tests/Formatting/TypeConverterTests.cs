using System.ComponentModel;

namespace Neravel.Tests.Formatting;

public class TypeConverterTests
{
    public static TheoryData<Type, string> GForms => new()
    {
        { typeof(NeravelDate), "2027-B01" },
        { typeof(NeravelTime), "625:000" },
        { typeof(NeravelDateTime), "2027-B01 500:000" },
        { typeof(NeravelDuration), "6.25 nh" },
    };

    [Theory]
    [MemberData(nameof(GForms))]
    public void Converter_RoundTripsGForm(Type type, string text)
    {
        TypeConverter converter = TypeDescriptor.GetConverter(type);

        Assert.True(converter.CanConvertFrom(typeof(string)));
        Assert.True(converter.CanConvertTo(typeof(string)));
        object? value = converter.ConvertFromInvariantString(text);
        Assert.IsType(type, value);
        Assert.Equal(text, converter.ConvertToInvariantString(value));
    }

    [Theory]
    [MemberData(nameof(GForms))]
    public void Converter_TrimsWhitespace(Type type, string text)
    {
        TypeConverter converter = TypeDescriptor.GetConverter(type);

        Assert.Equal(converter.ConvertFromInvariantString(text), converter.ConvertFromInvariantString($"  {text}\t"));
    }

    [Theory]
    [InlineData(typeof(NeravelDate))]
    [InlineData(typeof(NeravelTime))]
    [InlineData(typeof(NeravelDateTime))]
    [InlineData(typeof(NeravelDuration))]
    public void Converter_InvalidText_ThrowsFormatException(Type type)
    {
        TypeConverter converter = TypeDescriptor.GetConverter(type);

        Assert.Throws<FormatException>(() => converter.ConvertFromInvariantString("not a value"));
    }

    [Fact]
    public void Converter_UnsupportedSource_ThrowsNotSupported()
    {
        TypeConverter converter = TypeDescriptor.GetConverter(typeof(NeravelDate));

        Assert.False(converter.CanConvertFrom(typeof(int)));
        Assert.Throws<NotSupportedException>(() => converter.ConvertFrom(42));
    }
}
