# T32-selftest-flake: a failed self-test says which check failed, and the unreliable check is fixed

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · merge-check-reliability
State: accepted
Branch: `fix/T32-selftest-flake` in `.claude/worktrees/fix/T32-selftest-flake` (created at Approve)
Overrides: none
Director: Master 9 local_504091a6-02cc-4d97-b03e-4a4cd88d9495
Planned on: 0c7e7f8ef6c7b85b5dfdca1136b942eced23c14b

## Children
None.

## Request
- **Your words:** (2026-12-30, in the Master 9 chat) "start T32-selftest-flake".
- **Change:** a failed merge check names the failing self-test; find and fix the unreliable check. **Keep:** what each self-test checks.
- **Never:** touch the installed copy; hide a failure by retrying; remove or weaken a check.
- **You will see:** the merge refusal line names the failing check.
- **Not in this item:** A46a, A46b, release-runs-gate.

## Findings
- **Kind and why:** bug; the merge check can fail on unchanged code, and its refusal does not say why.
- **Now:** `visual-rail` failed 4 of 40 runs on 0c7e7f8e, nothing else: the row stays at hover alpha 28 for 1 s after the pointer leaves. Cause **not proven** (frames stall under `Sleep`+`RunJobs`, or the real mouse re-hovers). Preflight refuses without the check's name and drops stderr.
- **Where / Risk:** preflight and `SelfTest/Visual.Rail.cs`. Risk: a fix that stops catching a missing fade.
- **Source:** `.coord/reports/T32-selftest-flake-repro.md`, `.coord/reports/T32-selftest-flake-audit.md`.

## Plan
- **Current:**
  1. Preflight runs `--selftest` for each commit.
  2. On failure it prints 15 stdout lines, then `fails --selftest`.
  3. `visual-rail` fails about 1 run in 10.
  4. -- Finish --
- **After:** the refusal names the failing check, and `visual-rail` passes reliably for a proven reason.
  - 2. The refusal line itself carries every line after `SELFTEST FAIL`; with none (crash), the exit code and first stderr line.
  - 3. A failing `visual-rail` prints the sampled time:alpha pairs and pointer-over state.
  - 3.a. The check steps the fade with a test-driven clock to exact times; the 1 s wait and the stall excuse are gone. It no longer shows that the screen drew the fade.
  - 3.b. `shortcut-map` no longer fails on a temp file in use during cleanup (added 2026-12-30).
  - 2.a. Preflight `-SelfTest` passes: its out-of-date director message expectation matches current behavior (added 2026-12-30).
- **Pstack:** `how` (audit), `interrogate` (plan review), `tdd` for After 2. Skipped: lab, `architect`, `reframe` (nothing visible or new).
- **Assess:** None.
- **Expected time:** about 1.5 hours; two build runs, each under the 45 minute limit.
- **Must not change:** product behavior, other checks, `gate.ps1`.
- **Scope questions:** None. This also closes T31-visual-rail-no-frames.
- **Failure rules:**
  - No failure in 60 diagnostic runs in the Codex sandbox, or an ambiguous trace: stop and report; no guessed fix.
  - Cause lies in product code outside Files: stop and re-plan.
  - No retry, skip, longer bound or looser assertion.
  - Removing the face transition, or setting its duration to 0, must still fail the check.
  - A refusal after the output filter `^- ` still names the check.
- **Scenarios:**
  - `merge-preflight.ps1 -SelfTest`, through the real refusal path and the `^- ` filter: two named failures, a name beyond 15 lines, stderr-only crash, empty output, missing pass line, missing exe (each else says no details). Fails today.
  - The proven cause forced on demand (held frames or injected re-hover): the old check fails, the fixed one passes, and both mutations still fail under it.
  - `--selftest` 100 times in a row: 100 passes. Today 4 of 40 fail.
  - Each transition mutation (temporary, reverted): `visual-rail` fails.
- **Test plan:** preflight `-SelfTest` cases; `visual-rail` contract row updated. No hand checks (not visible).
- **Gates:** gate (build, selftest, scope); Codex review (weakened assertion, lost failure text).
- **Run table:** one Approve yes covers every row.
  | Run | Model:effort | Notes |
  |---|---|---|
  | build 1 | worker:terra high | steps 1-2: refusal line, trace, cause |
  | build 2 | worker:terra high | step 3: fix and proof; own brief `-b2` |
  | fix (max 2) | worker:terra high | only if needed |
  | review | reviewer:terra medium | read-only |
- **Needs from you:** nothing beyond Approve.

## Files
Codex:
- `tools/merge-preflight.ps1`
- `product/AntiNotepad/SelfTest/Visual.Rail.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/UI.cs`

## Contracts
`CONTRACTS` rows touched (`product/AntiNotepad/SelfTest/Contracts.cs`):
- `visual-rail`: keeps its promise; names this item's fix.

## Approve
"Approve" (2026-12-30, the user in the item chat)
"Add all three" (2026-12-30): After 2.a, 3.b and the frame-resume proof for 3, in build run 2.
"Try test clock" (2026-12-30): After 3 and 3.a changed to a test-driven clock; last fix run.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | After 2: tests first, then the refusal line | `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest` prints PASS |
| 1 | A | 2 | terra:high | After 3: trace, loop up to 60 runs, name the cause | a failing run prints the trace |
| 1 | A | 3 | terra:high | After 3.a: fix, mutations, 100 runs | 100 of 100 `--selftest` pass; both mutations fail |
| 1 | A | 4 | terra:high | After 2.a: fixture expectation | `merge-preflight.ps1 -SelfTest` prints PASS |
| 1 | A | 5 | terra:high | After 3.b: shortcut check cleanup | a held temp file no longer fails `shortcut-map` |

## For Codex
Role: worker, because the fault is timing with an unproven cause. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files.
- **Read first:** the two reports in Findings; `.claude/rules/coding.md`; Avalonia 12.1.4 animation and dispatcher source.
- Build exactly the After lines. Temporary mutations in `SettingsSidebar.cs` are allowed and must be reverted.
- Build into `build/T32-selftest-flake-check` with `AVALONIA_TELEMETRY_OPTOUT=1`; give each `--selftest` run its own `ANTINOTEPAD_DATA`; delete the folder at the end. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task T32-selftest-flake -Offline`.
- Never launch the app otherwise, never `--quit`, never edit STATUS or this card. Offline only.
- Done means: the three Scenarios pass, gate passes, 0 warnings.
- Stop if a Failure rule says so, or a third major fix is needed. Post [STEP n START] and [STEP n DONE].

Report `.coord/reports/T32-selftest-flake.md`, short: 1 Summary (cause and proof); 2 Change list; 3 Behavior changes; 4 Out-of-scope files; 5 Deviations; 6 Contracts; 7 Lens review; 8 Checks run (run counts); 9 Hand checks.

## Check
Verdict: accepted
- Gate PASS. Codex review: VERDICT: accept, no findings. Item-chat proof: both mutations fail, 100 of 100 `--selftest` pass, preflight `-SelfTest` PASS.
- Within plan: refusal line, shortcut cleanup, fixture expectation, clock-driven fade (changes approved above).
- Justified: Scenario 3 (old stall forced on demand) not shown; the new fade samples use no screen frames.
- Comments and formatting: gate Format PASS.
- Misses: found at Build, plan, caught by Codex run, should have been Findings: the planned wait-based fix could not work (Avalonia holds the clock until the frame is composed).
- Misses: found at Findings, env, caught by user-later: Claude ran the 40-run repro and log search itself instead of Codex.

## Hand test
Not needed: nothing visible changes.
