namespace Neravel.Cli.Tests;

/// <summary>What one run of the tool wrote, and its exit code. Lines end in \n.</summary>
internal sealed record CliResult(int ExitCode, string Output, string Error)
{
    public string[] Lines => Output.TrimEnd('\n').Split('\n');
}
