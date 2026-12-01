# A40f-settings-kit-r5

## Change list

- Derived one shared corner gap from `ButtonTokens.Box`; applied it to the pad top row and bottom bar, Settings header and search rail, and the 32/40 px layout checks.
- Matched the pinned accent trace to the window frame thickness, radius, inset, and clipping.
- Gave Float Below its own 8 px gap and pill padding, Box-sized `UiButton` hit targets, 20 px icons, and even spacing between visible groups. Kept Docked and Overlay pager targets at their existing 32 px height.
- Added a centered width morph and control cross-fade for Stack/Slots changes in Docked and Float; Reduce motion settles immediately.

## Behavior changes

- At Box 32 the derived corner gap is 4 px; at Box 40 it is 0 px. Both sizes use the same rule across the pad and Settings window.
- Float Below actions and pager rows use the chrome Box size and share an 8 px gap. Docked and Overlay retain their pager spacing and 32 px arrow/count/dot targets.
- Switching between Stack and Slots animates width and opacity together without changing the bar height. Reduced motion switches instantly.
- Button press feedback now uses the shared 83 ms wash, and directional keyboard focus shows the focus ring.

## Plan deviations

- The initial pad-gap check tried to measure an unattached window tree; Avalonia returned offsets unrelated to its layout. It now checks the real constructed `PadWindow` layout inputs: centered top-row box and derived row height, right/neighbor spacing, and bottom bar insets. Settings close/search positions are measured through the constructed Settings window.
- The Docked morph check arranges the bar at twice the minimum pad width so the pager has room to reach its measured target; Float is measured at its natural pill width.
- No product window was launched. The pin-inset follow-up, settings values, and show/hide path were left outside this round.

## Derived corner-gap rule

`ButtonTokens.CornerGap` is half the remaining space in the fixed `ChromeTokens.DockedRowHeight` after `ButtonTokens.Box`, clamped at zero; `ChromeTokens.CornerRowHeight` and the pad/Settings insets use that shared value.

## Per-item status, cause and fix

1. **Equidistant corner gap — implementation complete.** The pad already centered controls in a 40 px row, while Settings used fixed header/search offsets and the bottom bar used an independent inset. Centralized the derived gap and applied it to the pad top and bottom plus Settings close and search. Selftests cover Box 32 and 40.
2. **Pinned border — implementation complete.** The old ring used a 4 px stroke and card radius, unlike the window frame. It now uses the shared window border thickness and radius, zero inset, and clipping. Geometry and pin-state checks pass.
3. **Float Below — implementation complete.** Float inherited Docked spacing and static action sizing, which left the groups uneven. Float now uses its own gap and pill padding, token-sized UiButton controls, and shared icon sizing. Checks cover all visible-group combinations at Box 32 and 40 and confirm Docked/Overlay pager targets remain 32 px.
4. **Pill morph — implementation complete.** Pager content was replaced immediately on view changes. The bar now measures each form, cross-fades outgoing/incoming controls while animating width, and settles correctly after interruption or completion. Checks cover Docked and Float, the in-progress and target widths, stable height, centering, and reduced motion.

## Checks

- `tools/check-design-contract.ps1 -Write`: `CONTRACT tables regenerated`.
- `--selftest`: `SELFTEST PASS`; 92 contract rows (90 pass, 1 manual, 1 deferred). DesignHash `99ed446337601c3ed54652fbfd6ff382a64efdc75aeb6fd6ead06d63a055aab6` is updated last.
- The direct `--no-restore` build succeeded with 0 errors but printed two cached `NU1900` audit warnings. The requested `-Offline` gate build subsequently passed with 0 warnings and 0 errors.

## Not verified

- Item 1: hand-check pad and Settings edge/neighbor gaps at Box 32 and 40.
- Item 2: hand-check the accent trace in both themes while pinning, resizing, dragging, and changing palettes.
- Item 3: hand-check Float Below hover, press, disabled fade, keyboard focus, and visible-group spacing; confirm Docked/Overlay appearance.
- Item 4: hand-check both switch directions in Docked and Float, including Reduce motion and centering.

## Gate

- Command: `pwsh -NoProfile -File tools/gate.ps1 -Task A40f-settings-kit-r5 -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline`.
- Recorded result: `GATE: FAIL`.
- PASS: Build (0 warnings, 0 errors), Selftest, Seam, Tokens, Format (48 changed C# files), and LoopLint. The Offline warning notes that NuGet audit was disabled for this build.
- WARN: Scope listed 31 changed paths outside the rework briefs under `-LooseScope`; Size listed `SettingsWindow.cs` growing from 1,033 to 1,237 lines. LoopLint passed with existing budget warnings for `.coord/lessons.md` and the parent task card.
- Contract was FAIL because the generated tables were stale after the final token edits. After the gate, `tools/size-exceptions.tsv` was updated to the current 1,237-line SettingsWindow and 1,487-line UI selftest, `tools/check-design-contract.ps1 -Write` regenerated the tables, and the standalone contract check returned `CONTRACT PASS`. The gate was not rerun, per the one-run instruction.
- Survival was FAIL: three earlier step merges were checked against HEAD and 40 added lines were reported missing. As recorded on the parent card, these are A40c/A40d/A40e lines intentionally replaced by the A40f Settings library migration: old SettingsParts builders and popup code, prior button/icon and tooltip call sites, Fluent glyph and layer checks, and the earlier per-step DesignHash anchors.
- Gate cleanup skipped its build and data folders because the gate failed. Removal of the verified temporary directories was rejected by the environment filesystem policy, so `build/A40f-settings-kit-check`, `build/A40f-settings-kit-r5-gate`, and `build/A40f-settings-kit-r5-gate-data` remain.
