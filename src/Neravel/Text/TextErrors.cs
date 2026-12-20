namespace Neravel.Text;

internal static class TextErrors
{
    public static FormatException InvalidFormat(string typeName) =>
        new($"The format string is not valid for {typeName}.");

    public static FormatException InvalidText(string typeName) =>
        new($"The text is not a valid {typeName}.");

    public static FormatException FromStatus(ParseStatus status, string typeName) => status switch
    {
        ParseStatus.InvalidFormat => InvalidFormat(typeName),
        ParseStatus.CenturyRequired => new FormatException(
            "The format has a two-digit year but no four-digit year. Use an overload that takes twoDigitYearMax."),
        _ => InvalidText(typeName),
    };
}
