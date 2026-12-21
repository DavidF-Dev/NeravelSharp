namespace Neravel.Cli.Text;

internal static class MonthText
{
    /// <summary>Reads a month from its letter or spoken name, ignoring case.</summary>
    public static bool TryParse(string text, out NeravelMonth month)
    {
        string trimmed = text.Trim();
        for (NeravelMonth candidate = NeravelMonth.A; candidate <= NeravelMonth.Z; candidate++)
        {
            if (string.Equals(trimmed, candidate.GetLetter().ToString(), StringComparison.OrdinalIgnoreCase)
                || string.Equals(trimmed, candidate.GetSpokenName(), StringComparison.OrdinalIgnoreCase))
            {
                month = candidate;
                return true;
            }
        }

        month = default;
        return false;
    }
}
