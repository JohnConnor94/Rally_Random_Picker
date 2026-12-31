using System.Collections.Frozen;

namespace DR2RandomPicker;

public static class DirtRally1
{
    private const Discipline R = Discipline.Rally;
    private const Discipline X = Discipline.Rallycross;
    private const Discipline H = Discipline.Hillclimb;

    private static readonly ClassSpec[] ClassSpecs =
    [
        new(R, "1960s", ["Mini Cooper S", "Lancia Fulvia HF", "Renault Alpine A110"]),
        new(R, "1970s", ["Opel Kadett GT/E 16v", "Fiat 131 Abarth", "Ford Escort Mk II", "Lancia Stratos"]),
        new(R, "1980s", ["BMW E30 M3 Evo Rally", "Ford Sierra Cosworth RS500", "Renault 5 Turbo"]),
        new(R, "Group B (4WD)", ["MG Metro 6R4", "Audi Sport quattro Rallye", "Ford RS200", "Peugeot 205 T16 Evo 2", "Lancia Delta S4"]),
        new(R, "Group B (RWD)", ["Opel Manta 400", "Lancia 037 Evo 2"]),
        new(R, "Group A", ["Ford Escort RS Cosworth", "Subaru Impreza 1995", "Lancia Delta HF Integrale"]),
        new(R, "F2 Kit Car", ["Seat Ibiza Kitcar", "Peugeot 306 Maxi"]),
        new(R, "R4", ["Subaru Impreza WRX STI 2011", "Mitsubishi Lancer Evolution X"]),
        new(R, "2000s", ["Ford Focus RS Rally 2001", "Subaru Impreza 2001", "Ford Focus RS Rally 2007", "Citroën C4 Rally 2010"]),
        new(R, "2010s", ["Mini Countryman Rally Edition", "Ford Fiesta RS Rally", "Volkswagen Polo Rally", "Hyundai i20 Rally"]),
        new(X, "Rallycross Classic", ["Mini Classic Rallycross"]),
        new(X, "Rallycross 1600s", ["Opel Corsa Super 1600", "Renault Clio S1600", "Peugeot 207 S1600"]),
        new(X, "Rallycross Supercars", ["DS Automobiles DS 3", "Ford Fiesta Rallycross", "Volkswagen Polo Rallycross", "Peugeot 208 WRX", "Mini Countryman Rallycross", "Subaru WRX STI"]),
        new(H, "Hillclimb", ["Peugeot 205 T16 Pikes Peak", "Audi Sport quattro S1 PP", "Peugeot 405 T16 Pikes Peak"]),
        new(H, "Modern", ["Peugeot 208 T16 Pikes Peak"]),
    ];

    private static IEnumerable<Track> RallyTracks(string country, params (string Name, decimal Km)[] tracks) =>
        tracks.Select(t => new Track(R, country, t.Name, t.Km));

    private static IEnumerable<Track> PikesPeak(string suffix) =>
    [
        new(H, "USA", $"Pikes Peak - Full Course{suffix}", 19.48m),
        new(H, "USA", $"Pikes Peak - Sector 1{suffix}", 6.33m),
        new(H, "USA", $"Pikes Peak - Sector 2{suffix}", 6.46m),
        new(H, "USA", $"Pikes Peak - Sector 3{suffix}", 7.08m),
    ];

    private static readonly Track[] Tracks =
    [
        .. RallyTracks("Greece", ("Anodou Farmakas", 9.67m), ("Kathodo Leontiou", 9.67m), ("Pomona Ékrixi", 5.09m), ("Ampelonas Ormi", 4.86m), ("Koryfi Dafni", 4.58m), ("Fourkéta Kourva", 4.52m), ("Perasma Platani", 10.69m), ("Tsiristra Théa", 10.36m), ("Ourea Spevsi", 5.74m), ("Ypsona tou Dasos", 5.38m), ("Abies Koiláda", 7.09m), ("Pedines Epidaxi", 6.60m)),
        .. RallyTracks("Wales", ("Sweet Lamb", 9.94m), ("Geufron Forest", 10.06m), ("Pant Mawr", 4.79m), ("Pant Mawr Reverse", 4.82m), ("Bidno Moorland", 4.99m), ("Bidno Moorland Reverse", 5.17m), ("River Severn Valley", 11.40m), ("Bronfelen", 11.44m), ("Fferm Wynt", 5.72m), ("Fferm Wynt Reverse", 5.72m), ("Dyffryn Afon", 5.72m), ("Dyffryn Afon Reverse", 5.72m)),
        .. RallyTracks("Monaco", ("Pra d'Alart", 9.83m), ("Col de Turini Départ", 9.83m), ("Gordolon - Courte montée", 5.18m), ("Col de Turini - Descente", 5.18m), ("Col de Turini - Sprint en montée", 4.73m), ("Col de Turini - Sprint en descente", 4.73m), ("Vallée descendante", 10.87m), ("Route de Turini", 10.81m), ("Col de Turini - Départ en descente", 6.85m), ("Route de Turini Montée", 6.84m), ("Route de Turini Descente", 4.02m), ("Approche du Col de Turini - Montée", 3.95m)),
        .. RallyTracks("Germany", ("Oberstein", 11.68m), ("Frauenberg", 11.68m), ("Waldaufstieg", 5.39m), ("Waldabstieg", 6.02m), ("Kreuzungsring", 6.32m), ("Kreuzungsring Reverse", 5.69m), ("Hammerstein", 10.81m), ("Ruschberg", 10.70m), ("Verbundsring", 5.86m), ("Verbundsring Reverse", 5.55m), ("Flugzeugring", 4.94m), ("Flugzeugring Reverse", 5.13m)),
        .. RallyTracks("Finland", ("Kontinjärvi", 15.05m), ("Hämelahti", 14.96m), ("Kailajärvi", 7.51m), ("Paskuri", 7.55m), ("Naarajärvi", 7.43m), ("Jyrkysjärvi", 7.34m), ("Kakaristo", 16.20m), ("Pitkäjärvi", 16.20m), ("Iso Oksjärvi", 8.04m), ("Oksala", 8.05m), ("Kotajärvi", 8.10m), ("Järvenkylä", 8.10m)),
        .. RallyTracks("Sweden", ("Ransbysäter", 11.90m), ("Norraskoga", 11.50m), ("Älgsjön Sprint", 5.24m), ("Skogsrallyt", 4.80m), ("Stor-jangen Sprint", 6.60m), ("Stor-jangen Sprint Reverse", 6.60m), ("Hamra", 12.10m), ("Lysvik", 12.10m), ("Elgsjön", 7.00m), ("Älgsjön", 7.00m), ("Östra Hinnsjön", 4.90m), ("Björklangen", 4.90m)),
        new(X, "England", "Lydden Hill - Full Circuit", 1.4m),
        new(X, "England", "Lydden Hill - Clubman Circuit", null),
        new(X, "England", "Lydden Hill - Junior Circuit", null),
        new(X, "Norway", "Hell - Full Circuit", 1.0m),
        new(X, "Norway", "Hell - Clubman Circuit", null),
        new(X, "Sweden", "Höljes - Full Circuit", 1.2m),
        new(X, "Sweden", "Höljes - Clubman Circuit", null),
        new(X, "Sweden", "Höljes - Junior Circuit", null),
        .. PikesPeak(""),
        .. PikesPeak(" (Mixed Surface)"),
        .. PikesPeak(" (Gravel)"),
    ];

    private static Conditions C(TimeOfDay t, Weather w) => new(null, t, w);

    private static readonly Conditions[] RallycrossPresets =
    [
        C(TimeOfDay.Midday, Weather.Sunny),
        C(TimeOfDay.Afternoon, Weather.Clear),
        C(TimeOfDay.Afternoon, Weather.Overcast),
        C(TimeOfDay.Afternoon, Weather.Rain),
    ];

    private static readonly Conditions[] HillclimbPresets =
    [
        C(TimeOfDay.Afternoon, Weather.Sunny),
        C(TimeOfDay.Afternoon, Weather.Rain),
        C(TimeOfDay.Afternoon, Weather.Overcast),
        C(TimeOfDay.Sunset, Weather.Clear),
    ];

    private static readonly FrozenDictionary<string, Conditions[]> RallyPresets = new Dictionary<string, Conditions[]>
    {
        ["Greece"] =
        [
            C(TimeOfDay.Morning, Weather.Clear),
            C(TimeOfDay.Midday, Weather.Sunny),
            C(TimeOfDay.Sunset, Weather.Clear),
            C(TimeOfDay.Night, Weather.Clear),
        ],
        ["Wales"] =
        [
            C(TimeOfDay.Morning, Weather.Overcast),
            C(TimeOfDay.Morning, Weather.Rain),
            C(TimeOfDay.Afternoon, Weather.Overcast),
            C(TimeOfDay.Midday, Weather.Cloudy),
            C(TimeOfDay.Night, Weather.Overcast),
            C(TimeOfDay.Night, Weather.Rain),
        ],
        ["Monaco"] =
        [
            C(TimeOfDay.Afternoon, Weather.Mist),
            C(TimeOfDay.Afternoon, Weather.Snow),
            C(TimeOfDay.Midday, Weather.Sunny),
            C(TimeOfDay.Afternoon, Weather.Cloudy),
            C(TimeOfDay.Night, Weather.Mist),
            new(Surface.Wet, TimeOfDay.Night), // The game labels it "Night / Wet", without a weather.
            C(TimeOfDay.Night, Weather.Snow),
        ],
        ["Germany"] =
        [
            C(TimeOfDay.Morning, Weather.Overcast),
            C(TimeOfDay.Morning, Weather.Rain),
            C(TimeOfDay.Midday, Weather.Clear),
            C(TimeOfDay.Morning, Weather.Clear),
            C(TimeOfDay.Night, Weather.Clear),
        ],
        ["Finland"] =
        [
            C(TimeOfDay.Morning, Weather.Overcast),
            C(TimeOfDay.Morning, Weather.Rain),
            C(TimeOfDay.Midday, Weather.Sunny),
            C(TimeOfDay.Afternoon, Weather.Clear),
            C(TimeOfDay.Night, Weather.Clear),
        ],
        ["Sweden"] =
        [
            C(TimeOfDay.Afternoon, Weather.Mist),
            C(TimeOfDay.Afternoon, Weather.Snow),
            C(TimeOfDay.Midday, Weather.Sunny),
            C(TimeOfDay.Afternoon, Weather.Cloudy),
            C(TimeOfDay.Night, Weather.Mist),
            C(TimeOfDay.Night, Weather.Overcast),
            C(TimeOfDay.Night, Weather.Snow),
        ],
    }.ToFrozenDictionary();

    private static IReadOnlyList<Conditions> ConditionsFor(Track t) => t.Discipline switch
    {
        X => RallycrossPresets,
        H => HillclimbPresets,
        _ => RallyPresets[t.Country],
    };

    public static readonly Catalog Catalog = new("dr1", "DiRT Rally", ClassSpecs, Tracks, ConditionsFor);
}
