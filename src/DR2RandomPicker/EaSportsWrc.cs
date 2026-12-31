using System.Collections.Frozen;

namespace DR2RandomPicker;

public static class EaSportsWrc
{
    private const Discipline R = Discipline.Rally;

    private static readonly ClassSpec[] ClassSpecs =
    [
        new(R, "WRC", ["Ford Puma Rally1 HYBRID 2023", "Hyundai i20 N Rally1 HYBRID 2023", "Toyota GR Yaris Rally1 HYBRID 2023", "Ford Puma Rally1 HYBRID 2024", "Hyundai i20 N Rally1 HYBRID 2024", "Toyota GR Yaris Rally1 HYBRID 2024"]),
        new(R, "WRC2", ["Citroën C3 Rally2", "Ford Fiesta Rally2", "Hyundai i20 N Rally2", "Škoda Fabia Rally2 Evo", "Škoda Fabia RS Rally2", "Toyota GR Yaris Rally2", "Volkswagen Polo GTI R5"]),
        new(R, "Junior WRC", ["Ford Fiesta Rally3", "Ford Fiesta Rally3 Evo"]),
        new(R, "WRC 2017-2021", ["Citroën C3 WRC", "Ford Fiesta WRC", "Hyundai i20 Coupe WRC 2021", "Volkswagen Polo 2017"]),
        new(R, "WRC 2012-2016", ["Citroën DS3 WRC 2012", "Mini John Cooper Works WRC", "Volkswagen Polo R WRC 2013"]),
        new(R, "WRC 1997-2011", ["Citroën C4 WRC", "Citroën Xsara WRC", "Ford Focus RS Rally 2001", "Ford Focus RS Rally 2008", "Ford Focus WRC 1999", "Mini Countryman Rally Edition", "Mitsubishi Lancer Evolution VI", "Peugeot 206 Rally", "Seat Córdoba WRC", "Škoda Fabia WRC", "Subaru Impreza 1998", "Subaru Impreza 2001", "Subaru Impreza 2008"]),
        new(R, "Rally2", ["Ford Fiesta R5 MK7 Evo 2", "Peugeot 208 T16 R5", "Škoda Fabia Rally2 Evo", "Škoda Fabia RS Rally2", "Volkswagen Polo GTI R5"]),
        new(R, "Rally3", ["Ford Fiesta Rally3", "Renault Clio Rally3"]),
        new(R, "Rally4", ["Citroën C2 R2 Max", "Ford Fiesta MK8 Rally4", "Opel Adam R2", "Opel Corsa Rally4", "Peugeot 208 Rally4", "Renault Clio Rally4", "Renault Twingo II"]),
        new(R, "NR4/R4", ["McRae R4", "Mitsubishi Lancer Evolution X", "Subaru WRX STI NR4"]),
        new(R, "S2000", ["Fiat Grande Punto Abarth S2000", "Opel Corsa S2000", "Peugeot 207 S2000"]),
        new(R, "S1600", ["Citroën C2 Super 1600", "Citroën Saxo Super 1600", "Ford Puma S1600", "Peugeot 206 S1600", "Renault Clio S1600"]),
        new(R, "F2 Kit Car", ["Citroën Xsara Kit Car", "Ford Escort Mk 6 Maxi", "Peugeot 306 Maxi", "Renault Maxi Mégane", "Seat Ibiza Kit Car", "Vauxhall Astra Rally Car", "Volkswagen Golf IV Kit Car"]),
        new(R, "Group A", ["Ford Escort RS Cosworth", "Lancia Delta HF Integrale", "Mitsubishi Galant VR4", "Subaru Impreza 1995", "Subaru Legacy RS"]),
        new(R, "Group B (4WD)", ["Audi Sport quattro S1 (E2)", "Ford RS200", "Lancia Delta S4", "MG Metro 6R4", "Peugeot 205 T16 Evo 2"]),
        new(R, "Group B (RWD)", ["BMW M1 Procar Rally", "Lancia 037 Evo 2", "Opel Manta 400", "Porsche 911 SC RS"]),
        new(R, "H3 (RWD)", ["BMW M3 Evo Rally", "Ford Escort MK2 McRae Motorsport", "Ford Sierra Cosworth RS500", "Lancia Stratos", "Opel Ascona 400", "Renault 5 Turbo"]),
        new(R, "H2 (RWD)", ["Alpine Renault A110 1600 S", "Fiat 131 Abarth Rally", "Ford Escort MK2", "Ford Escort RS 1600 MK1", "Hillman Avenger", "Opel Kadett C GT/E", "Talbot Sunbeam Lotus"]),
        new(R, "H2 (FWD)", ["Peugeot 205 GTI", "Peugeot 309 GTI", "Volkswagen Golf GTI"]),
        new(R, "H1 (FWD)", ["Lancia Fulvia HF", "Mini Cooper S", "Vauxhall Nova Sport"]),
    ];

    private static IEnumerable<Track> RallyTracks(string country, params (string Name, decimal Km)[] tracks) =>
        tracks.Select(t => new Track(R, country, t.Name, t.Km));

    // Italy is Rally Italia Sardegna. Pacifico, Oceania, Iberia, Mediterraneo and Scandia are the game's fictional rallies.
    private static readonly Track[] Tracks =
    [
        .. RallyTracks("Pacifico", ("Abai", 5.4m), ("Batukangkung", 8.8m), ("Bidaralam", 7.7m), ("Gunung Tujuh", 9.1m), ("Kebun Raya Solok", 8.7m), ("Loeboekmalaka", 7.7m), ("Moearaikoer", 6.3m), ("Sangir Balai Janggo", 15.5m), ("South Solok", 16.9m), ("Sungai Kunit", 14.6m), ("Talanghilirair", 32.4m), ("Talao", 31.4m)),
        .. RallyTracks("Chile", ("Bio Bío", 34.7m), ("Chivilingo", 8.5m), ("El Poñen", 10.1m), ("Hualqui", 8.1m), ("Laja", 7.9m), ("Las Pataguas", 16.9m), ("María Las Cruces", 16.7m), ("Pulpería", 34.8m), ("Rere", 10.8m), ("Río Claro", 8.2m), ("Río Lía", 18m), ("Yumbel", 7.8m)),
        .. RallyTracks("CentralEurope", ("Brusné", 8.8m), ("Chvalčov", 16.9m), ("Libosváry", 14.7m), ("Lukoveček", 32.3m), ("Osíčko", 8.9m), ("Příkazy", 8.7m), ("Provodovice", 17m), ("Raztoka", 15.4m), ("Rouské", 32.4m), ("Rusava", 14.6m), ("Vítová", 8.8m), ("Žabárna", 15.4m)),
        .. RallyTracks("Croatia", ("Bliznec", 25.6m), ("Grdanjci", 12.9m), ("Hartje", 7.8m), ("Kostanjevac", 8.7m), ("Krašić", 8.8m), ("Kumrovec", 12.9m), ("Mali Lipovec", 10.2m), ("Petruš Vrh", 8.8m), ("Stojdraga", 10.2m), ("Trakošćan", 25.6m), ("Vrbno", 12.7m), ("Zagorska Sela", 12.7m)),
        .. RallyTracks("Greece", ("Amfissa", 8.7m), ("Bauxites", 5.6m), ("Delphi", 11.1m), ("Drosochori", 8.7m), ("Drosopigi - Aghia Triada", 8.8m), ("Eptalofos", 10.4m), ("Gravia", 24.6m), ("Harvati", 14.1m), ("Irini - Schinos", 8.3m), ("Karoutes", 13.5m), ("Lilea", 10.4m), ("Mariolata", 13.5m), ("Parnassós", 5.6m), ("Perachora", 8.8m), ("Pisia", 14.2m), ("Posidonia", 8.2m), ("Prosilio", 24.6m), ("Viniani", 11.1m)),
        .. RallyTracks("Oceania", ("Brynderwyn", 6.6m), ("Doctors Hill", 11m), ("Makarau", 8.6m), ("Mangapai", 6.6m), ("Mareretu", 4.4m), ("Noakes Hill", 9.2m), ("Oakleigh", 11m), ("Orewa", 9.2m), ("Tahekeroa", 18m), ("Tahekeroa - Orewa", 8.5m), ("Taipuha", 4.4m), ("Waiwera", 18m)),
        .. RallyTracks("Japan", ("Habucho", 10.3m), ("Habu Dam", 10.3m), ("Higashino", 6.9m), ("Hokono Lake", 6.9m), ("Kudarisawa", 19.9m), ("Lake Mikawa", 19.9m), ("Nakatsugawa", 6.8m), ("Nenoue Highlands", 6.8m), ("Nenoue Plateau", 13.7m), ("Okuwacho", 11.4m), ("Oninotaira", 11.4m), ("Tegano", 13.7m)),
        .. RallyTracks("Mexico", ("Alfaro", 8m), ("Derramadero", 7.2m), ("El Brinco", 10.5m), ("El Chocolate", 26.7m), ("El Mosquito", 6.8m), ("Guanajuatito", 10.6m), ("Ibarrilla", 12.9m), ("Las Minas", 11.5m), ("Mesa Cuata", 8m), ("Ortega", 13.1m), ("Otates", 24.7m), ("San Diego", 5.8m)),
        .. RallyTracks("Poland", ("Chełchy", 8.5m), ("Czerwonki", 4.5m), ("Dybowo", 8.5m), ("Gajrowskie", 10m), ("Gmina Mragowo", 4.4m), ("Jelonek", 18.1m), ("Kosewo", 4.8m), ("Mikolajki", 9.4m), ("Pietrasze", 9.7m), ("Probark", 4.6m), ("Swietajno", 18.5m), ("Zawada", 9.5m)),
        .. RallyTracks("Estonia", ("Elva", 11.8m), ("Koigu", 8.5m), ("Kooraste", 8.5m), ("Külaaseme", 6.2m), ("Metsalaane", 11.6m), ("Nüpli", 8.6m), ("Otepää", 17.1m), ("Rebaste", 17.1m), ("Truuta", 8.6m), ("Vahessaare", 6.2m), ("Vellavere", 5.6m), ("Vissi", 5.6m)),
        .. RallyTracks("Iberia", ("Aiguamúrcia", 9.2m), ("Alforja", 16.3m), ("Botareli", 7.3m), ("Campdasens", 9.7m), ("L'Argentera", 8.9m), ("Les Irles", 16.3m), ("Les Voltes", 8.9m), ("Montagut", 9.2m), ("Montclar", 7.3m), ("Pontils", 9.7m), ("Santes Creus", 19m), ("Valldossera", 19m)),
        .. RallyTracks("Italy", ("Alà del Sardi", 18.2m), ("Bassacutena", 7.5m), ("Bortigiadas", 9m), ("Li Pinnenti", 7.6m), ("Littichedda", 13.3m), ("Malti", 7.7m), ("Mamone", 16.5m), ("Monte Acuto", 7.4m), ("Monte Muvri", 7.5m), ("Monte Olia", 31.6m), ("Rena Majore", 31.5m), ("Sa Mela", 9.1m)),
        .. RallyTracks("Mediterraneo", ("Albarello", 16.2m), ("Asco", 29.2m), ("Cabanella", 10.1m), ("Capannace", 20.5m), ("Maririe", 8.5m), ("Moltifao", 11.2m), ("Monte Alloradu", 10.7m), ("Monte Cinto", 15.2m), ("Poggiola", 8.5m), ("Ponte", 28.6m), ("Ravin de Finelio", 9.5m), ("Serra Di Cuzzioli", 7.7m)),
        .. RallyTracks("Scandia", ("Bergsøytjønn", 7.3m), ("Dagtrolltjønn", 9.3m), ("Fordol", 6.6m), ("Fyresdal", 5.4m), ("Fyresvatn", 17.1m), ("Hengeltjønn", 31.8m), ("Holtjønn", 30.9m), ("Kottjønn", 6.6m), ("Ljosdalstjønn", 9.4m), ("Russvatn", 16.8m), ("Tovsli", 13.8m), ("Tovslioytjorn", 7.5m)),
        .. RallyTracks("Sweden", ("Älgsjön", 3.4m), ("Åslia", 10.4m), ("Åsnes", 21.5m), ("Ekshärad", 3.4m), ("Ersboda", 10m), ("Ersmark", 10.1m), ("Haga", 5m), ("Hof-Finnskog", 21.5m), ("Knapptjernet", 10.5m), ("Lauksjøen", 11m), ("Lövstaholm", 8.2m), ("Sandbacka", 10.8m), ("Spikbrenna", 11.1m), ("Stora Jangen", 4.9m), ("Sunne", 4.9m), ("Umeå", 10.8m), ("Umeå Sprint", 5.2m), ("Vargasen", 8.2m)),
        .. RallyTracks("Monaco", ("Ancelle", 8m), ("Baisse de Patronel", 9.3m), ("Briançonnet - Entrevaux", 14.3m), ("Entrevaux - Briançonnet", 13.7m), ("La Bâtie-Neuve - Saint-Léger-les-Mélèzes", 16.6m), ("La Bollène-Vésubie - Col de Turini", 9.2m), ("La Bollène-Vésubie - Peïra Cava", 18.5m), ("La Maïris", 9.3m), ("Le Champ", 7.4m), ("Les Borels", 8.6m), ("Les Vénières", 6.9m), ("Moissière", 8.2m), ("Parbiou", 6.2m), ("Peïra Cava - La Bollène-Vésubie", 18.2m), ("Pertus", 7.4m), ("Pra d'Alart", 8.9m), ("Ravin de Coste Belle", 8.6m), ("Saint-Léger-les-Mélèzes - La Bâtie-Neuve", 16.8m)),
        .. RallyTracks("Kenya", ("Kanyawa", 10.7m), ("Kanyawa - Nakura", 10.7m), ("Kingono", 4.4m), ("Malewa", 9.7m), ("Marula", 5.5m), ("Mbaruk", 20.2m), ("Moi North", 5.5m), ("Nakuru", 10m), ("Soysambu", 20.7m), ("Sugunoi", 9.7m), ("Tarambete", 9.6m), ("Wileli", 4.9m)),
        .. RallyTracks("Finland", ("Hatanpää", 12.5m), ("Honkanen", 10.4m), ("Lahdenkylä", 11m), ("Leustu", 11.1m), ("Maahi", 4.7m), ("Päijälä", 22.9m), ("Painaa", 6.4m), ("Peltola", 6.1m), ("Ruokolahti", 22.9m), ("Saakoski", 4.8m), ("Vehmas", 12.6m), ("Venkajärvi", 10.4m)),
        .. RallyTracks("Latvia", ("Baznīca", 7.7m), ("Cērpi", 4.9m), ("Dinsdurbe", 9.9m), ("Kaģene", 16.3m), ("Kalēti", 5m), ("Kalvene", 4.9m), ("Ķirsīts", 8.4m), ("Krote", 4.9m), ("Mazilmāja", 8.5m), ("Podnieki", 9.9m), ("Stroķacs", 7.7m), ("Vecpils", 16.3m)),
        .. RallyTracks("Portugal", ("Anjos", 7.4m), ("Baião", 30.3m), ("Barbosa", 5.7m), ("Caminha", 31.2m), ("Carrazedo", 7.5m), ("Celeiro", 8.2m), ("Ervideiro", 7.3m), ("Fafe", 11.3m), ("Fridão", 16.7m), ("Marão", 15.1m), ("Moreira do Rei", 5.5m), ("Passos", 5.5m), ("Ponte de Lima", 14.8m), ("Ruivães", 5.5m), ("Touca", 7.5m), ("Viana do Castelo", 7.9m), ("Vila Boa", 7.4m), ("Vila Pouca", 11m)),
    ];

    // No DLC car or track shares its name with another one, so the name alone identifies it.
    private static readonly string[] DlcCars =
    [
        "Ford Puma Rally1 HYBRID 2024", "Hyundai i20 N Rally1 HYBRID 2024", "Toyota GR Yaris Rally1 HYBRID 2024", "Toyota GR Yaris Rally2",
        "Ford Fiesta Rally3 Evo", "Citroën C3 WRC", "Hyundai i20 Coupe WRC 2021", "Citroën DS3 WRC 2012",
        "Volkswagen Polo R WRC 2013", "Ford Focus WRC 1999", "Renault Clio Rally3", "Citroën C2 R2 Max",
        "Opel Corsa Rally4", "Renault Clio Rally4", "Peugeot 206 S1600", "Citroën Xsara Kit Car",
        "Ford Escort RS 1600 MK1",
    ];

    // Poland and Latvia are DLC as a whole.
    private static readonly string[] DlcTracks =
    [
        "Briançonnet - Entrevaux", "Entrevaux - Briançonnet", "Les Vénières", "Parbiou", "Le Champ", "Pertus",
        "Fafe", "Vila Pouca", "Barbosa", "Passos", "Moreira do Rei", "Ruivães",
        "Umeå", "Sandbacka", "Ersmark", "Ersboda", "Umeå Sprint", "Haga",
        "Harvati", "Pisia", "Drosopigi - Aghia Triada", "Perachora", "Irini - Schinos", "Posidonia",
    ];

    private static readonly IEnumerable<string> Dlc =
    [
        .. ClassSpecs.SelectMany(s => s.Cars.Where(n => DlcCars.Contains(n)).Select(n => new Car(new CarClass(s.D, s.Name), n).Key)),
        .. Tracks.Where(t => t.Country is "Poland" or "Latvia" || DlcTracks.Contains(t.Name)).Select(t => t.Key),
    ];

    private static readonly TimeOfDay[] Times = [TimeOfDay.Morning, TimeOfDay.Afternoon, TimeOfDay.Sunset, TimeOfDay.Dusk, TimeOfDay.Night];

    private static readonly Weather[] SnowyWeather =
        [Weather.Clear, Weather.PartlyCloudy, Weather.Cloudy, Weather.Overcast, Weather.LightSnow, Weather.HeavySnow];

    private static readonly (Weather Weather, Surface Surface)[] Clouds =
    [
        (Weather.Clear, Surface.Dry),
        (Weather.PartlyCloudy, Surface.Dry), (Weather.PartlyCloudy, Surface.Wet),
        (Weather.Cloudy, Surface.Dry), (Weather.Cloudy, Surface.Wet),
        (Weather.Overcast, Surface.Dry), (Weather.Overcast, Surface.Wet),
    ];

    // Storm is left out: the game offers it only in some rallies and seasons.
    private static IEnumerable<(Weather Weather, Surface Surface)> WeatherFor(string country, Season season) => (country, season) switch
    {
        ("Sweden" or "Scandia", _) => SnowyWeather.Select(w => (w, Surface.Snow)),
        ("Monaco", Season.Winter) => SnowyWeather.Select(w => (w, Surface.Ice)),
        (not ("Kenya" or "Pacifico" or "Oceania"), Season.Winter) =>
            [.. Clouds, (Weather.Overcast, Surface.Snow), (Weather.LightSnow, Surface.Snow), (Weather.HeavySnow, Surface.Snow)],
        ("Mexico", Season.Spring or Season.Autumn) or ("Italy", Season.Spring) or ("Pacifico", Season.Spring or Season.Summer) =>
            [.. Clouds, (Weather.LightRain, Surface.Wet)],
        _ => [.. Clouds, (Weather.LightRain, Surface.Wet), (Weather.HeavyRain, Surface.Wet)],
    };

    private static bool IsWinterOnly(string country) => country is "Sweden" or "Scandia";

    private static Conditions[] Combine(string country) =>
    [
        .. from season in IsWinterOnly(country) ? [Season.Winter] : Enum.GetValues<Season>()
           from time in Times
           from w in WeatherFor(country, season)
           select new Conditions(w.Surface, time, w.Weather, season),
    ];

    private static readonly FrozenDictionary<string, Conditions[]> Presets =
        Tracks.Select(t => t.Country).Distinct().ToFrozenDictionary(c => c, Combine);

    private static readonly Conditions[] DryOrWet = [new(Surface.Dry), new(Surface.Wet)];
    private static readonly Conditions[] DryOnly = [new(Surface.Dry)];

    public static readonly Catalog Catalog = new("wrc", "EA SPORTS WRC", ClassSpecs, Tracks,
        t => Presets[t.Country], Dlc, t => IsWinterOnly(t.Country) ? DryOnly : DryOrWet);
}
