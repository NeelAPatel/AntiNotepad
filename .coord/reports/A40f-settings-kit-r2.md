# A40f-settings-kit-r2

## Change list

- Added the `SettingsTile` library control and spec; `SettingsParts.Tile` now delegates to it.
- Added `LayoutMorph` to capture tile states and card/expander heights, seed rebuilt controls before attachment, then animate measured heights and fade in new rows.
- Wired morphing only to same-page `rows: true` rebuilds without an active search. Added a tile sample to Controls Preview, motion self-checks through `Contracts.cs`, and updated the design contract, exceptions, size allowance and DesignHash.

## Behavior changes

- Tile rings and label colors fade using `MotionTokens.HoverWash`; picture insets and selected/unselected tile sizes stay fixed.
- Same-page row changes animate card and open expander body heights with the existing Win11 enter/exit motion tokens. New rows fade in. Reduced motion settles immediately; first show, page changes, search results and restyles skip morphing. Focus restoration remains on the rebuilt control with the same automation name.

## Plan deviations

- None. Existing motion tokens are reused; no duration literals or settings values were added or changed.

## Checks

- Offline build: 0 warnings, 0 errors.
- `--selftest`: `SELFTEST PASS`; 83 contracts, 81 pass, 1 manual, 1 deferred.
- `tools/check-design-contract.ps1 -Write`: passed. Gate seam, tokens, contract, format and loop-lint checks passed.
- Gate: **FAIL** on the umbrella Survival scan; the other checks above passed. Survival reported 33 previously merged lines across A40c/A40d/A40e that this umbrella intentionally replaced: A40c's Fluent button/glyph changes, `GlyphIcon` sizing and button/tooltip checks; A40d/e's removed `SettingsParts` builders and popup fields, the `MenuTokens` glyph-size change, and child `DesignHash` updates. This matches the base card's Survival reasons.
- Gate warnings: Scope listed 21 files outside the rework file lists under `-LooseScope`; Size reported `SettingsWindow.cs` growth from 1033 to 1176 lines; Offline disabled NuGet audit for the sandbox build. The gate retained its build/data folders after Survival failed; those and `build/A40f-settings-kit-check` were removed afterward.
- Read-only self-review found no proven implementation issue; this worker run did not include an independent second reviewer.

## Not verified

- Hand test in a dev copy: Blank to Dotted tile fade; Pattern weight growing the panel and moving Writing aids down smoothly; shrinking back to Blank; Reduce motion snapping the change.
- AntiNotepad was not launched.
