# A40c-button-tip-r2: fix the five proven review findings

Rework round of `A40c-button-tip` (`docs/loop.md`). Read the item card `.coord/tasks/A40c-button-tip.md` first: its Plan, Files, Contracts and "For Codex" section still apply unless this file says otherwise.

Tier: Medium (same as the card)
Role: worker, because the fixes touch paint, motion, palette and a menu style in several files.

## Why this round
Codex review `.coord/reports/A40c-button-tip.review.md` (VERDICT: rework). Fix exactly these, with a selftest each where the review says one is possible; read the lab constants from the files again (card: "Lab paths" in the findings report):
1. `UI/Kit.cs:95-101`: the selector rename dropped the stock-chrome suppression for `PadMenu.MenuButton` (it still uses class `plain`, `PadMenu.cs:259-271`). Keep the suppression for `plain` as well as `ui-button`. Do not migrate the menu.
2. `Theme/Palette.cs:45`: the Ink palette's Caret changed from `#F2B84B` to `#FFA554`. Only the Accent (row 46) may change. Restore the Caret (and check Paper's Caret is unchanged too).
3. `UI/Controls/Buttons/ButtonPaint.cs:49-51`: Filled hover/pressed must mix toward the lab's endpoint (`ProposedPaint.cs:30-35`: white in dark mode, black in light mode; decision 1: "lighten in dark, darken in light"), not by fallback text luminance. Keep the text choice contrast-safe on the resulting fills. Add checks against independent expected colors (default Snow accent `#2F7CF6`: expected hover `#296DD8`, pressed `#245EBB` from the lab formula).
4. `UI/Controls/Buttons/UiButton.cs:139-144`: the glyph highlight (Delete/New hover color, `PadBar.cs:133-134`) still uses `Win11Fast` 167 ms. Use `MotionTokens.HoverWash` 83 ms in and out; add a selftest that no 167 ms hover remains in `UiButton`.
5. `UI/Controls/Tooltips/Tip.cs:76`: the shortcut gap is 8 px; lab and `TOOLTIP-PRINCIPLES.md:21` say 16 px. Put 16 in `Theme/TooltipTokens.cs` and use it.

## Change to the plan
None. Not in this round (recorded as follow-up): Filled/Tonal selected state is not driven by `UiButton` (first user is A40f); the icon-only radius 8 vs lab prototype 4 and the disabled fade timing stay as the written principles say, for the user's hand test.

## Files
- `product/AntiNotepad/UI/Kit.cs`
- `product/AntiNotepad/Theme/Palette.cs`
- `product/AntiNotepad/UI/Controls/Buttons/ButtonPaint.cs`
- `product/AntiNotepad/Theme/Contrast.cs`
- `product/AntiNotepad/Theme/ButtonTokens.cs`
- `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs`
- `product/AntiNotepad/UI/Controls/Tooltips/Tip.cs`
- `product/AntiNotepad/Theme/TooltipTokens.cs`
- `product/AntiNotepad/SelfTest/Controls.Buttons.cs`
- `product/AntiNotepad/SelfTest/Controls.Tooltips.cs`
- `product/AntiNotepad/SelfTest/Bar.cs`
- `product/AntiNotepad/SelfTest/UI.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `product/AntiNotepad/SelfTest/Contrast.cs`
- `docs/design-contract.md`
- `tools/size-exceptions.tsv`

## Done means
Offline checks only (`docs/agents.md`).
- All five fixed, each with a check where stated; report lists section 10 "Lab match" rows for items 3 to 5 re-read from the lab files.
- Build 0 warnings, `SELFTEST PASS`, `pwsh -NoProfile -File tools/gate.ps1 -Task A40c-button-tip-r2 -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` passes. Contract: run `pwsh -NoProfile -File tools/check-design-contract.ps1 -Write`; never raise a size max.

Report: `.coord/reports/A40c-button-tip-r2.md`, in the card's report format.
