# BDO External Launcher

A lightweight launcher to start Black Desert Online from Steam while choosing between:

- Steam mode (Steam account / overlay flow)
- Non-Steam mode (Pearl Abyss launcher flow)

It also applies a CPU affinity mask after launch and can optionally copy your non-Steam password to the clipboard.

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

## Build

From the project root:

```powershell
./build.ps1
```

Build output:

- `build/BlackDesertLauncher.exe`
- `build/config.json`

## Configuration

Edit `build/config.json` after building (or `config.json` in root before building).

### Fields

- `DEFAULT`: default option in the launcher UI
  - `"1"` = Non-Steam (Pearl Abyss)
  - `"2"` = Steam
- `TIMEOUT`: seconds before auto-selecting `DEFAULT`
- `AFFINITY`: CPU affinity mask in hexadecimal (example: `"5554"`)
- `STEAM_LOCATION`: folder for Steam mode executable
- `STEAM_LAUNCH`: executable filename for Steam mode
- `NONSTEAM_LOCATION`: folder for Non-Steam mode executable
- `NONSTEAM_LAUNCH`: executable filename for Non-Steam mode
- `NON_STEAM_PASSWORD`: optional; if set, copied to clipboard when launching Non-Steam mode
- `SAVE_LOGS`: `true`/`false`

Logs are written to:

- `%USERPROFILE%\Documents\dev\logs\BdoExternalLauncher`

## Example setups

### 1) Separate installations

Use different folders/executables:

```json
{
  "DEFAULT": "1",
  "TIMEOUT": "5",
  "AFFINITY": "5554",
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
  "AFFINITY": "5554",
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
4. Copy this launcher from `build/BlackDesertLauncher.exe` into the BDO folder.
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
9. This launcher starts the original launcher and applies affinity (tunnel behavior).

## Notes

- If affinity cannot be applied, the launcher will show an error.
- If `NON_STEAM_PASSWORD` is set, it is copied to clipboard only in Non-Steam mode.
- Steam launch arguments are forwarded when Steam mode is selected.
- Affinity quick note (Intel/AMD): use hexadecimal masks. Common starts are `55` (8 threads), `555` (12), `5555` (16). `5554` is also a common BDO variant on 16-thread CPUs.
