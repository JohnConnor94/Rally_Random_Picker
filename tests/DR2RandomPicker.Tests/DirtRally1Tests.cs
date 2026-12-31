namespace DR2RandomPicker.Tests;

public class DirtRally1Tests
{
    private static readonly Catalog Game = DirtRally1.Catalog;
    private static readonly IReadOnlySet<string> None = new HashSet<string>();

    [Fact]
    public void Counts_match_the_plan()
    {
        Assert.Equal(15, Game.Classes.Length);
        Assert.Equal(46, Game.Cars.Length);
        Assert.Equal(92, Game.Tracks.Length);
        Assert.Equal(6, Game.MaxCountries);
        Assert.Equal(12, Game.MaxTracksPerCountry);
        Assert.Equal(5, Game.Tracks.Count(t => t.Km is null));
    }

    [Fact]
    public void Time_trial_has_no_conditions_even_after_a_track_reroll()
    {
        var rng = new Random(1);

        for (var i = 0; i < 100; i++)
        {
            var e = new Picker(Game, None, [], rng).Draw(new DrawOptions(Countries: 2))!;
            Assert.All(e.Stages, s => Assert.Equal(new Conditions(), s.Conditions));

            var next = new Picker(Game, None, [e], rng).RerollTrack(e, e.Stages[0].TrackKey)!;
            Assert.All(next.Stages, s => Assert.Equal(new Conditions(), s.Conditions));
        }
    }

    [Fact]
    public void Custom_event_has_a_time_on_every_stage()
    {
        var picker = new Picker(Game, None, [], new Random(2));

        for (var i = 0; i < 200; i++)
        {
            var e = picker.Draw(new DrawOptions(ConditionsMode: ConditionsMode.CustomEvent, Countries: 3, TracksPerCountry: 2))!;
            Assert.All(e.Stages, s => Assert.NotNull(s.Conditions.Time));
        }
    }

    [Fact]
    public void Hillclimb_alone_gives_only_pikes_peak()
    {
        var excluded = new HashSet<string> { Catalog.DisciplineKey(Discipline.Rally), Catalog.DisciplineKey(Discipline.Rallycross) };
        var picker = new Picker(Game, excluded, [], new Random(3));

        for (var i = 0; i < 100; i++)
        {
            var e = picker.Draw(new DrawOptions(TracksPerCountry: 2))!;
            Assert.Equal(Discipline.Hillclimb, Game.CarByKey[e.CarKey].Class.Discipline);
            Assert.All(e.Stages, s => Assert.StartsWith("Pikes Peak", Game.TrackByKey[s.TrackKey].Name));
        }
    }
}
