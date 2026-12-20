using System.Text;

namespace Neravel.Tests.Formatting;

public class NeravelTimeFormattingTests
{
    [Theory]
    [InlineData(625_000, "625:000", "62.50%", "62:50", "62:50:00", "625000")]
    [InlineData(627_083, "627:083", "62.70%", "62:70", "62:70:83", "627083")]
    [InlineData(500_000, "500:000", "50.00%", "50:00", "50:00:00", "500000")]
    [InlineData(0, "000:000", "00.00%", "00:00", "00:00:00", "000000")]
    [InlineData(999_999, "999:999", "99.99%", "99:99", "99:99:99", "999999")]
    [InlineData(1, "000:001", "00.00%", "00:00", "00:00:01", "000001")]
    public void StandardFormats_PunctuateTheSixDigits(int tickOfDay, string general, string percent, string hoursMinutes, string hoursMinutesTicks, string raw)
    {
        NeravelTime time = NeravelTime.FromTickOfDay(tickOfDay);

        Assert.Equal(general, time.ToString());
        Assert.Equal(general, time.ToString("G"));
        Assert.Equal(general, time.ToString(string.Empty));
        Assert.Equal(percent, time.ToString("P"));
        Assert.Equal(hoursMinutes, time.ToString("h"));
        Assert.Equal(hoursMinutesTicks, time.ToString("H"));
        Assert.Equal(raw, time.ToString("R"));
    }

    [Fact]
    public void CivilTime1503_Is627083()
    {
        NeravelTime time = NeravelTime.FromTimeOnly(new TimeOnly(15, 3));

        Assert.Equal("627:083", time.ToString());
        Assert.Equal("62.70%", time.ToString("P"));
    }

    [Fact]
    public void PercentFormat_Truncates()
    {
        Assert.Equal("62.50%", NeravelTime.FromTickOfDay(625_099).ToString("P"));
    }

    [Theory]
    [InlineData("hh:mm:tt", "62:70:83")]
    [InlineData("hh'h' mm'm' tt't'", "62h 70m 83t")]
    [InlineData("hh:mm", "62:70")]
    [InlineData("\\hhh", "h62")]
    public void CustomPattern_FormatsTokens(string format, string expected)
    {
        Assert.Equal(expected, NeravelTime.FromTickOfDay(627_083).ToString(format));
    }

    [Theory]
    [InlineData("s")]
    [InlineData("d")]
    [InlineData("x")]
    [InlineData("yyyy")]
    [InlineData("hh:M")]
    [InlineData("HH:mm")]
    [InlineData("hhh")]
    [InlineData("hh:mm:ss")]
    public void InvalidFormat_Throws(string format)
    {
        NeravelTime time = NeravelTime.FromTickOfDay(625_000);

        Assert.Throws<FormatException>(() => time.ToString(format));
        Assert.Throws<FormatException>(() => time.TryFormat(new byte[64], out _, format));
        Assert.False(NeravelTime.TryParseExact("625:000", format, out _));
        Assert.Throws<FormatException>(() => NeravelTime.ParseExact("625:000", format));
    }

    [Theory]
    [InlineData("G", 7)]
    [InlineData("P", 6)]
    [InlineData("h", 5)]
    [InlineData("H", 8)]
    [InlineData("R", 6)]
    [InlineData("hh:mm", 5)]
    public void TryFormat_DestinationTooSmall_ReturnsFalse(string format, int length)
    {
        NeravelTime time = NeravelTime.FromTickOfDay(625_000);

        Assert.False(time.TryFormat(new char[length - 1], out int written, format));
        Assert.Equal(0, written);
        Assert.False(time.TryFormat(new byte[length - 1], out written, format));
        Assert.Equal(0, written);
        Assert.True(time.TryFormat(new char[length], out written, format));
        Assert.Equal(length, written);
    }

    [Theory]
    [InlineData("625:000", "G", 625_000)]
    [InlineData("62.50%", "P", 625_000)]
    [InlineData("62.70%", "P", 627_000)]
    [InlineData("62:50", "h", 625_000)]
    [InlineData("62:70:83", "H", 627_083)]
    [InlineData("627083", "R", 627_083)]
    [InlineData("000000", "R", 0)]
    [InlineData("99:99:99", "H", 999_999)]
    [InlineData("62:70:83", "hh:mm:tt", 627_083)]
    [InlineData("62h70", "hh'h'mm", 627_000)]
    [InlineData("83", "tt", 83)]
    public void ParseExact_StandardAndCustom_GivesTick(string text, string format, int tickOfDay)
    {
        Assert.Equal(tickOfDay, NeravelTime.ParseExact(text, format).TickOfDay);
        Assert.True(NeravelTime.TryParseExact(text.AsSpan(), format.AsSpan(), out NeravelTime parsed));
        Assert.Equal(tickOfDay, parsed.TickOfDay);
    }

    [Theory]
    [InlineData("625:000")]
    [InlineData("000:000")]
    [InlineData("999:999")]
    public void Parse_GeneralForm_RoundTrips(string text)
    {
        Assert.Equal(text, NeravelTime.Parse(text).ToString());
        Assert.Equal(text, NeravelTime.Parse(text.AsSpan(), null).ToString());
        Assert.Equal(text, NeravelTime.Parse(Encoding.UTF8.GetBytes(text)).ToString());
        Assert.True(NeravelTime.TryParse(text, null, out NeravelTime parsed));
        Assert.Equal(text, parsed.ToString());
    }

    [Theory]
    [InlineData("625:00")]
    [InlineData("625:0000")]
    [InlineData("625.000")]
    [InlineData("625000")]
    [InlineData(" 625:000")]
    [InlineData("625:000 ")]
    [InlineData("62a:000")]
    [InlineData("-25:000")]
    [InlineData("62.50%")]
    [InlineData("")]
    public void Parse_InvalidText_Fails(string text)
    {
        Assert.False(NeravelTime.TryParse(text, out _));
        Assert.False(NeravelTime.TryParse(Encoding.UTF8.GetBytes(text), out _));
        Assert.Throws<FormatException>(() => NeravelTime.Parse(text));
    }

    [Theory]
    [InlineData("62.5%", "P")]
    [InlineData("62.50", "P")]
    [InlineData("62:50%", "P")]
    [InlineData("62.50", "h")]
    [InlineData("62:50:0", "H")]
    [InlineData("62500", "R")]
    [InlineData("6250000", "R")]
    [InlineData("62:5", "hh:mm")]
    [InlineData("62:50:", "hh:mm")]
    public void ParseExact_TextNotMatchingFormat_Fails(string text, string format)
    {
        Assert.False(NeravelTime.TryParseExact(text, format, out _));
        Assert.Throws<FormatException>(() => NeravelTime.ParseExact(text, format));
    }

    [Fact]
    public void ExactFormats_RoundTripEveryTick()
    {
        Span<char> buffer = stackalloc char[16];
        Span<byte> bytes = stackalloc byte[16];
        for (int tick = 0; tick < 1_000_000; tick++)
        {
            NeravelTime time = NeravelTime.FromTickOfDay(tick);

            Assert.True(time.TryFormat(buffer, out int written));
            Assert.Equal(tick, NeravelTime.Parse(buffer[..written]).TickOfDay);
            Assert.True(time.TryFormat(bytes, out written));
            Assert.Equal(tick, NeravelTime.Parse(bytes[..written]).TickOfDay);
            Assert.True(time.TryFormat(buffer, out written, "H"));
            Assert.Equal(tick, NeravelTime.ParseExact(buffer[..written], "H").TickOfDay);
            Assert.True(time.TryFormat(buffer, out written, "R"));
            Assert.Equal(tick, NeravelTime.ParseExact(buffer[..written], "R").TickOfDay);
        }
    }

    [Fact]
    public void MinuteFormats_ParseToFirstTickOfMinute()
    {
        for (int tick = 0; tick < 1_000_000; tick += 37)
        {
            NeravelTime time = NeravelTime.FromTickOfDay(tick);
            int minuteStart = tick - (tick % 100);

            Assert.Equal(minuteStart, NeravelTime.ParseExact(time.ToString("P"), "P").TickOfDay);
            Assert.Equal(minuteStart, NeravelTime.ParseExact(time.ToString("h"), "h").TickOfDay);
        }
    }

    [Fact]
    public void ReferenceReadings_TimeTextMatchesTick()
    {
        foreach (ReferenceReading reading in ReferenceReading.Load())
        {
            Assert.Equal(reading.Time, NeravelTime.FromTickOfDay(reading.Tick).ToString());
            Assert.Equal(reading.Tick, NeravelTime.Parse(reading.Time).TickOfDay);
        }
    }
}
