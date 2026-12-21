using Microsoft.AspNetCore.Components;

namespace Neravel.Web.Layout;

/// <summary>Works out which page the browser is on.</summary>
internal static class CurrentPage
{
    /// <summary>Whether the current address is the page at <paramref name="path"/> ("" for Now, "learn" for Learn).</summary>
    public static bool Is(NavigationManager navigation, string path)
    {
        string relative = navigation.ToBaseRelativePath(navigation.Uri);
        int end = relative.IndexOfAny(['?', '#']);
        string page = end < 0 ? relative : relative[..end];
        return string.Equals(page.TrimEnd('/'), path, StringComparison.OrdinalIgnoreCase);
    }
}
