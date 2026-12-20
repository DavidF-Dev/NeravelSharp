using System.Globalization;
using System.Text;

namespace Neravel.Tests.Formatting;

public class NeravelDateFormattingTests
{
    [Theory]
    [InlineData(2027, 1, 15, "2027-B01", "01B27", "B · Bernal")]
    [InlineData(2027, 12, 31, "2027-Z15", "15Z27", "Z · Zyra")]
    [InlineData(2028, 12, 31, "2028-Z16", "16Z28", "Z · Zyra")]
    [InlineData(2026, 1, 1, "2026-A01", "01A26", "A · Aren")]
    [InlineData(1, 1, 1, "0001-A01", "01A01", "A · Aren")]
    [InlineData(9999, 12, 31, "9999-Z15", "15Z99", "Z · Zyra")]
    public void StandardFormats_GiveDesignExamples(int year, int month, int day, string sortable, string display, string monthName)
    {
        NeravelDate date = NeravelDate.FromDateOnly(new DateOnly(year, month, day));

        Assert.Equal(sortable, date.ToString());
        Assert.Equal(sortable, date.ToString("G"));
        Assert.Equal(sortable, date.ToString("s"));
        Assert.Equal(display, date.ToString("d"));
        Assert.Equal(monthName, date.ToString("L"));
    }

    [Fact]
    public void ToString_NullOrEmptyFormat_IsG()
    {
        NeravelDate date = NeravelDate.FromDateOnly(new DateOnly(2027, 1, 15));

        Assert.Equal("2027-B01", date.ToString(null));
        Assert.Equal("2027-B01", date.ToString(string.Empty));
        Assert.Equal("2027-B01", date.ToString(null, null));
    }

    [Fact]
    public void ToString_IgnoresCulture()
    {
        NeravelDate date = NeravelDate.FromDateOnly(new DateOnly(2027, 1, 15));

        Assert.Equal("01B27", date.ToString("d", new CultureInfo("ar-SA")));
        Assert.Equal("2027-B01", $"{date}");
        Assert.Equal("01B27", $"{date:d}");
    }

    [Theory]
    [InlineData("yyyy/M/dd", "2027/B/01")]
    [InlineData("d MMMM yyyy", "1 Bernal 2027")]
    [InlineData("'Day' d 'of' MMMM", "Day 1 of Bernal")]
    [InlineData("dd\\Myy", "01M27")]
    [InlineData("ddMyy", "01B27")]
    [InlineData("yyyy-Mdd", "2027-B01")]
    [InlineData("M.d", "B.1")]
    [InlineData("''yy", "27")]
    public void CustomPattern_FormatsTokensAndLiterals(string format, string expected)
    {
        NeravelDate date = NeravelDate.FromDateOnly(new DateOnly(2027, 1, 15));

        Assert.Equal(expected, date.ToString(format));
    }

    [Fact]
    public void CustomPattern_ThresholdDay_UsesZyraAndTwoDigitDay()
    {
        NeravelDate date = NeravelDate.FromDateOnly(new DateOnly(2028, 12, 31));

        Assert.Equal("16 Zyra 2028", date.ToString("d MMMM yyyy"));
        Assert.Equal("2028-Z-16", date.ToString("yyyy-M-d"));
    }

    [Theory]
    [InlineData("x")]
    [InlineData("D")]
    [InlineData("h")]
    [InlineData("R")]
    [InlineData("yyy")]
    [InlineData("MM")]
    [InlineData("ddd")]
    [InlineData("yyyyy")]
    [InlineData("hh:mm")]
    [InlineData("yyyy-Mdd 'open")]
    [InlineData("yyyy\\")]
    [InlineData("yyyy-Q")]
    public void InvalidFormat_Throws(string format)
    {
        NeravelDate date = NeravelDate.FromDateOnly(new DateOnly(2027, 1, 15));

        Assert.Throws<FormatException>(() => date.ToString(format));
        Assert.Throws<FormatException>(() => date.TryFormat(new char[64], out _, format));
        Assert.Throws<FormatException>(() => date.TryFormat(new byte[64], out _, format));
    }

    [Fact]
    public void InvalidCustomFormat_ThrowsEvenWhenDestinationIsTooSmall()
    {
        NeravelDate date = NeravelDate.FromDateOnly(new DateOnly(2027, 1, 15));

        Assert.Throws<FormatException>(() => date.TryFormat(new char[2], out _, "yyyy-MM"));
    }

    [Theory]
    [InlineData("G", 8)]
    [InlineData("d", 5)]
    [InlineData("L", 10)]
    [InlineData("d MMMM yyyy", 13)]
    public void TryFormat_DestinationTooSmall_ReturnsFalse(string format, int length)
    {
        NeravelDate date = NeravelDate.FromDateOnly(new DateOnly(2027, 1, 15));

        Assert.False(date.TryFormat(new char[length - 1], out int written, format));
        Assert.Equal(0, written);
        Assert.True(date.TryFormat(new char[length], out written, format));
        Assert.Equal(length, written);
    }

    [Fact]
    public void TryFormatUtf8_WritesUtf8()
    {
        NeravelDate date = NeravelDate.FromDateOnly(new DateOnly(2027, 1, 15));
        byte[] buffer = new byte[32];

        Assert.True(date.TryFormat(buffer, out int written));
        Assert.Equal("2027-B01"u8.ToArray(), buffer[..written]);

        Assert.True(date.TryFormat(buffer, out written, "d"));
        Assert.Equal("01B27"u8.ToArray(), buffer[..written]);

        Assert.True(date.TryFormat(buffer, out written, "L"));
        Assert.Equal(Encoding.UTF8.GetBytes("B · Bernal"), buffer[..written]);

        Assert.True(date.TryFormat(buffer, out written, "d MMMM"));
        Assert.Equal("1 Bernal"u8.ToArray(), buffer[..written]);
    }

    [Fact]
    public void TryFormatUtf8_DestinationTooSmall_ReturnsFalse()
    {
        NeravelDate date = NeravelDate.FromDateOnly(new DateOnly(2027, 1, 15));

        Assert.False(date.TryFormat(new byte[7], out int written));
        Assert.Equal(0, written);

        // "B · Bernal" is ten characters but eleven UTF-8 bytes.
        Assert.False(date.TryFormat(new byte[10], out written, "L"));
        Assert.Equal(0, written);
        Assert.True(date.TryFormat(new byte[11], out written, "L"));
        Assert.Equal(11, written);
    }

    [Theory]
    [InlineData("2027-B01", 2027, 1, 15)]
    [InlineData("2027-Z15", 2027, 12, 31)]
    [InlineData("2028-Z16", 2028, 12, 31)]
    [InlineData("0001-A01", 1, 1, 1)]
    [InlineData("9999-Z15", 9999, 12, 31)]
    public void Parse_ValidText_GivesDate(string text, int year, int month, int day)
    {
        NeravelDate expected = NeravelDate.FromDateOnly(new DateOnly(year, month, day));

        Assert.Equal(expected, NeravelDate.Parse(text));
        Assert.Equal(expected, NeravelDate.Parse(text, CultureInfo.InvariantCulture));
        Assert.Equal(expected, NeravelDate.Parse(text.AsSpan()));
        Assert.Equal(expected, NeravelDate.Parse(Encoding.UTF8.GetBytes(text)));
        Assert.True(NeravelDate.TryParse(text, out NeravelDate parsed));
        Assert.Equal(expected, parsed);
        Assert.True(NeravelDate.TryParse(Encoding.UTF8.GetBytes(text), null, out parsed));
        Assert.Equal(expected, parsed);
        Assert.Equal(expected, NeravelDate.ParseExact(text, "G"));
        Assert.Equal(expected, NeravelDate.ParseExact(text, "s"));
        Assert.Equal(expected, NeravelDate.ParseExact(text, string.Empty));
    }

    [Theory]
    [InlineData("2027-Z16")]
    [InlineData("2100-Z16")]
    [InlineData("2027-Z17")]
    [InlineData("2027-B15")]
    [InlineData("2027-B00")]
    [InlineData("0000-A01")]
    [InlineData("10000-A01")]
    [InlineData("2027-b01")]
    [InlineData("2027-B1")]
    [InlineData("2027-B001")]
    [InlineData("2027/B01")]
    [InlineData(" 2027-B01")]
    [InlineData("2027-B01 ")]
    [InlineData("2027-[01")]
    [InlineData("２０２７-B01")]
    [InlineData("01B27")]
    [InlineData("")]
    public void Parse_InvalidText_Fails(string text)
    {
        Assert.False(NeravelDate.TryParse(text, out NeravelDate result));
        Assert.Equal(default, result);
        Assert.False(NeravelDate.TryParse(Encoding.UTF8.GetBytes(text), out _));
        Assert.Throws<FormatException>(() => NeravelDate.Parse(text));
        Assert.Throws<FormatException>(() => NeravelDate.Parse(Encoding.UTF8.GetBytes(text)));
    }

    [Fact]
    public void Parse_Null_ThrowsOrFails()
    {
        Assert.Throws<ArgumentNullException>(() => NeravelDate.Parse((string)null!));
        Assert.False(NeravelDate.TryParse((string?)null, out _));
        Assert.Throws<ArgumentNullException>(() => NeravelDate.ParseExact(null!, "G"));
        Assert.Throws<ArgumentNullException>(() => NeravelDate.ParseExact("2027-B01", null!));
        Assert.False(NeravelDate.TryParseExact(null, "G", out _));
        Assert.False(NeravelDate.TryParseExact("2027-B01", null, out _));
    }

    [Fact]
    public void ParseUtf8_InvalidBytes_Fails()
    {
        Assert.False(NeravelDate.TryParse(new byte[] { 0x32, 0x30, 0x32, 0x37, 0x2D, 0xC2, 0x30, 0x31 }, out _));
    }

    [Theory]
    [InlineData("01B27", 2049, 2027)]
    [InlineData("01B50", 2049, 1950)]
    [InlineData("01B49", 2049, 2049)]
    [InlineData("01B99", 2099, 2099)]
    [InlineData("01B00", 2099, 2000)]
    public void ParseExactDisplay_WithCentury_ResolvesYear(string text, int twoDigitYearMax, int year)
    {
        NeravelDate expected = new(year, NeravelMonth.B, 1);

        Assert.Equal(expected, NeravelDate.ParseExact(text, "d", twoDigitYearMax));
        Assert.True(NeravelDate.TryParseExact(text, "d", twoDigitYearMax, out NeravelDate parsed));
        Assert.Equal(expected, parsed);
        Assert.Equal(expected, NeravelDate.ParseExact(text, "ddMyy", twoDigitYearMax));
    }

    [Fact]
    public void ParseExactDisplay_ResolvingToYearZero_Fails()
    {
        Assert.False(NeravelDate.TryParseExact("01B00", "d", 50, out _));
    }

    [Theory]
    [InlineData("d")]
    [InlineData("ddMyy")]
    [InlineData("yy-M-dd")]
    public void ParseExact_TwoDigitYearWithoutCentury_Throws(string format)
    {
        FormatException exception = Assert.Throws<FormatException>(() => NeravelDate.ParseExact("01B27", format));

        Assert.Contains("twoDigitYearMax", exception.Message, StringComparison.Ordinal);
        Assert.False(NeravelDate.TryParseExact("01B27", format, out _));
    }

    [Fact]
    public void ParseExact_TwoDigitYearMaxOutOfRange_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.ParseExact("01B27", "d", 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.ParseExact("01B27", "d", 10_000));
        Assert.Throws<ArgumentOutOfRangeException>(() => NeravelDate.TryParseExact("01B27", "d", 0, out _));
    }

    [Theory]
    [InlineData("1 Bernal 2027", "d MMMM yyyy")]
    [InlineData("2027-B-1", "yyyy-M-d")]
    [InlineData("2027/B/01", "yyyy/M/dd")]
    [InlineData("Day 1 of B, 2027", "'Day' d 'of' M, yyyy")]
    [InlineData("B Bernal 01 2027", "M MMMM dd yyyy")]
    [InlineData("2027 27 B 01", "yyyy yy M dd")]
    [InlineData("01M2027B", "dd\\MyyyyM")]
    public void ParseExact_CustomPattern_ParsesDate(string text, string format)
    {
        NeravelDate expected = new(2027, NeravelMonth.B, 1);

        Assert.Equal(expected, NeravelDate.ParseExact(text, format));
        Assert.True(NeravelDate.TryParseExact(text.AsSpan(), format.AsSpan(), out NeravelDate parsed));
        Assert.Equal(expected, parsed);
    }

    [Theory]
    [InlineData("2027-B-15", "yyyy-M-d")]
    [InlineData("2027-Z-16", "yyyy-M-d")]
    [InlineData("C Bernal 01 2027", "M MMMM dd yyyy")]
    [InlineData("2027 28 B 01", "yyyy yy M dd")]
    [InlineData("1 bernal 2027", "d MMMM yyyy")]
    [InlineData("1 Bern 2027", "d MMMM yyyy")]
    [InlineData("2027-B-1 ", "yyyy-M-d")]
    [InlineData("2027-B-", "yyyy-M-d")]
    [InlineData("207-B-01", "yyyy-M-d")]
    [InlineData("2027-B-001", "yyyy-M-d")]
    public void ParseExact_CustomPatternMismatch_Fails(string text, string format)
    {
        Assert.False(NeravelDate.TryParseExact(text, format, out _));
        Assert.Throws<FormatException>(() => NeravelDate.ParseExact(text, format));
    }

    [Theory]
    [InlineData("B · Bernal", "L")]
    [InlineData("2027-B", "yyyy-M")]
    [InlineData("2027-01", "yyyy-dd")]
    [InlineData("B-01", "M-dd")]
    [InlineData("2027-B01", "x")]
    [InlineData("2027-B01", "yyyy-MMdd")]
    [InlineData("2027-B01 00:00", "yyyy-Mdd hh:mm")]
    public void ParseExact_InvalidFormat_Throws(string text, string format)
    {
        Assert.False(NeravelDate.TryParseExact(text, format, out _));
        Assert.Throws<FormatException>(() => NeravelDate.ParseExact(text, format));
        Assert.Throws<FormatException>(() => NeravelDate.ParseExact(text, format, 2049));
    }

    [Fact]
    public void GFormat_RoundTripsEveryDayOf400YearCycle()
    {
        DateOnly day = new(2000, 1, 1);
        DateOnly end = new(2400, 1, 1);
        Span<char> chars = stackalloc char[16];
        Span<byte> bytes = stackalloc byte[16];
        string previous = string.Empty;
        while (day < end)
        {
            NeravelDate date = NeravelDate.FromDateOnly(day);
            string text = date.ToString();

            Assert.Equal(date, NeravelDate.Parse(text));
            Assert.True(string.CompareOrdinal(previous, text) < 0);
            Assert.True(date.TryFormat(bytes, out int written));
            Assert.Equal(date, NeravelDate.Parse(bytes[..written]));
            Assert.True(date.TryFormat(chars, out written, "d"));
            Assert.Equal(date, NeravelDate.ParseExact(chars[..written], "d", (day.Year / 100 * 100) + 99));

            previous = text;
            day = day.AddDays(1);
        }
    }

    [Fact]
    public void CustomPattern_RoundTripsAcrossCycle()
    {
        const string format = "d MMMM yyyy";
        for (int dayNumber = new DateOnly(2000, 1, 1).DayNumber; dayNumber < new DateOnly(2004, 1, 1).DayNumber; dayNumber++)
        {
            NeravelDate date = NeravelDate.FromDayNumber(dayNumber);

            Assert.Equal(date, NeravelDate.ParseExact(date.ToString(format), format));
        }
    }

    [Fact]
    public void ReferenceReadings_DateTextMatchesCivilDate()
    {
        foreach (ReferenceReading reading in ReferenceReading.Load())
        {
            NeravelDate expected = NeravelDate.FromDateOnly(DateOnly.ParseExact(reading.Civil[..10], "yyyy-MM-dd", CultureInfo.InvariantCulture));

            Assert.Equal(reading.Date, expected.ToString());
            Assert.Equal(expected, NeravelDate.Parse(reading.Date));
        }
    }
}
