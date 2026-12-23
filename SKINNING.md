# Skinning ScreenControl

The plugin loads `GUIGraphicsContext.Skin + "\ScreenControl.xml"`. Every skin needs
that file; the plugin DLL itself is skin-independent.

## Installation strategy

The MPE1 installs polished files for Backdrop, Titan and Apollo, per-skin
layouts for all 26 selectable MediaPortal 1.39 skins (scaled from the generic
layout to the skin reference resolution), and a generic fallback via
`GenericSkinFile` into every other installed skin. Stock files on DefaultWideHD,
LCARS, PureVisionHD 1080 and PureVisionHD 1080 XMAS 2026 are protected with
`NeverOverwrite`; aMPed imports `aMPed.settings.xml`.

- polished files for **DefaultWideHD**, **Backdrop**, **Titan**, **Apollo** and
  **PureVisionHD 1080** (including the XMAS variant)
- a **generic fallback** via `GenericSkinFile` into every other installed skin,
  skipped for the skins above
- generic media assets `ScreenControl_panel.png` and `ScreenControl_focus.png` into the
  fallback skins

The generic fallback uses `font12`; if a skin does not define it, MediaPortal
falls back to its built-in debug font. The fallback files are installed with
`NeverOverwrite`, so skin-specific files always win.

## Window ID

`3359`

## Controls

- `3` `listcontrol` – display modes
- `4` `label` – header
- `5` `label` – status/confirmation timer

## Customising

1. Copy `Skins\Generic\ScreenControl.xml` into your skin folder as `ScreenControl.xml`.
2. Adjust positions, fonts and textures.
3. Keep the control IDs and types unchanged.
4. Do not rename the plugin window.

The generic XML references `ScreenControl_panel.png` and `ScreenControl_focus.png`; either
copy them from `Skins\Generic\Media` into the skin's `Media` folder or replace
the textures with skin-native ones.
