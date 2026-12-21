namespace Neravel.Cli.Tests;

public class ConvertCommandTests
{
    [Theory]
    [InlineData("2027-01-15", "2027-B01", "Friday, 1 Bernal 2027")]
    [InlineData("2027-01-01", "2027-A01", "Friday, 1 Aren 2027")]
    [InlineData("2027-12-31", "2027-Z15", "Friday, threshold day Z15 of 2027")]
    [InlineData("2028-12-31", "2028-Z16", "Sunday, threshold day Z16 of 2028")]
    public void Convert_CivilDate_PrintsNeravelDate(string input, string expected, string context)
    {
        CliResult result = CliRunner.Run("convert", input);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal($"{expected}\n{context}\n", result.Output);
    }

    [Theory]
    [InlineData("2027-B01", "2027-01-15", "Friday, 15 January 2027")]
    [InlineData("2027-b01", "2027-01-15", "Friday, 15 January 2027")]
    [InlineData("2027-Z15", "2027-12-31", "Friday, 31 December 2027")]
    [InlineData("2028-Z16", "2028-12-31", "Sunday, 31 December 2028")]
    public void Convert_NeravelDate_PrintsCivilDate(string input, string expected, string context)
    {
        Assert.Equal($"{expected}\n{context}\n", CliRunner.Run("convert", input).Output);
    }

    [Theory]
    [InlineData("2027-01-15T15:03")]
    [InlineData("2027-01-15 15:03")]
    [InlineData("2027-01-15t15:03:00")]
    public void Convert_CivilDateTime_PrintsNeravelReading(string input)
    {
        Assert.Equal(
            "2027-B01 627:083\nFriday, 1 Bernal 2027, 62.70% of the day\n",
            CliRunner.Run("convert", input).Output);
    }

    [Fact]
    public void Convert_DateAndTimeAsTwoArguments_ReadsThemTogether()
    {
        Assert.Equal("2027-B01 627:083", CliRunner.Run("convert", "2027-01-15", "15:03").Lines[0]);
        Assert.Equal("2027-01-15 12:00:00", CliRunner.Run("convert", "2027-B01", "500:000").Lines[0]);
    }

    [Theory]
    [InlineData("2027-B01 500:000", "2027-01-15 12:00:00")]
    [InlineData("2027-B01 627:083", "2027-01-15 15:02:59.971")]
    public void Convert_NeravelReading_PrintsCivilDateTime(string input, string expected)
    {
        Assert.Equal($"{expected}\nFriday, 15 January 2027\n", CliRunner.Run("convert", input).Output);
    }

    [Theory]
    [InlineData("15:03", "627:083", "62.70% of the day")]
    [InlineData("12:00", "500:000", "50.00% of the day")]
    [InlineData("0:00", "000:000", "00.00% of the day")]
    [InlineData("23:59:59.9999999", "999:999", "99.99% of the day")]
    public void Convert_CivilTime_PrintsNeravelTime(string input, string expected, string context)
    {
        Assert.Equal($"{expected}\n{context}\n", CliRunner.Run("convert", input).Output);
    }

    [Theory]
    [InlineData("625:000", "15:00:00", "62.50% of the day")]
    [InlineData("500:000", "12:00:00", "50.00% of the day")]
    [InlineData("627:083", "15:02:59.971", "62.70% of the day")]
    public void Convert_NeravelTime_PrintsCivilTime(string input, string expected, string context)
    {
        Assert.Equal($"{expected}\n{context}\n", CliRunner.Run("convert", input).Output);
    }

    [Theory]
    [InlineData("America/New_York", "2027-B01 291:666", "29.16%")]
    [InlineData("Asia/Tokyo", "2027-B01 875:000", "87.50%")]
    public void Convert_InstantWithZone_ReadsInThatZone(string zone, string expected, string percent)
    {
        CliResult result = CliRunner.Run("convert", "2027-01-15T12:00Z", "--zone", zone);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(
            $"{expected}\nFriday, 1 Bernal 2027, {percent} of the day\nRead in time zone {zone}.\n",
            result.Output);
    }

    [Fact]
    public void Convert_InstantWithoutZone_ReadsInLocalZone()
    {
        CliResult result = CliRunner.Run(CliRunner.DefaultNow, Zones.Tokyo, "convert", "2027-01-15T12:00:00Z");

        Assert.Equal("2027-B01 875:000", result.Lines[0]);
    }

    [Theory]
    [InlineData("2027-01-15T21:00+09:00")]
    [InlineData("2027-01-15T07:00-05:00")]
    [InlineData("2027-01-15 12:00z")]
    public void Convert_InstantWithOffset_ReadsTheSameInstant(string input)
    {
        Assert.Equal("2027-B01 500:000", CliRunner.Run("convert", input, "--zone", "UTC").Lines[0]);
    }

    [Fact]
    public void Convert_CivilDateTimeWithoutOffset_IgnoresZone()
    {
        Assert.Equal("2027-B01 627:083", CliRunner.Run("convert", "2027-01-15T15:03", "--zone", "Asia/Tokyo").Lines[0]);
    }

    [Theory]
    [InlineData("tomorrow")]
    [InlineData("2027-13-01")]
    [InlineData("25:00")]
    [InlineData("2027-01-15T15:03+25:00")]
    public void Convert_UnreadableText_FailsWithMessage(string input)
    {
        CliResult result = CliRunner.Run("convert", input);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal("", result.Output);
        Assert.StartsWith($"neravel: Cannot read '{input}' as a date or time. Examples:", result.Error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("2027-Z16")]
    [InlineData("2027-B15")]
    [InlineData("2027-B00")]
    public void Convert_InvalidNeravelDate_FailsWithMessage(string input)
    {
        CliResult result = CliRunner.Run("convert", input);

        Assert.Equal(1, result.ExitCode);
        Assert.StartsWith($"neravel: '{input}' is not a valid Neravel date.", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public void Convert_NoValue_IsUsageError()
    {
        CliResult result = CliRunner.Run("convert");

        Assert.Equal(2, result.ExitCode);
        Assert.EndsWith("Run 'neravel convert --help' for usage.\n", result.Error, StringComparison.Ordinal);
    }
}
