# SR-56 Simulator

[![Release](https://img.shields.io/github/v/release/kreaton/SR56)](https://github.com/kreaton/SR56/releases/latest)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
![Windows, Mac and Linux](https://img.shields.io/badge/platform-Windows%20%7C%20Mac%20%7C%20Linux-lightgrey)
![.NET 10](https://img.shields.io/badge/.NET-10-lightgrey)
![Avalonia](https://img.shields.io/badge/UI-Avalonia-lightgrey)
[![GitHub stars](https://img.shields.io/github/stars/kreaton/SR56?style=flat&logo=github&color=yellow)](https://github.com/kreaton/SR56/stargazers)

⭐ If the SR-56 Simulator earns a place on your machine, [star it on GitHub](https://github.com/kreaton/SR56) — it's free, made by one developer, and stars are how other people find it. I'd also be grateful if you <a href="https://www.buymeacoffee.com/phejndorf"><img src="https://img.shields.io/badge/buy%20me%20a%20coffee-FFDD00?style=flat&logo=buymeacoffee&logoColor=black" alt="buy me a coffee ☕" align="top"></a> to show your appreciation.

⬇️ **[Download for Windows](https://github.com/kreaton/SR56/releases/latest/download/Sr56-win-Setup.exe)** · **Download for Mac: [Apple processor](https://github.com/kreaton/SR56/releases/latest/download/Sr56-osx-arm64-Setup.pkg), [Intel](https://github.com/kreaton/SR56/releases/latest/download/Sr56-osx-x64-Setup.pkg)** · **[Download for Linux](https://github.com/kreaton/SR56/releases/latest/download/Sr56.AppImage)** · [How to install](#install) · [Build it yourself](#build-it-yourself) · [HOWTO guide](HOWTO.md)

⚠️ **The downloads are not code-signed. Read the [security warning](#install) before you install.**

**The 1976 programmable calculator, on your desktop.**

A simulator of the Texas Instruments SR-56: every key and second function, the red display that flashes on errors, and 100 program steps to fill. Programs are saved as text files you can read and edit.

![The simulator after stepping through the sphere example](images/screenshot.png)

## What it does

- **The whole keyboard**, laid out as on the original, with the G/D angle switch. Use the mouse or the PC keyboard
- **Programs** with tests, loops and four levels of subroutines. Run them fast, slowly, or one step at a time
- **Text files** for programs, with your own notes at the top. They can be written in any text editor
- **A side panel** with the program listing, the registers and the paper of a PC-100 printer
- **Eight examples**, including triangle area, sphere, loan payment and compound interest
- **A guide** to every key, also in the app with F1

## Install

> [!CAUTION]
> ## ⚠️ Security warning: installing unsigned programs is a risk
>
> **A program you install can do anything you can do on your computer**: read, change or delete your files, and send them to others. Your system's warnings are there to protect you. Don't make a habit of clicking past them.
>
> **These downloads are not code-signed.** Windows, macOS and Linux can't confirm who made them or that nobody has changed them. The warnings you will see are the same ones you would get for a harmful program.
>
> - **Only download from [this project's releases](https://github.com/kreaton/SR56/releases/latest)**, never from another site, an email or a message.
> - **Check the file.** The release page shows a **sha256** value next to each file. Compare it with your copy: `Get-FileHash <file>` in PowerShell, `shasum -a 256 <file>` on a Mac, `sha256sum <file>` on Linux. If they differ, delete the file.
> - **Never turn off** SmartScreen, Gatekeeper or your antivirus to install this or any other program.
> - **On a work computer**, ask your IT department first.
> - **If you're in doubt, don't install it.** You can read the source code and [build it yourself](#build-it-yourself) instead.

### How the code is checked

The source code on `main` is scanned with [CodeQL](https://codeql.github.com), GitHub's free security scanner, once a week and normally each time it changes. It reads the code without running it, and looks for known kinds of security mistakes, such as unsafe handling of files and input, weak encryption or passwords left in the code. It also scans the GitHub workflows that start the release builds, but not the build scripts they run. You can see [every scan](https://github.com/kreaton/SR56/actions/workflows/codeql.yml) and [its settings](.github/workflows/codeql.yml).

What that tells you about the risk of installing:

- **It lowers the risk of common programming mistakes** that a harmful file could take advantage of.
- **It doesn't prove the program is safe.** CodeQL looks for mistakes, not bad intentions. It isn't an antivirus, and it can miss things.
- **It checks the source code, not the file you download**, and not the code inside the libraries the program uses. It runs alongside the release build, so a release doesn't wait for the result.
- **A green check mark means that the scan finished**, not that it found nothing. GitHub shows the findings only to the project's developers.

So count it as one good sign, not a guarantee. You still have to decide whether you trust this project, and the advice above still applies.

### Windows

**[Download the installer](https://github.com/kreaton/SR56/releases/latest/download/Sr56-win-Setup.exe)** and run it. If your PC doesn't have the .NET 10 Desktop Runtime yet, the installer adds it.

Expect these warnings, because the installer isn't signed and not many people have downloaded it yet:

1. **The browser** may hold the download back. In Edge, point at the file in the Downloads panel, click **⋯** and choose **Keep**, then **Show more** and **Keep anyway**.
2. **"Windows protected your PC"** may appear when you start the installer. Click **More info**, then **Run anyway**.

The [illustrated install guide](https://kreaton.github.io/WindowsApps/#install) shows each step, and also covers [other blockers](https://kreaton.github.io/WindowsApps/#blocked) such as Smart App Control, antivirus and work PCs.

### Mac

Download the installer for your Mac. **Apple menu > About This Mac** shows which processor it has:

- **[Apple processor](https://github.com/kreaton/SR56/releases/latest/download/Sr56-osx-arm64-Setup.pkg)** (M1 or newer)
- **[Intel processor](https://github.com/kreaton/SR56/releases/latest/download/Sr56-osx-x64-Setup.pkg)**

.NET is included. macOS stops the installer the first time, because it isn't signed with an Apple certificate:

1. Open the downloaded file. macOS says it can't verify it. Click **Done**, not Move to Trash.
2. Open **System Settings > Privacy & Security**, scroll down to the message about the file and click **Open Anyway**.
3. Confirm with your password or Touch ID, and follow the installer.

Or remove the mark that macOS puts on downloaded files, in Terminal, and then open the installer (for Intel, write `x64` instead of `arm64`):

```bash
xattr -d com.apple.quarantine ~/Downloads/Sr56-osx-arm64-Setup.pkg
```

A Mac managed by a company or school may not allow this. Mac support is new: it has been tested on GitHub's build machines, both Intel and Apple processor, not yet on a Mac in daily use. If you try it, please [report how it goes](https://github.com/kreaton/SR56/issues).

### Linux

**[Download the AppImage](https://github.com/kreaton/SR56/releases/latest/download/Sr56.AppImage)**, a single file for 64-bit Intel and AMD PCs that includes .NET. There is nothing to install and no signing warning, but Linux doesn't run a downloaded file until you make it executable with `chmod +x`. In a terminal:

```bash
mkdir -p ~/Applications
mv ~/Downloads/Sr56.AppImage ~/Applications/
chmod +x ~/Applications/Sr56.AppImage
~/Applications/Sr56.AppImage
```

You only need the last line the next time. Without a terminal: right-click the file, open **Properties** and allow it to run as a program.

It has to stay in a folder you can write to, so it can update itself. Linux support is new: the package is built and the calculator is tested on GitHub's Linux machines, but the window has not been tried on a Linux desktop yet. If you try it, please [report how it goes](https://github.com/kreaton/SR56/issues).

### Build it yourself

You don't have to trust the finished downloads. All the source code is here. You need [Git](https://git-scm.com/downloads) and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The commands are the same on Windows, Mac and Linux:

```bash
git clone https://github.com/kreaton/SR56.git
cd SR56
dotnet run --project Sr56.App
```

### Updates

**You only need to install it once: the installed app updates itself.** It checks for a newer version each time it starts, downloads it in the background and installs it when you close the app.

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

## Changelog

See [CHANGELOG.md](https://github.com/kreaton/SR56/blob/changelog/CHANGELOG.md) for what changed in each release. It is rebuilt from the commit history after every release (`.github/workflows/changelog.yml`).

## License & Authorship

This project is distributed under the terms of the [MIT License](LICENSE).

**AI authorship note:** Most of the source code in this repository was generated with AI coding agents (Claude Code), under my direction and review. Purely AI-generated material may not be eligible for copyright protection in some jurisdictions. To the extent any part of this project is protected by copyright, it is licensed under the MIT License, and the license's warranty and liability disclaimers apply to the project as a whole.

<!-- notices:start -->
### Independent development

SR-56 Simulator is an independent, personal project developed by Per Hejndorf. It is not affiliated with, endorsed by or sponsored by Texas Instruments, Microsoft, GitHub or any other rights holder. It contains no Texas Instruments code. Product names and logos are trademarks of their respective owners and are used only to identify the calculator that is simulated and the tools the project works with.

### Third-party notices and asset provenance

[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists every third-party library and service the project uses, with version, licence, source and whether it was modified. It also records where the icon and images came from and how they are licensed.
<!-- notices:end -->
