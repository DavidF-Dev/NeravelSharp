namespace Neravel.Web.Services;

/// <summary>Where the app keeps the visitor's choices between visits, and how it learns the browser's zone.</summary>
public interface ISettingsStore
{
    /// <summary>The stored value for <paramref name="key"/>, or null.</summary>
    ValueTask<string?> GetAsync(string key);

    /// <summary>Stores <paramref name="value"/> under <paramref name="key"/>; null removes it.</summary>
    ValueTask SetAsync(string key, string? value);

    /// <summary>The browser's IANA time zone ID, or null if it cannot tell.</summary>
    ValueTask<string?> GetBrowserZoneIdAsync();
}
