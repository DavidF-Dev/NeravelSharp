using System.ComponentModel;
using System.Text;
using System.Text.Json;

namespace Neravel.Tests.Formatting;

public class NeravelMonthPairFormattingTests
{
    [Theory]
    [InlineData(2027, 1, "2027-A+B")]
    [InlineData(2027, 13, "2027-Y+Z")]
    [InlineData(1, 1, "0001-A+B")]
    [InlineData(9999, 13, "9999-Y+Z")]
    public void ToString_UsesSortableForm(int year, int number, string expected)
    {
        var pair = new NeravelMonthPair(year, number);

        Assert.Equal(expected, pair.ToString());
        Assert.Equal(expected, pair.ToString("G"));
        Assert.Equal(expected, pair.ToString(""));
        Assert.Equal(pair, NeravelMonthPair.Parse(expected));
        Assert.Equal(pair, NeravelMonthPair.Parse(Encoding.UTF8.GetBytes(expected)));
    }

    [Fact]
    public void FormatAndParse_RoundTripEverySupportedPair()
    {
        Span<char> chars = stackalloc char[16];
        Span<byte> bytes = stackalloc byte[16];
        for (NeravelMonthPair pair = NeravelMonthPair.MinValue; ; pair = pair.AddPairs(1))
        {
            Assert.True(pair.TryFormat(chars, out int charsWritten));
            Assert.True(pair.TryFormat(bytes, out int bytesWritten));
            Assert.True(NeravelMonthPair.TryParse(chars[..charsWritten], out NeravelMonthPair fromChars));
            Assert.True(NeravelMonthPair.TryParse(bytes[..bytesWritten], out NeravelMonthPair fromBytes));
            Assert.Equal(pair, fromChars);
            Assert.Equal(pair, fromBytes);
            if (pair == NeravelMonthPair.MaxValue)
            {
                break;
            }
        }
    }

    [Theory]
    [InlineData("2027-B+C")]
    [InlineData("2027-A+C")]
    [InlineData("2027-a+b")]
    [InlineData("2027-AB")]
    [InlineData("2027-A-B")]
    [InlineData("0000-A+B")]
    [InlineData("10000-A+B")]
    [InlineData("27-A+B")]
    [InlineData(" 2027-A+B")]
    [InlineData("2027-Y+Z ")]
    [InlineData("")]
    public void TryParse_InvalidText_Fails(string text)
    {
        Assert.False(NeravelMonthPair.TryParse(text, out _));
        Assert.Throws<FormatException>(() => NeravelMonthPair.Parse(text));
    }

    [Fact]
    public void TryParse_Null_Fails()
    {
        Assert.False(NeravelMonthPair.TryParse((string?)null, out _));
        Assert.Throws<ArgumentNullException>(() => NeravelMonthPair.Parse((string)null!));
    }

    [Fact]
    public void Format_OtherThanG_Throws()
    {
        var pair = new NeravelMonthPair(2027, 1);

        Assert.Throws<FormatException>(() => pair.ToString("d"));
        Assert.Throws<FormatException>(() => pair.ToString("yyyy"));
    }

    [Fact]
    public void TryFormat_DestinationTooSmall_ReturnsFalse()
    {
        var pair = new NeravelMonthPair(2027, 1);

        Assert.False(pair.TryFormat(new char[7], out int charsWritten));
        Assert.Equal(0, charsWritten);
        Assert.False(pair.TryFormat(new byte[7], out int bytesWritten));
        Assert.Equal(0, bytesWritten);
    }

    [Fact]
    public void Json_RoundTripsAsValueAndKey()
    {
        var pair = new NeravelMonthPair(2027, 2);
        var totals = new Dictionary<NeravelMonthPair, int> { [pair] = 20 };

        // The default encoder escapes '+'; the text is still the G form.
        Assert.Equal("\"2027-C\\u002BD\"", JsonSerializer.Serialize(pair));
        Assert.Equal(pair, JsonSerializer.Deserialize<NeravelMonthPair>(JsonSerializer.Serialize(pair)));
        Assert.Equal(pair, JsonSerializer.Deserialize<NeravelMonthPair>("\"2027-C+D\""));
        Assert.Equal("{\"2027-C\\u002BD\":20}", JsonSerializer.Serialize(totals));
        Assert.Equal(totals, JsonSerializer.Deserialize<Dictionary<NeravelMonthPair, int>>("{\"2027-C+D\":20}"));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<NeravelMonthPair>("\"2027-B+C\""));
    }

    [Fact]
    public void TypeConverter_ConvertsToAndFromString()
    {
        TypeConverter converter = TypeDescriptor.GetConverter(typeof(NeravelMonthPair));

        Assert.Equal(new NeravelMonthPair(2027, 13), converter.ConvertFromInvariantString(" 2027-Y+Z "));
        Assert.Equal("2027-Y+Z", converter.ConvertToInvariantString(new NeravelMonthPair(2027, 13)));
    }
}
