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
- **`SettingsContext` is a thin front over the window this round.** The window constructs it (`new SettingsContext(this)`) and keeps it. It exposes only what pages call: palette, current settings, `Set`, `SetLanguageEnabled`, the entry builders (`Row`, `SubRow`, `Expander`, `Card`), `TextButton`, `Choices`, `Dropdown`, `ReadOnlyPath`, `Tile`, `Heading`, `Group`, the preview, the four services (`SettingsService`, `ShortcutMap`, `ISettingsHost`, `NotesSession`) and the refresh and rebuild-with-focus callbacks. Each member forwards to the window member, which becomes `internal` where needed. **All state stays on the window**: search recording, layout morph, look fade, focus, `_searchQuery`, `_controlTitle`, `_segmentPositions`, static `_section` and `Expanded`. Do not move state or builder bodies this round.
- `SettingsWindow` builds the sidebar and `BuildSection` from `SettingsPages.Create(...)`: the static `Sections` array and the `switch` in `BuildSection` are deleted.
- **If a member is entangled, leave it on the window and expose it through the context. Do not stop.**

## This round: steps
1. Add `ISettingsPage`, `SettingsPages`, and the front `SettingsContext`.
2. Registry drives the sidebar and `BuildSection`; delete `Sections` and the switch.
3. Move `AboutPage` into `UI/Settings/Pages/AboutPage.cs` (body as is, calls go through the context). Move `ExperimentalPage` into `UI/Settings/Pages/ExperimentalPage.cs` and delete `UI/Settings/SettingsWindow.Experimental.cs` only if that is a straight move (its static `ApplyExperimental` keeps every caller working); otherwise leave it for 3b and say so.
4. The other pages stay as methods on `SettingsWindow`, each wrapped by a small adapter page (one private nested class or a generic delegate-backed page) so the registry lists all nine in today's order.
5. Selftests: keep every existing check passing with the same meaning; update reflection names only where a member moved. Add to `SelfTest/Settings.Pages.cs`: a test page registered next to the real ones shows up in the sidebar and builds; without it, it is absent (one registration is the item's goal). It must fail on the pre-round code and pass after; say how you confirmed that (for example, it cannot compile or finds no registry before).
6. `SelfTest/Layers.cs`: the settings-setter allowance names exact types and methods. Lambdas passed to `Set` in a page compile into that page's type, so list each new page type (and `SettingsContext` if it calls setters) explicitly; never widen to all of UI. Confirm the rule still fails if an unlisted UI type sets a setting, and say how.

## Constraints
- No behavior change: same sidebar order, headings, rows, search results, preview reuse, morph and focus. Moves are content-identical apart from owner/receiver edits (`_p` to `context.P` style).
- Only files in the card's `## Files` may change. New files exactly as named above.
- Run `dotnet format whitespace --include <each changed file>`; if the sandbox blocks it, say so.
- Build into `build/A39c-settings-split-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Design snapshot hash must stay `614587bf6eb127fd6464b47611e559d9ac00b5cd92fd447d516c1dfb0272bfaf`; if it changes, stop and report why. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A39c-settings-split -Offline`.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or any card. Offline only.

Done means: the three new types exist with those shapes; About (and Experimental, if straight) lives in `Pages/`; `Sections` and the `BuildSection` switch are gone; the new registry check passes (and failed before); build 0 warnings; `SELFTEST PASS`; design hash unchanged; gate passes.

Round r2 (2026-12-04): the first run stopped because moving builder ownership is entangled with search, morph and focus; this brief no longer moves state. Overwrite the report.

Report `.coord/reports/A39c-settings-split-b3a.md`, short: 1 Summary; 2 Change list (`file | what`); 3 Behavior changes ("None" only if true); 4 What `SettingsContext` holds (member list) and what stayed on the window; 5 Plan deviations; 6 Checks run (selftest, design hash, gate).
