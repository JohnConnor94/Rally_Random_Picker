using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace DR2RandomPicker;

public enum AppTheme { System, Light, Dark }

public sealed class GameData
{
    [JsonIgnore]
    public Catalog Catalog { get; private set; } = null!;

    public HashSet<string> Excluded { get; set; } = [];
    // Kept apart from Excluded, so switching the filter off brings back the manual choices. null: saved before the filter had its own field.
    public bool? ExcludeDlc { get; set; }
    public DrawOptions Options { get; set; } = new();
    public List<DrawnEvent> History { get; set; } = [];

    // Missing, null or malformed input falls back to defaults; history rows with unknown keys are dropped.
    public static GameData Parse(Catalog catalog, string? json)
    {
        GameData? d = null;
        if (!string.IsNullOrWhiteSpace(json))
        {
            try { d = JsonSerializer.Deserialize(json, AppJson.Default.GameData); }
            catch (JsonException) { }
        }
        d ??= new GameData();
        d.Catalog = catalog;

        d.Excluded ??= [];
        if (d.ExcludeDlc is null)
        {
            // The first version of the filter wrote every DLC key into Excluded.
            d.ExcludeDlc = catalog.Dlc.Count > 0 && catalog.Dlc.Where(k => !catalog.ClassByKey.ContainsKey(k)).All(d.Excluded.Contains);
            if (d.ExcludeDlc == true) d.Excluded.ExceptWith(catalog.Dlc);
        }
        d.Options ??= new DrawOptions();
        d.Options = d.Options with
        {
            Countries = Math.Clamp(d.Options.Countries, 1, catalog.MaxCountries),
            TracksPerCountry = Math.Clamp(d.Options.TracksPerCountry, 1, catalog.MaxTracksPerCountry),
        };
        d.History = (d.History ?? []).Where(d.IsKnown).ToList();
        return d;
    }

    public string ToJson() => JsonSerializer.Serialize(this, AppJson.Default.GameData);

    // Turned off by the DLC filter: the manual choice is kept but cannot be changed.
    public bool IsLocked(string key) => ExcludeDlc == true && Catalog.Dlc.Contains(key);

    public bool IsIncluded(string key) => !Excluded.Contains(key) && !IsLocked(key);

    public IReadOnlySet<string> AllExcluded => ExcludeDlc == true ? Excluded.Union(Catalog.Dlc).ToHashSet() : Excluded;

    // true: all keys included; false: all excluded; null: mixed (checkbox indeterminate). Locked keys do not count.
    public bool? GroupState(IReadOnlyCollection<string> keys)
    {
        var free = keys.Count(k => !IsLocked(k));
        var included = keys.Count(IsIncluded);
        if (included == 0) return false;
        if (included == free) return true;
        return null;
    }

    public void SetIncluded(IEnumerable<string> keys, bool included)
    {
        foreach (var k in keys.Where(k => !IsLocked(k)))
        {
            if (included) Excluded.Remove(k);
            else Excluded.Add(k);
        }
    }

    private bool IsKnown(DrawnEvent e) =>
        e is not null
        && (Catalog.CarByKey.ContainsKey(e.CarKey) || Catalog.ClassByKey.ContainsKey(e.CarKey))
        && e.Stages is { Length: > 0 } stages
        && stages.All(s => s is not null && Catalog.TrackByKey.ContainsKey(s.TrackKey));
}

public sealed class AppSettings
{
    public AppTheme Theme { get; set; } = AppTheme.System;
    public string? Culture { get; set; }
    // Id of the catalog whose tab was open last.
    public string? Game { get; set; }

    // Missing, null or malformed input falls back to defaults.
    public static AppSettings Parse(string? json)
    {
        AppSettings? s = null;
        if (!string.IsNullOrWhiteSpace(json))
        {
            try { s = JsonSerializer.Deserialize(json, AppJson.Default.AppSettings); }
            catch (JsonException) { }
        }
        s ??= new AppSettings();
        if (!Localization.IsSupported(s.Culture)) s.Culture = null;
        return s;
    }

    public string ToJson() => JsonSerializer.Serialize(this, AppJson.Default.AppSettings);
}

[JsonSourceGenerationOptions(UseStringEnumConverter = true)]
[JsonSerializable(typeof(GameData))]
[JsonSerializable(typeof(AppSettings))]
public sealed partial class AppJson : JsonSerializerContext;

public sealed class AppState(IJSRuntime js, Microsoft.Extensions.Logging.ILogger<AppState> log)
{
    private const string SettingsKey = "rally-settings-v1";

    public AppSettings Settings { get; private set; } = AppSettings.Parse(null);

    // Same order as Games.All.
    public GameData[] Data { get; private set; } = [.. Games.All.Select(c => GameData.Parse(c, null))];

    public async Task LoadAsync()
    {
        try
        {
            for (var i = 0; i < Data.Length; i++)
                Data[i] = GameData.Parse(Games.All[i], await ReadAsync(StorageKey(Games.All[i])));

            var settings = await ReadAsync(SettingsKey);
            // Theme and culture used to live in the DiRT Rally 2.0 state, and its next save drops them: keep them now.
            Settings = AppSettings.Parse(settings ?? await ReadAsync(StorageKey(DirtRally2.Catalog)));
            if (settings is null) await SaveSettingsAsync();
        }
        catch (JSException ex)
        {
            log.LogWarning(ex, "Saved state unavailable; starting empty.");
        }
    }

    public Task SaveAsync(GameData data) => WriteAsync(StorageKey(data.Catalog), data.ToJson());

    public Task SaveSettingsAsync() => WriteAsync(SettingsKey, Settings.ToJson());

    private static string StorageKey(Catalog catalog) => $"{catalog.Id}-state-v1";

    private ValueTask<string?> ReadAsync(string key) => js.InvokeAsync<string?>("localStorage.getItem", key);

    private async Task WriteAsync(string key, string json)
    {
        try
        {
            await js.InvokeVoidAsync("localStorage.setItem", key, json);
        }
        catch (JSException ex)
        {
            log.LogWarning(ex, "State not saved.");
        }
    }
}
