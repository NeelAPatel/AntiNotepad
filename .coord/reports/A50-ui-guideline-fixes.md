# A50-ui-guideline-fixes report

## 1 Summary
The four checklist points are built. Marks draw 1 thick, pointer presses fade over 83 ms, disabled menu and list
rows fade whole to 50%, and each gap between Settings sidebar rows belongs to the row above. The gate passes.
Looks and feel are not checked; they wait for the hand test.

## 2 Change list
| File | What | Plan line |
|---|---|---|
| `Theme/Marks.cs` | stroke 1.5 to 1 | After 1 |
| `UI/Controls/Toggles/{SegmentedControl,ChipGroup,UiToggle}.cs` | press fades; capture loss ends the press | After 2 |
| `UI/Controls/Inputs/{NumberField,TextField,SliderField}.cs` | same | After 2 |
| `UI/Controls/Lists/ChoiceField.cs` | dropdown press and release fade from the value on screen | After 2 |
| `UI/Controls/Lists/{ListRow,RowPaint,RowHighlight}.cs` | whole-row disabled fade, enabled colors kept | After 3 |
| `UI/Controls/Menus/MenuSkin.cs` | same; stock theme's disabled colors overridden | After 3 |
| `Theme/{ListTokens,MenuTokens}.cs` | unused dim tokens removed | After 3 |
| `UI/Controls/Settings/SettingsSidebar.cs` | gap moved inside the row above | After 4 |
| `SelfTest/*`, `docs/ui-checklist.md`, `docs/design-contract.md` | scenarios, contract rows, design hash, notes | After 5 |

## 3 Behavior changes
- The four above. Sidebar faces and the selection bar stay where they were.
- A slider dot returns to rest when the pointer leaves during a drag, and to pressed when it comes back.

## 4 Out-of-scope files
`SelfTest/Design.cs` (design hash) and `UI/Controls/Lists/RowHighlight.cs` (disabled rows) were added to the card's
file list during the build. Both serve the four points.

## 5 Plan deviations
- The item chat finished the selftests and three small product fixes itself (user, 2026-12-30: "You finish them"):
  Codex could not build in its sandbox and stopped partway on each run.
- Codex ran the build in parts. S1-S4 were shown failing after the product code, not before it: the finished tests
  were run against the old app.

## 6 Contracts
Updated `list-menu-hover-timing`. Added `shared-mark-stroke`, `press-frame-fades`, `disabled-row-opacity`,
`sidebar-gap-hit`.

## 7 Lens review
Codex review (Terra medium): fix needed, no behavior bug found. Three test gaps, fixed once by the item chat: presses
now use real pointer press and release events, the sidebar gap click goes through the pointer, and the menu shortcut
text is asserted to exist. Disabling a control mid-press is not tested.

Re-review: rework, one test gap (the release check passed with a release handler removed). Fixed: a release must now
animate back to rest; with each release handler broken on purpose, the check named all six controls.

## 8 Checks run
- Gate: pass (build 0 warnings; 127 contract rows, 125 pass, 1 manual, 1 deferred; format, scope, tokens).
- New tests on the old app: fail for marks, press, disabled rows and sidebar gap. On this branch: pass.
- `visual-rail` (sidebar exit fade) failed once in one gate run and passed on rerun. It also fails on unchanged dev.

| Checklist line | Result | Evidence |
|---|---|---|
| 4 marks 1 thick | pass for shared marks; editor marks stay thicker; look not checked | `shared-mark-stroke` |
| 7 no dead gap | pass | `sidebar-gap-hit`, normal and compact |
| 12 keyboard and pointer look the same | fail, unchanged here | keyboard presses show no pressed look, unchanged |
| 15 disabled 50% on the whole row | pass (values), look not checked | `disabled-row-opacity` |
| 19 press fades 83 ms | pass (values), feel not checked | `press-frame-fades` |
| 20 animations continue from where they are | pass for the changed presses, others not checked | `press-frame-fades` |
| 22 strength in the color, not opacity | fail, unchanged here | number and clear-button washes |

Lookups: none found in the Codex logs.

Card questions:
- Did Codex's report list each applicable line with evidence? No. The build report marked every line not checked.
- Did the reviewer test those claims? Yes, by reading the tests; it did not build or run them.
- Did Codex use the "Read first" links and lookups on allowed sites? No lookups found in its logs.
- Visual misses at the hand test: none reported (user: "Looks right").

Other checklist gaps, reported and not fixed: search result cards show no press wash (19); some washes set strength
with brush opacity (22); most hover and press follows pointer events only (12); editor ticks and fold chevrons are
drawn thicker than 1; the app's own shortcut-text color in menus never applies, the stock color wins.

## 9 Hand checks
1. Ticks and chevrons (menu, submenu, dropdown, stepper, Settings row) look thinner and still read clearly.
2. Press a dropdown, segment, chip, toggle, stepper, clear button and slider: soft press, nothing sticks.
3. Disabled menu and list rows look evenly faded, with no hover.
4. Run the pointer down the Settings sidebar: no dead spot, nothing has moved.
