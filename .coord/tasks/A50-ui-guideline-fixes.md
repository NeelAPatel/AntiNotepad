# A50-ui-guideline-fixes: make four controls follow the UI checklist

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it.

Tier: Medium · shared-controls
State: accepted
Branch: `fix/A50-ui-guideline-fixes` in `.claude/worktrees/fix/A50-ui-guideline-fixes`
Overrides: lab waived for this item (user, 2026-12-30: "For this item only: I waive the lab.")
Planned on: c4192c09117b27e9098a9d5c9b8af2408a9d9dbd
Director: Master 9 local_504091a6-02cc-4d97-b03e-4a4cd88d9495

## Request
- **Your words:** (2026-12-30, in the pstack chat) "Once we're done, I want Master 9 to take charge and update the UI immediately with this new set of guidelines and rules we have made just now. We'll consider it a test for whatever changes we have made with this chat." Then "okay split." (hover helper moved out). Then in the Master 9 chat: "Build it".
- **Change:** the four points below, found by reading code only; Findings confirms each.
  1. Checks and chevrons are drawn 1.5 thick (`product/AntiNotepad/Theme/Marks.cs`); target 1 (`docs/ui-checklist.md` 4).
  2. Dropdowns, chips, segmented controls and some others press instantly; target an 83 ms fade in and out (19).
  3. Disabled menu and list rows use dim colors; target 50% opacity on the whole row (15).
  4. 2 px dead gap between Settings sidebar rows; the space belongs inside the row (7).
- **Keep:** layout, behavior and show speed.
- **Like:** `docs/ui-checklist.md` lines 4, 7, 15, 19.
- **Never:** touch the installed copy; change anything outside the four points without the user's yes.
- **You will see:** thinner checks and chevrons; a soft press; evenly faded disabled rows; no dead spot between sidebar rows.
- **Not in this item:** the shared hover helper (`idea: hover-helper`). Other checklist gaps are reported, not fixed; the user decides what joins.

Also in Findings: go through the rest of `docs/ui-checklist.md` and report other gaps. After the build, update the "until an approved item changes it" notes in `docs/ui-checklist.md` lines 4 and 19 and in `docs/design-contract.md`.

This item also tests the new checklist and lookup setup. Record on the card:
- Did Codex's report list each applicable checklist item as pass, fail or not checked, with evidence?
- Did the reviewer test those claims?
- Did Codex use the "Read first" links and its own doc lookups, and did they stay on the allowed sites?
- How many visual misses reached the hand test, and was each on the checklist, unclear, or missing from it?

## Children
None.

## Findings
- **Kind and why:** polish; first real test of `docs/ui-checklist.md` (user, 2026-12-30).
- **Now** (read from code, not seen in the app):
  - Marks: `Marks.Stroke` = 1.5 (`product/AntiNotepad/Theme/Marks.cs:11`), used by row and menu ticks, submenu, dropdown, number and Settings row chevrons. A selftest pins 1.5 (`product/AntiNotepad/SelfTest/Controls.Toggles.cs:35`).
  - Pointer press is instant in: dropdown face (both down and up), segmented, chips, toggle (wash and knob), number steppers, text-field clear button, slider dot (down). Menus, list rows, buttons, sidebar, tabs, Settings rows and toast already fade. Contract `list-menu-hover-timing` promises the instant dropdown press and must change.
  - Disabled rows: menu rows (`product/AntiNotepad/UI/Controls/Menus/MenuSkin.cs:58`, muted color at .62) and list rows (`product/AntiNotepad/UI/Controls/Lists/RowPaint.cs:34`, `product/AntiNotepad/UI/Controls/Lists/ListRow.cs:82`) dim by color. Fields, toggles, buttons, tabs, Settings rows, hero cells already use 50%% opacity.
  - Sidebar: `StackPanel.Spacing = SidebarGap` (2) leaves 2 px between each pair of rows that belongs to no button.
  - Not point 1: the editor draws its own checkbox ticks (1.9) and fold chevrons (1.6), not through `Marks`. Keyboard presses show no instant look, so point 2 is pointer presses only.
- **Where / Risk:** riskiest is the sidebar: the row layers have no background, so a gap moved inside the button is still dead unless the layer grid is transparent-filled. Disabled menu rows can end up dimmed twice (Fluent's own disabled color plus opacity).
- **Source:** own scout; Codex Plan review also sweeps callers and the other checklist lines.
- **Other checklist gaps (reported, not fixed):** search result cards show no press wash (19); some washes put strength in brush `Opacity` (22: number and text-field washes, segmented preview, search cards); most hover/press follows pointer events only (12, hover-helper). Lines not listed here: not checked.

## Plan
- **Current:**
  1. A check or chevron draws 1.5 px thick.
  2. Pressing a dropdown, segment, chip, toggle, stepper, clear button or slider jumps to the pressed look.
  3. A disabled menu or list row swaps to dim colors.
  4. A click in the 2 px between sidebar rows does nothing.
  5. -- Finish --
- **After:** thinner marks, soft press, evenly faded disabled rows, no dead spot in the sidebar.
  - 1. `Marks.Stroke` is 1; every user of it follows. Editor ticks and fold chevrons do not change.
  - 2. The controls in Current 2 fade the pointer press in and out over `MotionTokens.HoverWash`, continuing from the value on screen (dropdown release too).
  - 3. Disabled menu and list rows keep their enabled colors and fade whole to `Paint.DisabledIcon` over `MotionTokens.PillFade`, with no hover; dim tokens left with no caller are removed (`DisabledFill` stays: the dropdown uses it).
  - 4. Every sidebar row but the last takes the 2 px below its face inside its button, so faces, list height and the selection bar stay exactly where they are, and each gap hit-tests to the row above.
  - 5. Selftests and contract rows match (including the 1.5 check in `product/AntiNotepad/SelfTest/Controls.Toggles.cs`, the disabled list-row opacity 1 check in `product/AntiNotepad/SelfTest/Controls.Lists.cs` and contract `list-menu-hover-timing`); the 1.5 and instant-press notes in `docs/ui-checklist.md` and `docs/design-contract.md` are updated, and the token table regenerated.
- **Pstack:** how = own scout plus Codex Plan review (interrogate). tdd: scenarios fail first. Lab skipped only if the user waives it. Architect, reframe, in-your-own-words skipped: four named fixes, no new structure.
- **Assess:** None.
- **Expected time:** a few hours, then the user's hand test.
- **Must not change:** layout, sizes, colors of enabled states, hover timing, keyboard behavior, show/hide speed, ForcePreview states.
- **Scope questions:** None.
- **Failure rules:**
  - A press must not stick after release or drag-away, and a quick click must not jump.
  - Stepper hold-repeat and slider dragging still react at once; only the look fades.
  - A disabled row is not dimmed twice and gets no hover or press wash.
  - No sidebar face or the selection bar moves.
- **Scenarios:** (written first, shown failing)
  - S1 marks: list tick, menu tick, submenu chevron, dropdown chevron, stepper chevron and Settings row chevron, as built, have stroke 1.
  - S2 press: for each control in Current 2, with reduced motion off and a captured `Anim.FrameDriverForTesting` (pattern: `product/AntiNotepad/SelfTest/Startup.cs:37`; restore both), a mid frame is strictly between rest and pressed and the last frame is pressed. Release mid-fade continues from the value on screen. Pointer exit or capture loss while pressed ends without the pressed look. Stepper value changes at the press; slider value follows the pointer at once. ForcePreview final states are unchanged.
  - S2 also proves each press animation is asked to run for `MotionTokens.HoverWash` (83), by a test hook that records the duration or a source check.
  - S3 disabled: an attached, styled menu row and list row, disabled directly and by a parent, settle at row opacity .5 with label, secondary, check and shortcut colors equal to enabled, and no hover wash; re-enabled they return to 1. A mid frame on disable and on re-enable is between 1 and .5, the duration is `MotionTokens.PillFade` (160), and no template child adds its own dimming.
  - S4 sidebar: in the real Settings window, normal and compact, a hit test in every gap lands in the row button above and a click there selects it; face and selection bar positions equal today's; the `visual-rail` gap check measures face spacing, and button bounds touch.
- **Test plan:** S1-S4 as selftests with `CONTRACTS` rows. Hand checks: chevrons and ticks look thinner; press each control in After 2; open the preview's disabled rows; sweep the pointer down the sidebar.
- **Gates:** Build (0 warnings), Selftest, Contract table, design tokens, file bounds (the gate script).
- **Run table:** one Approve yes covers every row.
  | Run | Model:effort | Notes |
  |---|---|---|
  | Plan review, read-only | terra:medium | checks Findings, callers, other checklist lines |
  | Build | terra:medium | with lens review |
  | Fix (max 2) | terra:medium | only if needed |
  | Review | terra:medium | tests the checklist claims |
- **Needs from you:** the approval line (lab, Approve, model and effort, Computer Use); hand test.

## Files
Codex:
- `product/AntiNotepad/Theme/Marks.cs`
- `product/AntiNotepad/Theme/ListTokens.cs`
- `product/AntiNotepad/Theme/MenuTokens.cs`
- `product/AntiNotepad/UI/Controls/Lists/ChoiceField.cs`
- `product/AntiNotepad/UI/Controls/Lists/ListRow.cs`
- `product/AntiNotepad/UI/Controls/Lists/RowPaint.cs`
- `product/AntiNotepad/UI/Controls/Lists/RowHighlight.cs`
- `product/AntiNotepad/UI/Controls/Menus/MenuSkin.cs`
- `product/AntiNotepad/UI/Controls/Toggles/SegmentedControl.cs`
- `product/AntiNotepad/UI/Controls/Toggles/ChipGroup.cs`
- `product/AntiNotepad/UI/Controls/Toggles/UiToggle.cs`
- `product/AntiNotepad/UI/Controls/Inputs/NumberField.cs`
- `product/AntiNotepad/UI/Controls/Inputs/TextField.cs`
- `product/AntiNotepad/UI/Controls/Inputs/SliderField.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsSidebar.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `product/AntiNotepad/SelfTest/Controls.Toggles.cs`
- `product/AntiNotepad/SelfTest/Controls.Inputs.cs`
- `product/AntiNotepad/SelfTest/Controls.Lists.cs`
- `product/AntiNotepad/SelfTest/Controls.Menus.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.Rail.cs`
- `product/AntiNotepad/SelfTest/Visual.Rail.cs`
- `docs/ui-checklist.md`
- `docs/design-contract.md`

## Contracts
- Update `list-menu-hover-timing` (dropdown press now fades).
- Keep `control-disabled-opacity`, `lists-disabled-opacity`, `shared-control-hover`, `visual-rail`, `settings-sidebar-navigation`, `settings-rail-edges`.
- Add one row each for mark stroke, press fade, disabled row opacity, sidebar gap.

## Approve
2026-12-30, in the item chat: "Approve."
Earlier line, same day: "For this item only: I waive the lab. If the plan covers only the four fixes on the A50 card and passes the card check and Codex plan review, that is my Approve. Codex Terra medium for Findings, plan review, build and review. No Computer Use. Leave it ready for my hand test."

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 5: write S1-S4 and show them failing | `AntiNotepad.exe --selftest` from `build/A50-ui-guideline-fixes-check` prints a FAIL line per scenario |
| 1 | A | 2 | terra:medium | After 1, 4: marks and sidebar gap | S1 and S4 print PASS |
| 1 | A | 3 | terra:medium | After 2: press fades | S2 prints PASS |
| 1 | A | 4 | terra:medium | After 3: disabled rows | S3 prints PASS |
| 1 | A | 5 | terra:medium | After 5: contracts, docs, gate | `pwsh -NoProfile -File tools/gate.ps1 -Task A50-ui-guideline-fixes -Offline` passes and `SELFTEST PASS` |

## For Codex
Role: terra (`docs/agents.md`), because this is a bounded build across shared controls. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- **Read first:** `docs/ui-checklist.md` lines 4, 7, 15, 19, 20, 22; `.claude/rules/coding.md`; `.coord/lessons.md`; the press code to copy in `product/AntiNotepad/UI/Controls/Toggles/SegmentedControl.cs` (`SetWash`); Avalonia at the version in the project file (transitions, pseudoclasses, hit testing of panels without a background): https://docs.avaloniaui.net/ . Look up details yourself with Context7 or web search; never put project code or personal details in a search.
- **Visible change:** in the report's "Checks run", list each checklist line that applies as `pass`, `fail` or `not checked`, with evidence. Never pass a look or feel from code alone. Name the lookups you made and their sites.
- Build exactly the After lines for the Files above; no drive-by changes. If the Findings are wrong, stop and report that.
- Build into `build/A50-ui-guideline-fixes-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A50-ui-guideline-fixes -Offline`.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or this card. Offline checks only. Run no git yourself; scripts may run read-only git.
- Done means: S1-S4 exist and pass, build 0 warnings, `SELFTEST PASS`, gate passes.
- Finish all five steps in this run. Stopping to report what is left is not done; hand back early only for a stop condition below, and name it. A doc lookup that cannot confirm the exact version is not a stop: check the behavior against the code and the package here.
- **No builds in your sandbox** (compiler pipe denied, MSB3883, seen twice on 2026-12-30): do not run dotnet, the selftest or the gate. The item chat runs them outside and returns failures. Write the S1-S4 scenarios and all product, contract and doc changes in this run, check them by reading against the package and source, and report the checks as "not run". This is not a stop condition. A [STEP n DONE] means the code for that step is written.
- Stop if Findings or plan are wrong, a scenario cannot run offline, out-of-scope changes are needed, or a third major fix is needed.
- Order: scenarios failing, build, scenarios and gate, one lens review, fix proven majors (max 2), rerun, report. Post [STEP n START] and [STEP n DONE] as separate short updates.

Report `.coord/reports/A50-ui-guideline-fixes.md`, short: 1 Summary; 2 Change list (`file:lines | what | Plan line`); 3 Behavior changes; 4 Out-of-scope files; 5 Plan deviations; 6 Contracts; 7 Lens review; 8 Checks run; 9 Hand checks for the user.

## Check
- Gate passes; report `.coord/reports/A50-ui-guideline-fixes.md`.
- Verdict: accepted.
- Codex review: two rounds of test-only findings, both fixed by the item chat (user, 2026-12-30: "You finish them"); third run VERDICT: accept.
- Branch folded into one commit before Merge (director, /merge-task step 0); gate and merge check re-run at the new tip.
- Codex use check:

- Checklist claims: Codex's build report gave none with evidence; the reviewer judged them by reading the tests.
- Lookups: none found in the logs.

## Hand test
Passed, 2026-12-30, user: "Looks right" (red dev copy, checks in report section 9).
Visual misses reported at the hand test: none.
