using Microsoft.JSInterop;

namespace Neravel.Web.Services;

/// <summary>Keeps settings in the browser's local storage, through the functions in <c>wwwroot/js/app.js</c>.</summary>
/// <param name="js">The JavaScript runtime.</param>
public sealed class LocalStorageSettingsStore(IJSRuntime js) : ISettingsStore
{
    /// <inheritdoc/>
    public async ValueTask<string?> GetAsync(string key)
    {
        try
        {
            return await js.InvokeAsync<string?>("neravelSettings.get", key);
        }
        catch (JSException)
        {
            // Storage can be blocked (private browsing, policies). The app then simply forgets.
            return null;
        }
    }

    /// <inheritdoc/>
    public async ValueTask SetAsync(string key, string? value)
    {
        try
        {
            await js.InvokeVoidAsync("neravelSettings.set", key, value);
        }
        catch (JSException)
        {
            // As above: not remembering is better than failing.
        }
    }

    /// <inheritdoc/>
    public async ValueTask<string?> GetBrowserZoneIdAsync()
    {
        try
        {
            return await js.InvokeAsync<string?>("neravelSettings.browserZone");
        }
        catch (JSException)
        {
            return null;
        }
    }
}
