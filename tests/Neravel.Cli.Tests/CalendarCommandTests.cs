namespace Neravel.Cli.Tests;

public class CalendarCommandTests
{
    [Fact]
    public void Cal_NoArguments_ShowsCurrentMonthWithTodayMarked()
    {
        CliResult result = CliRunner.Run("cal");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(
            """
            B Bernal 2027
            15 Jan 2027 to 28 Jan 2027

                Fri     Sat     Sun     Mon     Tue     Wed     Thu
               [B01]    B02     B03     B04     B05     B06     B07
             15 Jan  16 Jan  17 Jan  18 Jan  19 Jan  20 Jan  21 Jan

                B08     B09     B10     B11     B12     B13     B14
             22 Jan  23 Jan  24 Jan  25 Jan  26 Jan  27 Jan  28 Jan

            Today is 2027-B01.

            """.ReplaceLineEndings("\n"),
            result.Output);
    }

    [Fact]
    public void Cal_OtherMonth_HasNoTodayMarker()
    {
        CliResult result = CliRunner.Run("cal", "2027", "C");

        Assert.Equal("C Ciren 2027", result.Lines[0]);
        Assert.Equal("29 Jan 2027 to 11 Feb 2027", result.Lines[1]);
        Assert.DoesNotContain("[", result.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("Today", result.Output, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("b")]
    [InlineData("B")]
    [InlineData("Bernal")]
    [InlineData("bernal")]
    public void Cal_MonthByLetterOrName_IgnoresCase(string month)
    {
        CliResult result = CliRunner.Run("cal", "2028", month);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal("B Bernal 2028", result.Lines[0]);
        Assert.Equal("15 Jan 2028 to 28 Jan 2028", result.Lines[1]);
    }

    [Fact]
    public void Cal_EveryMonthLetterAndName_IsRecognised()
    {
        for (NeravelMonth month = NeravelMonth.A; month <= NeravelMonth.Z; month++)
        {
            string expected = $"{month.GetLetter()} {month.GetSpokenName()} 2027";
            Assert.Equal(expected, CliRunner.Run("cal", "2027", month.GetLetter().ToString()).Lines[0]);
            Assert.Equal(expected, CliRunner.Run("cal", "2027", month.GetSpokenName().ToUpperInvariant()).Lines[0]);
        }
    }

    [Fact]
    public void Cal_MonthOnly_UsesCurrentYear()
    {
        Assert.Equal("Z Zyra 2027", CliRunner.Run("cal", "Zyra").Lines[0]);
    }

    [Fact]
    public void Cal_MonthBeforeYear_IsAccepted()
    {
        Assert.Equal("D Doria 2030", CliRunner.Run("cal", "d", "2030").Lines[0]);
    }

    [Fact]
    public void Cal_ColumnsStartFromFirstWeekdayOfMonth()
    {
        // Every month of 2028 starts on a Saturday.
        CliResult result = CliRunner.Run("cal", "2028", "G");

        Assert.Equal("    Sat     Sun     Mon     Tue     Wed     Thu     Fri", result.Lines[3]);
        Assert.Equal("    G01     G02     G03     G04     G05     G06     G07", result.Lines[4]);
        Assert.Equal(" 25 Mar  26 Mar  27 Mar  28 Mar  29 Mar  30 Mar  31 Mar", result.Lines[5]);
    }

    [Fact]
    public void Cal_MonthZInCommonYear_ListsOneThresholdDay()
    {
        CliResult result = CliRunner.Run("cal", "2027", "Z");

        Assert.EndsWith(
            """

            Threshold day, after month Z:
               Z15  Fri 31 Dec 2027

            """.ReplaceLineEndings("\n"),
            result.Output,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Cal_MonthZInLeapYear_ListsTwoThresholdDays()
    {
        CliResult result = CliRunner.Run("cal", "2028", "Z");

        Assert.Equal("16 Dec 2028 to 29 Dec 2028", result.Lines[1]);
        Assert.EndsWith(
            """

            Threshold days, after month Z:
               Z15  Sat 30 Dec 2028
               Z16  Sun 31 Dec 2028

            """.ReplaceLineEndings("\n"),
            result.Output,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Cal_OnThresholdDay_ShowsMonthZAndMarksThresholdDay()
    {
        DateTimeOffset lastDay = new(2028, 12, 31, 12, 0, 0, TimeSpan.Zero);

        CliResult result = CliRunner.Run(lastDay, TimeZoneInfo.Utc, "cal");

        Assert.Equal("Z Zyra 2028", result.Lines[0]);
        Assert.Contains("\n  [Z16] Sun 31 Dec 2028\n", result.Output, StringComparison.Ordinal);
        Assert.EndsWith("Today is 2028-Z16.\n", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Cal_WithZone_UsesTodayInThatZone()
    {
        // 14 January 23:00 in New York is already 15 January (B01) in Tokyo.
        DateTimeOffset instant = new(2027, 1, 15, 4, 0, 0, TimeSpan.Zero);

        Assert.Equal("A Aren 2027", CliRunner.Run(instant, Zones.NewYork, "cal").Lines[0]);
        Assert.Equal("B Bernal 2027", CliRunner.Run(instant, Zones.NewYork, "cal", "--zone", "Asia/Tokyo").Lines[0]);
    }

    [Theory]
    [InlineData("2027", "Q9", "'Q9' is not a year or a month.")]
    [InlineData("0", "B", "Year 0 is out of range. Use a year from 1 to 9999.")]
    [InlineData("10000", "B", "Year 10000 is out of range. Use a year from 1 to 9999.")]
    [InlineData("2027", "2028", "Two years given: 2027 and 2028.")]
    [InlineData("B", "C", "Two months given: B and C.")]
    public void Cal_BadArguments_FailWithMessage(string first, string second, string message)
    {
        CliResult result = CliRunner.Run("cal", first, second);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal("", result.Output);
        Assert.StartsWith("neravel: " + message, result.Error, StringComparison.Ordinal);
    }
}
