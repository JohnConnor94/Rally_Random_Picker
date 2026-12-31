namespace DR2RandomPicker.Tests;

public class AssettoCorsaRallyTests
{
    private static readonly IReadOnlySet<string> None = new HashSet<string>();

    private static Weather?[] WeatherOf(string country) =>
        [.. AssettoCorsaRally.Catalog.Tracks
            .Where(t => t.Country == country)
            .SelectMany(AssettoCorsaRally.Catalog.ConditionsFor)
            .Select(c => c.Weather)
            .Distinct()];

    [Fact]
    public void Catalog_has_the_expected_counts()
    {
        var catalog = AssettoCorsaRally.Catalog;

        Assert.Equal(14, catalog.Classes.Length);
        Assert.Equal(20, catalog.Cars.Length);
        Assert.Equal(60, catalog.Tracks.Length);
        Assert.Equal(6, catalog.MaxCountries);
        Assert.Equal(14, catalog.MaxTracksPerCountry);
    }

    [Fact]
    public void Time_trial_has_no_conditions_even_after_a_track_reroll()
    {
        var rng = new Random(1);
        var first = new Picker(AssettoCorsaRally.Catalog, None, [], rng).Draw(new DrawOptions(Countries: 6))!;
        Assert.Equal(6, first.Stages.Length);
        Assert.All(first.Stages, s => Assert.Equal(new Conditions(), s.Conditions));

        var next = new Picker(AssettoCorsaRally.Catalog, None, [first], rng).RerollTrack(first, first.Stages[0].TrackKey)!;
        Assert.All(next.Stages, s => Assert.Equal(new Conditions(), s.Conditions));
    }

    [Fact]
    public void Custom_event_gives_a_time_on_every_stage()
    {
        var e = new Picker(AssettoCorsaRally.Catalog, None, [], new Random(2))
            .Draw(new DrawOptions(Countries: 6, TracksPerCountry: 2, ConditionsMode: ConditionsMode.CustomEvent))!;

        Assert.Equal(12, e.Stages.Length);
        Assert.All(e.Stages, s => Assert.NotNull(s.Conditions.Time));
    }

    [Fact]
    public void Greece_never_gives_snow()
    {
        var weather = WeatherOf("Greece");

        Assert.NotEmpty(weather);
        Assert.DoesNotContain(weather, w => w is Weather.Snow or Weather.LightSnow or Weather.HeavySnow or Weather.Blizzard);
    }

    [Theory]
    [InlineData("Sweden")]
    [InlineData("Italy")]
    public void Snow_rallies_never_give_rain_or_storm(string country)
    {
        var weather = WeatherOf(country);

        Assert.NotEmpty(weather);
        Assert.DoesNotContain(weather, w => w is Weather.LightShowers or Weather.Showers or Weather.LightRain
            or Weather.Rain or Weather.HeavyRain or Weather.Storm);
    }
}
