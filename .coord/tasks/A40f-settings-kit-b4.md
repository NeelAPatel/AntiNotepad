# A40f-settings-kit-b4: sidebar, page transition, help overlay header and sections, Kit cleanup

Run 4 of 6 for card `.coord/tasks/A40f-settings-kit.md` (read it, findings report, reports `-b1` to `-b3`, `AGENTS.md`, `.claude/rules/coding.md`). Library pieces exist: `UI/Controls/Settings/SettingsSidebar.cs`, `SettingsHeader.cs`, `SettingsSection.cs`, `UI/Motion/PageTransition.cs`.

Role: terra, because the library side is built and this is wiring. Branch checked out: never switch, merge or commit; do not edit `.coord/STATUS.md` or the card. Never launch AntiNotepad; offline only; `AVALONIA_TELEMETRY_OPTOUT=1`; build into `build/A40f-settings-kit-check`; `--selftest` with a 5 minute limit; delete the folder. Same error twice: stop and report.

## Build
1. `SettingsWindow.BuildRail` and the `_rail` StackPanel become one `SettingsSidebar` (width 214 column as today), built once per window build (not per page change): titles and icons from `Sections`; `Changed` runs today's click logic (clear search text, `RebuildWithFocus(...)`, `Show(target)`); `Selected = -1` while search results show; `Show` sets `Selected` (no animation call needed beyond the library's own). `IdentifyFocus`/`RebuildWithFocus` focus restoring uses `sidebar.Buttons`. `Compact` follows window width under `SettingsTokens.CompactBelow` (window `SizeChanged`). Selected row no longer bold. Keep the automation names (`<name> settings`) and the dev-preview "Control preview" button below the sidebar.
2. Page change: `Show(..., animate)` uses `PageTransition.Show(host, page)`; `_scroll.Content` becomes a persistent host `Border` (add one field) so the scroller keeps working (`_scroll.Offset`, `keepScroll`, smooth scroll). `animate == false` (search clear, restyle) stays instant. The old inline 10 px rise code and the `MotionTokens.SettingsPage` use are deleted; if `MotionTokens.SettingsPage` becomes unused, delete it and fix selftests that name it. Reduce motion: the rise snaps, the fade stays (library does this).
3. `HelpOverlay`: `Kit.PanelHeader` becomes `SettingsHeader.Make(p, title, close)`, `Kit.Section` becomes `SettingsSection.Make(p, text)`; delete `Kit.PanelHeader` and `Kit.Section` and the stale `/// Draws a registered icon...` orphan summary above `Kit` if it has no member. Fix selftests that name them.
4. Chrome size: nothing new hard-codes 32 or 40.
5. Add checks (extend `Controls.Settings.Window.cs` or a new `Controls.Settings.Wiring.cs`, <= 400 lines, registered through `Contracts.cs`): a built `SettingsWindow` has one `SettingsSidebar` whose selected index follows `Show`; search results set it to -1; `_scroll.Content` is the persistent host; page host child changes on section switch and its opacity ends at 1; no `BuildRail`, `Kit.Section`, `Kit.PanelHeader` text remains in `product/`. Prove one fails when broken.
6. `tools/size-exceptions.tsv`: update `SettingsWindow.cs` and `Kit.cs` line counts if needed.
7. Do not touch `Icons.cs` (run 5) or the library files except to fix a defect you can prove (say so in the report).

## Done means
Build 0 warnings; `--selftest` ends `SELFTEST PASS` except the design-dump hash line (report the new value); report `.coord/reports/A40f-settings-kit-b4.md`: files, anything not verified (focus restore and animation need a dev-copy hand test).
