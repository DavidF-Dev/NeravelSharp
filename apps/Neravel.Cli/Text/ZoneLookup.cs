namespace Neravel.Cli.Text;

internal static class ZoneLookup
{
    /// <summary>Returns the named zone, or the local zone when no name is given.</summary>
    public static TimeZoneInfo Resolve(string? id, TimeZoneInfo local)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return local;
        }

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(id.Trim());
        }
        catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            throw new CliException($"Unknown time zone '{id}'. Use an IANA name such as Europe/Madrid or UTC.", ex);
        }
    }
}
