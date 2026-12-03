# A40k-settings-rail-align: Settings rail search box and Control preview button share the sidebar item edges

Tier: Low (proposed) · Settings rail layout only, no pad chrome, no show/hide change
State: accepted
Branch: `refactor/A40k-settings-rail-align` in `.claude/worktrees/refactor/A40k-settings-rail-align` (off `refactor/A40-ui-library` at 12938139; merges back `--no-ff`)
Overrides: none
Director: A40-ui-library manager local_0e06edbe-a976-4d6f-bbef-dce84b52efb1

## Request
From the A40i lab check (user, 2026-12-02): in the Settings sidebar the search box (24-229 px on screen) and the Control preview button (32-155 px) do not share the sidebar items' edges (41-211 px) at 32 px chrome. Make the three share one left and one right edge, per the lab, at 32 px chrome. Leave the 40 px chrome experiment alone (user: "leave 40px for now in experimental. its a low priority"); no pad bar fixes here. Fix before A40 merges to dev.

## Findings
- **Where the edges come from** (`UI/SettingsWindow.cs` Build, rail column 214 wide):
  - `railHost` margin is `ButtonTokens.CornerGap` on each side. CornerGap = (DockedRowHeight 40 − Box) / 2, so 4 at 32 px chrome and 0 at 40 px.
  - Search box (`TextField`) fills `railHost`: 4 to 210 in the column.
  - `railItems` margin is `Space.M − CornerGap`, which cancels CornerGap, so its content starts at 12 at both chrome sizes.
  - Sidebar list margin inside `SettingsSidebar` is `Space.S + Space.Nudge` (10, lab value): items 22 to 192 (170 wide).
  - Control preview `TextButton` sits in `railItems`, left aligned and content sized: starts at 12.
- **Measured numbers match the code.** The A40i screenshot sits about 20 px right of the column: search 24-229 ≈ 4-210, items 41-211 ≈ 22-192, button 32-155 ≈ 12-136.
- **The lab has no search box or button in its sidebar.** Lab `SettingsLab.Window` is a 200 column holding only `SettingsSidebar`, whose list inset is `Space.S + Space.Nudge` (lab `Proposed/SettingsKit.cs`). So the lab defines the item edges; the search box and button align to those. No lab search constant exists.
- **Product vs lab column, noted, not fixed:** product items sit 22 in from a 214 column; lab items sit 10 in from a 200 column. Matching that is a separate call; not in this item.
- **40 px side effect:** at 40 px, CornerGap is 0, so today the search box spans the full column there too. Deriving the search inset from the same chain as the items aligns the Settings rail at 40 px as well. That is Settings only, not the pad bars, so it stays inside "leave 40 px as is".
- **Selftest reach:** the button exists only when `_devControls && ControlsPreview.IsAvailable`; `IsAvailable` is `IsDevSlot`, likely false in the selftest process. The test needs a small testing override to build the button.
- **A40j-hover-exit-fade overlap:** no commits on its branch yet. It works in `UI/Motion` and paint helpers; this item touches neither. If it later touches `SettingsWindow.cs`, whichever lands second rebases.

## Plan
- **Data shape:** one named value, `SettingsTokens.SidebarInset = Space.S + Space.Nudge` (the lab's list inset). `SettingsSidebar` uses it in place of the inline sum.
- **Search box:** give it a horizontal margin so its edges land on the items' edges at any chrome size: left/right inset = `Space.M − CornerGap + SidebarInset` inside `railHost` (18 at 32 px, 22 at 40 px). Derived from the same chain, never a literal 18.
- **Control preview button:** `HorizontalAlignment = Stretch` with horizontal margin `SidebarInset` inside `railItems`, so it spans the item edges; label stays centered as text buttons do today.
- **Must not change:** sidebar item position, vertical spacing, pad chrome, show/hide, other Settings pages.
- **Selftest (behavior, not margins):** new contract row `settings-rail-edges` in `SelfTest/Contracts.cs`, check in `SelfTest/Controls.Settings.Window.cs`. Build the real `SettingsWindow` at Box 32 with the preview forced available, lay it out, translate the search field face, one sidebar item face and the button to window coordinates, assert left and right match within 0.5 px, and print the numbers. Repeat at Box 40 as a report line (not a fail) so the side effect is visible.
- **Testing override:** `ControlsPreview` gets an internal testing switch (same pattern as `Anim.FrameDriverForTesting`) so the selftest builds the button; restored after.
- **Builder:** Codex, one short run (`A40k-settings-rail-align-b1`), role terra. Claude runs build, selftest, gate and DesignHash, commits.
- **Commits (each builds + selftest):** 1 card; 2 fix + selftest row together (row passes with the fix).
- **Speed:** not needed (Settings only, no pad chrome).
- **Test plan:** build 0 warnings; `--selftest` with the new row's numbers on this card; gate `tools/gate.ps1 -Task A40k-settings-rail-align -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` (Survival reasons under Check).
- **Hand test (user):** dev copy from this worktree, 32 px chrome: open Settings; search box, sidebar items and Control preview button share both edges; type in search and clear it; click Control preview. Optional: glance at 40 px.

## Approve
Approved by the user, 2026-12-02, as written (button stretches to the item edges).

## Files
- `.coord/reports/A40k-settings-rail-align-b1.md`
- `.coord/tasks/A40k-settings-rail-align-b1.md`
- `.coord/tasks/A40k-settings-rail-align.md`
- `docs/design-contract.md`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.Rail.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.Window.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `product/AntiNotepad/Theme/SettingsTokens.cs`
- `product/AntiNotepad/UI/Controls/ControlsPreview.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsSidebar.cs`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `tools/size-exceptions.tsv`

## Check
- Gate `-LooseScope -Umbrella -Offline`: build 0 warnings, selftest (98 rows, 96 pass, 1 manual, 1 deferred), seam, tokens, contract, format, scope, size PASS. Survival FAIL, expected: the same 67 lines already missing at the branch base (earlier children replaced them); none are this child's.
- This child's survival reasons: none new. `DesignHash` changes with the rail margins; the `settings-corner-gap` row now checks only the vertical gap, since the search box's horizontal inset is now the item edge.
- Measured (selftest `settings-rail-edges`, real SettingsWindow, window coordinates): 32 px chrome: search 22-192, item 22-192, button 22-192; 40 px chrome: search 22-192, item 22-192, button 22-192.
- Verdict: accepted.
- Claude review of Codex b1: dropped unrelated blank-line deletions and a worktree STATUS edit; raised the `SettingsWindow.cs` size cap 1237 -> 1243 (as A40f and A40g did; A39c splits it); moved the new check to `SelfTest/Controls.Settings.Rail.cs` so `Controls.Settings.Window.cs` stays under 600.

## Hand test
User, 2026-12-02: red dev copy at 32 px; search box, sidebar items and Control preview button share both edges (screenshot). Passed.
