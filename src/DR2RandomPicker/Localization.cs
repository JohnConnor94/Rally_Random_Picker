using System.Collections;
using System.Globalization;
using System.Resources;
using DR2RandomPicker.Resources;
using Microsoft.Extensions.Localization;

namespace DR2RandomPicker;

public sealed record UiCulture(string Code, string NativeName);

public static class Localization
{
    public static readonly UiCulture[] Supported =
    [
        new("it", "Italiano"),
        new("en", "English"),
        new("es", "Español"),
        new("pt", "Português BR"),
        new("pt-PT", "Português PT"),
        new("de", "Deutsch"),
        new("pl", "Polski"),
        new("ru", "Русский"),
        new("zh", "简体中文"),
        new("ja", "日本語"),
        new("ko", "한국어"),
    ];

    public static bool IsSupported(string? code) => Supported.Any(c => c.Code == code);

    // Saved choice wins. Otherwise the browser language itself (pt-PT), then the first culture sharing its prefix (pt-BR -> pt, zh-CN -> zh). Otherwise en.
    // Prefix match on the name because InvariantGlobalization leaves no ICU to derive two-letter codes.
    public static string Resolve(string? saved, string browserLanguage)
    {
        if (IsSupported(saved)) return saved!;
        if (IsSupported(browserLanguage)) return browserLanguage;
        var prefix = browserLanguage.Split('-')[0];
        return Supported.FirstOrDefault(c => c.Code.Split('-')[0] == prefix)?.Code ?? "en";
    }

    // en is the neutral Strings.resx; the others are Strings.<code>.resx.
    public static ResourceManager ResourcesFor(string code) =>
        new("DR2RandomPicker.Resources.Strings" + (code == "en" ? "" : "." + code), typeof(Strings).Assembly);
}

public sealed class UiStrings : IStringLocalizer<Strings>
{
    private ResourceManager _resources = Localization.ResourcesFor("en");

    public string Code { get; private set; } = "en";
    public event Action? Changed;

    public void SetLanguage(string code)
    {
        if (code == Code) return;
        Code = code;
        _resources = Localization.ResourcesFor(code);
        Changed?.Invoke();
    }

    public LocalizedString this[string name]
    {
        get
        {
            var value = _resources.GetString(name, CultureInfo.InvariantCulture);
            return new(name, value ?? name, value is null);
        }
    }

    public LocalizedString this[string name, params object[] arguments]
    {
        get
        {
            var format = this[name];
            return new(name, string.Format(CultureInfo.InvariantCulture, format.Value, arguments), format.ResourceNotFound);
        }
    }

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
        _resources.GetResourceSet(CultureInfo.InvariantCulture, true, false)!
            .Cast<DictionaryEntry>().Select(e => new LocalizedString((string)e.Key, (string)e.Value!));
}
