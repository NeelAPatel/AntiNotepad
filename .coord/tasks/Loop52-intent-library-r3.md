# Loop52-intent-library-r3: fix where wrap-under-text says widths are measured

Card: .coord/tasks/Loop52-intent-library.md
Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/docs/Loop52-intent-library

Rework round of `Loop52-intent-library`. The card still applies. Never switch, merge or commit.
Tier: Medium
Role: worker, because this is the first fix after a major review finding (step-up rule).

## Why this round
Review (`.coord/reports/Loop52-intent-library-r2.review.md`), major 1: `docs/intent/wrap-under-text.md` says glyph widths are measured in `product/AntiNotepad/Editor/WrapIndent.cs`, but that file only returns a character offset; `third_party/AvaloniaEdit/Rendering/TextView.cs` receives it and measures it.

## Change to the plan
None.

## Files
- `docs/intent/wrap-under-text.md`

## Done means
- Values describes WrapIndent as the offset provider and links TextView.cs as where the width is measured; both links resolve and copy no number.
- `pwsh -NoProfile -File tools/loop-lint.ps1` prints LOOP-LINT: PASS. Do not run the gate or build the app: the item chat does.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | Correct the Values section of the one entry | loop-lint PASS and both links resolve |

Report: `.coord/reports/Loop52-intent-library-r3.md`, short.
