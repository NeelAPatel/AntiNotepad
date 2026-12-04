# A39c-settings-split-b5: notes-folder steps into Model/Notes/NotesFolderWorkflow

Build round 5 of `A39c-settings-split` (High-tier step; a design review follows). Read the item card `.coord/tasks/A39c-settings-split.md` first. Round 4 is committed: `Model/Shortcuts/ShortcutBindings.cs` shows the pattern (plain model class, window keeps UI and persistence).

Role: terra (`docs/agents.md`), because it moves an ordered data-safety workflow out of the window behind a port, plus selftests. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, `UI/Settings/SettingsWindow.cs` (`ChooseNotesFolder` to `OpenFolder`, the `_notes*` fields and properties), `UI/Settings/Pages/StoragePage.cs`, `UI/Settings/SettingsContext.cs`, `NotesSession.cs` (`MoveNotes`, `UseFolderOnNextStart`, `NotesLocationError`), `SelfTest/Notes.cs` (`SettingsNotesWorkflowChecks`), `SelfTest/Layers.cs`, `Model/Shortcuts/ShortcutBindings.cs`.

## Why this shape
User rule: decisions out of `UI/`. The move order (save first; stop on a save error; then move) is the data-safety rule and must live in the model and be checked there. The save goes through `ISettingsHost` (UI), so the model reaches it through a small port the window fills in.

## Shape (names fixed; adjust parameter details only if needed)
```csharp
// product/AntiNotepad/Model/Notes/NotesFolderWorkflow.cs
namespace AntiNotepad.Model.Notes;

/// What the workflow needs from the app; the Settings window supplies it.
internal interface INotesFolderPort
{
    string DataFolder { get; }
    string? SaveNotes();                                       // saves; returns the save error or null
    bool TryMove(string target, out string message);           // message: failure text, or the success text
    string? LocationError { get; }
    bool TryUseOnNextStart(string target, out string message);
}

/// Storage-page state and the choose / move / use-on-next-start steps, in today's order.
internal sealed class NotesFolderWorkflow
{
    internal string? Pending { get; }  internal string? Error { get; }  internal string? Success { get; }
    internal string? Notice { get; }   internal bool RestartPending { get; }
    internal bool Choose(string? picked, string currentFolder); // false: nothing picked or same folder (no refresh)
    internal void ChooseFailed(string message);                 // "Couldn't choose a notes folder · " + message
    internal void Move(INotesFolderPort port, string target);
    internal void UseFolder(INotesFolderPort port, string target);
    internal void Cancel();                                     // what the Storage page Cancel button does today
}
```
- Bodies are today's logic moved as is, field for field: which messages are set and cleared in each branch (for example a failed move sets `Error`, clears `Notice`, and leaves `Pending` and `Success` as they were), the `Path.GetFullPath` and `SamePath` check in `Choose`, the save-error prefix `"Couldn't save notes · "`. `SamePath` moves into the workflow.
- The window keeps: the folder picker (`StorageProvider`), `Refresh()` calls at the same points, `OpenNotesFolder` and `OpenFolder` (toasts), and a private port adapter over `_host.Save()`, `_notes.Store.LastError`, `_notes.MoveNotes` (success text is `result.OldCopy.Message(result.FileCount)`), `_notes.NotesLocationError`, `_notes.UseFolderOnNextStart`. Put the adapter in `UI/Settings/NotesFolderPort.cs`.
- `SettingsContext` and `StoragePage` read the workflow state (`context.NotesFolder.Pending` style, or keep forwarding properties); the page Cancel button calls `Cancel()`. Keep the window method names the selftests call (`MoveNotes`, `UseFolder`) or update the reflection to the new names with the same meaning.
- Delete `IsSameOrNestedPath` from the window: it has no callers.

## Tests
- New pure checks in `SelfTest/Notes.cs` against `NotesFolderWorkflow` with a fake port that records calls (no window, no disk): save runs before move; a save error stops the move and sets the prefixed error; a failed move sets error, clears notice, keeps pending and success; a successful move clears pending and error, sets success and notice from `LocationError`; use-on-next-start success and failure set the exact fields; choose with null, blank or the same folder (different case, trailing slash) returns false and changes nothing; choose with a new folder sets pending and clears the rest; `ChooseFailed`; `Cancel`. They cannot pass before this round (the type does not exist); say so.
- `SettingsNotesWorkflowChecks` (round 1, real disk temp folders) keeps passing with the same meaning; replace reflection on removed `_notes*` fields with the workflow state.
- `SelfTest/Layers.cs`: extend the round-4 Avalonia guard so it covers `Model.Notes` too (same rule kind, no new kind); `Model` already may not reference `UI`.
- Register the pure checks as a new row in `Contracts.cs` next to `settings-notes-workflow`; no `Run.cs`.

## Constraints
- No behavior change. Only files in the card's `## Files` may change.
- `dotnet format whitespace --include <each changed file>`; if blocked, say so.
- Build into `build/A39c-settings-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Design snapshot hash must stay `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A39c-settings-split -Offline`; update the `SettingsWindow.cs` size line to its new count.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card. Offline only; temp folders only, never real notes data.

Done means: `Model/Notes/NotesFolderWorkflow.cs` exists with that shape and no UI or Avalonia reference; the window delegates to it through `NotesFolderPort`; pure checks pass; round-1 notes checks pass; build 0 warnings; `SELFTEST PASS`; design hash unchanged; gate passes.

Report `.coord/reports/A39c-settings-split-b5.md`, short: 1 Summary; 2 Change list (`file | lines | what`); 3 Behavior changes ("None" only if true); 4 Branch table: each workflow branch and the fields it sets or clears, before and after (must match); 5 Tests added and why they could not pass before; 6 `SettingsWindow.cs` line count; 7 Checks run.
