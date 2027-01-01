# Screen Control for MediaPortal 1.39

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/plugins/system-utilities/screen-control
- Original author(s): Alexander Gola (Micropolis)
- Licence: No licence information was published in the original extension listing; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

A clean-room AnyCPU display mode plugin for MediaPortal 1. It enumerates the
available resolutions/refresh rates of the primary display and applies the
selected mode.

## Features

- Lists available display modes (width x height @ refresh, colour depth)
- Marks the current mode
- Applies a mode after confirmation
- Automatic 15-second revert when the mode is not confirmed
- `REC` resets the display mode to the Windows default
- Window layout is provided by the maintained MediaPortal 1.39 skins (`ScreenControl.xml`); the plugin package ships no skin files

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual install.

1. Close MediaPortal.
2. Copy `Plugins\Windows\ScreenControl.dll` to
   `<MediaPortal>\plugins\windows\ScreenControl.dll`.
3. Use a skin that provides `ScreenControl.xml` (Backdrop, Titan and the
   other maintained MediaPortal 1.39 skins do).
4. Enable **Screen Control** in the plugins list and open it.

## Keys

- `OK`: apply the selected mode
- `OK` again: keep the applied mode
- `BACK`: revert while the confirmation timer is running
- `REC`: reset to the Windows default mode
- `BACK` without a pending mode: leave the window

## Notes

- Only the primary display is handled.
- `ChangeDisplaySettings` changes the mode for the current session; the Windows
  default is restored with `REC`.
- The confirmation timer protects against an unreadable mode.

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

## Licence

GNU GPL v3. See `LICENSE`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (ScreenControl, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![ScreenControl - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![ScreenControl - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![ScreenControl - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![ScreenControl - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
