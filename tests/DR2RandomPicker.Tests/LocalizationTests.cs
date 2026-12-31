using System.Collections;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DR2RandomPicker.Tests;

public class LocalizationTests
{
    public static IEnumerable<object[]> Codes() => Localization.Supported.Select(c => new object[] { c.Code });

    private static Dictionary<string, string> Entries(string code)
    {
        var set = Localization.ResourcesFor(code).GetResourceSet(CultureInfo.InvariantCulture, true, false)!;
        return set.Cast<DictionaryEntry>().ToDictionary(e => (string)e.Key, e => (string)e.Value!);
    }

    private static string[] Placeholders(string s) =>
        Regex.Matches(s, @"\{\d+\}").Select(m => m.Value).OrderBy(x => x, StringComparer.Ordinal).ToArray();

    [Theory]
    [MemberData(nameof(Codes))]
    public void Culture_has_exactly_the_english_keys(string code)
    {
        var expected = Entries("en").Keys.OrderBy(k => k, StringComparer.Ordinal).ToArray();
        var actual = Entries(code).Keys.OrderBy(k => k, StringComparer.Ordinal).ToArray();

        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(Codes))]
    public void Culture_keeps_placeholders_and_has_no_empty_values(string code)
    {
        var en = Entries("en");
        foreach (var (key, value) in Entries(code))
        {
            Assert.False(string.IsNullOrWhiteSpace(value), key);
            Assert.Equal(Placeholders(en[key]), Placeholders(value));
        }
    }

    [Fact]
    public void Every_enum_value_and_catalog_country_has_a_key()
    {
        var en = Entries("en");
        var expected = new List<string>();
        expected.AddRange(Enum.GetNames<Discipline>().Select(n => $"Discipline_{n}"));
        expected.AddRange(Enum.GetNames<Surface>().Select(n => $"Surface_{n}"));
        expected.AddRange(Enum.GetNames<TimeOfDay>().Select(n => $"Time_{n}"));
        expected.AddRange(Enum.GetNames<Weather>().Select(n => $"Weather_{n}"));
        expected.AddRange(Enum.GetNames<Season>().Select(n => $"Season_{n}"));
        expected.AddRange(Games.All.SelectMany(c => c.Tracks).Select(t => t.Country).Distinct().Select(c => $"Country_{c}"));

        Assert.All(expected, k => Assert.True(en.ContainsKey(k), k));
    }

    [Fact]
    public void SetLanguage_switches_strings_and_notifies_only_on_change()
    {
        var ui = new UiStrings();
        var changes = 0;
        ui.Changed += () => changes++;
        Assert.Equal("Draw", ui["Draw"].Value);

        ui.SetLanguage("it");
        ui.SetLanguage("it");

        Assert.Equal("Estrai", ui["Draw"].Value);
        Assert.Equal(1, changes);
    }

    [Theory]
    [InlineData("de", "it-IT", "de")]
    [InlineData("xx", "fr-FR", "en")]
    [InlineData(null, "pt-BR", "pt")]
    [InlineData(null, "pt-PT", "pt-PT")]
    [InlineData(null, "zh-CN", "zh")]
    [InlineData(null, "fr-FR", "en")]
    [InlineData(null, "it-IT", "it")]
    public void Resolve_prefers_saved_then_browser_then_english(string? saved, string browser, string expected) =>
        Assert.Equal(expected, Localization.Resolve(saved, browser));
}
