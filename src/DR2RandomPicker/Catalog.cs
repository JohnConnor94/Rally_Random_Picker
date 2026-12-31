using System.Collections.Frozen;

namespace DR2RandomPicker;

public enum Discipline { Rally, Rallycross }
public enum TimeOfDay { Daytime, Sunset, Dusk, Night }
public enum Weather { Clear, PartlyCloudy, Cloudy, Overcast, LightShowers, Showers, LightRain, Rain, HeavyRain, LightSnow, HeavySnow }
public enum Surface { Dry, Wet, Snow }

public readonly record struct Conditions(Surface Surface, TimeOfDay? Time = null, Weather? Weather = null);

public sealed record CarClass(Discipline Discipline, string Name)
{
    public string Key => $"class|{Discipline}|{Name}";
}

public sealed record Car(CarClass Class, string Name)
{
    public string Key => $"car|{Class.Discipline}|{Class.Name}|{Name}";
}

public sealed record Track(Discipline Discipline, string Country, string Name, decimal Km)
{
    public string Key => $"track|{Discipline}|{Country}|{Name}";
}

public static class Catalog
{
    private const Discipline R = Discipline.Rally;
    private const Discipline X = Discipline.Rallycross;

    private sealed record ClassSpec(Discipline D, string Name, string[] Cars);

    private static readonly ClassSpec[] ClassSpecs =
    [
        new(R, "H1 FWD", ["DS Automobiles DS 21", "Lancia Fulvia HF", "Mini Cooper S"]),
        new(R, "H2 FWD", ["Peugeot 205 GTI", "Volkswagen Golf GTI 16V"]),
        new(R, "H2 RWD", ["Alpine Renault A110 1600 S", "Fiat 131 Abarth Rally", "Ford Escort Mk II", "Opel Kadett C GT/E"]),
        new(R, "H3 RWD", ["BMW E30 M3 Evo Rally", "Datsun 240Z", "Ford Sierra Cosworth RS500", "Lancia Stratos", "Opel Ascona 400", "Renault 5 Turbo"]),
        new(R, "Group B RWD", ["BMW M1 Procar Rally", "Lancia 037 Evo 2", "Opel Manta 400", "Porsche 911 SC RS"]),
        new(R, "Group B 4WD", ["Audi Sport quattro S1 E2", "Ford RS200", "Lancia Delta S4", "MG Metro 6R4", "Peugeot 205 T16 Evo 2"]),
        new(R, "F2 Kit Car", ["Peugeot 306 Maxi", "Seat Ibiza Kit Car", "Volkswagen Golf Kitcar"]),
        new(R, "Group A", ["Ford Escort RS Cosworth", "Lancia Delta HF Integrale", "Mitsubishi Lancer Evolution VI", "Subaru Impreza 1995", "Subaru Legacy RS"]),
        new(R, "R2", ["Ford Fiesta R2", "Opel Adam R2", "Peugeot 208 R2"]),
        new(R, "NR4/R4", ["Mitsubishi Lancer Evolution X", "Subaru WRX STI NR4"]),
        new(R, "Up to 2000cc 4WD", ["Citroën C4 Rally", "Ford Focus RS Rally 2001", "Ford Focus RS Rally 2007", "Peugeot 206 Rally", "Škoda Fabia Rally", "Subaru Impreza", "Subaru Impreza 2001", "Subaru Impreza S4 Rally"]),
        new(R, "R5", ["Citroën C3 R5", "Ford Fiesta R5", "Ford Fiesta R5 MKII", "Mitsubishi Space Star R5", "Peugeot 208 T16 R5", "Škoda Fabia R5", "Volkswagen Polo GTI R5"]),
        new(R, "Rally GT", ["Aston Martin V8 Vantage GT4", "BMW M2 Competition", "Chevrolet Camaro GT4.R", "Ford Mustang GT4", "Porsche 911 RGT Rally Spec"]),
        new(X, "Crosskart", ["Speedcar Xtrem"]),
        new(X, "RX Super 1600", ["Opel Corsa Super 1600", "Renault Clio RS S1600", "Volkswagen Polo S1600"]),
        new(X, "RX2", ["Ford Fiesta OMSE SuperCar Lites"]),
        new(X, "RX Group B", ["Ford RS200 Evolution", "Lancia Delta S4 Rallycross", "MG Metro 6R4 Rallycross", "Peugeot 205 T16 Rallycross"]),
        new(X, "RX Supercars", ["Audi S1 EKS RX quattro", "Ford Fiesta Rallycross MK7", "Ford Fiesta Rallycross MK8", "Peugeot 208 WRX", "Renault Megane RS RX", "Subaru WRX STI Rallycross", "Volkswagen Polo R Supercar"]),
        new(X, "RX Supercars 2019", ["Audi S1 EKS RX quattro", "Ford Fiesta Rallycross MK8", "Ford Fiesta Rallycross STARD", "Ford Fiesta RXS Evo 5", "Mini Cooper SX1", "Peugeot 208 WRX", "Renault Clio RS RX", "Renault Megane RS RX", "Seat Ibiza RX"]),
    ];

    public static readonly CarClass[] Classes = [.. ClassSpecs.Select(s => new CarClass(s.D, s.Name))];

    public static readonly Car[] Cars =
        [.. ClassSpecs.SelectMany(s => s.Cars.Select(n => new Car(new CarClass(s.D, s.Name), n)))];

    private static IEnumerable<Track> RallyTracks(string country, params (string Name, decimal Km)[] tracks) =>
        tracks.Select(t => new Track(R, country, t.Name, t.Km));

    public static readonly Track[] Tracks =
    [
        .. RallyTracks("Argentina", ("Las Juntas", 8.25m), ("Valle de los puentes", 7.98m), ("Camino de acantilados y rocas", 5.30m), ("San Isidro", 4.48m), ("Miraflores", 3.35m), ("El Rodeo", 2.84m), ("Camino a La Puerta", 8.25m), ("Valle de los puentes a la inversa", 7.98m), ("Camino de acantilados y rocas inverso", 5.30m), ("Camino a Coneta", 4.48m), ("Huillaprima", 3.35m), ("La Merced", 2.84m)),
        .. RallyTracks("Australia", ("Mount Kaye Pass", 12.50m), ("Chandlers Creek", 12.34m), ("Bondi Forest", 7.01m), ("Rockton Plains", 6.89m), ("Yambulla Mountain Ascent", 6.64m), ("Noorinbee Ridge Ascent", 5.28m), ("Mount Kaye Pass Reverse", 12.50m), ("Chandlers Creek Reverse", 12.34m), ("Taylor Farm Sprint", 7.01m), ("Rockton Plains Reverse", 6.89m), ("Yambulla Mountain Descent", 6.64m), ("Noorinbee Ridge Descent", 5.28m)),
        .. RallyTracks("NewZealand", ("Waimarama Point Forward", 16.06m), ("Te Awanga Forward", 11.48m), ("Waimarama Sprint Forward", 8.81m), ("Elsthorpe Sprint Forward", 7.32m), ("Ocean Beach Sprint", 6.61m), ("Te Awanga Sprint Forward", 4.79m), ("Waimarama Point Reverse", 16.06m), ("Ocean Beach", 11.48m), ("Waimarama Sprint Reverse", 8.81m), ("Elsthorpe Sprint Reverse", 7.32m), ("Ocean Beach Sprint Reverse", 6.61m), ("Te Awanga Sprint Reverse", 4.79m)),
        .. RallyTracks("Spain", ("Comienzo en Bellriu", 14.34m), ("Centenera", 10.57m), ("Ascenso por valle el Gualet", 7.00m), ("Viñedos dentro del valle Parra", 6.81m), ("Viñedos Dardenyà", 6.55m), ("Descenso por carretera", 4.58m), ("Final en Bellriu", 14.34m), ("Camino a Centenera", 10.57m), ("Salida desde Montverd", 7.00m), ("Ascenso bosque Montverd", 6.81m), ("Viñedos Dardenyà inversa", 6.55m), ("Subida por carretera", 4.58m)),
        .. RallyTracks("USA", ("Beaver Creek Trail Forward", 12.86m), ("North Fork Pass", 12.50m), ("Hancock Creek Burst", 6.89m), ("Fuller Mountain Ascent", 6.64m), ("Tolt Valley Sprint Forward", 6.10m), ("Hancock Hill Sprint Forward", 6.01m), ("Beaver Creek Trail Reverse", 12.86m), ("North Fork Pass Reverse", 12.50m), ("Fury Lake Depart", 6.89m), ("Fuller Mountain Descent", 6.64m), ("Tolt Valley Sprint Reverse", 6.10m), ("Hancock Hill Sprint Reverse", 6.01m)),
        .. RallyTracks("Poland", ("Zaróbka", 16.46m), ("Zienki", 13.42m), ("Marynka", 9.25m), ("Kopina", 7.03m), ("Lejno", 6.72m), ("Czarny Las", 6.62m), ("Zagórze", 16.46m), ("Jezioro Rotcze", 13.42m), ("Borysik", 9.25m), ("Józefin", 7.03m), ("Jagodno", 6.82m), ("Jezioro Lukie", 6.62m)),
        .. RallyTracks("Monaco", ("Vallée descendante", 10.87m), ("Pra d'Alart", 9.83m), ("Col de Turini - Départ en descente", 6.85m), ("Gordolon - Courte montée", 5.17m), ("Col de Turini - Sprint en montée", 4.73m), ("Route de Turini Descente", 3.95m), ("Route de Turini", 10.87m), ("Col de Turini Départ", 9.83m), ("Route de Turini Montée", 6.84m), ("Col de Turini - Descente", 5.17m), ("Col de Turini - Sprint en descente", 4.73m), ("Approche du Col de Turini - Montée", 3.95m)),
        .. RallyTracks("Sweden", ("Hamra", 12.34m), ("Ransbysäter", 11.98m), ("Elgsjön", 7.28m), ("Stor-jangen Sprint", 6.69m), ("Älgsjön Sprint", 5.25m), ("Östra Hinnsjön", 5.19m), ("Lysvik", 12.34m), ("Norraskoga", 11.98m), ("Älgsjön", 7.28m), ("Stor-jangen Sprint Reverse", 6.69m), ("Skogsrallyt", 5.25m), ("Björklangen", 5.19m)),
        .. RallyTracks("Germany", ("Oberstein", 11.67m), ("Hammerstein", 10.81m), ("Kreuzungsring", 6.31m), ("Verbundsring", 5.85m), ("Innerer Feld-Sprint", 5.56m), ("Waldaufstieg", 5.39m), ("Frauenberg", 11.67m), ("Ruschberg", 10.70m), ("Kreuzungsring reverse", 6.31m), ("Verbundsring reverse", 5.85m), ("Innerer Feld-Sprint (umgekehrt)", 5.56m), ("Waldabstieg", 5.39m)),
        .. RallyTracks("Finland", ("Kakaristo", 16.20m), ("Kontinjärvi", 15.05m), ("Kotajärvi", 8.10m), ("Iso Oksjärvi", 8.04m), ("Kailajärvi", 7.51m), ("Naarajärvi", 7.43m), ("Pitkäjärvi", 16.20m), ("Hämelahti", 14.96m), ("Oksala", 8.10m), ("Järvenkylä", 8.05m), ("Jyrkysjärvi", 7.55m), ("Paskuri", 7.34m)),
        .. RallyTracks("Greece", ("Anodou Farmakas", 9.60m), ("Pomona Érixi", 5.09m), ("Koryfi Dafni", 4.50m), ("Perasma Platani", 10.69m), ("Ourea Spevsi", 5.74m), ("Abies Koiláda", 7.09m), ("Kathodo Leontiou", 9.60m), ("Fourkéta Kourva", 4.50m), ("Ampelonas Ormi", 4.95m), ("Tsiristra Théa", 10.36m), ("Pedines Epidaxi", 5.38m), ("Ypsona tou Dasos", 6.59m)),
        .. RallyTracks("Wales", ("River Severn Valley", 11.40m), ("Sweet Lamb", 9.90m), ("Fferm Wynt", 5.70m), ("Dyffryn Afon", 5.70m), ("Bidno Moorland", 4.90m), ("Pant Mawr", 4.70m), ("Bronfelen", 11.40m), ("Geufron Forest", 10.00m), ("Fferm Wynt Reverse", 5.70m), ("Dyffryn Afon Reverse", 5.70m), ("Bidno Moorland Reverse", 4.80m), ("Pant Mawr Reverse", 5.10m)),
        .. RallyTracks("Scotland", ("Newhouse Bridge", 12.86m), ("South Morningside", 12.58m), ("Annbank Station", 7.77m), ("Rosebank Farm", 7.16m), ("Old Butterstone Muir", 5.82m), ("Glencastle Farm", 5.25m), ("Newhouse Bridge Reverse", 12.98m), ("South Morningside Reverse", 12.66m), ("Annbank Station Reverse", 7.59m), ("Rosebank Farm Reverse", 6.96m), ("Old Butterstone Muir Reverse", 5.66m), ("Glencastle Farm Reverse", 5.24m)),
        new(X, "UAE", "Yas Marina Circuit", 1.0m),
        new(X, "Belgium", "Mettet", 1.2m),
        new(X, "Canada", "Trois-Rivières", 1.4m),
        new(X, "England", "Silverstone", 1.0m),
        new(X, "England", "Lydden Hill", 1.4m),
        new(X, "France", "Lohéac Bretagne", 1.1m),
        new(X, "Germany", "Estering", 1.0m),
        new(X, "Latvia", "Biķernieki", 1.3m),
        new(X, "Norway", "Hell", 1.0m),
        new(X, "Portugal", "Montalegre", 1.0m),
        new(X, "SouthAfrica", "Killarney International Raceway", 1.1m),
        new(X, "Spain", "Circuit de Barcelona-Catalunya", 1.1m),
        new(X, "Sweden", "Höljes", 1.2m),
    ];

    public static readonly FrozenDictionary<string, CarClass> ClassByKey = Classes.ToFrozenDictionary(c => c.Key);
    public static readonly FrozenDictionary<string, Car> CarByKey = Cars.ToFrozenDictionary(c => c.Key);
    public static readonly FrozenDictionary<string, Track> TrackByKey = Tracks.ToFrozenDictionary(t => t.Key);

    private static bool IsDlcClass(CarClass c) =>
        c.Name is "Group B RWD" or "F2 Kit Car" or "Up to 2000cc 4WD" or "RX Group B" or "RX Supercars 2019";

    // Keys of the classes, cars and tracks sold separately: Seasons 1-4, the Colin McRae FLAT OUT pack and the Porsche 911 RGT.
    public static readonly FrozenSet<string> Dlc =
    [
        .. Classes.Where(IsDlcClass).Select(c => c.Key),
        .. Cars.Where(c => IsDlcClass(c.Class) || c.Name is "Subaru Legacy RS" or "Porsche 911 RGT Rally Spec").Select(c => c.Key),
        .. Tracks.Where(t => t.Discipline == R
            ? t.Country is "Monaco" or "Sweden" or "Germany" or "Finland" or "Greece" or "Wales" or "Scotland"
            : t.Name is "Yas Marina Circuit" or "Lydden Hill" or "Estering" or "Biķernieki" or "Killarney International Raceway").Select(t => t.Key),
    ];

    public static string DisciplineKey(Discipline d) => $"discipline|{d}";

    private static Conditions C(TimeOfDay t, Weather w, Surface s) => new(s, t, w);

    private static readonly Conditions[] RallycrossDefault =
    [
        C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
        C(TimeOfDay.Daytime, Weather.Cloudy, Surface.Wet),
        C(TimeOfDay.Daytime, Weather.HeavyRain, Surface.Wet),
        C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Dry),
        C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Wet),
        C(TimeOfDay.Sunset, Weather.HeavyRain, Surface.Wet),
    ];

    private static readonly FrozenDictionary<(Discipline, string), Conditions[]> Presets = new Dictionary<(Discipline, string), Conditions[]>
    {
        [(R, "Argentina")] =
        [
            C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.Overcast, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.LightShowers, Surface.Wet),
            C(TimeOfDay.Daytime, Weather.LightRain, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Dusk, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Dusk, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Night, Weather.Clear, Surface.Dry),
        ],
        [(R, "Australia")] =
        [
            C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Daytime, Weather.Showers, Surface.Wet),
            C(TimeOfDay.Daytime, Weather.Rain, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Sunset, Weather.Overcast, Surface.Dry),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Dusk, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Night, Weather.Clear, Surface.Dry),
        ],
        [(R, "NewZealand")] =
        [
            C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Daytime, Weather.Showers, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Dusk, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Dusk, Weather.LightRain, Surface.Wet),
            C(TimeOfDay.Night, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Night, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Night, Weather.LightShowers, Surface.Wet),
        ],
        [(R, "Spain")] =
        [
            C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Daytime, Weather.Showers, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.Overcast, Surface.Dry),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.LightRain, Surface.Wet),
            C(TimeOfDay.Dusk, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Dusk, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Dusk, Weather.Showers, Surface.Wet),
            C(TimeOfDay.Night, Weather.Clear, Surface.Dry),
        ],
        [(R, "USA")] =
        [
            C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Daytime, Weather.Showers, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.LightShowers, Surface.Wet),
            C(TimeOfDay.Dusk, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Night, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Night, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Night, Weather.Showers, Surface.Wet),
            C(TimeOfDay.Night, Weather.Cloudy, Surface.Dry),
        ],
        [(R, "Poland")] =
        [
            C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Daytime, Weather.Overcast, Surface.Dry),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.LightShowers, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Dusk, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Night, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Night, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Night, Weather.Cloudy, Surface.Dry),
        ],
        [(R, "Monaco")] =
        [
            C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Sunset, Weather.LightSnow, Surface.Dry),
            C(TimeOfDay.Dusk, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Night, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Night, Weather.LightSnow, Surface.Dry),
        ],
        [(R, "Sweden")] =
        [
            C(TimeOfDay.Daytime, Weather.Cloudy, Surface.Snow),
            C(TimeOfDay.Daytime, Weather.HeavySnow, Surface.Snow),
            C(TimeOfDay.Sunset, Weather.PartlyCloudy, Surface.Snow),
            C(TimeOfDay.Sunset, Weather.HeavySnow, Surface.Snow),
            C(TimeOfDay.Dusk, Weather.Cloudy, Surface.Snow),
            C(TimeOfDay.Night, Weather.Cloudy, Surface.Snow),
            C(TimeOfDay.Night, Weather.HeavySnow, Surface.Snow),
        ],
        [(R, "Germany")] =
        [
            C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Sunset, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Dusk, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Night, Weather.Clear, Surface.Dry),
        ],
        [(R, "Finland")] =
        [
            C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.Overcast, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Dusk, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Dusk, Weather.Overcast, Surface.Dry),
            C(TimeOfDay.Dusk, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Night, Weather.Clear, Surface.Dry),
        ],
        [(R, "Greece")] =
        [
            C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.Overcast, Surface.Dry),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Sunset, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Dusk, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Night, Weather.Clear, Surface.Dry),
        ],
        [(R, "Wales")] =
        [
            C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Night, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Night, Weather.HeavyRain, Surface.Wet),
        ],
        [(R, "Scotland")] =
        [
            C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Daytime, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Sunset, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Dusk, Weather.HeavyRain, Surface.Wet),
            C(TimeOfDay.Night, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Night, Weather.HeavyRain, Surface.Wet),
        ],
        [(X, "UAE")] =
        [
            C(TimeOfDay.Daytime, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Daytime, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.Cloudy, Surface.Wet),
            C(TimeOfDay.Sunset, Weather.Clear, Surface.Dry),
            C(TimeOfDay.Dusk, Weather.Cloudy, Surface.Dry),
            C(TimeOfDay.Dusk, Weather.Cloudy, Surface.Wet),
        ],
    }.ToFrozenDictionary();

    // Rallycross circuits without a country-specific entry above.
    public static IReadOnlyList<Conditions> ConditionsFor(Track t) =>
        Presets.TryGetValue((t.Discipline, t.Country), out var p) ? p
        : t.Discipline == X ? RallycrossDefault
        : throw new ArgumentException($"No conditions preset for {t.Key}.", nameof(t));
}
