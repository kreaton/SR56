# Third-party notices

**SR-56 Simulator** is © 2026 Per Hejndorf and is licensed under the [MIT License](LICENSE), except where stated below. This file lists the third-party components and assets it uses, each under its own licence. Licence texts and copyright notices are kept by the upstream projects at the *Source* links; where a licence requires its notice to travel with binaries, the upstream package already carries it.

_Last reviewed: 2026-12-28. Versions are the ones resolved in this repository at that date; Dependabot keeps them current, so check the project files for the exact version of a given release._

## Libraries included in the application

| Library | Version | Licence | Source | Modified |
|---|---|---|---|---|
| Avalonia, Avalonia.Desktop, Avalonia.Themes.Fluent, Avalonia.Fonts.Inter and the Avalonia packages they bring in | 12.2.2 | MIT | [NuGet](https://www.nuget.org/packages/Avalonia/12.2.2) · [source](https://github.com/AvaloniaUI/Avalonia) | No |
| Inter font, through Avalonia.Fonts.Inter | as resolved | SIL Open Font License 1.1 | [source](https://github.com/rsms/inter) | No |
| SkiaSharp and HarfBuzzSharp, through Avalonia (they include Skia and HarfBuzz) | as resolved | MIT (Skia: BSD-3-Clause, HarfBuzz: MIT) | [source](https://github.com/mono/SkiaSharp) | No |
| ANGLE, through Avalonia | as resolved | BSD-3-Clause | [source](https://github.com/AvaloniaUI/angle) | No |
| Velopack | 1.3.39-g8d2844f | MIT | [NuGet](https://www.nuget.org/packages/Velopack/1.3.39-g8d2844f) · [source](https://github.com/velopack/velopack) | No |

## Assets

| Asset | Licence | Notes |
|---|---|---|
| App icon (`Sr56.App/Assets/app.ico`, `app.icns` and `app.png`) | MIT, as this repository | Drawn by `tools/make_icon.py` |
| `Sr56.App/Assets/bmc-button.png` | Buy Me a Coffee brand asset, used as they provide it for creators' links; not covered by this project's MIT License | Buy Me a Coffee's official yellow button, resized; links to the author's own page |
| Example programs (`samples/`) | MIT, as this repository | Written for this app |
| Screenshot (`images/`) | MIT, as this repository | Taken of the app itself |

## Reference material, not included

The calculator's behaviour and key codes come from the Texas Instruments *SR-56 Owner's Manual* (1976). No pages, images or firmware from Texas Instruments are included. Short key sequences and results from its worked examples are used as test cases.

## Runtime requirements, not included

| Component | Licence | Source |
|---|---|---|
| .NET 10 Desktop Runtime | MIT | [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/10.0); the Windows installer adds it when missing. The Linux AppImage and the Mac app include the .NET runtime (MIT) |

## Development tools, not included

| Tool | Licence | Used for |
|---|---|---|
| xUnit, Microsoft.NET.Test.Sdk | Apache-2.0 / MIT | The test project |
| Pillow | MIT-CMU (HPND) | `tools/make_icon.py` |
| vpk (Velopack CLI) | MIT | Packing releases |
