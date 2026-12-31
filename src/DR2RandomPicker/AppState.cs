using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace DR2RandomPicker;

public enum AppTheme { System, Light, Dark }

public sealed class AppData
{
    public const int MaxCountries = 13;
    public const int MaxTracksPerCountry = 12;

    public HashSet<string> Excluded { get; set; } = [];
    // Kept apart from Excluded, so switching the filter off brings back the manual choices. null: saved before the filter had its own field.
    public bool? ExcludeDlc { get; set; }
    public DrawOptions Options { get; set; } = new();
    public List<DrawnEvent> History { get; set; } = [];
    public AppTheme Theme { get; set; } = AppTheme.System;
    public string? Culture { get; set; }

    // Missing, null or malformed input falls back to defaults; history rows with unknown keys are dropped.
    public static AppData Parse(string? json)
    {
        AppData? d = null;
        if (!string.IsNullOrWhiteSpace(json))
        {
            try { d = JsonSerializer.Deserialize(json, AppJson.Default.AppData); }
            catch (JsonException) { }
        }
        d ??= new AppData();

        d.Excluded ??= [];
        if (d.ExcludeDlc is null)
        {
            // The first version of the filter wrote every DLC key into Excluded.
            d.ExcludeDlc = Catalog.Dlc.Where(k => !Catalog.ClassByKey.ContainsKey(k)).All(d.Excluded.Contains);
            if (d.ExcludeDlc == true) d.Excluded.ExceptWith(Catalog.Dlc);
        }
        d.Options ??= new DrawOptions();
        d.Options = d.Options with
        {
            Countries = Math.Clamp(d.Options.Countries, 1, MaxCountries),
            TracksPerCountry = Math.Clamp(d.Options.TracksPerCountry, 1, MaxTracksPerCountry),
        };
        d.History = (d.History ?? []).Where(IsKnown).ToList();
        if (!Localization.IsSupported(d.Culture)) d.Culture = null;
        return d;
    }

    public string ToJson() => JsonSerializer.Serialize(this, AppJson.Default.AppData);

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

    private static bool IsKnown(DrawnEvent e) =>
        e is not null
        && (Catalog.CarByKey.ContainsKey(e.CarKey) || Catalog.ClassByKey.ContainsKey(e.CarKey))
        && e.Stages is { Length: > 0 } stages
        && stages.All(s => s is not null && Catalog.TrackByKey.ContainsKey(s.TrackKey));
}

[JsonSourceGenerationOptions(UseStringEnumConverter = true)]
[JsonSerializable(typeof(AppData))]
public sealed partial class AppJson : JsonSerializerContext;

public sealed class AppState(IJSRuntime js, Microsoft.Extensions.Logging.ILogger<AppState> log)
{
    public const string StorageKey = "dr2-state-v1";

    public AppData Data { get; private set; } = new();

    public async Task LoadAsync()
    {
        try
        {
            Data = AppData.Parse(await js.InvokeAsync<string?>("localStorage.getItem", StorageKey));
        }
        catch (JSException ex)
        {
            log.LogWarning(ex, "Saved state unavailable; starting empty.");
        }
    }

    public async Task SaveAsync()
    {
        try
        {
            await js.InvokeVoidAsync("localStorage.setItem", StorageKey, Data.ToJson());
        }
        catch (JSException ex)
        {
            log.LogWarning(ex, "State not saved.");
        }
    }

}
