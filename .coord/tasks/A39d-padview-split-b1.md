# A39d-padview-split-b1: characterization checks before any move

Build round 1 of `A39d-padview-split`. Read the item card `.coord/tasks/A39d-padview-split.md` first (Findings, Plan, layout) and the audit `.coord/reports/A39d-padview-split-audit.md` (sections 2 to 4). This round adds checks only; it moves no product code.

Role: terra (`docs/agents.md`), because writing selftests needs reasoning across `PadView` and the existing selftest files. The branch `refactor/A39d-padview-split` is checked out: never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, `product/AntiNotepad/Editor/PadView.cs`, `product/AntiNotepad/Editor/Completion.cs`, `product/AntiNotepad/SelfTest/Editor.cs`, `SelfTest/Paste.cs`, `SelfTest/Lists.cs`, `SelfTest/UI.cs` (PadView and DocumentFor uses), `SelfTest/Contracts.cs`.

## Goal
Pin today's PadView behavior so later rounds (moves into `Editor/Pane/` and `Editor/Parts/`) prove they changed nothing. Every new check must pass on today's code. First list the existing coverage in the report, then add only the gaps. Assert what a user or caller can observe (document text, caret, selection, visibility, returned values), not private field names, unless no public route exists.

## Add (one file per area, new files under `product/AntiNotepad/SelfTest/`)
1. `PadAnalysis.cs`: a note of 1,500 lines analyses at once, 1,501 lines defers (about 140 ms) while `Edited` still fires at once; a second pending edit that changes the line count forces full analysis; Bind resets pending work.
2. `PadPaste.cs`: paste into a document whose selection or caret changed during the clipboard await is rejected (no text change); two pastes run one after the other; the fallback path is used when structured paste returns nothing.
3. `PadFolding.cs`: fold-at-caret picks the innermost foldable range; nothing happens with no range; switching notes leaves no folds from the old note.
4. `PadLinks.cs`: link and glyph hit tests: right and bottom edges are exclusive, URL end offsets, Ctrl is needed for a plain URL hand cursor.
5. `PadKeys.cs`: Enter and Tab decisions in list and plain lines, timer-key reset and start, completion taking Enter when open.
6. `PadMenus.cs`: context-menu entries and their order with and without a selection, the three convert choices, undo and redo enablement.
7. `PadParts.cs`: load hint shows the load text, the empty-note text (slot note and plain note), hides once the note has text, uses the error color for a load error; completion popup opens with the fence and command items and closes on caret-at-start.
8. Edge fade, only if a headless route exists: mask is null when fade is off and no backdrop; same key reuses the mask. Put it in `PadParts.cs`; skip and list it if not.
Register Avalonia-touching checks through `Contracts.cs` rows like the existing editor rows, never `Run.cs`.

## Files
- `product/AntiNotepad/SelfTest/PadAnalysis.cs`
- `product/AntiNotepad/SelfTest/PadPaste.cs`
- `product/AntiNotepad/SelfTest/PadFolding.cs`
- `product/AntiNotepad/SelfTest/PadLinks.cs`
- `product/AntiNotepad/SelfTest/PadKeys.cs`
- `product/AntiNotepad/SelfTest/PadMenus.cs`
- `product/AntiNotepad/SelfTest/PadParts.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs` (registration rows only)

## Constraints
- No product code changes in this round. If a case needs one, skip that case, list it in section 4, carry on.
- Run `dotnet format whitespace --include <each changed file>` before reporting.
- Build into `build/A39d-padview-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A39d-padview-split-b1 -Offline`.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card. Offline only (no ports, servers, browser).

Done means: the files exist, every new check passes on today's code, build 0 warnings, `SELFTEST PASS`, gate passes.

Report `.coord/reports/A39d-padview-split-b1.md`, short: 1 Summary; 2 Existing coverage found; 3 Checks added (`file:lines | what it pins`); 4 Gaps you could not cover and why; 5 Checks run (build, selftest, gate lines).
