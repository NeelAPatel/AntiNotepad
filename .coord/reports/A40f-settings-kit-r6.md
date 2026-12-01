# A40f-settings-kit-r6

## Change list
- `UI/SettingsParts.cs` (`PaletteChips`): label fade endpoints are the chip's own `palette.Ink`, not the window's ink and muted.
- `UI/Motion/LayoutMorph.cs` (`AddRemovedRows`): the neighbor a leaving row stays in front of is looked up in the new card by stable key, so the row keeps its place and the row below slides.
- `SelfTest/Controls.Settings.Window.cs`: the palette chip checks expect the chip's own ink; `SelfTest/Design.cs` DesignHash updated; `docs/design-contract.md` regenerated.

## Behavior changes
Palette chip labels stay readable on every chip. A disappearing row shrinks in place.

## Plan deviations
None.

## Not verified
Hand look at a light chip in a dark window and at Acrylic to Solid (Tint leaving). Both are covered by selftest only.
