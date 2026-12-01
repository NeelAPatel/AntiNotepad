# A40f-settings-kit-b1: tokens, group, item, sub item, expander, header, section

Run 1 of 5 for card `.coord/tasks/A40f-settings-kit.md` (read it, the findings report `.coord/reports/A40f-settings-kit-findings.md`, `AGENTS.md`, `.claude/rules/coding.md`). Lab source copies (read these, never memory): `.coord/scratch/a40f-lab/SettingsKit.cs`, `ProposedPaint.cs`, `Marks.cs`. Pattern to copy: how A40d/A40e did Spec, Paint, tokens and selftests (`UI/Controls/Toggles`, `Lists`, `SelfTest/Controls.Lists.cs`).

Role: terra, because it is a normal multi-file library piece with known patterns. Branch is checked out: never switch, merge or commit. Never launch AntiNotepad, offline only, `AVALONIA_TELEMETRY_OPTOUT=1`, build into `build/A40f-settings-kit-check`, run `--selftest`, delete the folder.

## Build (only this; no SettingsWindow migration, no sidebar, no tab bar, no icons)
1. `Theme/SettingsTokens.cs`: lab constants as plain consts: NarrowRow 330, SubIndent 52, RowIconSlot 20, ChevronSize 16, ColumnMin 380, ColumnGap 12, SidebarRow 36, SidebarGap 2, BarHeight 16, BarWidth 3, TabHeight 36, TabBar 3, TabPad 12, CompactBelow 640. Make `ChromeTokens.Size.SettingsSubrowIndent` use 52 (or remove it and fix callers); row mins 64 and 56 stay in ChromeTokens.
2. `UI/Controls/Settings/` (namespace `AntiNotepad.UI.Controls.Settings`; may not reference `Model`, `SettingsWindow` or other feature UI):
   - `SettingsPaint` (pure): line color (ink .09 dark / .06 light), card surface, sub-row band (`Paint.RowWash`, lab uses .02 light), hover, press, ring colors, all as functions of Palette; no literals for colors.
   - `SettingsItemSpec` record: `Icon? Icon`, `Title`, `Description`, `Control? Trailing`, `Value` (text before the chevron), `Kind` (Plain, Navigate, Expand), `Disabled`, `IconSlot` (default true), `Name`.
   - `SettingsItem`: Plain kind = non-clickable `Border`-based row; Navigate and Expand = the lab's whole-row `Button` (wash layer, 2 px inset ring only when focus came by Tab or arrows, 83 ms BrushTransition and DoubleTransition from `MotionTokens`/`TimingTokens`). Chevron = shared `Marks` stroked mark (right or down), muted. Thin row: control drops under text below `SettingsTokens.NarrowRow`. `SetOpen(bool, instant)` turns the chevron 180 deg in `MotionTokens.Win11Fast` with `Win11Enter` (instant when `Anim.Reduced`).
   - `SettingsGroup`: `Make(Palette, params Control[])` card (radius `Shape.Card`, 1 px line, `Paint.CardSurface`, clip) with a 1 px hairline between items; `Hairline(Palette)`.
   - `SettingsSubItem`: nested row: min `SettingsSecondaryRowMinHeight`, padding left `SubIndent` (or L when no icon slot), faint band, Body text left, control right; `Wide` option takes the whole row (product uses wide sub rows).
   - `SettingsExpander`: header `SettingsItem` (Expand) + clipped body of sub items separated by hairlines; body height animates open with `Win11Fast`/`Win11Enter` and closed with `Win11Faster`/`Win11Exit`; `Open` property, `Toggled` event, `Force(state)` for previews; instant under `Anim.Reduced`; keyboard Enter/Space via Button.
   - `SettingsHeader` (title + close `UiButton`, ex `Kit.PanelHeader`) and `SettingsSection` (caps label, ex `Kit.Section`), same output as today.
   - Disabled (decision 32): the whole control at .5 opacity with a 160 ms fade (`MotionTokens.PillFade`), no hover, arrow cursor. The lab code's colors-only disabled is NOT used.
   - Hit and close sizes follow `ButtonTokens.Box`, never a literal 32. No duration literal anywhere in `Controls/`.
3. Lab-match: every constant in findings table rows Card to Expander body. Read `SettingsKit.cs` for each.
4. `UI/Controls/ControlsPreview.cs`: add a Settings section (plain, navigate, expand items, an expander open and closed, a disabled item, header, section).
5. `SelfTest/Controls.Settings.cs` (<= 400 lines, register in `SelfTest/Run.cs`): every spec builds; card has hairlines between items; row min heights 64 and 56 at box 32 and 40; sub indent 52; expander body is hidden when closed and visible after open, and instant under `Anim.Reduced`; disabled item has opacity .5; ring only after Tab-arrived focus; palette sweep over all palettes x accents for line, chevron and title contrast (4.5:1 text, 3:1 marks, same helpers as `Controls.Lists.cs`); no duration literal in `UI/Controls/Settings`. Add the matching `Layers` rule lines (Controls must not reference Model or feature UI) only if not already present.
6. Do not edit `SettingsWindow.cs`, `SettingsParts.cs`, `Kit.cs`, `Icons.cs`.

## Done means
Build 0 warnings; `--selftest` pass; new checks fail if the code is broken (say how you proved one); report `.coord/reports/A40f-settings-kit-b1.md`: files changed, lab-match table (`constant | product file:line | lab file:line | match`) for every row you built, anything you could not do. Stop and report if blocked.
