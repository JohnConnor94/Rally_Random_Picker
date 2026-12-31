namespace DR2RandomPicker.Tests;

public class PickerTests
{
    private static readonly IReadOnlySet<string> None = new HashSet<string>();

    // Excludes every car and track except the given keys.
    private static HashSet<string> ExcludingAllBut(IEnumerable<string> cars, IEnumerable<string> tracks)
    {
        var keepCars = cars.ToHashSet();
        var keepTracks = tracks.ToHashSet();
        return
        [
            .. DirtRally2.Catalog.Cars.Select(c => c.Key).Where(k => !keepCars.Contains(k)),
            .. DirtRally2.Catalog.Tracks.Select(t => t.Key).Where(k => !keepTracks.Contains(k)),
        ];
    }

    private static IReadOnlySet<string> RallyOnly() =>
        new HashSet<string> { Catalog.DisciplineKey(Discipline.Rallycross) };

    private static string CountryOf(Stage s) => DirtRally2.Catalog.TrackByKey[s.TrackKey].Country;

    [Fact]
    public void Excluded_car_and_discipline_are_never_drawn()
    {
        var keep = DirtRally2.Catalog.Cars[0].Key; // rally car
        var excluded = ExcludingAllBut([keep], DirtRally2.Catalog.Tracks.Select(t => t.Key));
        excluded.Add(Catalog.DisciplineKey(Discipline.Rallycross));
        var picker = new Picker(DirtRally2.Catalog, excluded, [], new Random(1));

        for (var i = 0; i < 200; i++)
        {
            var e = picker.Draw(new DrawOptions(Countries: 3, TracksPerCountry: 2))!;
            Assert.Equal(keep, e.CarKey);
            Assert.All(e.Stages, s => Assert.Equal(Discipline.Rally, DirtRally2.Catalog.TrackByKey[s.TrackKey].Discipline));
        }
    }

    [Fact]
    public void Empty_pool_reports_empty_and_draws_nothing()
    {
        var picker = new Picker(DirtRally2.Catalog, ExcludingAllBut([], []), [], new Random(1));
        Assert.True(picker.PoolIsEmpty);
        Assert.Null(picker.Draw(new DrawOptions()));
    }

    [Fact]
    public void Pool_exhausts_after_its_pairs_are_used()
    {
        var car = DirtRally2.Catalog.Cars[0].Key;
        var tracks = DirtRally2.Catalog.Tracks.Where(t => t.Discipline == Discipline.Rally).Take(3).Select(t => t.Key).ToArray();
        var excluded = ExcludingAllBut([car], tracks);
        var rng = new Random(7);
        var history = new List<DrawnEvent>();

        for (var i = 0; i < 3; i++)
        {
            var e = new Picker(DirtRally2.Catalog, excluded, history, rng).Draw(new DrawOptions());
            Assert.NotNull(e);
            history.Add(e!);
        }

        var last = new Picker(DirtRally2.Catalog, excluded, history, rng);
        Assert.Null(last.Draw(new DrawOptions()));
        Assert.False(last.PoolIsEmpty);
        Assert.Equal(3, history.SelectMany(e => e.Stages).Select(s => s.TrackKey).Distinct().Count());
    }

    [Fact]
    public void Reroll_car_keeps_tracks_and_conditions_and_changes_car()
    {
        var rng = new Random(3);
        var first = new Picker(DirtRally2.Catalog, RallyOnly(), [], rng).Draw(new DrawOptions(Countries: 2, TracksPerCountry: 1))!;
        var next = new Picker(DirtRally2.Catalog, RallyOnly(), [first], rng).RerollCar(first)!;

        Assert.NotEqual(first.CarKey, next.CarKey);
        Assert.Equal(first.Stages, next.Stages);
    }

    [Fact]
    public void Reroll_country_replaces_only_that_country_in_place()
    {
        var rng = new Random(5);
        var first = new Picker(DirtRally2.Catalog, RallyOnly(), [], rng).Draw(new DrawOptions(Countries: 2, TracksPerCountry: 1))!;
        var before = first.Stages.Select(CountryOf).ToArray();
        var target = before[0];

        var next = new Picker(DirtRally2.Catalog, RallyOnly(), [first], rng).RerollCountry(first, target)!;
        var after = next.Stages.Select(CountryOf).ToArray();

        Assert.Equal(first.CarKey, next.CarKey);
        Assert.DoesNotContain(target, after);
        Assert.NotEqual(target, after[0]);
        Assert.Equal(before[1], after[1]);
    }

    [Fact]
    public void Reroll_track_picks_another_track_of_the_same_country()
    {
        var rng = new Random(9);
        var first = new Picker(DirtRally2.Catalog, RallyOnly(), [], rng).Draw(new DrawOptions())!;
        var old = first.Stages[0].TrackKey;

        var next = new Picker(DirtRally2.Catalog, RallyOnly(), [first], rng).RerollTrack(first, old)!;

        Assert.NotEqual(old, next.Stages[0].TrackKey);
        Assert.Equal(CountryOf(first.Stages[0]), CountryOf(next.Stages[0]));
        Assert.Equal(first.CarKey, next.CarKey);
    }

    [Fact]
    public void Car_mode_picks_classes_uniformly_before_cars()
    {
        var keepCars = DirtRally2.Catalog.Cars
            .Where(c => c.Class.Discipline == Discipline.Rally && (c.Class.Name is "H2 FWD" or "R5"))
            .Select(c => c.Key);
        var excluded = ExcludingAllBut(keepCars, DirtRally2.Catalog.Tracks.Select(t => t.Key));
        var picker = new Picker(DirtRally2.Catalog, excluded, [], new Random(11));

        var h2 = 0;
        const int draws = 4000;
        for (var i = 0; i < draws; i++)
        {
            var e = picker.Draw(new DrawOptions())!;
            if (DirtRally2.Catalog.CarByKey[e.CarKey].Class.Name == "H2 FWD") h2++;
        }

        Assert.InRange(h2, 1800, 2200);
    }

    [Fact]
    public void Custom_event_conditions_come_from_track_preset()
    {
        var e = new Picker(DirtRally2.Catalog, RallyOnly(), [], new Random(2)).Draw(new DrawOptions(ConditionsMode: ConditionsMode.CustomEvent, Countries: 2))!;

        foreach (var s in e.Stages)
        {
            Assert.NotNull(s.Conditions.Time);
            Assert.Contains(s.Conditions, DirtRally2.Catalog.ConditionsFor(DirtRally2.Catalog.TrackByKey[s.TrackKey]));
        }
    }

    [Fact]
    public void Class_mode_returns_class_keys_and_never_draws_an_excluded_class()
    {
        var excluded = DirtRally2.Catalog.Cars.Where(c => c.Class.Name == "R5").Select(c => c.Key).ToHashSet();
        excluded.Add(Catalog.DisciplineKey(Discipline.Rallycross));
        var picker = new Picker(DirtRally2.Catalog, excluded, [], new Random(4));

        for (var i = 0; i < 300; i++)
        {
            var e = picker.Draw(new DrawOptions(CarMode.Class))!;
            Assert.StartsWith("class|", e.CarKey);
            Assert.NotEqual("class|Rally|R5", e.CarKey);
        }
    }

    [Fact]
    public void Discipline_with_cars_but_no_tracks_is_never_drawn()
    {
        var excluded = DirtRally2.Catalog.Tracks.Where(t => t.Discipline == Discipline.Rallycross).Select(t => t.Key).ToHashSet();
        var picker = new Picker(DirtRally2.Catalog, excluded, [], new Random(6));

        for (var i = 0; i < 200; i++)
        {
            var e = picker.Draw(new DrawOptions())!;
            Assert.Equal(Discipline.Rally, DirtRally2.Catalog.CarByKey[e.CarKey].Class.Discipline);
        }
    }

    [Fact]
    public void Three_countries_by_two_tracks_gives_distinct_tracks_and_one_car()
    {
        var e = new Picker(DirtRally2.Catalog, RallyOnly(), [], new Random(8)).Draw(new DrawOptions(Countries: 3, TracksPerCountry: 2))!;

        Assert.Equal(6, e.Stages.Length);
        Assert.Equal(6, e.Stages.Select(s => s.TrackKey).Distinct().Count());
        Assert.Equal(3, e.Stages.Select(CountryOf).Distinct().Count());
    }

    [Fact]
    public void Rallycross_allows_one_track_per_country_except_england_with_two()
    {
        var excluded = new HashSet<string> { Catalog.DisciplineKey(Discipline.Rally) };
        var e = new Picker(DirtRally2.Catalog, excluded, [], new Random(10)).Draw(new DrawOptions(Countries: 13, TracksPerCountry: 2))!;

        var counts = e.Stages.GroupBy(CountryOf).ToDictionary(g => g.Key, g => g.Count());
        Assert.Equal(2, counts["England"]);
        Assert.All(counts.Where(kv => kv.Key != "England"), kv => Assert.Equal(1, kv.Value));
    }

    [Fact]
    public void Rerolls_return_null_when_nothing_else_is_free()
    {
        var car = DirtRally2.Catalog.Cars[0].Key;
        var track = DirtRally2.Catalog.Tracks.First(t => t.Discipline == Discipline.Rally).Key;
        var excluded = ExcludingAllBut([car], [track]);
        var e = new Picker(DirtRally2.Catalog, excluded, [], new Random(12)).Draw(new DrawOptions())!;
        var picker = new Picker(DirtRally2.Catalog, excluded, [e], new Random(12));

        Assert.Null(picker.RerollCar(e));
        Assert.Null(picker.RerollTrack(e, track));
        Assert.Null(picker.RerollCountry(e, CountryOf(e.Stages[0])));
    }

    [Fact]
    public void Time_trial_conditions_are_dry_or_wet_only()
    {
        var picker = new Picker(DirtRally2.Catalog, RallyOnly(), [], new Random(13));

        for (var i = 0; i < 200; i++)
        {
            var e = picker.Draw(new DrawOptions(Countries: 2))!;
            Assert.All(e.Stages, s =>
            {
                Assert.Null(s.Conditions.Time);
                Assert.Null(s.Conditions.Weather);
                Assert.True(s.Conditions.Surface is Surface.Dry or Surface.Wet);
            });
        }
    }
}
