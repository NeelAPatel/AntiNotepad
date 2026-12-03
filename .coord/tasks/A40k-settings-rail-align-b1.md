# A40k-settings-rail-align-b1: rail search box and Control preview button share the sidebar item edges

Role: terra, a small layout fix across three files plus a selftest that builds the real window.
Goal: in the Settings window rail, the search box, the sidebar items and the Control preview button share one left and one right edge (the items' edges), at 32 px chrome and, as a free side effect, at 40 px.
Read first: `.coord/tasks/A40k-settings-rail-align.md` (Findings, Plan), `docs/coding.md`.
Work in this worktree only. Never commit, never launch AntiNotepad, never touch the installed copy. Build with `AVALONIA_TELEMETRY_OPTOUT=1` into `build/A40k-settings-rail-align-check`, run `--selftest` there, then delete that folder. Offline only.

## Do
1. `product/AntiNotepad/Theme/SettingsTokens.cs`: add `public const double SidebarInset = Space.S + Space.Nudge;` (the lab's sidebar list inset). `UI/Controls/Settings/SettingsSidebar.cs`: use it for the list margin in place of the inline `Space.S + Space.Nudge`.
2. `UI/SettingsWindow.cs` (Build, rail): give the search `TextField` a horizontal margin of `Space.M - ButtonTokens.CornerGap + SettingsTokens.SidebarInset` on both sides (no literal 18). Keep its vertical layout unchanged.
3. Same file: the Control preview button gets `HorizontalAlignment = Stretch` and horizontal margin `SettingsTokens.SidebarInset`, so it spans the item edges. Label stays centered. Do not change `TextButton` for other callers.
4. `UI/Controls/ControlsPreview.cs`: add an internal testing switch so selftests can make `IsAvailable` true (same pattern as `Anim.FrameDriverForTesting`: a settable internal static, default off). No behavior change in normal runs.
5. Selftest: new check in `SelfTest/Controls.Settings.Window.cs`, registered as contract row `settings-rail-edges` in `SelfTest/Contracts.cs` (never `Run.cs`), item `A40k-settings-rail-align`, hand-test note "Dev copy: Settings at 32 px chrome; search box, sidebar items and Control preview button share both edges." The check: set `ButtonTokens.Box` to 32 (restore after), force the preview available (restore after), build the real `SettingsWindow` (dev controls on), lay out its content, translate to window coordinates the search field's visible face, a sidebar item's face Border and the button's bounds, and assert left and right each match within 0.5 px. Put the numbers in the report string (e.g. `search 22-192, item 22-192, button 22-192`). Repeat at Box 40 and add its numbers to the report as information, also asserted equal. Test the visible bounds, not margin values.

## Must not change
Sidebar item position and spacing, vertical spacing in the rail, pad chrome, show/hide, other Settings pages, `UI/Motion` and paint helpers (A40j works there).

## Done means (offline only)
Build 0 warnings; `--selftest` passes including `settings-rail-edges` with its numbers printed; `pwsh tools/check-design-tokens.ps1` and `pwsh tools/check-design-contract.ps1` pass (run `-Write` first only if the contract needs it, and say so).

## Report
`.coord/reports/A40k-settings-rail-align-b1.md` with sections: 1 Summary, 2 Change list (every file changed, exact paths), 3 Checks run (command and result, with the measured edge numbers at 32 and 40), 4 Deviations. Keep it short.
