# A39d-padview-split-b3

## 1 Summary

Moved edge fade, folding and key actions into owned pane helpers. Offline behavior checks pass; the gate remains red on scope, so this is not fully gate-ready.

## 2 Change list

- `product/AntiNotepad/Editor/Pane/EdgeFade.cs:11`, `Editor/PadView.cs:47` | fade state, mask and pure alpha functions | 1
- `product/AntiNotepad/Editor/Pane/Folding.cs:10`, `Editor/PadView.cs:300` | manager/gutter ownership and document lifecycle; margin callback | 2
- `product/AntiNotepad/Editor/Pane/PadKeyActions.cs:10`, `Editor/PadView.cs:145` | key, checkbox and timer routing | 3
- `product/AntiNotepad/SelfTest/PadParts.cs:53`, `PadBoundaries.cs:12`, `PadFolding.cs:19`, `PadKeys.cs:20` | pure fade and ownership checks; redirect existing checks | 1–3
- `tools/design-exceptions.tsv:3`, `docs/design-contract.md:572` | move existing mask exception and generated table to new file | 1

## 3 Behavior changes

None intended; automated checks and unchanged design snapshot support this. Hand checks remain outstanding.

## 4 Out-of-scope files

This round additionally changed `tools/design-exceptions.tsv` and `docs/design-contract.md` to relocate the existing mask exception and keep the token and contract gates valid. The gate compares the entire item branch to the umbrella and also flags twelve earlier b2 files, listed in the gate report; they were not edited in this round. The untracked b3 card was present at start and untouched.

## 5 Plan deviations

The gate fails Scope for the two necessary token bookkeeping files and twelve earlier b2 files outside this round's brief. It retains its build/data folders on failure. Sandbox policy rejected removal of `build/A39d-padview-split-check`; it remains. No branch switch, commit, installed app operation or card/status edit was performed.

## 6 Checks added and red-before proof

Before the moves, selftest failed `pad-boundaries`: `missing=EdgeFade,Folding,PadKeyActions; remaining=UpdateEdgeFade,UpdateFolds,OnKeyDown`. Afterward it passed. Added pure top, middle and bottom alpha and equal-alpha no-variation assertions; existing mask reuse, folding and key assertions remain.

## 7 Checks run

Each move built in order with zero warnings and errors (folding's missing using was fixed before its successful build); final build also passed. Selftest passed, layers reported zero violations, and design hash remained `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`. Selftest temporary data paths do not exist after the runs. Offline gate: Build, Selftest, Seam, Tokens, Contract, Format and Size pass; Scope fails as above; cleanup skipped. `git diff --check` passed. No live hand test run.

## 8 Hand checks for the user

In the dev copy, check edge fade and top backdrop while scrolling and resizing; fold and unfold nested blocks and switch notes; exercise Enter, Tab, indentation, checkbox and timer actions, including timer chips and shortcuts.
