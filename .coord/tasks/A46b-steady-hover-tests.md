# A46b-steady-hover-tests: the hover tests stop failing at random

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Low · test fix
State: checking (accepted)
Branch: `chore/A46b-steady-hover-tests` in `.claude/worktrees/chore/A46b-steady-hover-tests` (created at Approve)
Overrides: none
Director: Master 9 · LPv6.1.0 · push-triage local_504091a6-02cc-4d97-b03e-4a4cd88d9495
Planned on: 6c6c2c6ec0f522b1c2900c2316d8a589b372cbba

## Children
None.

## Request
Follow `docs/planning.md`; mark guesses and retain the user's words.
- **Your words:** "we need to start making some sort of test coverage that can be used even when the app evolves in terms of features and design" (2026-12-10); Split A46b into lettered steps, "Living test coverage" names the whole A46 family (2027-01-01)
- **Change:** the hover fade tests stop failing at random, and the two A51-hover-helper test gaps close.
  - The toggle, segmented and chip fade test steps the fade itself instead of waiting. It also fails if a reversed fade jumps.
  - The row and toast fade test survives a slow moment (stall up to about 0.3 s). It still uses real time. It also fails if a reversed fade snaps to rest.
  - The hover guard skips only `UI/Controls/PointerState.cs`, by path.
- **Keep:** app behavior and look; every existing check.
- **Never:** touch real notes; start or stop the installed app; register a hotkey, tray icon or clipboard watcher.
- **You will see:** no change in the app.
- **Pass:** a planted jump fails (toggle family, and row and toast); a second file named `PointerState.cs` with pointer wiring fails; with a 60 ms stall added at the mid-fade step, both fade tests still pass (today the toggle test fails). All plants are removed.
- **Not in this item:** journeys (A46c), old notes (A46d), feature map (A46e), more hover tests per control.
- **Builder (user, 2027-01-01):** "Codex is unavailable till 3:10 PM. You will have to self manage the tickets until then. Proceed with A46b". Claude builds this one (test files only); no Codex run.
- **Facts:** `.coord/research/A46b-refresh-2027-01-01.md`.

## Findings
- **Kind and why:** bug (test fault); it fails gates at random (Loop58) and A46c builds on these tests.
- **Now** (run 2027-01-01 in a throwaway copy of dev):
  - Toggle, segmented, chips fade test waits in real time. A 70 ms stall between two frames: 3 of 3 fail.
  - Row and toast fade test, same stall: 2 of 2 fail.
  - A reversed segmented fade that jumps 40% of the way back passes 3 of 3 (allowed error is 0.06).
  - With only a 600 ms fade (allowed error 0.05), a row fade snapped to rest still passes.
  - `HoverWiringGuard` passes a second `PointerState.cs` that has pointer wiring.
- **Where / Risk:** three files in `product/AntiNotepad.Tests`. Risk: a stepped test that passes without testing; the jump plants cover it.
- **Source:** own scout; Master 9 scout and trial fix (side-session notes, rechecked here).

## Plan
- **Current:**
  1. The toggle-family test waits about 30 ms into an 83 ms fade, then samples.
  2. The row and toast test does the same with Avalonia transitions.
  3. The guard skips any file named `PointerState.cs`.
- **After:** the hover tests no longer fail on a slow moment, and catch what they claim to.
  - 1. The toggle-family test steps the fade by hand (`Anim.FrameDriverForTesting`); a jump over 0.005 fails.
  - 2. The row and toast test sets a 600 ms fade inside the test only, samples about 200 ms in, waits 700 ms for full fades, and allows a 0.01 error (was 0.05). It still uses real time: 250 ms stalls pass, 300 ms fail (measured).
  - 3. The guard skips only `UI/Controls/PointerState.cs`, by path.
- **Pstack:** bug-fix playbook, repro done. Skipped: `/pstack:how` (own scout), `/pstack:architect`, `/pstack:interrogate` and any Codex audit or review (user: Codex unavailable), subagents (Claude writes it).
- **Assess:** None.
- **Expected time:** under 30 minutes from Approve to READY.
- **Must not change:** app code, behavior and look; every existing check.
- **Scope questions:** None.
- **Failure rules:**
  - A stepped test passes with nothing fading: it must assert the sample differs from both ends.
  - A plant survives into a commit: `git diff` must show only the three test files.
  - The test hooks leak into other tests: restore `Anim.Reduced` and the frame driver.
- **Scenarios** (failing today, see Now): stall in both fade tests passes; jump in each of toggle, segmented, chips fails; `face.Transitions = null` just before the reversal fails row and toast; second `PointerState.cs` fails.
- **Test plan:** all plants, then full test program 10 times in a row. No hand test (nothing visible). Run time grows by about 5 s.
- **Gates:** gate (format, build, self-test, test program).
- **Run table:** no Codex runs.
  | Run | Model:effort | Notes |
  |---|---|---|
  | build and check | Sonnet, this chat | Claude writes test code |
- **Needs from you:** Approve.

## Files
- `product/AntiNotepad.Tests/HoverControlTests.Toggles.cs`
- `product/AntiNotepad.Tests/HoverControlTests.cs`
- `product/AntiNotepad.Tests/HoverWiringGuard.cs`

## Contracts
None: test-only, no app promise changes.

## Approve
2027-01-01: "Approve. "

"Codex is not available till 5pm so you'll have to self manage" (same message)

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | sonnet:chat | After 1, 2: both fade tests | 60 ms stall passes; jump and snap plants fail |
| 1 | A | 2 | sonnet:chat | After 3: guard by path | second `PointerState.cs` fails |

## Check
- GATE: PASS; test program 58 of 58, 10 times in a row.
- Plants: 60 ms stall passes; jumps in toggle, segmented, chips fail; snap fails row and toast; second `PointerState.cs` fails. All removed.
- Review: Low tier, and no Codex audit or review (user, 2027-01-01: "Codex is not available till 5pm so you'll have to self manage").
- codex-use-check: run, informational.
- Bounds: within plan (three test files). Justified: the `pending.md` row stays for the director.
- Verdict: accepted.
- Report: `.coord/reports/A46b-steady-hover-tests.md`.

## Hand test
None (nothing visible).
