# A39c-settings-split-b3a: page interface, shared context, registry; About and Experimental first

Build round 3a of `A39c-settings-split`. Read the item card `.coord/tasks/A39c-settings-split.md` first ("Target tree", Files). Rounds 1-2 are committed: characterization checks exist, and the window files now live in `UI/Settings/` (namespace `AntiNotepad.UI.Settings`).

Role: terra (`docs/agents.md`), because this introduces the page seam across the window, its partial files and selftests. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, `UI/Settings/SettingsWindow.cs`, `UI/Settings/SettingsWindow.Parts.cs`, `UI/Settings/SettingsWindow.Experimental.cs` before editing.

## Shapes (build to these; names fixed)
```csharp
// UI/Settings/ISettingsPage.cs
internal interface ISettingsPage
{
    string Id { get; }        // "theme", "ui", ... as today
    string Name { get; }      // sidebar label and heading, as today
    Icon Icon { get; }
    void Build(StackPanel page, SettingsContext context, bool withPreview);
}

// UI/Settings/SettingsPages.cs  -- the ONE place pages are registered
internal static class SettingsPages
{
    // New instances per window, in today's sidebar order.
    internal static IReadOnlyList<ISettingsPage> Create(bool devControls) => [ new ThemePage(), ..., new ExperimentalPage() ];
}

// UI/Settings/SettingsContext.cs  -- what pages share; one per window, owned by SettingsWindow
internal sealed class SettingsContext { ... }
```
- `SettingsContext` takes over the state and the builders pages use today: palette, current settings, `Set`, `SetLanguageEnabled`, the entry builders (`Row`, `SubRow`, `Expander`, `Card`, `TextButton`, `Choices`, `Dropdown`, `ReadOnlyPath`, `Tile`, `Heading`, `Group`), `_searchQuery`, `_controlTitle`, `_segmentPositions`, the shared preview, the services (`SettingsService`, `ShortcutMap`, `ISettingsHost`, `NotesSession`) and the callbacks a page needs into the window (refresh, rebuild with focus). Move members as they are; change only their owner. Static `_section` and `Expanded` keep their process lifetime (they may stay static on whichever type owns them).
- `SettingsWindow` keeps window chrome, sidebar, search, rebuild, morph, look fade and focus wiring. It builds the sidebar and `BuildSection` from `SettingsPages.Create(...)`: the static `Sections` array and the `switch` in `BuildSection` are deleted. Page-specific state lives in the page instance.

## This round: steps
1. Add `ISettingsPage`, `SettingsPages`, `SettingsContext`; move the shared builders and state into the context.
2. Move exactly two pages into their own files: `UI/Settings/Pages/AboutPage.cs` and `UI/Settings/Pages/ExperimentalPage.cs` (content moved as is, now reading from the context). Delete `UI/Settings/SettingsWindow.Experimental.cs` (its static `ApplyExperimental` moves with the page; keep every caller working).
3. The other seven pages stay as methods on `SettingsWindow` for now, wrapped by a small adapter page each inside `SettingsPages.cs` or `SettingsWindow.cs`, so the registry already lists all nine. Round 3b moves them out.
4. Selftests: keep every round-1 and older check passing with the same meaning; update reflection names only where a member moved. Add to `SelfTest/Settings.Pages.cs`: a test page registered next to the real ones shows up in the sidebar and builds; removing it removes it (this is the item's goal: one registration). This check must fail on the pre-round code (no registry) and pass after; say how you confirmed that.
5. `SelfTest/Layers.cs`: the settings-setter allowance today names `SettingsWindow` methods (`ThemePage`, `AccentDots`, ..., `ExperimentalPage`); keep the same protection for the new owners (`SettingsContext.Set`, the page types) without widening it to all of UI.

## Constraints
- No behavior change: same sidebar order, headings, rows, search results, preview reuse, morph and focus. Moves are content-identical apart from owner/receiver edits (`_p` to `context.P` style).
- Only files in the card's `## Files` may change. New files exactly as named above.
- Run `dotnet format whitespace --include <each changed file>`; if the sandbox blocks it, say so.
- Build into `build/A39c-settings-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Design snapshot hash must stay `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`; if it changes, stop and report why. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A39c-settings-split -Offline`.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card. Offline only.

Done means: the three new types exist with those shapes; About and Experimental live in `Pages/`; `Sections` and the `BuildSection` switch are gone; the new registry check passes (and failed before); build 0 warnings; `SELFTEST PASS`; design hash unchanged; gate passes.

Report `.coord/reports/A39c-settings-split-b3a.md`, short: 1 Summary; 2 Change list (`file | what`); 3 Behavior changes ("None" only if true); 4 What `SettingsContext` holds (member list) and what stayed on the window; 5 Plan deviations; 6 Checks run (selftest, design hash, gate).
