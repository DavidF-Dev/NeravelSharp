namespace Neravel.Cli.Tests;

public class HelpAndAboutTests
{
    [Theory]
    [InlineData("about")]
    [InlineData("explain")]
    public void About_ExplainsNeravel(string command)
    {
        CliResult result = CliRunner.Run(command);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal("Neravel is a calendar and a clock.", result.Lines[0]);
        Assert.Contains("  1 nh   = 14 min 24 s\n", result.Output, StringComparison.Ordinal);
        Assert.Contains("  1 nmin = 8.64 s\n", result.Output, StringComparison.Ordinal);
        Assert.Contains("  1 tick = 86.4 ms\n", result.Output, StringComparison.Ordinal);
        Assert.Contains("More about Neravel: http://neravel.com/\n", result.Output, StringComparison.Ordinal);
        Assert.Contains("not affiliated with Neravel's authors", result.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("\r", result.Output, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("now", "neravel now --format long")]
    [InlineData("cal", "neravel cal 2027 B")]
    [InlineData("year", "neravel year 2028")]
    [InlineData("convert", "neravel convert 2027-01-15")]
    [InlineData("duration", "neravel duration 90m")]
    [InlineData("about", "neravel about")]
    public void Help_OnEachCommand_ShowsDescriptionAndExamples(string command, string example)
    {
        CliResult result = CliRunner.Run(command, "--help");

        Assert.Equal(0, result.ExitCode);
        Assert.StartsWith("Description:", result.Output, StringComparison.Ordinal);
        Assert.Contains($"neravel {command}", result.Output, StringComparison.Ordinal);
        Assert.Contains("\nExamples:\n", result.Output, StringComparison.Ordinal);
        Assert.Contains($"\n  {example}\n", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Help_OnRoot_ListsCommandsAndFormats()
    {
        CliResult result = CliRunner.Run("--help");

        Assert.Equal(0, result.ExitCode);
        foreach (string command in new[] { "now", "cal", "year", "convert", "duration", "about" })
        {
            Assert.Contains($"\n  {command}", result.Output, StringComparison.Ordinal);
        }

        Assert.Contains("Formats:\n  standard  date and time, sortable: 2027-B01 627:083\n", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Version_PrintsVersion()
    {
        CliResult result = CliRunner.Run("--version");

        Assert.Equal(0, result.ExitCode);
        Assert.NotEmpty(result.Output.Trim());
    }

    [Fact]
    public void UnknownCommand_IsUsageError()
    {
        CliResult result = CliRunner.Run("calendar");

        Assert.Equal(2, result.ExitCode);
        Assert.Equal("", result.Output);
        Assert.StartsWith("neravel: ", result.Error, StringComparison.Ordinal);
        Assert.Contains("'calendar'", result.Error, StringComparison.Ordinal);
        Assert.EndsWith("\nRun 'neravel --help' for usage.\n", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public void UnknownOption_IsUsageError()
    {
        CliResult result = CliRunner.Run("now", "--colour");

        Assert.Equal(2, result.ExitCode);
        Assert.EndsWith("Run 'neravel now --help' for usage.\n", result.Error, StringComparison.Ordinal);
    }
}
