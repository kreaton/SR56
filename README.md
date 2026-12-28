# SR-56 Simulator

[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
![Windows, Mac and Linux](https://img.shields.io/badge/platform-Windows%20%7C%20Mac%20%7C%20Linux-lightgrey)
![.NET 10](https://img.shields.io/badge/.NET-10-lightgrey)
![Avalonia](https://img.shields.io/badge/UI-Avalonia-lightgrey)
[![GitHub stars](https://img.shields.io/github/stars/kreaton/SR56?style=flat&logo=github&color=yellow)](https://github.com/kreaton/SR56/stargazers)

⭐ If the SR-56 Simulator earns a place on your machine, [star it on GitHub](https://github.com/kreaton/SR56) — it's free, made by one developer, and stars are how other people find it. I'd also be grateful if you <a href="https://www.buymeacoffee.com/phejndorf"><img src="https://img.shields.io/badge/buy%20me%20a%20coffee-FFDD00?style=flat&logo=buymeacoffee&logoColor=black" alt="buy me a coffee ☕" align="top"></a> to show your appreciation.

**The 1976 programmable calculator, on your desktop.**

A simulator of the Texas Instruments SR-56: every key and second function, the red display that flashes on errors, and 100 program steps to fill. Programs are saved as text files you can read and edit.

[HOWTO guide](HOWTO.md) · [Build it yourself](#build-it-yourself)

![The simulator after stepping through the sphere example](images/screenshot.png)

## What it does

- **The whole keyboard**, laid out as on the original, with the G/D angle switch. Use the mouse or the PC keyboard
- **Programs** with tests, loops and four levels of subroutines. Run them fast, slowly, or one step at a time
- **Text files** for programs, with your own notes at the top. They can be written in any text editor
- **A side panel** with the program listing, the registers and the paper of a PC-100 printer
- **Eight examples**, including triangle area, sphere, loan payment and compound interest
- **A guide** to every key, also in the app with F1

## Build it yourself

You need [Git](https://git-scm.com/downloads) and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The commands are the same on Windows, Mac and Linux:

```bash
git clone https://github.com/kreaton/SR56.git
cd SR56
dotnet run --project Sr56.App
```

## Good to know

- **Accuracy:** the behaviour follows the SR-56 Owner's Manual, and most of its worked examples are run as tests. The simulator calculates from the manual's rules, not from the original chip's code, so digits beyond the ten in the display can differ from a real SR-56.
- **Guesses,** where the manual says nothing: `rtn` with nothing to return to stops the program; `subr` and the tests, used from the keyboard, move to the location without starting the program; `dsz` leaves R0 at zero when it is already zero; `2nd` `CLR` acts as `CLR`, and `2nd` `+` does nothing.
- **Network:** an installed copy checks this repository's releases for updates. Nothing else is sent or fetched.

## Credits

Made by Per Hejndorf, with Claude (Anthropic).

- [Avalonia](https://avaloniaui.net) (MIT), for the window and drawing
- [Inter](https://rsms.me/inter/) (OFL 1.1), the font
- [Velopack](https://velopack.io) (MIT), for installs and updates

© 2026 Per Hejndorf

---

## For developers

| Folder | What's there |
|---|---|
| `Sr56.Core/Calculator.cs` | The calculator: registers, algebraic stack, program memory and keys, with no window code |
| `Sr56.Core/Num.cs` | 13-digit decimal numbers and the display format |
| `Sr56.Core/KeyCodes.cs`, `ProgramFile.cs` | Key codes and names, and the program text format |
| `Sr56.App/` | The Avalonia app: calculator face, display, side panel, guide window and updater |
| `Sr56.Tests/` | xUnit tests that press keys and read the display |
| `samples/` | The example programs, built into the app |
| `tools/make_icon.py` | Draws the icons in `Sr56.App/Assets/` (Python with Pillow) |

```powershell
dotnet test Sr56.Tests
```

### Releases

Every push to `main` builds, tests and publishes the next version for Windows, Mac and Linux as one GitHub release (`.github/workflows/release.yml`, which runs `Sr56.App/BuildMac.sh` on Macs and then `Sr56.App/BuildRelease.ps1`, with [Velopack](https://velopack.io)). To push without releasing, add `[skip ci]` to the commit message. To build the Windows and Linux packages locally without publishing, run `Sr56.App\BuildRelease.ps1 -LocalOnly`. It needs the vpk tool at the same version as the Velopack package:

```powershell
dotnet tool install -g vpk --version 1.3.39-g8d2844f
```

The repository must stay public, because the update check reads its releases without logging in. The first release is 1.0.0; local builds have the same number. The .NET SDK adds the git commit, and [`Directory.Build.props`](Directory.Build.props) stamps the build time.

## License & Authorship

This project is distributed under the terms of the [MIT License](LICENSE).

**AI authorship note:** Most of the source code in this repository was generated with AI coding agents (Claude Code), under my direction and review. Purely AI-generated material may not be eligible for copyright protection in some jurisdictions. To the extent any part of this project is protected by copyright, it is licensed under the MIT License, and the license's warranty and liability disclaimers apply to the project as a whole.

<!-- notices:start -->
### Independent development

SR-56 Simulator is an independent, personal project developed by Per Hejndorf. It is not affiliated with, endorsed by or sponsored by Texas Instruments, Microsoft, GitHub or any other rights holder. It contains no Texas Instruments code. Product names and logos are trademarks of their respective owners and are used only to identify the calculator that is simulated and the tools the project works with.

### Third-party notices and asset provenance

[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists every third-party library and service the project uses, with version, licence, source and whether it was modified. It also records where the icon and images came from and how they are licensed.
<!-- notices:end -->
