namespace Neravel.Cli;

/// <summary>What a command needs from the outside world, so tests can supply their own.</summary>
internal sealed record CliContext(TextWriter Out, TextWriter Error, TimeProvider Time, TimeZoneInfo LocalZone)
{
    public static CliContext System => new(Console.Out, Console.Error, TimeProvider.System, TimeZoneInfo.Local);
}
