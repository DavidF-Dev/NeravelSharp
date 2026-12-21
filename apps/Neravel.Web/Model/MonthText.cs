namespace Neravel.Web.Model;

/// <summary>Labels for Neravel months.</summary>
public static class MonthText
{
    /// <summary>The 26 months, A to Z.</summary>
    public static IReadOnlyList<NeravelMonth> All { get; } = Enum.GetValues<NeravelMonth>();

    /// <summary>"B · Bernal".</summary>
    public static string Label(NeravelMonth month) => month.GetLetter() + " · " + month.GetSpokenName();
}
