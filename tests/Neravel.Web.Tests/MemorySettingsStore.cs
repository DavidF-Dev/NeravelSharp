using Neravel.Web.Services;

namespace Neravel.Web.Tests;

/// <summary>Settings kept in a dictionary, with a fixed browser zone.</summary>
internal sealed class MemorySettingsStore(string? browserZoneId = "Europe/London") : ISettingsStore
{
    public Dictionary<string, string> Values { get; } = [];

    public ValueTask<string?> GetAsync(string key) =>
        ValueTask.FromResult(Values.TryGetValue(key, out string? value) ? value : null);

    public ValueTask SetAsync(string key, string? value)
    {
        if (value is null)
        {
            Values.Remove(key);
        }
        else
        {
            Values[key] = value;
        }

        return ValueTask.CompletedTask;
    }

    public ValueTask<string?> GetBrowserZoneIdAsync() => ValueTask.FromResult(browserZoneId);
}
