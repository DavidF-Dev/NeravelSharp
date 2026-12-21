namespace Neravel.Cli.Tests;

public class DurationCommandTests
{
    private const string NinetyMinutes = """
        1 h 30 min = 6.25 nh
                   = 625 nmin
                   = 62500 ticks
                   = 6.25% of a day

        """;

    [Theory]
    [InlineData("90m")]
    [InlineData("90min")]
    [InlineData("1h30m")]
    [InlineData("1.5h")]
    [InlineData("1:30")]
    [InlineData("1:30:00")]
    [InlineData("5400s")]
    public void Duration_CivilNinetyMinutes_IsSixPointTwoFiveNeravelHours(string input)
    {
        CliResult result = CliRunner.Run("duration", input);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(NinetyMinutes.ReplaceLineEndings("\n"), result.Output);
    }

    [Fact]
    public void Duration_CivilNotWholeTicks_IsCutToWholeTick()
    {
        Assert.Equal(
            """
            8 h = 33.3333 nh
                = 3333.33 nmin
                = 333333 ticks
                = 33.3333% of a day
                  (cut to a whole tick: a tick is 86.4 ms)

            """.ReplaceLineEndings("\n"),
            CliRunner.Run("duration", "8h").Output);
    }

    [Theory]
    [InlineData("6.25nh")]
    [InlineData("6.25 nh")]
    [InlineData("6.25NH")]
    public void Duration_NeravelHours_PrintsCivilAndOtherUnits(string input)
    {
        Assert.Equal(
            """
            6.25 nh = 1 h 30 min
                    = 625 nmin
                    = 62500 ticks
                    = 6.25% of a day

            """.ReplaceLineEndings("\n"),
            CliRunner.Run("duration", input).Output);
    }

    [Fact]
    public void Duration_NeravelMinutesAsTwoArguments_PrintsCivil()
    {
        Assert.Equal(
            """
            20 nmin = 2 min 52.8 s
                    = 0.2 nh
                    = 2000 ticks
                    = 0.2% of a day

            """.ReplaceLineEndings("\n"),
            CliRunner.Run("duration", "20", "nmin").Output);
    }

    [Theory]
    [InlineData("1tick", "1 tick = 0.0864 s")]
    [InlineData("62500ticks", "62500 ticks = 1 h 30 min")]
    [InlineData("6.25%", "6.25% = 1 h 30 min")]
    [InlineData("100nh", "100 nh = 24 h")]
    [InlineData("1nh", "1 nh = 14 min 24 s")]
    [InlineData("1nmin", "1 nmin = 8.64 s")]
    [InlineData("-6.25nh", "-6.25 nh = -1 h 30 min")]
    public void Duration_NeravelUnits_PrintsCivilFirst(string input, string firstLine)
    {
        Assert.Equal(firstLine, CliRunner.Run("duration", input).Lines[0]);
    }

    [Fact]
    public void Duration_NegativeAfterSeparator_IsAccepted()
    {
        Assert.Equal("-6.25 nh = -1 h 30 min", CliRunner.Run("duration", "--", "-6.25nh").Lines[0]);
    }

    [Fact]
    public void Duration_NeravelNotWholeTicks_FailsWithMessage()
    {
        CliResult result = CliRunner.Run("duration", "1.23456nh");

        Assert.Equal(1, result.ExitCode);
        Assert.Equal("neravel: '1.23456nh' is not a whole number of ticks. A tick is 0.0001 nh, 0.01 nmin or 0.0001%.\n", result.Error);
    }

    [Theory]
    [InlineData("soon")]
    [InlineData("1:75")]
    [InlineData("6.25 nhh")]
    [InlineData("1h30")]
    public void Duration_UnreadableText_FailsWithMessage(string input)
    {
        CliResult result = CliRunner.Run("duration", input);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal("", result.Output);
        Assert.StartsWith($"neravel: Cannot read '{input}' as a duration.", result.Error, StringComparison.Ordinal);
    }
}
