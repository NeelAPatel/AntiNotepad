# A51-hover-helper: one shared way to decide hover, press and disabled

Tier: Medium · shared control behavior
State: accepted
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
- **Advisor, headless (relayed by the user, 2026-12-31):** off-on-capture-loss drops the highlight after every click (shared button, toast Undo). The new rule plus helper-owned keys passed click tests and four `HoverControlTests` in a throwaway copy; row button and gate not checked.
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
  - 3. New `UI/Controls/PointerState.cs` reports the state from pointer events, `IsPointerOver`, `IsPressed` (tracked by itself where a control has none) and `IsEffectivelyEnabled`. It reports on every event it hears, even if the state looks unchanged. Exit means off. Capture loss clears the press, then hover follows `IsPointerOver` (a normal click ends in capture loss). Switched on for the shared button only, it also owns the Space and Enter press and clears it on key up, focus loss and disable.
  - 4. Shared button, row button, toast, toggle, segmented, chips, text field and clear, number stepper, slider, dropdown and rows use it. Each keeps its own paint, method names and timing.
  - 5. Headless pointer tests. Shared button, row button, toast, toggle, segmented, chips keep their per-control tests (slices 1 and 2). Text field and clear, number buttons, slider, dropdown and rows share one table-driven test: click and stay, drag off and release, parent disable; proven once by breaking `PointerState.cs`. Plus the pad journey.
  - 6. The dropdown's preview hover clears when its parent is disabled, with a test that fails first.
  - 7. The guard also catches a subscription split over two lines, shown catching one.
  - 8. `CONTRACTS` row `toast-press-clears` with a self-test.
- **Dropped (user, 2026-12-31), for text field and clear, number, slider, dropdown, rows:** removal while pressed, mid-fade reversal, separate fail proofs.
- **Listed gap:** `ToggleFamilyReversesFadeFromCurrentPaint` catches a missing fade, not a jumping one.
- **Pstack:** how, tdd (toast), interrogate (Plan review), architect shapes in Findings. Skipped: why, reframe (nothing unclear).
- **Assess:** None. **Expected time:** under an hour of build and check, plus your hand test (guess).
- **Must not change:** looks except After 2, design hash, 83 ms hover and press, 160 ms disabled, focus ring, selected plus hover, forced preview states, keyboard press, hold-to-repeat, slider drag, toast pause, existing checks.
- **Scope questions:** None.
- **Failure rules:**
  - A press stays after release, lost capture, removal or disable, or a highlight stays with the pointer away: it must clear.
  - Hover vanishes after a click with the pointer still on the control: it must stay.
  - Hold-to-repeat, slider drag or keyboard press stops working: they stay in their control.
  - An existing self-test goes red: fix the product code, never the check.
- **Scenarios:** the pad journey, toast test and dropdown preview test fail on today's code, then pass. Slices 1 and 2 tests were each seen failing. The shared table test is seen failing once with `PointerState.cs` broken; the guard is seen catching a split line. If only a shared-table case cannot be finished, it moves to the hand test.
- **Test plan:** xUnit tests above; the `toast-press-clears` self-test. Hand check: under "Hand test".
- **Gates:** `tools/gate.ps1` (build, self-test, tests, contracts, design hash); Codex review (coupling, latches); hand test (screen).
- **Run table:**
  | Run | Model:effort | Notes |
  |---|---|---|
  | Build | terra:medium | one run |
  | Fix (max 2) | terra:high | used (r1, r2) |
  | Slices r3 to r6 | terra:medium | one slice each, gate after each; next only when it passes |
  | Slice retry | terra:high | only a failed slice; slice 1 failing again: stop, offer "toast fix only" |
  | r7 (slices 3 and 4) | terra:high | one run; no -r8 |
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
- `product/AntiNotepad.Tests/HoverControlTests.Toggles.cs`
- `product/AntiNotepad.Tests/HoverControlTests.Inputs.cs`
- `product/AntiNotepad.Tests/HoverWiringGuard.cs`
- `tools/playground/a51-hover-lab.html`

## Contracts
- New `toast-press-clears`; keep `shared-control-hover`, `switch-slide-interruption`, `hover-exit-fade` passing.

## Approve
"Approved your plan" (user, 2026-12-31)
Changed (user, 2026-12-31), verbatim: "Small slices. Rounds raised up to -r6: four runs, one slice each, Terra medium; Terra high only if a slice fails." With it: fix After 3 first; slices as in Steps; every moved control gets a click-and-stay test plus its plan tests.
Changed again (user, 2026-12-31), verbatim: "Shrink what is left and finish in one run: -r7, Terra high, covering slices 3 and 4 together. No -r8. [...] Dropped for these five controls: removal while pressed, mid-fade reversal, and separate fail proofs. Also leave the toggle fade test's weak check as a listed gap. [...] Then run the full gate and the planned Codex review. If only a test from item 2 can't be finished, add that case to my hand test and carry on. If an app bug, item 1, 3 or 4, or the gate fails, stop and tell me."

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1, 2, 3, 5: slice 1, helper, shared button, row button, toast | Click-and-stay and plan tests seen failing, then pass; gate passes |
| 2 | A | 2 | terra:medium | After 4, 5: slice 2, toggle, segmented, chips | Same |
| 3 | A | 3 | terra:high | After 5 to 8 (r7): slices 3 and 4 in one run | Dropdown and toast checks pass, guard catches a split line, shared test seen failing once |

## For Codex
Role: terra (`docs/agents.md`), because this is a build across shared controls. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files.
- **Read first:** `.claude/rules/coding.md`, `docs/ui-checklist.md` 10-23, the reports in Findings, `product/AntiNotepad/SelfTest/Controls.Inputs.cs` (it raises pointer events and reflects `SetWash`, `SetLevel`, `Dot`, `Press` and level fields). Avalonia 12.
- **Visible change:** in "Checks run" mark each checklist line that applies pass, fail or not checked.
- Build only the After lines. Never edit an existing check's expectation, the card or STATUS. Never launch or kill AntiNotepad. Offline only.
- **Order:** follow the Steps, run the gate and the lens review once, fix proven majors, rerun. Post [STEP n START] and [STEP n DONE].
- **Done means:** the After lines hold, new tests pass and were seen failing, gate passes, build 0 warnings, `SELFTEST PASS`.
- **Stop** if Findings are wrong, a change outside Files is needed, a scenario cannot run offline, or a third major fix is needed within one slice.

Report `.coord/reports/A51-hover-helper.md`, short: summary; change list; behavior changes; out-of-scope files; deviations; contracts; lens review; checks run with fail-then-pass output; hand checks.

## Check
Rounds raised (user, 2026-12-31, up to -r6): "Rounds raised up to -r6: four runs, one slice each, Terra medium; Terra high only if a slice fails." A retry that would need a round past -r6 is asked first.
- Misses: Build (run 1) | cause `plan` | caught by Codex | should have: Plan review. "Never launch AntiNotepad" read as also banning the gate's `--selftest`; brief clarified, rerun at medium.
- Misses: Build (run 2) | cause `code` | ended early, no blocker; fix 1/2 at terra high under the Approve yes.
- Misses: Build (fix 1) | cause `code` | stopped on its third-major limit; Claude's check: gate then passed; its keyboard-press claim was not a change; `RowHighlight` lost its initial paint on attach (read from the diff, not run). Fix 2/2 at terra high.
- Misses: Build (fix 2) | cause `plan` | one run over about 11 controls hit its third-major stop. Both automatic fix runs used; pointer state vs keyboard press had majors twice (`docs/stop-rules.md`): re-plan, ask the user (answered: user shrank the plan and ran r7). Tree not committed. Tests run by Claude: 6 of 7 pass, `SharedButtonShowsKeyboardPressAwayFromPointer` fails. Open: that; forced dropdown hover survives parent disable; guard misses split-line subscriptions; per-control tests; `toast-press-clears`.
- r3 (slice 1, terra medium): both bugs fixed; Claude ran the gate: PASS, 10 tests. Slice failed on coverage (plan tests for the three controls not all written). Codex's own gate test step fails in its sandbox without `-m:1`. Retry r4 at terra high.
- r4 (slice 1 retry, terra high): failed. Claude ran tests: 34, 33 pass; row mid-fade reversal fails, and fails the same with dev's `RowButton.cs`, so not caused by the helper (cause `test`, unconfirmed). Some scenarios lack fail proof (detach, some keyboard and tint). Tests and r4 report uncommitted. Stopped per the user's rule; "toast fix only" offered.
- Rounds raised (user, 2026-12-31, up to -r7): "Keep slicing. Rounds raised up to -r7: slices 2, 3 and 4, one run each, Terra medium; Terra high only if a slice fails, and ask me before going past -r7." Fade tests in slices 2 to 4 reuse the `Tick` fix (invalidate the window each step).
- Row fade test fixed (Claude, the user's one allowed edit): fails with the `SettingsItem` face fade removed (`Actual: 0.1098`), restored; 34/34 three times. Gate: FAIL, only Format on `HoverControlTests.cs:432` (whitespace). Stopped per the user: nothing committed, slice 2 not started.
- For the final review, never seen failing: removal while pressed (all three); disable latch on keyboard press; row and toast keyboard cases; row tint with hover.
- r5 (slice 2, terra medium): failed. 52 tests pass; `UiToggle.SetLevel` now clears hover/press paint on disable (seen failing first). Gate FAIL: Contract only, `HoverControlTests.cs` over 600 lines. Most slice 2 scenarios lack their own fail proof. Uncommitted; slice 3 not started. A high retry here would push slice 4 past -r7: asked the user.
- Slice 2 finished (Claude, user: "Yes, you do it" to splitting the test file and running the fail proofs): toggle-family tests moved to `HoverControlTests.Toggles.cs`, assertions unchanged. Each failed with its behavior broken in `PointerState.cs` or the control, then restored: click-and-stay, capture loss, release, drag off, removal (broken by ignoring updates once removed; removing only the detach handler stays green, other events also clear), parent disable, keyboard, selected plus hover, preview hover and pressed, no fade.
- Gap: `ToggleFamilyReversesFadeFromCurrentPaint` stays green when a reversed fade jumps (it reads paint before any new frame, and 0.06 tolerance is about the whole wash). Left as a listed gap (user, 2026-12-31).
- r6 (slice 3, terra medium): failed, ran 7.3 min and ended incomplete (cause `code`). 54 tests pass; only forced previews and two arrow keys covered, one scenario seen failing; hold-repeat and slider drag not solved headless. No product change. Uncommitted. A high retry is -r7, so slice 4 needs -r8: asked the user.
- Briefs for the reruns: main checkout `.coord/tasks/A51-hover-helper-build2.md` and `-r1.md` (this chat could not write here until the user's "Yes, move it", 2026-12-31).
- r7 (slices 3 and 4, terra high): done. Gate PASS (58 tests; self-test 131 contract rows, 129 pass, 1 manual, 1 deferred). `toast-press-clears` seen failing with the pressed state broken (`held=0.14` light, `0.11` dark). Shared-table cases for text field and clear, slider, dropdown moved to the hand test.
- Codex review: rework, one major, ask the user (answered: accepted as a limit). The guard skips any file named `PointerState.cs`, so wiring in a second file of that name passes (After 1). Within plan otherwise; no pending rows.
- Misses: Check (review) | cause `test` | caught by Codex review | should have: the guard test in slice 1. Exclusion by file name, not by path.
- Finding 1: the driver chat relayed that the user chose "Accept as a gap" (no fix run, guard unchanged). Gap: the guard skips any file named `PointerState.cs`. The `Limits accepted` line waits for the user's own message in this chat.
- Codex use check: ran, no output.
- Tidy: card-only commits folded into one; already up to date with dev (RETEST: no); gate PASS at the tip (58 tests).
Limits accepted (user, 2026-12-31, A51-hover-helper-r7): "I accept the limit"; findings: 1
- Verdict: accepted (limits accepted: A51-hover-helper-r7)
- Review report renamed to `A51-hover-helper-r7.review.md`: it reviewed the tree after r7, and the readiness check reads the latest round's name.
- Misses: Check (readiness) | cause `env` | a self-test file-lock flake failed one commit once; the gate at the tip passed. Same area as `selftest-icon-fade-lock`.

## Hand test
In light and dark:
1. Drag off the toast Undo and a few buttons, then release: no highlight stays.
2. Hold a number button and release; hold it again and drag off. The number stops changing both times.
3. Drag a slider past its end and release outside.
4. Open and close a dropdown.
5. Hover a selected row.
6. Move on and off a Settings row quickly: the highlight fades fully in and out.
7. Text field: hover, click into it, move away; click elsewhere. No hover wash stays.
8. Clear button (appears once the field has text): hover, click, drag off. No highlight stays.
9. Slider and dropdown: hover, press, drag off and release. No highlight stays.

Result (user, 2026-12-31), verbatim: "All pass"
