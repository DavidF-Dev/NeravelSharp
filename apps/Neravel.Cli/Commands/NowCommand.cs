using Neravel.Cli.Text;

namespace Neravel.Cli.Commands;

/// <summary>Prints the current Neravel reading.</summary>
internal static class NowCommand
{
    public static int Run(CliContext context, string? zoneId, string? format)
    {
        TimeZoneInfo zone = ZoneLookup.Resolve(zoneId, context.LocalZone);
        NeravelDateTime now = new NeravelClock(context.Time, zone).Now;
        context.Out.WriteLine(NowFormat.Write(now, format ?? NowFormat.Default));
        return 0;
    }
}
