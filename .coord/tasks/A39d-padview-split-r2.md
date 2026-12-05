# A39d-padview-split-r2: narrow three seams and restore the swipe-cancel check

Rework round of `A39d-padview-split` Stage 1 (`docs/loop.md`). Read the item card `.coord/tasks/A39d-padview-split.md` first: its Plan, Rule, principles, Files and "Must not change" still apply. Then read the review `.coord/reports/A39d-padview-split-s1.review.md` (findings 1 and 2).

Tier: High (same as the card)
Role: terra, because it narrows three constructors across a few files and fixes one selftest. The branch is checked out: never switch, merge or commit.

## Why this round
Codex review of Stage 1: `VERDICT: accept` with two proven minor findings.
1. `SelfTest/PadMotion.cs:82` calls `StopNoteMotion()` before `swipe.Cancel()`, so the detached-cancel check tests an already-restored pane. The reviewer proved a mutation (removing Cancel's `StopNoteMotion` call in `UI/NoteSwipe.cs`) survives the whole suite.
2. `Editor/Pane/PadPointer.cs`, `Editor/Pane/PadKeyActions.cs` and `Editor/Parts/CompletionPopup.cs` take the whole `PadView` without needing it, against the card's small-seam principle (user, 2026-12-04: "Establish SOLID, DRY, KISS principles basically").

## Change to the plan
None; both are within the plan.
1. In `PadMotion.cs`, dirty the pane and inner content again (and seed fresh handles) immediately before `swipe.Cancel()`, separate from the direct `StopNoteMotion` check, so the assertion fails if Cancel stops restoring the pane. Before the fix, prove the mutation the review describes is caught: run it once with the Cancel call removed in a temporary copy under `build/`, report it red, then green with the real code. Never edit `UI/NoteSwipe.cs` itself.
2. Narrow the inputs: `PadPointer` takes the `TextView` plus live mode and palette getters and its existing action callbacks; `CompletionPopup.Create` takes the `TextArea` and `Palette`; `PadKeyActions` takes the `TextEditor` plus the live values and actions it uses (mode, settings, note, checkbox toggle, toast, paste, timers, analysis). Reuse `DocumentCommands`, `ListEditing` and timer logic; no new interface. `Folding` and `NoteMotion` keep their current inputs (the review accepts both). Behavior must not change.

## Files
- `product/AntiNotepad/Editor/PadView.cs`
- `product/AntiNotepad/Editor/Completion.cs`
- `product/AntiNotepad/Editor/Pane/PadPointer.cs`
- `product/AntiNotepad/Editor/Pane/PadKeyActions.cs`
- `product/AntiNotepad/Editor/Parts/CompletionPopup.cs`
- `product/AntiNotepad/SelfTest/PadMotion.cs`
- `product/AntiNotepad/SelfTest/PadKeys.cs`
- `product/AntiNotepad/SelfTest/PadLinks.cs`
- `product/AntiNotepad/SelfTest/PadParts.cs`

## Done means
Offline checks only (`docs/agents.md`).
- The three classes no longer take `PadView`; the swipe-cancel check catches the review's mutation (red with it, green without); all other checks unchanged in meaning.
- Never subclass a visual-tree control; keep the UI sync context in awaiting selftests. Design hash unchanged (`614587bf...`).
- Build into `build/A39d-padview-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, `--selftest` with `ANTINOTEPAD_DATA` set to a temp folder. Build 0 warnings, `SELFTEST PASS`, `pwsh -NoProfile -File tools/gate.ps1 -Task A39d-padview-split -Base refactor/A39-modularity-audit -Offline` passes except Format if `dotnet format` cannot run (the item chat runs it).
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card.

Report: `.coord/reports/A39d-padview-split-r2.md`, in the card's report format (Summary, Change list, Behavior changes, Out-of-scope files, Plan deviations, Checks added with the red-before proof, Checks run).
