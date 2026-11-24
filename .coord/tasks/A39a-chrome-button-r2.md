# A39a-chrome-button-r2: model the Text, Count and Dot variants; fix the filled regression

Rework round of `A39a-chrome-button` (`docs/loop.md`). Read the item card `.coord/tasks/A39a-chrome-button.md` first: its Plan, Files, Contracts and "For Codex" section still apply unless this file says otherwise.

Tier: Medium (same as the card)
Role: terra, because it is a bounded refactor across the same few files as round 1.

## Why this round
Codex review `.coord/reports/A39a-chrome-button.review.md`, VERDICT: rework, two proven findings:
1. [major] `ButtonSpec` has no Text, Count or Dot variants (approved in the Plan, "Scope"). Count typography and Dot selection/fill geometry still live in `UI/PadBar.cs` (about lines 218 and 240) and the Text action labels are built in `UI/PadWindow.Layout.cs` (about lines 802, 806). Add an explicit variant to `ButtonSpec` (for example `ButtonKind { Icon, Text, Count, Dot }` with the fields each needs: label text, count value, selected flag) and make `ChromeButton.Create` build each kind; route the PadBar pager count, the nine pager dots and the toast and save-prompt Text actions through it. Appearance, sizes, names, actions and tooltip behavior stay exactly as today. Dot and Count sizes and radii that are literals today move into `ButtonTokens` with the same values.
2. [minor] `Kit.IconButton(..., filled: true)` now draws the filled-pin underlay for any icon. Restore the old rule at the compatibility boundary: only the KeepOnTop icon gets it (keep the real Pin on the explicit toggled-icon path), and add a Bar self-test for a non-pin icon with `filled: true`.

## Change to the plan
None. This delivers the variants the card already promises.

## Files
- `product/AntiNotepad/UI/Chrome/Buttons/ButtonSpec.cs`
- `product/AntiNotepad/UI/Chrome/Buttons/ChromeButton.cs`
- `product/AntiNotepad/Theme/ButtonTokens.cs`
- `product/AntiNotepad/UI/Kit.cs`
- `product/AntiNotepad/UI/PadBar.cs`
- `product/AntiNotepad/UI/PadWindow.Layout.cs`
- `product/AntiNotepad/UI/PadWindow.Bar.cs`
- `product/AntiNotepad/SelfTest/Bar.cs`
- `docs/design-contract.md`

## Done means
Offline checks only (`docs/agents.md`).
- Text, Count and Dot buttons are built by `ChromeButton` from a `ButtonSpec`; the design snapshot hash `ac08aea9779b8398a054f60b94cc833a9d28df467850dd5e9d662d7b3f012c22` is unchanged; new Bar checks cover each variant and the non-pin `filled` case.
- Build 0 warnings, `SELFTEST PASS`, `pwsh -NoProfile -File tools/gate.ps1 -Task A39a-chrome-button-r2 -Offline` passes. Delete `build/A39a-chrome-button-check` and `build/A39a-chrome-button-review` if present and removable; otherwise say so.

Report: `.coord/reports/A39a-chrome-button-r2.md`, in the card's report format.
