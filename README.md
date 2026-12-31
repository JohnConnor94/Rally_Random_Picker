# Rally Random Picker

Can't decide what to drive in **DiRT Rally**, **DiRT Rally 2.0**, **Assetto Corsa Rally** or **EA SPORTS WRC**? Press one button and get a random car, random tracks and random conditions, then set up the event in the game.

**Try it online: <https://johnconnor94.github.io/Rally_Random_Picker/>**

Rally Random Picker is a small web app that runs entirely in your browser. Each game has its own tab, settings and history. There is no account and no server-side data: your settings and history stay in your browser's local storage.

> [!NOTE]
> **This project was written with the help of AI.** The code, translations and data were produced with an AI assistant. Automated tests cover the draw logic, the catalog and the translations, but mistakes are possible.

> [!TIP]
> **Forking is strongly encouraged.** Take this project, change it and tune it to your own needs. See [Make it yours](#make-it-yours).

## What it does

1. Choose what to draw: a **single car**, or only a **class** so you can pick the car yourself.
2. Choose how many countries (1–13) and how many tracks per country (1–12) you want.
3. Choose the conditions:
   - **Time trial**: dry or wet surface only.
   - **Custom event**: surface, time of day and weather, picked from presets for that location.
4. Press **Draw**.

Don't like part of the result? Reroll only the car, one country or one track, and keep the rest.

### Features

- **Full catalog**: DiRT Rally 2.0 has 82 cars in 19 classes, 156 rally stages in 13 countries and 13 rallycross circuits. DiRT Rally has 46 cars in 15 classes and 92 tracks in 6 countries, rallycross and hillclimb. Assetto Corsa Rally (Early Access 0.7) has 20 cars in 14 classes and 60 tracks in 6 countries. EA SPORTS WRC has 100 cars in 20 classes and 264 tracks in 20 countries, with DLC labeled. Track distances are included.
- **Your own pool**: include or exclude disciplines, classes, countries, single cars and single tracks.
- **DLC filter**: DLC content is labeled, and one switch excludes all of it. Your manual choices come back when you turn the switch off.
- **No repeats**: a car and track combination that has been drawn does not come up again until you clear the history.
- **11 languages**: English, Italian, Spanish, Portuguese (Brazil and Portugal), German, Polish, Russian, Chinese, Japanese and Korean.
- **Light, dark and system themes**, on a layout designed for phones first.

## Build and run locally

Get the code first:

```sh
git clone https://github.com/JohnConnor94/Rally_Random_Picker.git
cd Rally_Random_Picker
```

Then choose one of the two options.

### Option 1: Docker

You need [Docker](https://docs.docker.com/get-started/get-docker/) with Compose. You do not need .NET.

```sh
docker compose up --build --detach
```

Open <http://localhost:8080>. To stop the app:

```sh
docker compose down
```

### Option 2: .NET SDK

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```sh
dotnet run --project src/DR2RandomPicker
```

Open <http://localhost:5070>. Press `Ctrl+C` to stop.

### Run the tests

```sh
dotnet test
```

### Helper scripts

The scripts need [PowerShell](https://learn.microsoft.com/powershell/scripting/install/installing-powershell) 7.7 or later and the .NET 10 SDK.

| Command | What it does |
|---|---|
| `pwsh scripts/build.ps1` | Builds the solution and runs the tests |
| `pwsh scripts/release.ps1` | Does the same in Release mode, then starts the app in Docker on port 8080 |

## Make it yours

Fork the repository and change whatever you like. These are good places to start:

| To change | Edit |
|---|---|
| Cars, classes, tracks, distances, DLC labels, weather presets | `src/DR2RandomPicker/DirtRally2.cs` |
| Cars, classes, tracks, distances and presets of DiRT Rally | `src/DR2RandomPicker/DirtRally1.cs` |
| Cars, classes, stages, distances and conditions of Assetto Corsa Rally | `src/DR2RandomPicker/AssettoCorsaRally.cs` |
| Cars, classes, stages, distances, DLC and seasons of EA SPORTS WRC | `src/DR2RandomPicker/EaSportsWrc.cs` |
| List of games and order of the tabs | `src/DR2RandomPicker/Games.cs` |
| Draw and reroll rules | `src/DR2RandomPicker/Picker.cs` |
| Texts and translations | `src/DR2RandomPicker/Resources/Strings*.resx` |
| List of languages | `src/DR2RandomPicker/Localization.cs` and `src/DR2RandomPicker/wwwroot/flags/` |
| Page and layout | `src/DR2RandomPicker/Components/GamePicker.razor`, `src/DR2RandomPicker/Pages/Home.razor` and `src/DR2RandomPicker/Layout/MainLayout.razor` |
| Styles | `src/DR2RandomPicker/wwwroot/css/app.css` |

Run `dotnet test` after your changes. Some tests check the exact contents of the catalog, so update them when you add or remove cars and tracks.

### Publish your fork on GitHub Pages

The workflow in `.github/workflows/deploy.yml` tests and publishes the app on every push to `master`.

1. In your fork, open the **Actions** tab and enable workflows.
2. Open **Settings > Pages** and set **Source** to **GitHub Actions**.
3. Push to `master`, or start the workflow by hand from the **Actions** tab.

## Built with

- [Blazor WebAssembly](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor) on .NET 10
- [MudBlazor](https://mudblazor.com/) for the interface
- [country-flag-icons](https://gitlab.com/catamphetamine/country-flag-icons) for the flags
- [xUnit](https://xunit.net/) for the tests

## Data sources

The game data was collected from the websites and projects below. Thank you to everyone who maintains them.

### DiRT Rally 2.0

| Source | Used for |
|---|---|
| [Colin McRae Rally and DiRT Wiki: Locations](https://dirt.fandom.com/wiki/DiRT_Rally_2.0/Locations) | Rally stage names and distances |
| [WRCsetups: stages](https://wrcsetups.com/dirt-rally-2-0/stages) | Track list and rallycross circuit lengths |
| [WRCsetups: cars](https://wrcsetups.com/dirt-rally-2-0/cars) | Cars and classes |
| [Push Square: full car and location list](https://www.pushsquare.com/news/2020/04/guide_dirt_rally_2_0_-_full_car_list_and_all_rally_and_rallycross_locations) | Cross-check of cars and locations, DLC labels |
| [Steam Community: complete stage listing](https://steamcommunity.com/app/690790/discussions/0/2271447149927896347) | Cross-check of stages and distances |
| [Steam: DiRT Rally 2.0 DLC page](https://store.steampowered.com/dlc/690790/DiRT_Rally_20/) | DLC labels |
| Codemasters: [Season One content](https://www.codemasters.com/season-one-content-revealed-for-dirt-rally-2-0) and [Season One, Stage One](https://www.codemasters.com/dirt-rally-2-0-season-one-stage-one-starts-12th-march) | DLC labels, Season One |
| [Gamereactor: Season Two](https://www.gamereactor.eu/dirt-rally-20s-season-two-dlc-releasing-on-june-4) | DLC labels, Season Two |
| [Team VVV: Seasons Three and Four](https://www.teamvvv.com/news/dirt-rally-2-0s-seasons-3-4-dlc-content-launching-this-month) | DLC labels, Seasons Three and Four |
| [Motor Sport Magazine: car list](https://www.motorsportmagazine.com/articles/news/dirt-rally-20-car-list/) | Cross-check of DLC cars |
| [Horizon Forge: car list](https://horizonforgeofficial.wordpress.com/2025/08/27/dirt-rally-2-car-list/) | Cross-check of DLC cars |

| Project | Used for |
|---|---|
| [winrid/dirtforever](https://github.com/winrid/dirtforever) | Time of day, weather and surface presets for each location, from [`conditions_by_location.json`](https://github.com/winrid/dirtforever/blob/HEAD/data/verified/conditions_by_location.json) |
| [NickP-Github/Dirt-Rally-2.0-Stage-Generator](https://github.com/NickP-Github/Dirt-Rally-2.0-Stage-Generator) | Consulted as an existing stage generator |

### DiRT Rally

| Source | Used for |
|---|---|
| [Steam Community: DiRT Rally guide](https://steamcommunity.com/sharedfiles/filedetails/?id=445493282) | Stage distances |
| [DiRT Wiki: DiRT Rally](https://dirt.fandom.com/wiki/DiRT_Rally) | Cars, Finland and Sweden distances |
| [Overtake.gg: DiRT Rally cars and tracks folder names](https://www.overtake.gg/threads/dirt-rally-cars-tracks-folder-names-list.104727/) | Cars and tracks |
| [mikosans: DiRT Rally](https://mikosans.web.fc2.com/game/dirt-rally.html) | Time and weather presets, tracks, cars |

### Assetto Corsa Rally

Data is for Early Access 0.7 (November 2026). Later updates add cars and stages.

| Source | Used for |
|---|---|
| [Traxion: Assetto Corsa Rally car list](https://traxion.gg/assetto-corsa-rally-car-list/) | Cars, classes |
| [Traxion: Assetto Corsa Rally stage list](https://traxion.gg/assetto-corsa-rally-stage-list/) | Stages, distances |
| [PitSetup: rally setups](https://pitsetup.com/en/setups/rally/) | Cross-check of stage names |
| [SoloX: Assetto Corsa Rally](https://solox.gg/assetto-corsa-rally/) | Cross-check |
| [VictorLab75/AssettoCorsaRally-Launcher](https://github.com/VictorLab75/AssettoCorsaRally-Launcher) | Consulted for the names of the weather types; no code or text used |

### EA SPORTS WRC

Data is for the game's public release and its DLC listed below. Weather and seasons are checked against one community source; if the game refuses a combination, the rule in `EaSportsWrc.cs` is the one to change.

| Source | Used for |
|---|---|
| [WRCsetups: EA SPORTS WRC cars](https://wrcsetups.com/ea-sports-wrc/cars) | Cars, classes |
| [WRCsetups: EA SPORTS WRC stages](https://wrcsetups.com/ea-sports-wrc/stages) | Stages, distances |
| `ids.json` from the game's telemetry files | Official names |
| [EA: EA SPORTS WRC car list](https://www.ea.com/games/ea-sports-wrc/wrc-24/news/ea-sports-wrc-car-list) | DLC cars |
| [EA: DLC Le Maestros](https://www.ea.com/games/ea-sports-wrc/wrc-24/news/dlc-lemaestros) | DLC stages |
| [EA: DLC Hard Chargers](https://www.ea.com/games/ea-sports-wrc/wrc-24/news/dlc-hardchargers) | DLC stages |
| [XCLHove/ea-wrc-club-manager](https://github.com/XCLHove/ea-wrc-club-manager) (MIT) | Names of seasons, times and weather |
| [ikashana/EA-SPORTS-WRC-CN-Patch](https://github.com/ikashana/EA-SPORTS-WRC-CN-Patch) (MIT) | Names of seasons, times and weather |

### Flags

| Project | Used for |
|---|---|
| [country-flag-icons](https://gitlab.com/catamphetamine/country-flag-icons) | Flag images, MIT license. The English flag combines its US and UK flags |

Sources sometimes disagree, so small differences from the game are possible. If something is wrong, fix it in the data file of that game.

## Disclaimer

This is an unofficial fan project. It is not affiliated with or endorsed by Codemasters or Electronic Arts. DiRT Rally and all car and track names belong to their respective owners.

## License

Released under the [MIT License](LICENSE). The flag icons have their own MIT license in `src/DR2RandomPicker/wwwroot/flags/LICENSE`.
