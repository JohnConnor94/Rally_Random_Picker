using System.Collections.Frozen;

namespace DR2RandomPicker;

// Saved as strings: append values, never rename them.
public enum Discipline { Rally, Rallycross, Hillclimb }
public enum TimeOfDay { Daytime, Sunset, Dusk, Night, Morning, Midday, Afternoon }
public enum Weather { Clear, PartlyCloudy, Cloudy, Overcast, LightShowers, Showers, LightRain, Rain, HeavyRain, LightSnow, HeavySnow, Sunny, Mist, Snow, LightClouds, HeavyClouds, LightFog, HeavyFog, Storm, Blizzard }
public enum Surface { Dry, Wet, Snow, Ice }
public enum Season { Spring, Summer, Autumn, Winter }

public readonly record struct Conditions(Surface? Surface = null, TimeOfDay? Time = null, Weather? Weather = null, Season? Season = null);

public sealed record CarClass(Discipline Discipline, string Name)
{
    public string Key => $"class|{Discipline}|{Name}";
}

public sealed record Car(CarClass Class, string Name)
{
    public string Key => $"car|{Class.Discipline}|{Class.Name}|{Name}";
}

// Km is null when the distance is unknown.
public sealed record Track(Discipline Discipline, string Country, string Name, decimal? Km)
{
    public string Key => $"track|{Discipline}|{Country}|{Name}";
}

public sealed record ClassSpec(Discipline D, string Name, string[] Cars);

public sealed class Catalog
{
    private static readonly Conditions[] NoConditions = [new()];

    private readonly Func<Track, IReadOnlyList<Conditions>> _conditions, _timeTrial;

    public Catalog(string id, string name, ClassSpec[] classes, Track[] tracks,
        Func<Track, IReadOnlyList<Conditions>> conditions, IEnumerable<string>? dlc = null,
        Func<Track, IReadOnlyList<Conditions>>? timeTrial = null)
    {
        Id = id;
        Name = name;
        Classes = [.. classes.Select(s => new CarClass(s.D, s.Name))];
        Cars = [.. classes.SelectMany(s => s.Cars.Select(n => new Car(new CarClass(s.D, s.Name), n)))];
        Tracks = tracks;
        Disciplines = [.. Classes.Select(c => c.Discipline).Distinct().Order()];
        ClassByKey = Classes.ToFrozenDictionary(c => c.Key);
        CarByKey = Cars.ToFrozenDictionary(c => c.Key);
        TrackByKey = Tracks.ToFrozenDictionary(t => t.Key);
        Dlc = (dlc ?? []).ToFrozenSet();
        MaxCountries = Tracks.GroupBy(t => t.Discipline).Max(g => g.Select(t => t.Country).Distinct().Count());
        MaxTracksPerCountry = Tracks.GroupBy(t => (t.Discipline, t.Country)).Max(g => g.Count());
        _conditions = conditions;
        _timeTrial = timeTrial ?? (_ => NoConditions);
    }

    // Prefix of the storage key.
    public string Id { get; }
    // Tab title, not translated.
    public string Name { get; }
    public Discipline[] Disciplines { get; }
    public CarClass[] Classes { get; }
    public Car[] Cars { get; }
    public Track[] Tracks { get; }
    public FrozenDictionary<string, CarClass> ClassByKey { get; }
    public FrozenDictionary<string, Car> CarByKey { get; }
    public FrozenDictionary<string, Track> TrackByKey { get; }
    // Empty when the game has no DLC.
    public FrozenSet<string> Dlc { get; }
    public int MaxCountries { get; }
    public int MaxTracksPerCountry { get; }

    public IReadOnlyList<Conditions> ConditionsFor(Track t) => _conditions(t);

    // A game without time trial conditions gives one empty entry.
    public IReadOnlyList<Conditions> TimeTrialFor(Track t) => _timeTrial(t);

    public static string DisciplineKey(Discipline d) => $"discipline|{d}";
}
