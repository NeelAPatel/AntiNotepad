# A40c-button-tip-r2

## 1 Summary

Fixed all five review findings: restored menu presenter suppression and the Ink Caret, corrected Filled mixing and state text contrast, changed the glyph highlight to the 83 ms hover token, and set the tooltip shortcut gap to 16 px. Added regression checks, updated the design snapshot, regenerated contract tables, and passed the offline gate.

## 2 Change list

| File:lines | What | Plan line |
| --- | --- | --- |
| `product/AntiNotepad/UI/Kit.cs:95-103`; `SelfTest/Controls.Buttons.cs:121-125` | Applies the existing transparent presenter chrome styles to both `plain` menu buttons and `ui-button`; checks both classes remain covered. | Keep menu behavior unchanged; do not migrate the menu. |
| `product/AntiNotepad/Theme/Palette.cs:45`; `SelfTest/Controls.Buttons.cs:28-30` | Restores Ink Caret to `#F2B84B`; verifies Paper Caret remains `#C2571A`. Ink Accent stays `#FFA554`. | Only the approved Accent may change. |
| `product/AntiNotepad/UI/Controls/Buttons/ButtonPaint.cs:19-51`; `product/AntiNotepad/Theme/Contrast.cs:41-49`; `SelfTest/Controls.Buttons.cs:51-98` | Uses white as the dark-mode endpoint and black as the light-mode endpoint. Chooses mode-preferred text only when it meets 4.5:1 contrast on the resulting fill; otherwise selects the better of white and near-black. Checks Snow hover `#296DD8` and pressed `#245EBB`. | Filled wash matches the lab formula and stays contrast-safe. |
| `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs:133-151`; `SelfTest/Controls.Buttons.cs:125-130` | Uses `MotionTokens.HoverWash` for glyph highlight entry and exit; checks that the actual highlight path contains no `Win11Fast` use. | 83 ms hover in and out. |
| `product/AntiNotepad/Theme/TooltipTokens.cs:14`; `product/AntiNotepad/UI/Controls/Tooltips/Tip.cs:73-78`; `SelfTest/Controls.Tooltips.cs:38-43` | Adds and uses the 16 px shortcut-gap token; measures the rendered shortcut margin in selftest. | Match the approved tooltip principle. |
| `product/AntiNotepad/SelfTest/Design.cs:21`; `docs/design-contract.md:379` | Updates the deterministic design snapshot and adds the new token to the generated contract table. No size maximum changed. | Preserve design and token checks. |

## 3 Behavior changes

All five requested behaviors now match the approved product rules and cited lab values. The menu remains on its existing button recipe. Ink keeps its original Caret while its approved Accent remains `#FFA554`. Filled text stays at or above 4.5:1 contrast on each state fill. Glyph hover color now fades in and out over 83 ms. Tooltip shortcut labels have a 16 px gap.

## 4 Out-of-scope files

None. No menu migration or other palette change was made; `tools/size-exceptions.tsv` was not changed.

## 5 Plan deviations

None.

## 6 Contracts

`pwsh -NoProfile -File tools/check-design-contract.ps1 -Write` regenerated the token table, including `TooltipTokens.ShortcutGap`. The selftest reports 57 contract rows: 55 pass, 1 manual and 1 deferred. The gate's contract check passes.

## 7 Lens review

This rework addresses the five proven findings in `.coord/reports/A40c-button-tip.review.md`. The lab source and principle lines in section 10 were reread during this round. No separate independent lens review was run on this worker pass.

## 8 Checks run

- `dotnet build product/AntiNotepad -c Debug -o build/A40c-button-tip-r2-check -p:NuGetAudit=false`: pass, 0 warnings and 0 errors.
- `dotnet build/A40c-button-tip-r2-check/AntiNotepad.dll --selftest`: `SELFTEST PASS`. The first run caught the stale design hash; after updating the snapshot, the repeated run passed with hash `1073886d2f0acd4861ebaa7bd4c15a1817f398207d58d1fa3101e11677830203`.
- `pwsh -NoProfile -File tools/check-design-contract.ps1 -Write`: `CONTRACT tables regenerated`.
- `pwsh -NoProfile -File tools/gate.ps1 -Task A40c-button-tip-r2 -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline`:

```text
GATE: PASS
Offline: WARN - NuGet audit disabled for this build only
Survival: PASS
Build: PASS - 0 warnings, 0 errors
Selftest: PASS - SELFTEST PASS
Seam: PASS
Tokens: PASS
Contract: PASS
Format: PASS - no format problems on changed lines
Scope: PASS - all changed files allowed by the two rework briefs
LoopLint: SKIP - no loop files changed
Size: PASS - no size limit raised
Cleanup: PASS
```

- `git diff --check`: pass.

## 9 Hand checks for the user

Not run here; this was an offline-only worker pass. The item hand test remains: compare the light and dark button state grid with the lab, check the pin backwash, visit all eight tooltip sites, and confirm Tab opens a tooltip and Esc closes it.

## 10 Lab match

Lab source paths are relative to `C:\Users\Neel\AppData\Local\Claude-Data\claude_pzs8sxrjxfjjc\side-session-notes\local_fdc34f74-a5e0-4f81-8dcc-558ec877a463\control-lab\lab\`; `P/` is `Proposed/`, `K/` is `Kit/`. Principle and decision paths are relative to `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\docs\research\control-library\`. Values below were re-read from those files for this round.

| Constant | Product (file:line) | Lab (file:line) | Match |
| --- | --- | --- | --- |
| Filled hover and pressed: 12% and 24%, white endpoint in dark mode and black in light mode; mode-preferred text falls back when it misses 4.5:1 | `Theme/ButtonTokens.cs:30`; `UI/Controls/Buttons/ButtonPaint.cs:41-51`; `Theme/Contrast.cs:41-49` | `P/ProposedPaint.cs:30-35` | Match. Default Snow (`#2F7CF6`) checks pass at hover `#296DD8` and pressed `#245EBB`. |
| Glyph highlight hover duration: 83 ms in and out | `UI/Controls/Buttons/UiButton.cs:142-144`; `Motion/MotionTokens.cs:14-15` | `P/ActionButton.States.cs:33-34`; `K/MotionTokens.cs:14`; `rules/LOCKED-DECISIONS.md:29` | Match. |
| Tooltip shortcut gap: 16 px | `Theme/TooltipTokens.cs:14`; `UI/Controls/Tooltips/Tip.cs:76` | `P/Tip.cs:23`; `principles/TOOLTIP-PRINCIPLES.md:21` | Match. |
