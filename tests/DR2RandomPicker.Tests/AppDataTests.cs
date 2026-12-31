using System.Text.Json;

namespace DR2RandomPicker.Tests;

public class AppDataTests
{
    private const string BaseCar = "car|Rally|Group A|Subaru Impreza 1995";
    private const string DlcCar = "car|Rally|Group A|Subaru Legacy RS";
    private const string OtherDlcCar = "car|Rally|Rally GT|Porsche 911 RGT Rally Spec";

    [Fact]
    public void Dlc_filter_hides_every_dlc_and_gives_back_the_manual_choices()
    {
        var d = AppData.Parse(null);
        d.SetIncluded([BaseCar, DlcCar], false);

        d.ExcludeDlc = true;
        d = AppData.Parse(d.ToJson());
        Assert.True(d.AllExcluded.IsSupersetOf(Catalog.Dlc));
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
        var old = new AppData { Excluded = [BaseCar, .. Catalog.Dlc] };

        var d = AppData.Parse(old.ToJson());

        Assert.True(d.ExcludeDlc);
        Assert.True(d.Excluded.SetEquals([BaseCar]));
    }
    [Fact]
    public void Round_trip_keeps_every_field()
    {
        var car = Catalog.Cars[0].Key;
        var track = Catalog.Tracks[0].Key;
        var data = new AppData
        {
            Excluded = [Catalog.DisciplineKey(Discipline.Rallycross), car],
            Options = new DrawOptions(CarMode.Class, 3, 2, ConditionsMode.CustomEvent),
            History = [new DrawnEvent(car, [new Stage(track, new Conditions(Surface.Wet, TimeOfDay.Night, Weather.Rain))])],
            Theme = AppTheme.Dark,
            Culture = "it",
        };

        var back = AppData.Parse(data.ToJson());

        Assert.True(back.Excluded.SetEquals(data.Excluded));
        Assert.Equal(data.Options, back.Options);
        var ev = Assert.Single(back.History);
        Assert.Equal(car, ev.CarKey);
        var stage = Assert.Single(ev.Stages);
        Assert.Equal(track, stage.TrackKey);
        Assert.Equal(new Conditions(Surface.Wet, TimeOfDay.Night, Weather.Rain), stage.Conditions);
        Assert.Equal(AppTheme.Dark, back.Theme);
        Assert.Equal("it", back.Culture);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("{not json")]
    [InlineData("{\"Theme\":\"Purple\"}")]
    public void Corrupt_or_missing_state_falls_back_to_defaults(string? json)
    {
        var d = AppData.Parse(json);

        Assert.Empty(d.Excluded);
        Assert.Empty(d.History);
        Assert.Equal(new DrawOptions(), d.Options);
        Assert.Equal(AppTheme.System, d.Theme);
    }

    [Fact]
    public void Options_are_clamped_to_their_ranges()
    {
        var high = AppData.Parse("{\"Options\":{\"Countries\":99,\"TracksPerCountry\":99}}");
        Assert.Equal(AppData.MaxCountries, high.Options.Countries);
        Assert.Equal(AppData.MaxTracksPerCountry, high.Options.TracksPerCountry);

        var low = AppData.Parse("{\"Options\":{\"Countries\":0,\"TracksPerCountry\":0}}");
        Assert.Equal(1, low.Options.Countries);
        Assert.Equal(1, low.Options.TracksPerCountry);
    }

    [Fact]
    public void Group_state_reports_all_none_or_mixed()
    {
        var d = new AppData();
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
        var d = new AppData();
        d.SetIncluded(["a", "b"], false);
        Assert.True(d.Excluded.SetEquals(["a", "b"]));
        d.SetIncluded(["a"], true);
        Assert.True(d.Excluded.SetEquals(["b"]));
    }

    [Fact]
    public void Null_excluded_list_becomes_empty()
    {
        Assert.Empty(AppData.Parse("{\"Excluded\":null}").Excluded);
    }

    [Fact]
    public void Unsupported_culture_becomes_null()
    {
        Assert.Null(AppData.Parse("{\"Culture\":\"xx\"}").Culture);
        Assert.Equal("de", AppData.Parse("{\"Culture\":\"de\"}").Culture);
    }

    [Fact]
    public void History_rows_with_unknown_keys_are_dropped()
    {
        var known = new DrawnEvent(Catalog.Cars[0].Key, [new Stage(Catalog.Tracks[0].Key, new Conditions(Surface.Dry))]);
        var unknownCar = known with { CarKey = "car|gone" };
        var unknownTrack = known with { Stages = [new Stage("track|gone", new Conditions(Surface.Dry))] };
        var json = JsonSerializer.Serialize(new AppData { History = [known, unknownCar, unknownTrack] }, AppJson.Default.AppData);

        var d = AppData.Parse(json);

        var ev = Assert.Single(d.History);
        Assert.Equal(known.CarKey, ev.CarKey);
        Assert.Equal(known.Stages[0].TrackKey, ev.Stages[0].TrackKey);
    }
}
