using DR2RandomPicker;
using DR2RandomPicker.Resources;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

builder.Services.AddMudServices();
builder.Services.AddSingleton<UiStrings>();
builder.Services.AddSingleton<IStringLocalizer<Strings>>(sp => sp.GetRequiredService<UiStrings>());
builder.Services.AddSingleton<AppState>();

var host = builder.Build();

var js = host.Services.GetRequiredService<IJSRuntime>();
var state = host.Services.GetRequiredService<AppState>();
await state.LoadAsync();

var browser = await js.InvokeAsync<string>("eval", "navigator.language");
var code = Localization.Resolve(state.Settings.Culture, browser);
host.Services.GetRequiredService<UiStrings>().SetLanguage(code);
await js.InvokeVoidAsync("document.documentElement.setAttribute", "lang", code);

await host.RunAsync();
