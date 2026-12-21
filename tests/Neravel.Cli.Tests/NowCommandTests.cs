namespace Neravel.Cli.Tests;

public class NowCommandTests
{
    private static readonly DateTimeOffset s_noonUtc = new(2027, 1, 15, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void NoArguments_PrintsCurrentReading()
    {
        CliResult result = CliRunner.Run();

        Assert.Equal(0, result.ExitCode);
        Assert.Equal("2027-B01 627:083\n", result.Output);
        Assert.Equal("", result.Error);
    }

    [Fact]
    public void Now_PrintsCurrentReading()
    {
        Assert.Equal("2027-B01 627:083\n", CliRunner.Run("now").Output);
    }

    [Fact]
    public void Now_UsesLocalZoneByDefault()
    {
        Assert.Equal("2027-B01 875:000\n", CliRunner.Run(s_noonUtc, Zones.Tokyo, "now").Output);
    }

    [Theory]
    [InlineData("America/New_York", "2027-B01 291:666")]
    [InlineData("Asia/Tokyo", "2027-B01 875:000")]
    [InlineData("UTC", "2027-B01 500:000")]
    public void Now_WithZone_ReadsClockInThatZone(string zone, string expected)
    {
        CliResult result = CliRunner.Run(s_noonUtc, Zones.NewYork, "now", "--zone", zone);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expected + "\n", result.Output);
    }

    [Fact]
    public void Root_WithZone_ReadsClockInThatZone()
    {
        Assert.Equal("2027-B01 875:000\n", CliRunner.Run(s_noonUtc, TimeZoneInfo.Utc, "-z", "Asia/Tokyo").Output);
    }

    [Theory]
    [InlineData("standard", "2027-B01 627:083")]
    [InlineData("display", "01B27 627:083")]
    [InlineData("long", "Friday, 1 Bernal 2027, 627:083")]
    [InlineData("date", "2027-B01")]
    [InlineData("time", "627:083")]
    [InlineData("percent", "62.70%")]
    [InlineData("hours", "62:70")]
    [InlineData("full", "62:70:83")]
    [InlineData("ticks", "627083")]
    public void Now_WithFormat_WritesThatFormat(string format, string expected)
    {
        Assert.Equal(expected + "\n", CliRunner.Run("now", "--format", format).Output);
        Assert.Equal(expected + "\n", CliRunner.Run("-f", format).Output);
    }

    [Fact]
    public void Now_LongFormatOnThresholdDay_NamesThresholdDay()
    {
        DateTimeOffset lastDay = new(2027, 12, 31, 12, 0, 0, TimeSpan.Zero);

        Assert.Equal(
            "Friday, threshold day Z15 of 2027, 500:000\n",
            CliRunner.Run(lastDay, TimeZoneInfo.Utc, "now", "--format", "long").Output);
    }

    [Fact]
    public void Now_UnknownFormat_IsUsageError()
    {
        CliResult result = CliRunner.Run("now", "--format", "fancy");

        Assert.Equal(2, result.ExitCode);
        Assert.Equal("", result.Output);
        Assert.Contains("'fancy'", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public void Now_UnknownZone_FailsWithMessage()
    {
        CliResult result = CliRunner.Run("now", "--zone", "Nowhere/Special");

        Assert.Equal(1, result.ExitCode);
        Assert.Equal("", result.Output);
        Assert.Equal("neravel: Unknown time zone 'Nowhere/Special'. Use an IANA name such as Europe/Madrid or UTC.\n", result.Error);
    }
}
