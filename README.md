 # Premier-Pal : a premier league command palette extension for Microsoft powertoys

![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)
![Platform: Windows](https://img.shields.io/badge/Platform-Windows-blue.svg)
![Status: In development](https://img.shields.io/badge/Status-Actively%20developed-orange.svg)

## Overview

- Premier-Pal is an extension for **Command Palette**, the keyboard based launcher part of Microsoft PowerToys.
- Open Command Palette, type, and get the information you need without opening a browser.
- Live scores, the current league table, and fixtures are all available directly inside Command Palette.
- A live score can be pinned to the Command Palette **dock**, so an ongoing match(s) is always visible while you work.
- Match data is fetched from ESPN's public API and kept behind a separate data layer, so the provider can be swapped later without touching the rest of the app.
- Inspired by : [NBACmdPalExtension](https://github.com/joadoumie/NBACmdPalExtension)

## Features

- **Live scores**: follow ongoing Premier League matches as they happen.
- **Current team standings**: view the up-to-date league table.
- **Fixtures**: look at upcoming and recent matches.

## Screenshots

<img width="776" height="454" alt="Screenshot 2026-11-28 020659" src="https://github.com/user-attachments/assets/15d2fb97-b5d1-4a87-9231-59a735297035" />

<img width="770" height="455" alt="Screenshot 2026-11-28 020610" src="https://github.com/user-attachments/assets/07ca2daa-add5-4411-bded-b569b4b0f1a6" />



## Dock support

<img width="156" height="38" alt="Screenshot 2026-11-28 020454" src="https://github.com/user-attachments/assets/0eeaccd4-594e-4f92-abd1-b7f65c870410" />

<img width="1440" height="40" alt="Screenshot 2026-11-28 020448" src="https://github.com/user-attachments/assets/5a09602e-e14c-430a-a569-5691f62e2307" />


Premier-Pal adds a live-score band to the Command Palette dock.

- When a Premier League match is in progress, its live score is shown on the dock and updates in real time.
- When no match is live, the dock shows a greyed-out Premier League icon with the text "Premier League".
- Supports multiple matches, adds more tiles to the dock as number of live matches increase.

## Getting started

The extension is available to download from the Microsoft store : https://apps.microsoft.com/detail/9NKSBR1Q69XC?hl=en-in&gl=IN&ocid=pdpshare

### Requirements

- Windows 10 or 11
- [Microsoft PowerToys](https://github.com/microsoft/PowerToys) with Command Palette enabled
- [.NET SDK](https://dotnet.microsoft.com/download) and Visual Studio (or another IDE with .NET support) to build from source

### Build from source

- Will update this part later.

> Packaged releases are not available yet. Install steps will be updated once they are.

## Project structure

```
Premier-Pal/
├── Assets/        # Icons and images (coloured and greyed-out Premier League icons)
├── Pages/         # Command Palette pages (matches, table, fixtures)
├── data/          # ESPN data feed, kept separate from the core app logic
├── services/      # Formatting services 
├── Models/        # Data models
├── Program.cs
├── Package.appxmanifest
└── app.manifest
```

The core app logic does not depend on ESPN directly. All ESPN-specific code lives in `data/`, so switching to a different data provider only means replacing that folder's implementation.

## Data source

Match, fixture and standings data comes from ESPN's public API. This is an unofficial, undocumented endpoint, so it may change or break without notice.

## License

This project is licensed under the [MIT License](LICENSE).

## Contributing

Premier-Pal is under active development. Contributions are not open yet, but I'll start looking into them in about a week. Check back soon, and feel free to star or watch the repo in the meantime.

## Issues and feature requests

Found a bug or have an idea? Please use the [GitHub Issues](../../issues) tab. I'll start going through issues in about a week.

When reporting a bug, it helps to include:

- Your Windows and PowerToys versions
- What you expected to happen and what actually happened
- Screenshots, if relevant

## Acknowledgements

- [joadoumie/NBACmdPalExtension](https://github.com/joadoumie/NBACmdPalExtension) for the inspiration and tutorial (pls check him out!)
- [Microsoft PowerToys](https://github.com/microsoft/PowerToys) and the Command Palette extension SDK
- ESPN for the data feed

## Disclaimer

Premier-Pal is an unofficial fan project. It is not affiliated with, endorsed by, or connected to the Premier League, ESPN, or Microsoft. All trademarks, club names and crests belong to their respective owners.
