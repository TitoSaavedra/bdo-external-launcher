# BDO External Launcher

A lightweight launcher to start Black Desert Online from Steam while choosing between:

- Steam mode (Steam account / overlay flow)
- Non-Steam mode (Pearl Abyss launcher flow)

It can optionally copy your non-Steam password to the clipboard and paste it automatically into the PAPatcher login window.

## What this app is for

This project is useful if you want to launch BDO through Steam but keep flexibility in how the game starts:

- Use two separate installations (one for Steam, one for Pearl Abyss)
- Or use one shared installation for both modes

Both scenarios are supported by configuring different (or identical) paths/executables in `config.json`.

## Requirements

- Windows
- .NET Framework compiler available at:
  - `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`
- PowerShell

The console UI is rendered with [Spectre.Console](https://spectreconsole.net/). There is no NuGet/MSBuild step: `Spectre.Console.dll` and its runtime dependencies are vendored in `lib/` and referenced directly by `build.ps1` via `csc.exe /r:`.

## Build

From the project root:

```powershell
./build.ps1
```

Build output:

- `build/BlackDesertLauncher.exe`
- `build/config.json`
- the DLLs from `lib/` (required at runtime, must stay next to the exe)

## Configuration

Edit `build/config.json` after building (or `config.json` in root before building).

### Fields

- `DEFAULT`: default option in the launcher UI
  - `"1"` = Non-Steam (Pearl Abyss)
  - `"2"` = Steam
- `TIMEOUT`: seconds before auto-selecting `DEFAULT`
- `STEAM_LOCATION`: folder for Steam mode executable
- `STEAM_LAUNCH`: executable filename for Steam mode
- `NONSTEAM_LOCATION`: folder for Non-Steam mode executable
- `NONSTEAM_LAUNCH`: executable filename for Non-Steam mode
- `NON_STEAM_PASSWORD`: optional; if set, copied to clipboard when launching Non-Steam mode
- `SAVE_LOGS`: `true`/`false`
- `AUTO_PASTE_PASSWORD`: `true`/`false`; if `true` and `NON_STEAM_PASSWORD` is set, the launcher waits for the PAPatcher login window and pastes the password into it automatically (Ctrl+V), instead of requiring you to paste it manually
- `PA_WINDOW_HINT`: text used to find the Pearl Abyss login window by its title (default `"Pearl Abyss"`); adjust it if your window title differs (check with `Get-Process | Where-Object MainWindowTitle`)

Logs are written to:

- `%USERPROFILE%\Documents\dev\logs\BdoExternalLauncher`

## Example setups

### 1) Separate installations

Use different folders/executables:

```json
{
  "DEFAULT": "1",
  "TIMEOUT": "5",
  "STEAM_LOCATION": "D:\\Games\\BDO-Steam",
  "STEAM_LAUNCH": "Steam_BlackDesertLauncher.exe",
  "NONSTEAM_LOCATION": "D:\\Games\\BDO-PA",
  "NONSTEAM_LAUNCH": "BlackDesertLauncher.exe",
  "NON_STEAM_PASSWORD": "",
  "SAVE_LOGS": true
}
```

### 2) Shared installation

Point both Steam and Non-Steam to the same folder/executable:

```json
{
  "DEFAULT": "2",
  "TIMEOUT": "5",
  "STEAM_LOCATION": "G:\\SteamLibrary\\steamapps\\common\\Black Desert Online",
  "STEAM_LAUNCH": "Steam_BlackDesertLauncher.exe",
  "NONSTEAM_LOCATION": "G:\\SteamLibrary\\steamapps\\common\\Black Desert Online",
  "NONSTEAM_LAUNCH": "Steam_BlackDesertLauncher.exe",
  "NON_STEAM_PASSWORD": "",
  "SAVE_LOGS": true
}
```

## How to use it (Steam tunnel method)

1. Build the project with `./build.ps1`.
2. Open your BDO install folder (the one Steam launches).
3. Rename the original BDO launcher executable (backup name), for example:
- `Steam_BlackDesertLauncher.exe` -> `Steam_BlackDesertLauncher.original.exe`
4. Copy `build/BlackDesertLauncher.exe` and the DLLs next to it into the BDO folder (the launcher needs them alongside it to run).
5. Rename this launcher to the original launcher name, for example:
- `BlackDesertLauncher.exe` -> `Steam_BlackDesertLauncher.exe`
6. Configure `config.json` (next to this launcher in the BDO folder):
- `STEAM_LAUNCH` and/or `NONSTEAM_LAUNCH` must point to the renamed original file (example: `Steam_BlackDesertLauncher.original.exe`).
- Keep `STEAM_LOCATION` / `NONSTEAM_LOCATION` pointing to that same BDO folder.
7. Launch BDO normally from Steam (do not add as a Non-Steam game).
8. In the console, choose:
   - `[1]` Non-Steam (Pearl Abyss launcher flow)
   - `[2]` Steam
   - Or wait for timeout to auto-select `DEFAULT`.
9. This launcher starts the original launcher (tunnel behavior).

## Notes

- If `NON_STEAM_PASSWORD` is set, it is copied to clipboard only in Non-Steam mode.
- If `AUTO_PASTE_PASSWORD` is `true`, the launcher also tries to paste it automatically into the PAPatcher window (matched via `PA_WINDOW_HINT`) once it appears, within a 20s window. If the window isn't found in time, it falls back to the clipboard so you can paste manually with Ctrl+V. It does not press Enter for you, so you still confirm the login yourself.
- Steam launch arguments are forwarded when Steam mode is selected.
