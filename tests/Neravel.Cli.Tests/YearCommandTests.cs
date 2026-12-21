namespace Neravel.Cli.Tests;

public class YearCommandTests
{
    [Fact]
    public void Year_NoArguments_ShowsCurrentYearAndMarksCurrentMonth()
    {
        CliResult result = CliRunner.Run("year");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(
            """
            2027
            26 months of 14 days in 13 pairs, then 1 threshold day.
            Every month starts on a Friday.

            A+B  A  Aren    1 Jan to 14 Jan
                 B  Bernal 15 Jan to 28 Jan  <- today

            C+D  C  Ciren  29 Jan to 11 Feb
                 D  Doria  12 Feb to 25 Feb
            """.ReplaceLineEndings("\n"),
            string.Join('\n', result.Lines[..9]));
        Assert.EndsWith(
            """
            Y+Z  Y  Yorin   3 Dec to 16 Dec
                 Z  Zyra   17 Dec to 30 Dec

            Threshold day
                 Z15       31 Dec

            """.ReplaceLineEndings("\n"),
            result.Output,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Year_ListsAllPairsAndMonths()
    {
        CliResult result = CliRunner.Run("year", "2027");

        Assert.Equal(13, result.Lines.Count(l => l.Length > 3 && l[1] == '+'));
        for (NeravelMonth month = NeravelMonth.A; month <= NeravelMonth.Z; month++)
        {
            Assert.Contains($"{month.GetLetter()}  {month.GetSpokenName()}", result.Output, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Year_LeapYear_ListsTwoThresholdDays()
    {
        CliResult result = CliRunner.Run("year", "2028");

        Assert.Equal("26 months of 14 days in 13 pairs, then 2 threshold days.", result.Lines[1]);
        Assert.Equal("Every month starts on a Saturday.", result.Lines[2]);
        Assert.Contains("     F  Faron  11 Mar to 24 Mar\n", result.Output, StringComparison.Ordinal);
        Assert.EndsWith(
            """
            Threshold days
                 Z15       30 Dec
                 Z16       31 Dec

            """.ReplaceLineEndings("\n"),
            result.Output,
            StringComparison.Ordinal);
        Assert.DoesNotContain("today", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Year_OnThresholdDay_MarksThresholdDay()
    {
        DateTimeOffset lastDay = new(2027, 12, 31, 12, 0, 0, TimeSpan.Zero);

        CliResult result = CliRunner.Run(lastDay, TimeZoneInfo.Utc, "year");

        Assert.Equal("     Z15       31 Dec  <- today", result.Lines[^1]);
        Assert.Single(result.Lines, l => l.EndsWith("<- today", StringComparison.Ordinal));
    }

    [Fact]
    public void Year_MonthInsteadOfYear_FailsWithMessage()
    {
        CliResult result = CliRunner.Run("year", "B");

        Assert.Equal(1, result.ExitCode);
        Assert.Equal("neravel: 'B' is not a year. For one month, use 'neravel cal'.\n", result.Error);
    }

    [Fact]
    public void Year_TooManyArguments_IsUsageError()
    {
        CliResult result = CliRunner.Run("year", "2027", "2028");

        Assert.Equal(2, result.ExitCode);
        Assert.EndsWith("Run 'neravel year --help' for usage.\n", result.Error, StringComparison.Ordinal);
    }
}
