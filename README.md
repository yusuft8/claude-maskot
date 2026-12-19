[English](README.md) · [Türkçe](README.tr.md)

<img src="docs/logo.png" alt="" width="96">

# Claude Maskot

An animated anime mascot that stands at the edge of your Windows screen and shows what Claude Code is doing.

![The characters](docs/characters.png)

## Install

1. Download **ClaudeMaskot-Setup.exe** from the [latest release](../../releases/latest) and run it.
2. Leave "Show the 5-hour and weekly limits" ticked if you want the limit bars.
3. Open a new Claude session. The bars fill after your first message.

You need 64-bit Windows 10 or 11 and Claude Code, in the Claude desktop app or in a terminal. The installer needs no administrator rights.

The installer is not code-signed, so Windows may say "Windows protected your PC". Choose **More info → Run anyway** if you trust this project, or build it yourself as shown below.

## What it does

- **Mascot:** thinks while Claude works, waits when Claude needs you, celebrates when a task ends. There are 22 characters, and you can set the size.
- **Limits:** two bars for your 5-hour and weekly limits, with the time each one resets.
- **Chats:** lists your open sessions and their state. Click one to open it in the Claude desktop app. Terminal sessions are listed but cannot be opened from here.
- **Sounds:** one for a finished task and one for a question or permission request. Use your own wav or mp3, or add sound packs from the [peon-ping](https://github.com/PeonPing/peon-ping) registry under **Sound packs**. Each pack is a card you can open, drag into a new order and star sounds from. Packs are made by others: check each pack's license before you share its sounds.

Drag the mascot to move it, double-click it for settings, right-click it for the menu. Click the limits or the chat header to fold them. The app is in Turkish on a Turkish Windows and in English everywhere else.

## Privacy

The app goes online only when you open **Sound packs**: it loads the pack list from `peonping.github.io` and downloads the packs you add from GitHub, checking each against the list. Otherwise it reads the session files Claude Code keeps in `~/.claude/sessions`. A small plugin, `maskot-kopru`, writes your limit percentages to `~/.claude/maskot-usage.json`. Your settings are in `~/.claude/maskot`.

Those session files are not a documented interface, so a Claude Code update can break the chat list until this app is updated.

## Limit bars are empty

Send a message in a session you opened after installing. If they stay empty, add the plugin by hand in PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File "$env:LOCALAPPDATA\Programs\Claude Maskot\installer\plugin.ps1" install
```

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

A free fan project, not affiliated with or endorsed by Anthropic. The code is under the [MIT license](LICENSE). The license does not cover the character art in `app/pets` and `docs`: character names and designs belong to their respective rights holders. Rights holders can open an issue to have a character removed.
