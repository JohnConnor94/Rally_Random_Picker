namespace DR2RandomPicker;

// Early Access 0.7 (November 2026). Later updates add cars and stages.
public static class AssettoCorsaRally
{
    private const Discipline R = Discipline.Rally;

    private static readonly ClassSpec[] ClassSpecs =
    [
        new(R, "H1", ["Lancia Stratos HF", "Fiat 131 Abarth", "Audi Quattro"]),
        new(R, "H2", ["Alpine A110 1.8", "Fiat 124 Abarth Rally 16V"]),
        new(R, "H3", ["Lancia Fulvia Coupé 1.6 HF", "Alfa Romeo GTA 1300 Junior", "Mini Cooper S"]),
        new(R, "A8 Evo2", ["Lancia Delta HF Integrale Evoluzione"]),
        new(R, "A8 Evo3", ["Subaru Impreza S3"]),
        new(R, "K11", ["Peugeot 306 Maxi Kit Car"]),
        new(R, "Rally2", ["Hyundai i20 N Rally2", "Škoda Fabia RS Rally2"]),
        new(R, "R5", ["Volkswagen Polo GTI R5"]),
        new(R, "Rally4", ["Peugeot 208 Rally4"]),
        new(R, "WR Evo1", ["Peugeot 206 WRC"]),
        new(R, "WR Evo2", ["Citroën Xsara WRC"]),
        new(R, "B1", ["Lancia Delta S4"]),
        new(R, "B2", ["Lancia Rally 037 Evo 2"]),
        new(R, "Group S", ["Lancia Delta S4 Evo2 Italtecnica"]),
    ];

    private static IEnumerable<Track> RallyTracks(string country, params (string Name, decimal Km)[] tracks) =>
        tracks.Select(t => new Track(R, country, t.Name, t.Km));

    private static readonly Track[] Tracks =
    [
        .. RallyTracks("France", ("Vallée de Munster Descente", 10m), ("Vallée de Munster Montée", 10m), ("Forêt de Munster", 6m), ("Luttenbach près Munster", 7m), ("Col du petit Ballon", 5m), ("Sommet de Munster", 5m), ("Steigenbach", 8m), ("Forêt de Saverne", 9m), ("Obersteigen", 4m), ("La traversée de La Mossig", 4m)),
        .. RallyTracks("Greece", ("Elatia - Zeli", 11m), ("Zeli - Elatia", 11m), ("Elatia", 4m), ("Elatia Reverse", 6m), ("Zeli", 5m), ("Zeli Reverse", 5m), ("Loutraki - Aghii Theodori", 10m), ("Aghii Theodori - Loutraki", 10m), ("New Loutraki", 4m), ("New Loutraki Reverse", 4m), ("Aghii Theodori", 5m), ("Aghii Theodori Reverse", 5m)),
        .. RallyTracks("Monaco", ("La Bollène-Vésubie - Peïra Cava", 18m), ("Peïra Cava - La Bollène-Vésubie", 18m), ("La Bollène-Vésubie - Turini", 11m), ("Turini - La Bollène-Vésubie", 11m), ("Turini - Peïra Cava", 6m), ("Peïra Cava - Turini", 6m), ("Pra d'Alart", 5m), ("Sommet de Turini", 5m), ("Sisteron - St. Geniez", 13m), ("St. Geniez - Sisteron", 13m), ("Sisteron - Mézien", 7m), ("Mézien - Sisteron", 7m), ("Mézien - St. Geniez", 5m), ("St. Geniez - Mézien", 5m)),
        .. RallyTracks("Sweden", ("Vargåsvägen", 18m), ("Ransbysätter", 18m), ("Vargåsvägen East", 12m), ("Ransbysätter East", 12m), ("Vargåsvägen West", 11m), ("Ransbysätter West", 12m), ("Vargåsvägen South", 10m), ("Ransbysätter South", 10m), ("Yxtjärnshöjden", 12m), ("Gravendal", 12m), ("Yxtjärnshöjden West", 7m), ("Gravendal West", 7m), ("Yxtjärnshöjden East", 6m), ("Gravendal East", 6m)),
        .. RallyTracks("Wales", ("Cwmbiga - Afon Biga", 11m), ("Afon Biga - Cwmbiga", 11m), ("Cwmbiga - Fedw Fain", 6m), ("Fedw Fain - Cwmbiga", 6m), ("Banc Gwyn - Afon Biga", 5m), ("Afon Biga - Banc Gwyn", 5m), ("Afon Bidno - Severn", 4m), ("Severn - Afon Bidno", 4m)),
        .. RallyTracks("Italy", ("Ghiacciodromo Livigno - Main Circuit", 0.9m), ("Ghiacciodromo Livigno - Main Circuit Reverse", 0.9m)),
    ];

    private static readonly TimeOfDay[] Times = [TimeOfDay.Morning, TimeOfDay.Midday, TimeOfDay.Afternoon, TimeOfDay.Sunset, TimeOfDay.Night];

    private static readonly Weather[] Dry = [Weather.Clear, Weather.LightClouds, Weather.HeavyClouds, Weather.LightFog, Weather.HeavyFog];
    private static readonly Weather[] Wet = [Weather.LightRain, Weather.HeavyRain, Weather.Storm];
    private static readonly Weather[] Snowy = [Weather.LightSnow, Weather.HeavySnow, Weather.Blizzard];

    private static Conditions[] Combine(Weather[] weathers) =>
        [.. Times.SelectMany(t => weathers.Select(w => new Conditions(null, t, w)))];

    private static readonly Conditions[] AllWeather = Combine([.. Dry, .. Wet, .. Snowy]);
    private static readonly Conditions[] NoSnow = Combine([.. Dry, .. Wet]);
    private static readonly Conditions[] NoRain = Combine([.. Dry, .. Snowy]);

    private static IReadOnlyList<Conditions> ConditionsFor(Track t) => t.Country switch
    {
        "France" or "Monaco" or "Wales" => AllWeather,
        "Greece" => NoSnow,
        "Sweden" or "Italy" => NoRain,
        _ => throw new ArgumentException($"No conditions preset for {t.Key}.", nameof(t)),
    };

    public static readonly Catalog Catalog = new("acr", "Assetto Corsa Rally", ClassSpecs, Tracks, ConditionsFor);
}
