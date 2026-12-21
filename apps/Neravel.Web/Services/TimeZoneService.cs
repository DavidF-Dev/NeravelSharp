using Neravel.Web.Model;

namespace Neravel.Web.Services;

/// <summary>
/// The time zone the app shows times in, and the cities on the world clock.
/// Both are remembered between visits. Raises <see cref="Changed"/> when either changes.
/// </summary>
public sealed class TimeZoneService
{
    /// <summary>The storage key for the chosen zone ID. Absent means the browser's zone.</summary>
    public const string ZoneKey = "neravel.zone";

    /// <summary>The storage key for the world clock's zone IDs, comma-separated.</summary>
    public const string CitiesKey = "neravel.cities";

    private readonly ISettingsStore _store;
    private readonly TimeProvider _timeProvider;
    private readonly List<string> _worldZoneIds = [.. City.DefaultWorldZoneIds];
    private Task? _initialization;

    /// <summary>Uses <paramref name="store"/> for memory and <paramref name="timeProvider"/> for the current instant.</summary>
    public TimeZoneService(ISettingsStore store, TimeProvider timeProvider)
    {
        _store = store;
        _timeProvider = timeProvider;
        BrowserZone = timeProvider.LocalTimeZone;
        Zone = BrowserZone;
        Clock = new NeravelClock(timeProvider, Zone);
    }

    /// <summary>Raised after the zone or the world clock's cities change.</summary>
    public event Action? Changed;

    /// <summary>Whether the stored settings have been read.</summary>
    public bool IsReady { get; private set; }

    /// <summary>The browser's own time zone.</summary>
    public TimeZoneInfo BrowserZone { get; private set; }

    /// <summary>The zone times are shown in.</summary>
    public TimeZoneInfo Zone { get; private set; }

    /// <summary>Whether <see cref="Zone"/> is the browser's own zone rather than one the visitor chose.</summary>
    public bool IsBrowserZone { get; private set; } = true;

    /// <summary>A clock reading the current time in <see cref="Zone"/>.</summary>
    public NeravelClock Clock { get; private set; }

    /// <summary>The world clock's zones, in the order added.</summary>
    public IReadOnlyList<string> WorldZoneIds => _worldZoneIds;

    /// <summary>The current instant.</summary>
    public DateTimeOffset UtcNow => _timeProvider.GetUtcNow();

    /// <summary>The time provider, for timers.</summary>
    public TimeProvider TimeProvider => _timeProvider;

    /// <summary>Reads the browser's zone and the stored settings. Safe to call more than once.</summary>
    public Task InitializeAsync() => _initialization ??= LoadAsync();

    /// <summary>Shows times in <paramref name="zoneId"/>; null or an unknown ID means the browser's zone.</summary>
    public async Task SetZoneAsync(string? zoneId)
    {
        TimeZoneInfo? zone = City.TryFindZone(zoneId);
        UseZone(zone ?? BrowserZone, zone is null);
        await _store.SetAsync(ZoneKey, zone?.Id);
        Changed?.Invoke();
    }

    /// <summary>Adds <paramref name="zoneId"/> to the world clock, if known and not there already.</summary>
    public async Task AddWorldZoneAsync(string zoneId)
    {
        if (City.TryFindZone(zoneId) is null || _worldZoneIds.Contains(zoneId, StringComparer.Ordinal))
        {
            return;
        }

        _worldZoneIds.Add(zoneId);
        await SaveWorldZonesAsync();
    }

    /// <summary>Removes <paramref name="zoneId"/> from the world clock.</summary>
    public async Task RemoveWorldZoneAsync(string zoneId)
    {
        if (_worldZoneIds.Remove(zoneId))
        {
            await SaveWorldZonesAsync();
        }
    }

    private async Task LoadAsync()
    {
        if (City.TryFindZone(await _store.GetBrowserZoneIdAsync()) is { } browser)
        {
            BrowserZone = browser;
        }

        TimeZoneInfo? chosen = City.TryFindZone(await _store.GetAsync(ZoneKey));
        UseZone(chosen ?? BrowserZone, chosen is null);

        string? cities = await _store.GetAsync(CitiesKey);
        if (cities is not null)
        {
            _worldZoneIds.Clear();
            _worldZoneIds.AddRange(cities
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(id => City.TryFindZone(id) is not null)
                .Distinct(StringComparer.Ordinal));
        }

        IsReady = true;
        Changed?.Invoke();
    }

    private void UseZone(TimeZoneInfo zone, bool isBrowserZone)
    {
        Zone = zone;
        IsBrowserZone = isBrowserZone;
        Clock = new NeravelClock(_timeProvider, zone);
    }

    private async Task SaveWorldZonesAsync()
    {
        await _store.SetAsync(CitiesKey, string.Join(',', _worldZoneIds));
        Changed?.Invoke();
    }
}
