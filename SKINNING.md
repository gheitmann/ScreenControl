# Skinning ScreenControl

The plugin loads `GUIGraphicsContext.Skin + "\ScreenControl.xml"`. Every skin needs
that file; the plugin DLL itself is skin-independent.

## Installation strategy

The plugin package ships only the plugin DLL and no `%Skin%` files. The
`ScreenControl.xml` layouts are maintained by the skin projects; Titan,
DefaultWideHD, Backdrop, Apollo and the other maintained MediaPortal 1.39 skins
carry a layout. Maintained layouts reference `ScreenControl_panel.png` and
`ScreenControl_focus.png` and use `font12`.

## Window ID

`3359`

## Controls

- `3` `listcontrol` – display modes
- `4` `label` – header
- `5` `label` – status/confirmation timer

## Customising

1. Start from the `ScreenControl.xml` of a maintained skin project (or write a
   layout that follows the control contract above).
2. Adjust positions, fonts and textures.
3. Keep the control IDs and types unchanged.
4. Do not rename the plugin window.
