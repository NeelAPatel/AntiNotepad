# A39d-padview-split-s2: owned DocumentCache (Stage 2)

Stage 2 of `A39d-padview-split` (`docs/loop.md`). Read the item card `.coord/tasks/A39d-padview-split.md` first: Findings (cache bullets), Plan ("Stage 2", "Must not change"), Rule and principles, Files. Stage 1 passed its hand test (user, 2026-12-05: "All pass"). Also read the design review `.coord/reports/A39d-padview-split-s1.design.md` (findings 2 to 4 ride along here).

Tier: High (document memory, undo history, switch-note path)
Role: terra. The branch `refactor/A39d-padview-split` is checked out: never switch, merge or commit.

## Goal
Replace the static cache in `Editor/PadView.cs` (`Documents`, `Recent`, `Owners`, `DocumentFor`, `IsBlank`, `FirstLine`, `Forget`, `Evict`, `CachedDocuments`, about lines 32 and 190-241) with an instance class `Editor/DocumentCache.cs`, owned by PadWindow and shared by both panes. Behavior must not change.

## Moves (build after each)
1. `Editor/DocumentCache.cs`: the fields and methods above as instance members, same logic and order: undo limit 400, `note.Attach` then the `TextChanged` handler that calls `note.Touched(IsBlank, mode)`, most-recent-first list, eviction keeps the first `keep` plus on-screen plus dirty, `Forget` and `Evict` call `note.Detach()`. No interface.
2. PadView takes the cache as a constructor input and uses it in `Bind`. Preview isolation stays: a `Private` pad keeps using its own `_private` documents and never touches the cache. `UI/MotionPreview.cs` and `SelfTest/PadMotion.cs` pass their own fresh `DocumentCache` (never PadWindow's).
3. PadWindow creates one `DocumentCache` and passes it to both panes (`UI/PadWindow.Layout.cs:257`). Point every caller at that instance: `UI/PadWindow.cs` (Evict, CachedDocuments log), `UI/PadWindow.Keys.cs` (mem log), `UI/PadWindow.Navigation.cs` (DocumentFor, Forget), `UI/SearchOverlay.cs` (Forget; reach the instance through its owner, smallest seam), `SelfTest/UI.cs`. No static cache remains anywhere.
4. Design review findings: delete `FoldAtCaretShortcut` and point `UI/PadWindow.Keys.cs:109-110` at `FoldAtCaret`; point `Editor/Colorizers.cs` and `Editor/Renderers.cs` at `pad.Chips.*` and delete the three chip forwards in PadView; delete unused `using` lines in PadView (compile-check).

## Add checks
- `SelfTest/DocumentCache.cs` (new, register in `SelfTest/Contracts.cs` like the other Pad checks): same note returns the same document; undo limit 400; `Evict` keeps the first `keep`, on-screen and dirty notes and detaches the rest; `Forget` detaches; two caches are independent (proves instance, not static).
- `SelfTest/PadBoundaries.cs` (extend): `DocumentCache` exists; PadView declares no static `DocumentFor`, `Forget`, `Evict`. Run once before the moves and report it red, then green.

## Done means
Offline checks only (`docs/agents.md`).
- One cache instance per PadWindow; private pads isolated; every existing check passes with the same meaning; new checks pass; `PadBoundaries` red before, green after.
- Never subclass a visual-tree control; keep the UI sync context in awaiting selftests. Design hash unchanged (`614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`); layer rules hold (Model must not use Editor).
- Build into `build/A39d-padview-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, `--selftest` with `ANTINOTEPAD_DATA` set to a temp folder. If a run hangs, stop and report it.
- Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A39d-padview-split -Base refactor/A39-modularity-audit -Offline` passes, except Format if `dotnet format` cannot run (the item chat runs it).
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card. Stop and report if a move would change behavior.

Report: `.coord/reports/A39d-padview-split-s2.md`: 1 Summary; 2 Change list (`file:lines | what | move number`); 3 Behavior changes ("None" only if true); 4 Out-of-scope files; 5 Plan deviations; 6 Checks added and the red-before proof; 7 Checks run; 8 Hand checks for the user.
