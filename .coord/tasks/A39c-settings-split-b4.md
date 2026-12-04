# A39c-settings-split-b4: shortcut decisions into Model/Shortcuts/ShortcutBindings

Build round 4 of `A39c-settings-split`. Read the item card `.coord/tasks/A39c-settings-split.md` first ("Plan change r2b", "Target tree", Files). Rounds 1-3 are committed: all nine pages live in `UI/Settings/Pages/`; the shortcut decision methods and undo state still sit on `SettingsWindow` (`ApplyShortcut`, `SaveShortcut`, `ResetShortcut`, `ResetAllShortcuts`, `UndoShortcutReset`, `ClearShortcutUndo`, the `_shortcut*` fields, and the undo invalidation in `Refresh`).

Role: terra (`docs/agents.md`), because it extracts a small pure class and rewires one window plus selftests. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, `UI/Settings/SettingsWindow.cs` (shortcut methods and `Refresh`), `UI/Shortcuts.cs`, `SelfTest/Shortcuts.cs`, `SelfTest/UI.cs` (about 500-530), `SelfTest/Layers.cs`.

## Why this shape
The user rule: logic out of `UI/`. `Model/` may not reference UI types, and `ShortcutMap` and `ShortcutDefinition` live in `UI/Shortcuts.cs` (moving them is a later item, not this one). So the new class works on plain data: the overrides dictionary, ids and default-key strings. It has no Avalonia, no `SettingsService`, no `ShortcutMap`.

## Shape (names fixed; adjust parameter details only if needed)
```csharp
// product/AntiNotepad/Model/Shortcuts/ShortcutBindings.cs
namespace AntiNotepad.Model.Shortcuts;

internal enum ShortcutApply { Cleared, Refused, NeedsConfirm, Saved }

/// One per Settings window: decides shortcut edits and owns the reset/undo state.
internal sealed class ShortcutBindings
{
    internal string? UndoTarget { get; }                         // id, "all", or null
    internal static ShortcutApply Decide(string text, bool blocked, bool hasConflict);
    internal void Save(IDictionary<string, string> overrides, string id, string text, string defaultKey,
                       string? clearId = null, string? clearDefaultKey = null);   // clears undo first
    internal void Reset(IDictionary<string, string> overrides, string id);
    internal void ResetAll(IDictionary<string, string> overrides);
    internal bool Undo(IDictionary<string, string> overrides);   // false when nothing to undo
    internal void ForgetIfChanged(IReadOnlyDictionary<string, string> current); // today's check in Refresh
}
```
- Each method body is today's logic moved as is (same order, same comparer `StringComparer.Ordinal`, same "default key removes the override", same "clearing an owner with no default removes it, else sets empty").
- `SettingsWindow` keeps: `_settings.Update(s => bindings.Save(s.ShortcutOverrides, ...))`, `_shortcuts.Refresh(S)`, `AfterSet`, the focus post after save, and the confirm dialog (`ConfirmShortcutTake`). `ApplyShortcut` becomes: compute `blocked` with `ShortcutMap.BlockedReason`, `other` with `_shortcuts.FindConflict`, then switch on `ShortcutBindings.Decide(...)`. Keep the window method names that pages and selftests call (`ApplyShortcut`, `ResetShortcut`, `ResetAllShortcuts`, `UndoShortcutReset`, `ShortcutUndoTarget`).

## Tests
- New pure checks in `SelfTest/Shortcuts.cs` against `ShortcutBindings` alone (no window): every `Decide` outcome; save of default removes the override; save with `clearId` (owner with and without a default); reset offers undo only when an override existed; reset-all; undo restores the exact snapshot and clears undo; any save clears undo; `ForgetIfChanged` drops undo when overrides changed and keeps it when not. They cannot pass before this round (the type does not exist); say so in the report.
- The round-1 window checks keep passing with the same meaning; replace reflection on the removed `_shortcutUndoTarget` field with the existing `ShortcutUndoTarget` property.
- `SelfTest/Layers.cs`: `AntiNotepad.Model.Shortcuts` sits under the Model rules (no UI, no Avalonia); confirm it.
- Register the pure checks in the same contract row as the round-1 shortcut checks or a new row in `Contracts.cs`; no `Run.cs`.

## Constraints
- No behavior change. Only files in the card's `## Files` may change.
- `dotnet format whitespace --include <each changed file>`; if blocked, say so.
- Build into `build/A39c-settings-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`. Design snapshot hash must stay `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A39c-settings-split -Offline`; update the `SettingsWindow.cs` size line to its new count.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card. Offline only.

Done means: `Model/Shortcuts/ShortcutBindings.cs` exists with that shape and no UI or Avalonia reference; the window delegates to it; pure checks pass; round-1 checks pass; build 0 warnings; `SELFTEST PASS`; design hash unchanged; gate passes.

Report `.coord/reports/A39c-settings-split-b4.md`, short: 1 Summary; 2 Change list (`file | lines | what`); 3 Behavior changes ("None" only if true); 4 Tests added and why they could not pass before; 5 `SettingsWindow.cs` line count; 6 Checks run.
