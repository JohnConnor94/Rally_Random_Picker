namespace DR2RandomPicker.Tests;

public class CatalogTests
{
    public static IEnumerable<object[]> Ids() => Games.All.Select(c => new object[] { c.Id });

    private static Catalog Game(string id) => Games.All.Single(c => c.Id == id);

    [Fact]
    public void Counts_match_the_plan()
    {
        Assert.Equal(82, DirtRally2.Catalog.Cars.Length);
        Assert.Equal(19, DirtRally2.Catalog.Classes.Length);
        Assert.Equal(169, DirtRally2.Catalog.Tracks.Length);
        Assert.Equal(13, DirtRally2.Catalog.MaxCountries);
        Assert.Equal(12, DirtRally2.Catalog.MaxTracksPerCountry);
    }

    [Theory]
    [MemberData(nameof(Ids))]
    public void Keys_are_unique(string id)
    {
        var catalog = Game(id);
        Assert.Equal(catalog.Cars.Length, catalog.Cars.Select(c => c.Key).Distinct().Count());
        Assert.Equal(catalog.Tracks.Length, catalog.Tracks.Select(t => t.Key).Distinct().Count());
        Assert.Equal(catalog.Classes.Length, catalog.Classes.Select(c => c.Key).Distinct().Count());
    }

    [Fact]
    public void Tracks_carry_their_own_distance()
    {
        (string Name, decimal Km)[] expected =
        [
            ("Las Juntas", 8.25m),
            ("Jagodno", 6.82m),
            ("Route de Turini Montée", 6.84m),
            ("Ruschberg", 10.70m),
            ("Paskuri", 7.34m),
            ("Pant Mawr Reverse", 5.10m),
            ("Glencastle Farm Reverse", 5.24m),
            ("Höljes", 1.2m),
        ];

        Assert.All(expected, e => Assert.Equal(e.Km, DirtRally2.Catalog.Tracks.Single(t => t.Name == e.Name).Km));
        Assert.All(DirtRally2.Catalog.Tracks, t => Assert.True(t.Km > 0, t.Key));
    }

    [Theory]
    [MemberData(nameof(Ids))]
    public void Known_distances_are_positive(string id)
    {
        Assert.All(Game(id).Tracks.Where(t => t.Km is not null), t => Assert.True(t.Km > 0, t.Key));
    }

    [Fact]
    public void Dlc_covers_exactly_the_content_sold_separately()
    {
        // 4 Group B RWD, 3 F2, 8 up to 2000cc, 4 RX Group B, 9 RX 2019, Legacy RS, 911 RGT.
        Assert.Equal(30, DirtRally2.Catalog.Cars.Count(c => DirtRally2.Catalog.Dlc.Contains(c.Key)));
        // 7 rally countries of 12 stages, 5 rallycross circuits.
        Assert.Equal(89, DirtRally2.Catalog.Tracks.Count(t => DirtRally2.Catalog.Dlc.Contains(t.Key)));
        // A class is marked only when all its cars are.
        Assert.All(DirtRally2.Catalog.Classes, k => Assert.Equal(
            DirtRally2.Catalog.Cars.Where(c => c.Class == k).All(c => DirtRally2.Catalog.Dlc.Contains(c.Key)), DirtRally2.Catalog.Dlc.Contains(k.Key)));
        // Same names or countries on both sides of the line.
        IEnumerable<string> dlc = DirtRally2.Catalog.Dlc;
        Assert.Contains("car|Rallycross|RX Supercars 2019|Peugeot 208 WRX", dlc);
        Assert.DoesNotContain("car|Rallycross|RX Supercars|Peugeot 208 WRX", dlc);
        Assert.Contains("track|Rallycross|England|Lydden Hill", dlc);
        Assert.DoesNotContain("track|Rallycross|England|Silverstone", dlc);
        Assert.DoesNotContain("track|Rallycross|Sweden|Höljes", dlc);
    }

    [Theory]
    [MemberData(nameof(Ids))]
    public void Every_car_belongs_to_a_listed_class(string id)
    {
        var catalog = Game(id);
        Assert.All(catalog.Cars, c => Assert.Contains(c.Class, catalog.Classes));
    }

    [Theory]
    [MemberData(nameof(Ids))]
    public void Every_track_has_conditions(string id)
    {
        var catalog = Game(id);
        Assert.All(catalog.Tracks, t => Assert.NotEmpty(catalog.ConditionsFor(t)));
    }

    [Fact]
    public void Rallycross_circuit_without_country_preset_uses_default()
    {
        var spain = DirtRally2.Catalog.Tracks.Single(t => t.Discipline == Discipline.Rallycross && t.Country == "Spain");
        Assert.Equal(DirtRally2.Catalog.ConditionsFor(spain), DirtRally2.Catalog.ConditionsFor(DirtRally2.Catalog.Tracks.Single(t => t.Country == "Belgium")));
    }
}
