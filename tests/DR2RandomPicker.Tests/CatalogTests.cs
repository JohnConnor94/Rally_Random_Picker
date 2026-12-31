namespace DR2RandomPicker.Tests;

public class CatalogTests
{
    [Fact]
    public void Counts_match_the_plan()
    {
        Assert.Equal(82, Catalog.Cars.Length);
        Assert.Equal(19, Catalog.Classes.Length);
        Assert.Equal(169, Catalog.Tracks.Length);
    }

    [Fact]
    public void Keys_are_unique()
    {
        Assert.Equal(Catalog.Cars.Length, Catalog.Cars.Select(c => c.Key).Distinct().Count());
        Assert.Equal(Catalog.Tracks.Length, Catalog.Tracks.Select(t => t.Key).Distinct().Count());
        Assert.Equal(Catalog.Classes.Length, Catalog.Classes.Select(c => c.Key).Distinct().Count());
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

        Assert.All(expected, e => Assert.Equal(e.Km, Catalog.Tracks.Single(t => t.Name == e.Name).Km));
        Assert.All(Catalog.Tracks, t => Assert.True(t.Km > 0, t.Key));
    }

    [Fact]
    public void Dlc_covers_exactly_the_content_sold_separately()
    {
        // 4 Group B RWD, 3 F2, 8 up to 2000cc, 4 RX Group B, 9 RX 2019, Legacy RS, 911 RGT.
        Assert.Equal(30, Catalog.Cars.Count(c => Catalog.Dlc.Contains(c.Key)));
        // 7 rally countries of 12 stages, 5 rallycross circuits.
        Assert.Equal(89, Catalog.Tracks.Count(t => Catalog.Dlc.Contains(t.Key)));
        // A class is marked only when all its cars are.
        Assert.All(Catalog.Classes, k => Assert.Equal(
            Catalog.Cars.Where(c => c.Class == k).All(c => Catalog.Dlc.Contains(c.Key)), Catalog.Dlc.Contains(k.Key)));
        // Same names or countries on both sides of the line.
        IEnumerable<string> dlc = Catalog.Dlc;
        Assert.Contains("car|Rallycross|RX Supercars 2019|Peugeot 208 WRX", dlc);
        Assert.DoesNotContain("car|Rallycross|RX Supercars|Peugeot 208 WRX", dlc);
        Assert.Contains("track|Rallycross|England|Lydden Hill", dlc);
        Assert.DoesNotContain("track|Rallycross|England|Silverstone", dlc);
        Assert.DoesNotContain("track|Rallycross|Sweden|Höljes", dlc);
    }

    [Fact]
    public void Every_car_belongs_to_a_listed_class()
    {
        Assert.All(Catalog.Cars, c => Assert.Contains(c.Class, Catalog.Classes));
    }

    [Fact]
    public void Every_rally_country_has_a_preset_and_every_track_resolves_conditions()
    {
        Assert.All(Catalog.Tracks, t => Assert.NotEmpty(Catalog.ConditionsFor(t)));
    }

    [Fact]
    public void Rallycross_circuit_without_country_preset_uses_default()
    {
        var spain = Catalog.Tracks.Single(t => t.Discipline == Discipline.Rallycross && t.Country == "Spain");
        Assert.Equal(Catalog.ConditionsFor(spain), Catalog.ConditionsFor(Catalog.Tracks.Single(t => t.Country == "Belgium")));
    }
}
