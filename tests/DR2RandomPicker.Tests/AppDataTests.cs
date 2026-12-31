using System.Text.Json;

namespace DR2RandomPicker.Tests;

public class AppDataTests
{
    private const string BaseCar = "car|Rally|Group A|Subaru Impreza 1995";
    private const string DlcCar = "car|Rally|Group A|Subaru Legacy RS";
    private const string OtherDlcCar = "car|Rally|Rally GT|Porsche 911 RGT Rally Spec";

    public static IEnumerable<object[]> Ids() => Games.All.Select(c => new object[] { c.Id });

    [Fact]
    public void Dlc_filter_hides_every_dlc_and_gives_back_the_manual_choices()
    {
        var d = GameData.Parse(DirtRally2.Catalog, null);
        d.SetIncluded([BaseCar, DlcCar], false);

        d.ExcludeDlc = true;
        d = GameData.Parse(DirtRally2.Catalog, d.ToJson());
        Assert.True(d.AllExcluded.IsSupersetOf(DirtRally2.Catalog.Dlc));
        // Bulk changes under the filter reach the base game only.
        Assert.False(d.GroupState([BaseCar, DlcCar]));
        d.SetIncluded([BaseCar, DlcCar], true);
        Assert.True(d.GroupState([BaseCar, DlcCar]));

        d.ExcludeDlc = false;
        Assert.True(d.AllExcluded.SetEquals([DlcCar]));
        Assert.True(d.IsIncluded(OtherDlcCar));
    }

    [Fact]
    public void State_saved_by_the_first_dlc_filter_becomes_the_filter()
    {
        var old = new GameData { Excluded = [BaseCar, .. DirtRally2.Catalog.Dlc] };

        var d = GameData.Parse(DirtRally2.Catalog, old.ToJson());

        Assert.True(d.ExcludeDlc);
        Assert.True(d.Excluded.SetEquals([BaseCar]));
    }
    [Fact]
    public void Round_trip_keeps_every_field()
    {
        var car = DirtRally2.Catalog.Cars[0].Key;
        var track = DirtRally2.Catalog.Tracks[0].Key;
        var data = new GameData
        {
            Excluded = [Catalog.DisciplineKey(Discipline.Rallycross), car],
            Options = new DrawOptions(CarMode.Class, 3, 2, ConditionsMode.CustomEvent),
            History = [new DrawnEvent(car, [new Stage(track, new Conditions(Surface.Wet, TimeOfDay.Night, Weather.Rain))])],
        };

        var back = GameData.Parse(DirtRally2.Catalog, data.ToJson());

        Assert.True(back.Excluded.SetEquals(data.Excluded));
        Assert.Equal(data.Options, back.Options);
        var ev = Assert.Single(back.History);
        Assert.Equal(car, ev.CarKey);
        var stage = Assert.Single(ev.Stages);
        Assert.Equal(track, stage.TrackKey);
        Assert.Equal(new Conditions(Surface.Wet, TimeOfDay.Night, Weather.Rain), stage.Conditions);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("{not json")]
    public void Corrupt_or_missing_state_falls_back_to_defaults(string? json)
    {
        var d = GameData.Parse(DirtRally2.Catalog, json);

        Assert.Empty(d.Excluded);
        Assert.Empty(d.History);
        Assert.Equal(new DrawOptions(), d.Options);
    }

    [Theory]
    [MemberData(nameof(Ids))]
    public void Missing_state_leaves_the_dlc_filter_off(string id)
    {
        Assert.False(GameData.Parse(Games.All.Single(c => c.Id == id), null).ExcludeDlc);
    }

    [Fact]
    public void Settings_round_trip_keeps_every_field()
    {
        var back = AppSettings.Parse(new AppSettings { Theme = AppTheme.Dark, Culture = "it", Game = "dr2" }.ToJson());

        Assert.Equal(AppTheme.Dark, back.Theme);
        Assert.Equal("it", back.Culture);
        Assert.Equal("dr2", back.Game);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("{not json")]
    [InlineData("{\"Theme\":\"Purple\"}")]
    public void Corrupt_or_missing_settings_fall_back_to_defaults(string? json)
    {
        var s = AppSettings.Parse(json);

        Assert.Equal(AppTheme.System, s.Theme);
        Assert.Null(s.Culture);
        Assert.Null(s.Game);
    }

    [Fact]
    public void State_saved_before_the_split_gives_history_and_settings()
    {
        const string json = """
            {"Excluded":[],"ExcludeDlc":false,
             "Options":{"CarMode":"Car","Countries":1,"TracksPerCountry":1,"ConditionsMode":"CustomEvent"},
             "History":[{"CarKey":"car|Rally|Group A|Subaru Impreza 1995","Stages":[{"TrackKey":"track|Rally|Argentina|Las Juntas","Conditions":{"Surface":"Wet","Time":"Daytime","Weather":"LightRain"}}]}],
             "Theme":"Dark","Culture":"it"}
            """;

        var ev = Assert.Single(GameData.Parse(DirtRally2.Catalog, json).History);
        Assert.Equal(BaseCar, ev.CarKey);
        var stage = Assert.Single(ev.Stages);
        Assert.Equal("track|Rally|Argentina|Las Juntas", stage.TrackKey);
        Assert.Equal(new Conditions(Surface.Wet, TimeOfDay.Daytime, Weather.LightRain), stage.Conditions);

        var settings = AppSettings.Parse(json);
        Assert.Equal(AppTheme.Dark, settings.Theme);
        Assert.Equal("it", settings.Culture);
    }

    [Fact]
    public void Options_are_clamped_to_their_ranges()
    {
        var high = GameData.Parse(DirtRally2.Catalog, "{\"Options\":{\"Countries\":99,\"TracksPerCountry\":99}}");
        Assert.Equal(DirtRally2.Catalog.MaxCountries, high.Options.Countries);
        Assert.Equal(DirtRally2.Catalog.MaxTracksPerCountry, high.Options.TracksPerCountry);

        var low = GameData.Parse(DirtRally2.Catalog, "{\"Options\":{\"Countries\":0,\"TracksPerCountry\":0}}");
        Assert.Equal(1, low.Options.Countries);
        Assert.Equal(1, low.Options.TracksPerCountry);
    }

    [Fact]
    public void Group_state_reports_all_none_or_mixed()
    {
        var d = new GameData();
        string[] keys = ["a", "b"];
        Assert.True(d.GroupState(keys));
        d.Excluded.Add("a");
        Assert.Null(d.GroupState(keys));
        d.Excluded.Add("b");
        Assert.False(d.GroupState(keys));
    }

    [Fact]
    public void Set_included_applies_to_a_whole_group()
    {
        var d = new GameData();
        d.SetIncluded(["a", "b"], false);
        Assert.True(d.Excluded.SetEquals(["a", "b"]));
        d.SetIncluded(["a"], true);
        Assert.True(d.Excluded.SetEquals(["b"]));
    }

    [Fact]
    public void Null_excluded_list_becomes_empty()
    {
        Assert.Empty(GameData.Parse(DirtRally2.Catalog, "{\"Excluded\":null}").Excluded);
    }

    [Fact]
    public void Unsupported_culture_becomes_null()
    {
        Assert.Null(AppSettings.Parse("{\"Culture\":\"xx\"}").Culture);
        Assert.Equal("de", AppSettings.Parse("{\"Culture\":\"de\"}").Culture);
    }

    [Fact]
    public void History_rows_with_unknown_keys_are_dropped()
    {
        var known = new DrawnEvent(DirtRally2.Catalog.Cars[0].Key, [new Stage(DirtRally2.Catalog.Tracks[0].Key, new Conditions(Surface.Dry))]);
        var unknownCar = known with { CarKey = "car|gone" };
        var unknownTrack = known with { Stages = [new Stage("track|gone", new Conditions(Surface.Dry))] };
        var json = JsonSerializer.Serialize(new GameData { History = [known, unknownCar, unknownTrack] }, AppJson.Default.GameData);

        var d = GameData.Parse(DirtRally2.Catalog, json);

        var ev = Assert.Single(d.History);
        Assert.Equal(known.CarKey, ev.CarKey);
        Assert.Equal(known.Stages[0].TrackKey, ev.Stages[0].TrackKey);
    }
}
