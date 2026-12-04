# A39c-settings-split-b1: characterization checks before any move

Build round 1 of `A39c-settings-split`. Read the item card `.coord/tasks/A39c-settings-split.md` first (Findings, Plan, "Target tree"). This round adds checks only; it moves no product code.

Role: terra (`docs/agents.md`), because writing selftests needs reasoning across `SettingsWindow` and the existing selftest files. The branch `refactor/A39c-settings-split` is checked out: never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, `product/AntiNotepad/UI/SettingsWindow.cs`, `product/AntiNotepad/SelfTest/UI.cs` (around 480-560), `product/AntiNotepad/SelfTest/Controls.Settings.Window.cs`, `product/AntiNotepad/SelfTest/Notes.cs`, `product/AntiNotepad/SelfTest/Contracts.cs`.

## Goal
Pin today's Settings behavior so later rounds (moves and extractions) prove they changed nothing. Every new check must pass on today's code. Do not duplicate what is already covered (focus identity and restore: `Controls.Settings.Window.cs`, `UI.cs:553`; reset-all and undo: `UI.cs:507-525`). First list the existing coverage in the report, then add only the gaps.

## Add
1. `product/AntiNotepad/SelfTest/Settings.Pages.cs`: the sidebar shows exactly nine sections in this order with these names: Theme, UI, Editor, Feel, System, Shortcuts, Storage, About, Experimental (ids theme..experimental); building each section returns a page whose first child is its heading. Assert observable results (sidebar items, page heading text), not private field names where avoidable.
2. `product/AntiNotepad/SelfTest/Shortcuts.cs`: shortcut decisions through the Settings window as today: saving a key already owned by another shortcut does not save without confirmation and names the owner; accepting the take clears the old owner and saves the new key; saving a shortcut's default removes its override; a blocked gesture is refused; an empty key clears the binding; reset of one shortcut and then any other save clears undo. If the confirm dialog cannot be driven headless, assert up to the point the dialog is requested and say so.
3. `product/AntiNotepad/SelfTest/Notes.cs` (extend): the Settings Storage workflow in today's order, with disposable temp folders only: choosing the same folder or cancel leaves no pending state; Move calls the host save before `NotesSession.MoveNotes`; a refused target (nested, occupied) leaves the current folder in use and sets an error message; a successful move sets the success message; "use this folder" when the current location is unavailable writes the pointer for next start only. Skip the picker itself (cancel and same-folder cases go to the hand test): start from the step after the picker by calling the private `MoveNotes(target)` and `UseFolder(target)` methods via reflection, as `UI.cs` already does with `Invoke(window, ...)`. Read the result through the window's notes message state or the Storage page text. If any remaining case still needs a product-code change, skip that one case, list it in section 4, and carry on with the rest.
Register Avalonia-touching checks through `Contracts.cs` like the existing `controlsSettingsWindow` row, never `Run.cs` (it hangs).

## Constraints
- No product code changes in this round. Only these may change: the three SelfTest files above and `product/AntiNotepad/SelfTest/Contracts.cs` (registration rows only).
- Run `dotnet format whitespace --include <each changed file>` before reporting.
- Build into `build/A39c-settings-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A39c-settings-split -Offline`.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card. Offline only (no ports, servers, browser). Never touch real `%LOCALAPPDATA%` or Documents data; temp folders only.

Done means: the three files exist, every new check passes on today's code, build 0 warnings, `SELFTEST PASS`, gate passes.

Round r2 (2026-12-04): the first run stopped on the picker and on the Contracts.cs file limit; both are resolved above. Overwrite the report.

Report `.coord/reports/A39c-settings-split-b1.md`, short: 1 Summary; 2 Existing coverage found; 3 Checks added (`file:lines | what it pins`); 4 Gaps you could not cover and why; 5 Checks run (build, selftest, gate lines).
