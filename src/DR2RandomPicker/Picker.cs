namespace DR2RandomPicker;

public enum CarMode { Car, Class }
public enum ConditionsMode { TimeTrial, CustomEvent }

public sealed record DrawOptions(CarMode CarMode = CarMode.Car, int Countries = 1, int TracksPerCountry = 1, ConditionsMode ConditionsMode = ConditionsMode.TimeTrial);
public sealed record Stage(string TrackKey, Conditions Conditions);
public sealed record DrawnEvent(string CarKey, Stage[] Stages);

public sealed class Picker(Catalog catalog, IReadOnlySet<string> excluded, IEnumerable<DrawnEvent> history, Random rng)
{
    // Pairs already drawn, including the latest event, so a reroll never returns its own car.
    private readonly HashSet<(string Car, string Track)> _used =
        [.. history.SelectMany(e => e.Stages.Select(s => (e.CarKey, s.TrackKey)))];

    public bool PoolIsEmpty =>
        !catalog.Disciplines.Any(d => Cars(d).Any() && Tracks(d).Any());

    public DrawnEvent? Draw(DrawOptions o)
    {
        var pools = catalog.Disciplines
            .Select(d => (D: d, C: Candidates(d, o.CarMode, k => FreeTracks(k, d).Any())))
            .Where(x => x.C.Length > 0)
            .ToArray();
        if (pools.Length == 0) return null;

        var (d, cands) = pools[rng.Next(pools.Length)];
        var key = PickByClass(cands)!;
        var byCountry = FreeTracks(key, d).GroupBy(t => t.Country).ToArray();
        rng.Shuffle(byCountry);

        var stages = new List<Stage>();
        foreach (var group in byCountry.Take(o.Countries))
        {
            var tracks = group.ToArray();
            rng.Shuffle(tracks);
            stages.AddRange(BuildStages(tracks.Take(o.TracksPerCountry), o.ConditionsMode));
        }
        return new DrawnEvent(key, [.. stages]);
    }

    // Reroll the car only: the same tracks and conditions stay.
    public DrawnEvent? RerollCar(DrawnEvent current)
    {
        var d = DisciplineOf(current.CarKey);
        var mode = IsClassKey(current.CarKey) ? CarMode.Class : CarMode.Car;
        var key = PickByClass(Candidates(d, mode, k => current.Stages.All(s => !_used.Contains((k, s.TrackKey)))));
        return key is null ? null : current with { CarKey = key };
    }

    // Replace every track of one country with up to the same number from another free country.
    public DrawnEvent? RerollCountry(DrawnEvent current, string country)
    {
        var d = DisciplineOf(current.CarKey);
        var stages = current.Stages;
        var oldCount = stages.Count(s => CountryOf(s.TrackKey) == country);
        var present = stages.Select(s => CountryOf(s.TrackKey)).ToHashSet();

        var options = catalog.Tracks
            .Where(t => t.Discipline == d && IsIncluded(t) && !present.Contains(t.Country) && !_used.Contains((current.CarKey, t.Key)))
            .GroupBy(t => t.Country)
            .ToArray();
        if (options.Length == 0) return null;

        var group = options[rng.Next(options.Length)].ToArray();
        rng.Shuffle(group);
        var fresh = BuildStages(group.Take(oldCount), ModeOf(current));

        var result = new List<Stage>();
        var inserted = false;
        foreach (var s in stages)
        {
            if (CountryOf(s.TrackKey) != country) result.Add(s);
            else if (!inserted) { result.AddRange(fresh); inserted = true; }
        }
        return current with { Stages = [.. result] };
    }

    // Replace one track with another free track of the same country that is not already in the event.
    public DrawnEvent? RerollTrack(DrawnEvent current, string trackKey)
    {
        var idx = Array.FindIndex(current.Stages, s => s.TrackKey == trackKey);
        if (idx < 0) return null;

        var old = catalog.TrackByKey[trackKey];
        var present = current.Stages.Select(s => s.TrackKey).ToHashSet();
        var options = catalog.Tracks
            .Where(t => t.Discipline == old.Discipline && t.Country == old.Country && IsIncluded(t)
                && !present.Contains(t.Key) && !_used.Contains((current.CarKey, t.Key)))
            .ToArray();
        if (options.Length == 0) return null;

        var t = options[rng.Next(options.Length)];
        var sameCountry = current.Stages.Where((s, i) => i != idx && CountryOf(s.TrackKey) == old.Country);
        var stages = (Stage[])current.Stages.Clone();
        stages[idx] = new Stage(t.Key, RandomConditions(t, ModeOf(current), sameCountry));
        return current with { Stages = stages };
    }

    private bool IsIncluded(Discipline d) => !excluded.Contains(Catalog.DisciplineKey(d));
    private bool IsIncluded(Car c) => IsIncluded(c.Class.Discipline) && !excluded.Contains(c.Key);
    private bool IsIncluded(Track t) => IsIncluded(t.Discipline) && !excluded.Contains(t.Key);

    private IEnumerable<Car> Cars(Discipline d) =>
        catalog.Cars.Where(c => c.Class.Discipline == d && IsIncluded(c));

    private IEnumerable<Track> Tracks(Discipline d) =>
        catalog.Tracks.Where(t => t.Discipline == d && IsIncluded(t));

    private IEnumerable<Track> FreeTracks(string entryKey, Discipline d) =>
        Tracks(d).Where(t => !_used.Contains((entryKey, t.Key)));

    // Each candidate is (class, key). Car mode: included cars; class mode: classes with an included car.
    private (CarClass Class, string Key)[] Candidates(Discipline d, CarMode mode, Func<string, bool> isFree)
    {
        if (mode == CarMode.Class)
            return [.. catalog.Classes
                .Where(c => c.Discipline == d && Cars(d).Any(x => x.Class == c) && isFree(c.Key))
                .Select(c => (c, c.Key))];
        return [.. Cars(d).Where(c => isFree(c.Key)).Select(c => (c.Class, c.Key))];
    }

    // Uniform over classes first, then uniform over the candidates of that class.
    private string? PickByClass((CarClass Class, string Key)[] candidates)
    {
        if (candidates.Length == 0) return null;
        var groups = candidates.GroupBy(c => c.Class).ToArray();
        var group = groups[rng.Next(groups.Length)].ToArray();
        return group[rng.Next(group.Length)].Key;
    }

    // The stages of one country, built one at a time so that they share a season.
    private List<Stage> BuildStages(IEnumerable<Track> tracks, ConditionsMode mode)
    {
        var stages = new List<Stage>();
        foreach (var t in tracks)
            stages.Add(new Stage(t.Key, RandomConditions(t, mode, stages)));
        return stages;
    }

    private Conditions RandomConditions(Track t, ConditionsMode mode, IEnumerable<Stage> sameCountry)
    {
        var options = mode == ConditionsMode.TimeTrial ? catalog.TimeTrialFor(t) : catalog.ConditionsFor(t);
        if (sameCountry.FirstOrDefault() is { } first)
            options = [.. options.Where(c => c.Season == first.Conditions.Season)];
        return options[rng.Next(options.Count)];
    }

    private static ConditionsMode ModeOf(DrawnEvent e) =>
        e.Stages[0].Conditions.Time is null ? ConditionsMode.TimeTrial : ConditionsMode.CustomEvent;

    private static bool IsClassKey(string key) => key.StartsWith("class|", StringComparison.Ordinal);

    private Discipline DisciplineOf(string key) =>
        IsClassKey(key) ? catalog.ClassByKey[key].Discipline : catalog.CarByKey[key].Class.Discipline;

    private string CountryOf(string trackKey) => catalog.TrackByKey[trackKey].Country;
}
