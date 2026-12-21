namespace Neravel.Web.Model;

/// <summary>Labels for Neravel months.</summary>
public static class MonthText
{
    /// <summary>The 26 months, A to Z.</summary>
    public static IReadOnlyList<NeravelMonth> All { get; } = Enum.GetValues<NeravelMonth>();

    /// <summary>"B · Bernal".</summary>
    public static string Label(NeravelMonth month) => month.GetLetter() + " · " + month.GetSpokenName();

    /// <summary>Reads a month letter such as "B"; null if it is not one.</summary>
    public static NeravelMonth? FromLetter(string? letter)
    {
        if (letter is not { Length: 1 } || letter[0] is < 'A' or > 'Z')
        {
            return null;
        }

        return (NeravelMonth)(letter[0] - 'A');
    }
}
