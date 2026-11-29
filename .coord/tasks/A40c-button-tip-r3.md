# A40c-button-tip-r3: one stable text color per Filled button

Rework round of `A40c-button-tip` (`docs/loop.md`). Read the item card `.coord/tasks/A40c-button-tip.md` first; its Plan, Files, Contracts and "For Codex" still apply unless this file says otherwise.

Tier: Medium (same as the card)
Role: terra, because it is one paint rule, one file pair and a selftest.

## Why this round
Codex review `.coord/reports/A40c-button-tip-r2.review.md` (VERDICT: rework), the only finding: `ButtonPaint.cs:21` picks the Filled text color separately for each state's fill. On Snow (`#2F7CF6`) rest text is `#111111` and hover text is white, and `UiButton.cs:91-106` fades text RGB over 83 ms through gray, so mid-fade text is `#888888` on `#2C74E7` = 1.24:1 (below 4.5:1). Fix: choose ONE Filled text color per palette and accent that meets 4.5:1 on rest, hover and pressed fills together (the mode-preferred color if it does, else the better of white and near-black across the worst of the three), and use it for every state, so text never changes between states and no transition passes through gray. Keep the fill mix as it is (lab endpoints: white in dark mode, black in light mode; Snow hover `#296DD8`, pressed `#245EBB`). Add a selftest over all 72 palette/accent combinations: Filled text color is identical in rest, hover, pressed, selected; each state is at least 4.5:1 (report the minimum). Update `Contrast.OnAccent` and its callers if needed. If no single color reaches 4.5:1 on all three fills for some combination, report that combination and its best ratio instead of hiding it.

## Change to the plan
None.

## Files
- `product/AntiNotepad/UI/Controls/Buttons/ButtonPaint.cs`
- `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs`
- `product/AntiNotepad/Theme/Contrast.cs`
- `product/AntiNotepad/SelfTest/Controls.Buttons.cs`
- `product/AntiNotepad/SelfTest/Contrast.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `docs/design-contract.md`
- `tools/size-exceptions.tsv`

## Done means
Offline checks only (`docs/agents.md`).
- Filled text is one color per palette and accent; the new selftest passes; minimum ratio reported.
- Build 0 warnings, `SELFTEST PASS`, `pwsh -NoProfile -File tools/gate.ps1 -Task A40c-button-tip-r3 -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` passes. Run `pwsh -NoProfile -File tools/check-design-contract.ps1 -Write`; never raise a size max.

Report: `.coord/reports/A40c-button-tip-r3.md`, in the card's report format.
