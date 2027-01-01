# A51-hover-helper: one shared way to decide hover, press and disabled

Tier: Medium · shared control behavior
State: building
Branch: `refactor/A51-hover-helper` in `.claude/worktrees/refactor/A51-hover-helper` (created at Approve)
Overrides: none
Director: Master 9 · LPv6.1.0 · push-triage local_504091a6-02cc-4d97-b03e-4a4cd88d9495
Planned on: 59dd537ba3424ce2399ee7e5e4f1a27b3f4411be

## Request
Follow `docs/planning.md`; mark guesses and retain the user's words.
- **Your words (2026-12-30):** "okay split" (hover helper moved out of A50-ui-guideline-fixes). **(2026-12-31):** "every control has its own directions for how hovers should work for that specific control. by typica fluent design standard, some controls and motions such as connected animations (we dont use that right now) have differnt timings and phases along its hovering/animation timeline."; "Take both. When you kick off hover-helper ticket, ensure pstack is part of it."
- **Change:** one shared helper decides each control's state (rest, hover, pressed, disabled). Each control keeps drawing its own look and may keep its own timing.
- **Settled (user took both, 2026-12-31):** only buttons have `IsPressed`, so the helper tracks press itself (press, release, lost capture) for rows, text field, dropdown and slider, and uses `IsEffectivelyEnabled`. The check against hand-made hover wiring is added first, with a list of today's files that only shrinks; the toast pause timer is a permanent exception.
- **Keep:** looks and design hash, 83 ms press and hover fade, disabled state, selected plus hover, keyboard focus ring, press-and-hold on number buttons, slider dragging.
- **Like:** `docs/ui-checklist.md` 11-15 and 19-20; `UI/Controls/Buttons/RowButton.cs` already follows properties.
- **Never:** change a look; touch real notes; weaken a check.
- **You will see:** (guess) dragging off a button and releasing leaves no highlight, in light and dark; the new tests pass, each seen failing with the behavior broken.
- **Over time:** 83 ms in and out; reversing halfway continues from where it is.
- **Not in this item:** `Editor/` hover, the pad's bar reveal, the toast pause timer, `checklist-gaps` look changes.
- **Source:** the "1. hover-helper" section (S2-S6 and "Settled") of `.coord/research/advisor-ticket-review-2026-12-31.md`. Advice, not an approved plan; check its claims in Findings.

## Findings
- **Kind:** bug fix (toast) plus refactor. **Tier:** Medium.
- **Bug, shown headless on 59dd537b:** the toast action button (`product/AntiNotepad/UI/Controls/Dialogs/Toast.cs`, `Cell`) stays at the pressed shade after press, drag off, release, and shows only hover while held. Likely cause: `Wash()` runs in tunnel handlers, before `IsPressed` updates.
- **Not stuck:** shared button, row button (all four cases); toast after hide, capture taken, remove and add. Native capture, hiding and on-screen motion are untested.
- **Others (from code, not run):** each wires its own events and handles lost capture. Self-tests raise these events directly and read private paint methods and fields.
- **Source:** `.coord/reports/A51-hover-helper-findings-run2.md`, `A51-hover-helper-repro-audit.md`, `A51-hover-helper-probe.txt`.

## Interview
- **Toast pressed shade (user, 2026-12-31):** "show pressed shade."
- **Preview (user, 2026-12-31):** "Have codex build a localhost preview..."; then "Looks right" on `tools/playground/a51-hover-lab.html`.

## Plan
- **Current:**
  1. Each control wires its own pointer events and decides its own state.
  2. Toast action: held shows hover; drag off and release leaves the pressed shade.
  3. -- Finish --
- **After:** one helper decides rest, hover, pressed and disabled; the toast clears after a drag off.
  - 1. A guard test fails on new hover wiring under `UI/Controls`: it lists each permitted site by file and source line, fails on an unlisted line and on a listed line that is gone, so the list only shrinks. The two toast pause lines are permanent entries. A same-count swap must fail.
  - 2. Toast action shows the pressed shade while held and clears on drag off, in light and dark.
  - 3. New `UI/Controls/PointerState.cs` reports the state from pointer events, `IsPointerOver`, `IsPressed` (tracked by itself where a control has none) and `IsEffectivelyEnabled`. It reports on every event it hears, even if the state looks unchanged, and an exit or capture-loss event means off even when the property did not change (existing self-tests raise bare events).
  - 4. Shared button, row button, toast, toggle, segmented, chips, text field and clear, number stepper, slider, dropdown and rows use it. Each keeps its own paint, method names and timing.
  - 5. Headless pointer tests per moved control: release, drag off, capture loss, removal, parent disable, and where they apply keyboard press, hold-to-repeat and its stop, slider drag, selected plus hover, forced preview, mid-fade reversal. Plus one real pad journey (delete, press Undo, drag off); shared setup moves out of `DeleteUndoJourney`.
- **Pstack:** how, tdd (toast), interrogate (Plan review), architect shapes in Findings. Skipped: why, reframe (nothing unclear).
- **Assess:** None. **Expected time:** under an hour of build and check, plus your hand test (guess).
- **Must not change:** looks except After 2, design hash, 83 ms hover and press, 160 ms disabled, focus ring, selected plus hover, forced preview states, keyboard press, hold-to-repeat, slider drag, toast pause, existing checks.
- **Scope questions:** None.
- **Failure rules:**
  - A press or highlight stays after release, lost capture, removal or disable: it must clear.
  - Hold-to-repeat, slider drag or keyboard press stops working: they stay in their control.
  - An existing self-test goes red: fix the product code, never the check.
- **Scenarios:** the pad journey and the toast test fail on today's code, then pass. Each other control's test is shown failing with that control's behavior deliberately broken, then passing.
- **Test plan:** xUnit tests above; a `CONTRACTS` row `toast-press-clears` with a self-test. Hand check: drag off toast Undo and a few buttons in light and dark; hold a number button; drag a slider.
- **Gates:** `tools/gate.ps1` (build, self-test, tests, contracts, design hash); Codex review (coupling, latches); hand test (screen).
- **Run table:**
  | Run | Model:effort | Notes |
  |---|---|---|
  | Build | terra:medium | one run |
  | Fix (max 2) | terra:high | only after a failure |
  | Review | terra:medium | read-only |
- **Needs from you:** the hand test.

## Files
Codex:
- `product/AntiNotepad/UI/Controls/PointerState.cs`
- `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs`
- `product/AntiNotepad/UI/Controls/Buttons/RowButton.cs`
- `product/AntiNotepad/UI/Controls/Dialogs/Toast.cs`
- `product/AntiNotepad/UI/Controls/Toggles/UiToggle.cs`
- `product/AntiNotepad/UI/Controls/Toggles/SegmentedControl.cs`
- `product/AntiNotepad/UI/Controls/Toggles/ChipGroup.cs`
- `product/AntiNotepad/UI/Controls/Inputs/TextField.cs`
- `product/AntiNotepad/UI/Controls/Inputs/NumberField.cs`
- `product/AntiNotepad/UI/Controls/Inputs/SliderField.cs`
- `product/AntiNotepad/UI/Controls/Lists/ChoiceField.cs`
- `product/AntiNotepad/UI/Controls/Lists/RowHighlight.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Controls.Dialogs.cs`
- `product/AntiNotepad.Tests/PadHarness.cs`
- `product/AntiNotepad.Tests/DeleteUndoJourney.cs`
- `product/AntiNotepad.Tests/HoverJourney.cs`
- `product/AntiNotepad.Tests/HoverControlTests.cs`
- `product/AntiNotepad.Tests/HoverWiringGuard.cs`
- `tools/playground/a51-hover-lab.html`

## Contracts
- New `toast-press-clears`; keep `shared-control-hover`, `switch-slide-interruption`, `hover-exit-fade` passing.

## Approve
"Approved your plan" (user, 2026-12-31)

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1: guard test with today's counts | Test passes; one added `PointerEntered` makes it fail |
| 1 | A | 2 | terra:medium | After 2, 5: toast and pad journey tests, then shared setup | Both new tests fail on today's code |
| 1 | A | 3 | terra:medium | After 3, 2: helper and toast | The two tests pass |
| 1 | A | 4 | terra:medium | After 4, 5, 1: move the rest, add tests, lower counts | Tests fail with behavior broken, then pass; existing self-tests unchanged; `tools/gate.ps1 -Task A51-hover-helper -Offline` passes |

## For Codex
Role: terra (`docs/agents.md`), because this is a build across shared controls. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files.
- **Read first:** `.claude/rules/coding.md`, `docs/ui-checklist.md` 10-23, the reports in Findings, `product/AntiNotepad/SelfTest/Controls.Inputs.cs` (it raises pointer events and reflects `SetWash`, `SetLevel`, `Dot`, `Press` and level fields). Avalonia 12.
- **Visible change:** in "Checks run" mark each checklist line that applies pass, fail or not checked.
- Build only the After lines. Never edit an existing check's expectation, the card or STATUS. Never launch or kill the AntiNotepad app; `--selftest` with a disposable `ANTINOTEPAD_DATA` (as `tools/gate.ps1` does it) is not a launch and is required. Set `AVALONIA_TELEMETRY_OPTOUT=1`; build with `-m:1`. Offline only.
- **Continue (fix 2, the last automatic one):** the tree already holds the helper, the migrations, the toast fix and the pad journey; `tools/gate.ps1` passes on it (self-test, 5 tests, design check). Do not redo them. Remaining, in order: (a) `RowHighlight.cs` lost its initial `Sync()` when a row is attached to a list item, so an already selected, hovered or disabled row is not painted until an event: add a test that fails now, then fix. Compare every other moved control with `git diff` for the same kind of lost initial paint, forced preview state or keyboard press. (b) Fix 1 called `PointerState` needing `_over` a keyboard-press defect in `RowButton`; the old code also required `IsPointerOver`, so keep that behavior and do not count it. (c) Write the After 5 tests per moved control and see each fail with that control's behavior broken. (d) Add the `toast-press-clears` contract row and self-test. (e) Check the guard list matches the final wiring. Run the gate. If time or a Stop condition cuts the run short, name what is untested.
- **Order:** follow the Steps, run the gate and the lens review once, fix proven majors, rerun. Post [STEP n START] and [STEP n DONE].
- **Done means:** the After lines hold, new tests pass and were seen failing, gate passes, build 0 warnings, `SELFTEST PASS`.
- **Stop** if Findings are wrong, a change outside Files is needed, a scenario cannot run offline, or a third major fix is needed.

Report `.coord/reports/A51-hover-helper.md`, short: summary; change list; behavior changes; out-of-scope files; deviations; contracts; lens review; checks run with fail-then-pass output; hand checks.

## Check
- Misses: Build (run 1) | cause `plan` | caught by Codex | should have: Plan review. "Never launch AntiNotepad" read as also banning the gate's `--selftest`; brief clarified, rerun at medium.
- Misses: Build (run 2) | cause `code` | ended early, no blocker; fix 1/2 at terra high under the Approve yes.
- Briefs for the reruns: main checkout `.coord/tasks/A51-hover-helper-build2.md` and `-r1.md` (this chat could not write here until the user's "Yes, move it", 2026-12-31).

## Hand test
