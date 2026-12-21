using Microsoft.Extensions.Time.Testing;

namespace Neravel.Cli.Tests;

/// <summary>Runs the tool in memory with a fixed clock and zone.</summary>
internal static class CliRunner
{
    /// <summary>15 January 2027 at 15:03 UTC: 2027-B01 627:083 in UTC.</summary>
    public static readonly DateTimeOffset DefaultNow = new(2027, 1, 15, 15, 3, 0, TimeSpan.Zero);

    public static CliResult Run(params string[] args) => Run(DefaultNow, TimeZoneInfo.Utc, args);

    public static CliResult Run(DateTimeOffset now, TimeZoneInfo localZone, params string[] args)
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };
        CliContext context = new(output, error, new FakeTimeProvider(now), localZone);
        int exitCode = CliApp.Run(args, context);
        return new CliResult(exitCode, output.ToString(), error.ToString());
    }
}
