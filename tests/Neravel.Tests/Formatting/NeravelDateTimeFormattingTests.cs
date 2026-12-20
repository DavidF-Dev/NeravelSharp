using System.Text;

namespace Neravel.Tests.Formatting;

public class NeravelDateTimeFormattingTests
{
    private static readonly NeravelDateTime Noon = NeravelDateTime.FromDateTime(new DateTime(2027, 1, 15, 12, 0, 0));

    [Fact]
    public void StandardFormats_GiveDesignExamples()
    {
        Assert.Equal("2027-B01 500:000", Noon.ToString());
        Assert.Equal("2027-B01 500:000", Noon.ToString("G"));
        Assert.Equal("2027-B01 500:000", Noon.ToString("s"));
        Assert.Equal("01B27 500:000", Noon.ToString("d"));
        Assert.Equal("2027-B01 500:000", Noon.ToString(null, null));
    }

    [Fact]
    public void MinAndMaxValues_Format()
    {
        Assert.Equal("0001-A01 000:000", NeravelDateTime.MinValue.ToString());
        Assert.Equal("9999-Z15 999:999", NeravelDateTime.MaxValue.ToString());
        Assert.Equal(NeravelDateTime.MaxValue, NeravelDateTime.Parse("9999-Z15 999:999"));
    }

    [Theory]
    [InlineData("yyyy-M-dd hh:mm:tt", "2027-B-01 50:00:00")]
    [InlineData("d MMMM yyyy, hh:mm", "1 Bernal 2027, 50:00")]
    [InlineData("ddMyy hh:mm", "01B27 50:00")]
    public void CustomPattern_AcceptsDateAndTimeTokens(string format, string expected)
    {
        Assert.Equal(expected, Noon.ToString(format));
        Assert.Equal(Noon, NeravelDateTime.ParseExact(expected, format, 2049));
    }

    [Theory]
    [InlineData("x")]
    [InlineData("L")]
    [InlineData("P")]
    [InlineData("yyyy-M-dd HH")]
    [InlineData("yyyy-MM-dd")]
    public void InvalidFormat_Throws(string format)
    {
        Assert.Throws<FormatException>(() => Noon.ToString(format));
        Assert.Throws<FormatException>(() => Noon.TryFormat(new byte[64], out _, format));
        Assert.Throws<FormatException>(() => NeravelDateTime.ParseExact("2027-B01 500:000", format));
    }

    [Theory]
    [InlineData("G", 16)]
    [InlineData("d", 13)]
    [InlineData("yyyy-M-dd hh:mm:tt", 18)]
    public void TryFormat_DestinationTooSmall_ReturnsFalse(string format, int length)
    {
        Assert.False(Noon.TryFormat(new char[length - 1], out int written, format));
        Assert.Equal(0, written);
        Assert.False(Noon.TryFormat(new byte[length - 1], out written, format));
        Assert.Equal(0, written);
        Assert.True(Noon.TryFormat(new byte[length], out written, format));
        Assert.Equal(length, written);
    }

    [Fact]
    public void Parse_GeneralForm_AllOverloads()
    {
        const string text = "2027-B01 500:000";
        byte[] utf8 = Encoding.UTF8.GetBytes(text);

        Assert.Equal(Noon, NeravelDateTime.Parse(text));
        Assert.Equal(Noon, NeravelDateTime.Parse(text, null));
        Assert.Equal(Noon, NeravelDateTime.Parse(text.AsSpan()));
        Assert.Equal(Noon, NeravelDateTime.Parse(utf8));
        Assert.Equal(Noon, NeravelDateTime.Parse(utf8, null));
        Assert.True(NeravelDateTime.TryParse(utf8, out NeravelDateTime parsed));
        Assert.Equal(Noon, parsed);
        Assert.Equal(Noon, NeravelDateTime.ParseExact(text, "s"));
    }

    [Theory]
    [InlineData("2027-B01T500:000")]
    [InlineData("2027-B01  500:000")]
    [InlineData("2027-B01 500:00")]
    [InlineData("2027-Z16 000:000")]
    [InlineData("2028-Z16 000:00a")]
    [InlineData("2027-B01")]
    [InlineData("01B27 500:000")]
    [InlineData("")]
    public void Parse_InvalidText_Fails(string text)
    {
        Assert.False(NeravelDateTime.TryParse(text, out _));
        Assert.False(NeravelDateTime.TryParse(Encoding.UTF8.GetBytes(text), out _));
        Assert.Throws<FormatException>(() => NeravelDateTime.Parse(text));
    }

    [Fact]
    public void ParseExactDisplay_NeedsCentury()
    {
        Assert.Throws<FormatException>(() => NeravelDateTime.ParseExact("01B27 500:000", "d"));
        Assert.False(NeravelDateTime.TryParseExact("01B27 500:000", "d", out _));
        Assert.Equal(Noon, NeravelDateTime.ParseExact("01B27 500:000", "d", 2049));
        Assert.True(NeravelDateTime.TryParseExact("01B27 500:000", "d", 2049, out NeravelDateTime parsed));
        Assert.Equal(Noon, parsed);
        Assert.False(NeravelDateTime.TryParseExact("01B27T500:000", "d", 2049, out _));
    }

    [Fact]
    public void ParseExact_CustomPatternWithoutTime_GivesMidnight()
    {
        NeravelDateTime value = NeravelDateTime.ParseExact("2028-Z16", "yyyy-Mdd");

        Assert.Equal(new NeravelDateTime(new NeravelDate(2028, NeravelMonth.Z, 16), NeravelTime.Midnight), value);
    }

    [Fact]
    public void ParseExact_CustomPatternWithoutDate_Throws()
    {
        Assert.Throws<FormatException>(() => NeravelDateTime.ParseExact("50:00", "hh:mm"));
    }

    [Fact]
    public void Formats_RoundTripAcrossRange()
    {
        Random random = new(20_270_115);
        long maxTicks = NeravelDateTime.MaxValue.Date.DayNumber * NeravelDuration.TicksPerDay;
        Span<byte> bytes = stackalloc byte[32];
        for (int i = 0; i < 20_000; i++)
        {
            NeravelDateTime value = NeravelDateTime.MinValue + NeravelDuration.FromTicks(random.NextInt64(maxTicks + NeravelDuration.TicksPerDay));
            string text = value.ToString();

            Assert.Equal(value, NeravelDateTime.Parse(text));
            Assert.True(value.TryFormat(bytes, out int written));
            Assert.Equal(value, NeravelDateTime.Parse(bytes[..written]));
            Assert.Equal(value, NeravelDateTime.ParseExact(value.ToString("d"), "d", (value.Year / 100 * 100) + 99));
            Assert.Equal(value, NeravelDateTime.ParseExact(value.ToString("yyyy M d hh mm tt"), "yyyy M d hh mm tt"));
        }
    }

    [Fact]
    public void SortableText_OrdersAsValues()
    {
        Random random = new(42);
        NeravelDateTime[] values = new NeravelDateTime[2_000];
        for (int i = 0; i < values.Length; i++)
        {
            values[i] = NeravelDateTime.MinValue + NeravelDuration.FromTicks(random.NextInt64(3_652_059L * NeravelDuration.TicksPerDay));
        }

        string[] texts = [.. values.Order().Select(value => value.ToString())];

        Assert.Equal(texts.Order(StringComparer.Ordinal), texts);
    }

    [Fact]
    public void ReferenceReadings_ParseAsDateAndTime()
    {
        foreach (ReferenceReading reading in ReferenceReading.Load())
        {
            string text = reading.Date + " " + reading.Time;
            NeravelDateTime value = NeravelDateTime.Parse(text);

            Assert.Equal(text, value.ToString());
            Assert.Equal(reading.Tick, value.TickOfDay);
        }
    }
}
