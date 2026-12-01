# A40f-settings-kit-r3: selection fade and height morph on every picture tile

Rework round of `A40f-settings-kit` (`docs/loop.md`). Read the card `.coord/tasks/A40f-settings-kit.md`, `AGENTS.md`, `.claude/rules/coding.md`, the r2 brief `.coord/tasks/A40f-settings-kit-r2.md` and its report `.coord/reports/A40f-settings-kit-r2.md`.

Tier: Medium (same as card)
Role: worker, because the diagnosis crosses the window rebuild paths
Branch checked out: never switch, merge or commit; do not edit `.coord/STATUS.md` or the card. Offline only; `AVALONIA_TELEMETRY_OPTOUT=1`; build into `build/A40f-settings-kit-check`; `--selftest` with a 5 minute limit; delete the folder when done. Never launch AntiNotepad. Register any new Avalonia-setup check through `SelfTest/Contracts.cs` (never call it from `Run.cs`).

## Why this round
User hand test, 2026-12-01, after r2: the Editor page Backing tiles (Blank, Lined, Dotted, Grid, Large grid) now animate correctly (ring and label fade, card and expander height morph). User: "apply that to the rest of the picture cards/tiles". Same behavior is required everywhere a picture is chosen:
- Caret style: `Bar`, `Block` tiles (Editor page, Caret card).
- Background: `Acrylic`, `Mica`, `Solid` tiles (UI page, Window card). Choosing `Solid` removes the Tint row and may rebuild through the palette/restyle path in `AfterSet` (`!Equals(_p, _host.CurrentPalette) || _builtBox != ButtonTokens.Box` goes to `RebuildWithFocus(Restyle)` and skips `LayoutMorph`). Check that.
- Open at: the five screen tiles (UI page, Opening card, expander `open-at`).
- Palette chips (Light mode palette, Dark mode palette expanders) and accent dots: they are picture cards too (accent ring on the chosen one). Give them the same selection fade (ring color, no layout jump); a palette change recolors the whole window, so fade only the ring and label, never the picture.
- Any other picture-style choice found by searching `Tile(`, `PatternSwatch`, `ScreenPicture`, `CaretPicture`, `MaterialPicture`, `PaletteChips`, `AccentDots`.

## Do
1. **Diagnose first, per site, with a selftest not a guess.** For each site above, build the real `SettingsWindow` page in a selftest (as `Controls.Settings.Window.cs` already does), drive the selection through the real `Set(..., rows: true)` / `AfterSet` path, and assert that after the rebuild the new tile starts in the old selection state and then fades (an in-progress color between old and new exists), and that any card height change morphs. Write down in the report which sites failed before the fix and why (restyle path, key collision, tiles outside a `SettingsGroup`, picture rebuilt, and so on).
2. **Fix each failing site at its cause.** Extend `LayoutMorph` to the restyle path where only a tile state or card height needs carrying (carry state; do not animate palette color changes themselves). Keep one tile control (`SettingsTile`); palette chips and accent dots either become `SettingsTile`-style (shared ring fade, a shared helper) or reuse the same fade helper. No new duration literals; use `MotionTokens` and `TimingTokens`.
3. Reduce motion: all of it snaps. First show, page change and search results do not morph.
4. Keep focus restore working (focused tile keeps its ring after rebuild).

## Must not change
Settings values, search, expander open/close, page transition, show/hide path, the Backing behavior that already passes.

## Files
- `product/AntiNotepad/UI/Controls/Settings/*.cs`
- `product/AntiNotepad/UI/Motion/LayoutMorph.cs`
- `product/AntiNotepad/UI/SettingsParts.cs`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `product/AntiNotepad/UI/SettingsWindow.Experimental.cs`
- `product/AntiNotepad/Theme/SettingsTokens.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.Window.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Design.cs` (DesignHash last)
- `docs/design-contract.md`, `tools/design-exceptions.tsv`, `tools/size-exceptions.tsv`

## Done means
- One selftest check per site (Caret, Background, Open at, palette chips, accent dots) passes through the real window path; contract row added; `tools/check-design-contract.ps1 -Write` run.
- Build 0 warnings, `SELFTEST PASS` (DesignHash updated last), `pwsh -NoProfile -File tools/gate.ps1 -Task A40f-settings-kit-r3 -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` summarized (Survival reasons as on the card).
- Report `.coord/reports/A40f-settings-kit-r3.md`: Change list, Behavior changes, Plan deviations, a per-site table (failed before? cause, fix), Not verified (hand test items per site).
