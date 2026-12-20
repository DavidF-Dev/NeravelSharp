using System.Text;

namespace Neravel.Tests.Formatting;

public class NeravelDurationFormattingTests
{
    [Theory]
    [InlineData(62_500, "6.25 nh", "625 nmin", "62500 ticks", "6.25%")]
    [InlineData(2_000, "0.2 nh", "20 nmin", "2000 ticks", "0.2%")]
    [InlineData(105_000, "10.5 nh", "1050 nmin", "105000 ticks", "10.5%")]
    [InlineData(0, "0 nh", "0 nmin", "0 ticks", "0%")]
    [InlineData(1, "0.0001 nh", "0.01 nmin", "1 ticks", "0.0001%")]
    [InlineData(-62_500, "-6.25 nh", "-625 nmin", "-62500 ticks", "-6.25%")]
    [InlineData(-1, "-0.0001 nh", "-0.01 nmin", "-1 ticks", "-0.0001%")]
    [InlineData(1_000_000, "100 nh", "10000 nmin", "1000000 ticks", "100%")]
    [InlineData(62_501, "6.2501 nh", "625.01 nmin", "62501 ticks", "6.2501%")]
    [InlineData(long.MaxValue, "922337203685477.5807 nh", "92233720368547758.07 nmin", "9223372036854775807 ticks", "922337203685477.5807%")]
    [InlineData(long.MinValue, "-922337203685477.5808 nh", "-92233720368547758.08 nmin", "-9223372036854775808 ticks", "-922337203685477.5808%")]
    public void StandardFormats_GiveShortestExactDecimal(long ticks, string hours, string minutes, string tickText, string percent)
    {
        NeravelDuration duration = NeravelDuration.FromTicks(ticks);

        Assert.Equal(hours, duration.ToString());
        Assert.Equal(hours, duration.ToString("G"));
        Assert.Equal(minutes, duration.ToString("m"));
        Assert.Equal(tickText, duration.ToString("t"));
        Assert.Equal(percent, duration.ToString("P"));

        Assert.Equal(duration, NeravelDuration.Parse(hours));
        Assert.Equal(duration, NeravelDuration.ParseExact(minutes, "m"));
        Assert.Equal(duration, NeravelDuration.ParseExact(tickText, "t"));
        Assert.Equal(duration, NeravelDuration.ParseExact(percent, "P"));
    }

    [Fact]
    public void GeneralFormat_MatchesTotalHours()
    {
        NeravelDuration duration = NeravelDuration.FromTicks(1_234_567);

        Assert.Equal(duration.TotalHours.ToString(System.Globalization.CultureInfo.InvariantCulture) + " nh", duration.ToString());
    }

    [Theory]
    [InlineData("x")]
    [InlineData("h")]
    [InlineData("M")]
    [InlineData("hh")]
    [InlineData("G2")]
    public void InvalidFormat_Throws(string format)
    {
        NeravelDuration duration = NeravelDuration.FromTicks(62_500);

        Assert.Throws<FormatException>(() => duration.ToString(format));
        Assert.Throws<FormatException>(() => duration.TryFormat(new char[1], out _, format));
        Assert.Throws<FormatException>(() => duration.TryFormat(new byte[64], out _, format));
        Assert.False(NeravelDuration.TryParseExact("6.25 nh", format, out _));
        Assert.Throws<FormatException>(() => NeravelDuration.ParseExact("6.25 nh", format));
    }

    [Theory]
    [InlineData(62_500, "G", 7)]
    [InlineData(-62_500, "G", 8)]
    [InlineData(62_500, "t", 11)]
    [InlineData(long.MinValue, "G", 24)]
    public void TryFormat_DestinationTooSmall_ReturnsFalse(long ticks, string format, int length)
    {
        NeravelDuration duration = NeravelDuration.FromTicks(ticks);

        Assert.False(duration.TryFormat(new char[length - 1], out int written, format));
        Assert.Equal(0, written);
        Assert.False(duration.TryFormat(new byte[length - 1], out written, format));
        Assert.Equal(0, written);
        Assert.True(duration.TryFormat(new byte[length], out written, format));
        Assert.Equal(length, written);
    }

    [Theory]
    [InlineData("6.250 nh", 62_500)]
    [InlineData("06.25 nh", 62_500)]
    [InlineData("-0 nh", 0)]
    [InlineData("0.0000 nh", 0)]
    [InlineData("00000000000000000000000001 nh", 10_000)]
    public void Parse_AcceptsLeadingAndTrailingZeros(string text, long ticks)
    {
        Assert.Equal(ticks, NeravelDuration.Parse(text).TotalTicks);
        Assert.Equal(ticks, NeravelDuration.Parse(Encoding.UTF8.GetBytes(text)).TotalTicks);
    }

    [Theory]
    [InlineData("6.25nh")]
    [InlineData("6.25 NH")]
    [InlineData("6.25")]
    [InlineData("6,25 nh")]
    [InlineData("6.00001 nh")]
    [InlineData("1. nh")]
    [InlineData(".5 nh")]
    [InlineData("+1 nh")]
    [InlineData("- 1 nh")]
    [InlineData("--1 nh")]
    [InlineData(" 1 nh")]
    [InlineData("1 nh ")]
    [InlineData("1e3 nh")]
    [InlineData("6.25 nmin")]
    [InlineData("922337203685477.5808 nh")]
    [InlineData("-922337203685477.5809 nh")]
    [InlineData("922337203685478 nh")]
    [InlineData("99999999999999999999 nh")]
    [InlineData("999999999999999999999999999999 nh")]
    [InlineData("")]
    [InlineData("-")]
    [InlineData(" nh")]
    public void Parse_InvalidText_Fails(string text)
    {
        Assert.False(NeravelDuration.TryParse(text, out _));
        Assert.False(NeravelDuration.TryParse(Encoding.UTF8.GetBytes(text), out _));
        Assert.Throws<FormatException>(() => NeravelDuration.Parse(text));
    }

    [Theory]
    [InlineData("1.5 ticks", "t")]
    [InlineData("1.001 nmin", "m")]
    [InlineData("1 nh", "m")]
    [InlineData("9223372036854775808 ticks", "t")]
    [InlineData("-9223372036854775809 ticks", "t")]
    [InlineData("6.25 %", "P")]
    public void ParseExact_InvalidText_Fails(string text, string format)
    {
        Assert.False(NeravelDuration.TryParseExact(text, format, out _));
        Assert.Throws<FormatException>(() => NeravelDuration.ParseExact(text, format));
    }

    [Fact]
    public void Formats_RoundTripManyValues()
    {
        Random random = new(625);
        Span<byte> bytes = stackalloc byte[32];
        string[] formats = ["G", "m", "t", "P"];
        for (int i = 0; i < 20_000; i++)
        {
            long ticks = (i % 4) switch
            {
                0 => random.NextInt64(long.MinValue, long.MaxValue),
                1 => random.NextInt64(-2_000_000, 2_000_000),
                2 => random.NextInt64(-100, 100) * NeravelDuration.TicksPerMinute,
                _ => long.MaxValue - random.NextInt64(1_000),
            };
            NeravelDuration duration = NeravelDuration.FromTicks(ticks);

            Assert.True(duration.TryFormat(bytes, out int written));
            Assert.Equal(duration, NeravelDuration.Parse(bytes[..written]));
            foreach (string format in formats)
            {
                Assert.Equal(duration, NeravelDuration.ParseExact(duration.ToString(format), format));
            }
        }
    }
}
