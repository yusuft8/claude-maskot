[English](README.md) · [Türkçe](README.tr.md)

<img src="docs/logo.png" alt="" width="96">

# Perch

An animated anime mascot that stands at the edge of your Windows screen and shows what Claude Code is doing.

![The characters](docs/characters.png)

## Install

1. Download **Perch-Setup.exe** from the [latest release](../../releases/latest) and run it.
2. Leave "Show the 5-hour and weekly limits" ticked if you want the limit bars.
3. Open a new Claude session. The bars fill after your first message.

You need 64-bit Windows 10 or 11 and Claude Code, in the Claude desktop app or in a terminal. The installer needs no administrator rights.

The installer is not code-signed, so Windows may say "Windows protected your PC". Choose **More info → Run anyway** if you trust this project, or build it yourself as shown below.

## What it does

- **Mascot:** thinks while Claude works, waits when Claude needs you, celebrates when a task ends. There are 22 characters, and you can set the size.
- **Limits:** two bars for your 5-hour and weekly limits, with the time each one resets.
- **Chats:** lists your open sessions and their state. Click one to open it in the Claude desktop app. Terminal sessions are listed but cannot be opened from here.
- **Sounds:** one for a finished task and one for a question or permission request. Use your own wav or mp3, or add sound packs from the [peon-ping](https://github.com/PeonPing/peon-ping) registry under **Sound packs**. Each pack is a card you can open, drag into a new order and star sounds from. Packs are made by others: check each pack's license before you share its sounds.
- **Claude theme:** gives Claude Code sessions in the Claude desktop app (the Code tab) new colors and a slow moving backdrop: Claude orange, Midnight blue, Forest (light and dark) or Sunset (dark only). Pick one under **Claude theme** in the settings. Open sessions switch within a few seconds. The Chat tab and the terminal show no theme.

Drag the mascot to move it, double-click it for settings, right-click it for the menu. Click the limits or the chat header to fold them. The app is in Turkish on a Turkish Windows and in English everywhere else.

## Privacy

The app goes online only when you open **Sound packs**: it loads the pack list from `peonping.github.io` and downloads the packs you add from GitHub, checking each against the list. Otherwise it reads the session files Claude Code keeps in `~/.claude/sessions`. A small plugin, `perch-limits`, writes your limit percentages to `~/.claude/perch-usage.json`. A second one, `perch-theme`, reads the theme you picked from `~/.claude/perch-theme.json`. Your settings are in `~/.claude/perch`.

Those session files are not a documented interface, so a Claude Code update can break the chat list until this app is updated.

## Limit bars are empty or the theme does nothing

Send a message in a session you opened after installing. If nothing changes, add the plugins by hand in PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File "$env:LOCALAPPDATA\Programs\Perch\installer\plugin.ps1" install
```

If you upgraded from Claude Maskot, the app stays in its old folder: use `Claude Maskot` in place of `Perch` in that path.

## Build from source

With the [.NET 9 SDK](https://dotnet.microsoft.com/download) installed:

```powershell
dotnet run --project app -c Release
```

```powershell
powershell -ExecutionPolicy Bypass -File installer\plugin.ps1 install
```

Pushing a tag such as `v1.0.0` makes GitHub Actions build the installer and publish the release.

## About

Perch was called Claude Maskot up to version 1.0.2. Your settings and sound packs move over on the first start.

A free fan project, not affiliated with or endorsed by Anthropic. The code is under the [MIT license](LICENSE). The license does not cover the character art in `app/pets` and `docs`: character names and designs belong to their respective rights holders. Rights holders can open an issue to have a character removed.
