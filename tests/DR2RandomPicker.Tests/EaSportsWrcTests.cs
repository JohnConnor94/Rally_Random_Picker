namespace DR2RandomPicker.Tests;

public class EaSportsWrcTests
{
    private static readonly Catalog Game = EaSportsWrc.Catalog;
    private static readonly IReadOnlySet<string> None = new HashSet<string>();

    private static string CountryOf(Stage s) => Game.TrackByKey[s.TrackKey].Country;

    [Fact]
    public void Counts_match_the_plan()
    {
        Assert.Equal(20, Game.Classes.Length);
        Assert.Equal(100, Game.Cars.Length);
        Assert.Equal(264, Game.Tracks.Length);
        Assert.Equal(20, Game.MaxCountries);
        Assert.Equal(18, Game.MaxTracksPerCountry);
    }

    [Fact]
    public void Dlc_covers_exactly_the_content_sold_separately()
    {
        Assert.Equal(17, Game.Cars.Count(c => Game.Dlc.Contains(c.Key)));
        Assert.Equal(48, Game.Tracks.Count(t => Game.Dlc.Contains(t.Key)));
        Assert.DoesNotContain(Game.Classes, c => Game.Dlc.Contains(c.Key));
        Assert.Equal(17 + 48, Game.Dlc.Count);
    }

    [Fact]
    public void Custom_events_have_one_season_per_country_and_rerolls_keep_it()
    {
        var picker = new Picker(Game, None, [], new Random(1));

        for (var i = 0; i < 200; i++)
        {
            var e = picker.Draw(new DrawOptions(Countries: 3, TracksPerCountry: 4, ConditionsMode: ConditionsMode.CustomEvent))!;
            Assert.Equal(12, e.Stages.Length);
            AssertSeasons(e);

            var old = e.Stages[0];
            var next = picker.RerollTrack(e, old.TrackKey)!;
            Assert.NotEqual(old.TrackKey, next.Stages[0].TrackKey);
            Assert.Equal(old.Conditions.Season, next.Stages[0].Conditions.Season);
            AssertSeasons(next);
        }
    }

    private static void AssertSeasons(DrawnEvent e)
    {
        Assert.All(e.Stages, s =>
        {
            Assert.NotNull(s.Conditions.Season);
            Assert.Contains(s.Conditions, Game.ConditionsFor(Game.TrackByKey[s.TrackKey]));
        });
        Assert.All(e.Stages.GroupBy(CountryOf), g => Assert.Single(g.Select(s => s.Conditions.Season).Distinct()));
    }

    [Fact]
    public void Snow_rallies_are_winter_only_and_dry_only_in_time_trial()
    {
        var snow = Game.Tracks.Where(t => t.Country is "Sweden" or "Scandia").ToArray();

        Assert.Equal(30, snow.Length);
        Assert.All(snow, t =>
        {
            Assert.All(Game.ConditionsFor(t), c => Assert.Equal(Season.Winter, c.Season));
            Assert.Equal(new Conditions(Surface.Dry), Assert.Single(Game.TimeTrialFor(t)));
        });
    }
}
