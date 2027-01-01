# A52-selftest-icon-fade-lock: make the self-test stop failing by chance on a held note file

Tier: Low · test-code only, cause reproduced (was Medium)
State: accepted
Branch: `fix/A52-selftest-icon-fade-lock` in `.claude/worktrees/fix/A52-selftest-icon-fade-lock` (created at Approve)
Overrides: none
Director: Master 9 · LPv6.1.0 · push-triage local_504091a6-02cc-4d97-b03e-4a4cd88d9495
Planned on: d64f76e8b7d3db1b844cfe4b69d4be9a63091d48

## Request
Follow `docs/planning.md`; mark guesses and retain the user's words.
- **Your words (2026-12-31):** "Start it", after this explanation: a failing self-test should mean something is really broken; reproduce first, find what holds the file, fix the cause, and say whether a normal save can hit it.
- **Seen:** `--selftest` failed once in 4 runs on the same build: contract `icon-disabled-fade`, a temp note file held by another process (`.md.tmp`), during the A48-dev-exe-bare-launch hand test. The installer runs the self-test, so this could stop an upgrade by chance.
- **Maybe the same (guess):** one commit failed once on a file lock in A51-hover-helper's readiness check.
- **Where (unchecked):** `Model/Store.cs` `Atomic` writes `path + ".tmp"`, then `File.Replace` or `File.Move`.
- **Change:** the self-test no longer fails on this; real note saves are covered if they can hit it.
- **Keep:** atomic save and `.bak` behavior; no lost or partial notes.
- **Never:** weaken or skip a check; touch real notes or the installed copy.
- **You will see:** (guess) repeated self-test runs pass, and a test that holds the file fails before the fix and passes after.
- **Over time:** none (not visible).
- **Not in this item:** `Loop57-post-mortem-fixes`, other flaky checks (extras go to `.coord/pending.md`).

## Findings
- **Kind and why:** bug; a chance self-test failure can stop an install.
- **Now (reproduced, throwaway copy, 2026-12-31):** `PinRingChecks` (`SelfTest/UI.cs:346`) deletes its temp folder while the app's own background writer may still be writing there. Holding the temp file 400 ms and waiting 100 ms before the delete failed `icon-disabled-fade` and 5 rows that share the check with the reported error (`….md.tmp … used by another process`). Without the hold: pass. An outside program as the holder was never seen (guess: not the cause).
- **Already fixed once:** T32 added `store.Flush()` before the same delete in another check (`UI.cs:833`).
- **Design dump** (`Design.cs:262`): same unguarded delete, but no save in flight when probed. Left alone.
- **Normal save (proven, probe on the built app):** a held `.md.tmp`, `index.json.tmp` or `index.json` makes `Save()` return false with the reason; the note stays dirty, the next save succeeds. Nothing lost. Limit (read from code): the Windows shutdown save tries once.
- **Source:** own scout.

## Plan
- **Current:**
  1. The pin-ring check changes settings and text, which queues saves.
  2. It deletes its folder without waiting; a save in progress makes the delete throw.
- **After:** the self-test waits for its own saves before deleting its folder.
  - 2. A helper drains the store, then deletes; a leftover-folder `IOException` is ignored, as in T32. `PinRingChecks` uses it.
  - 2.a. Contract row `selftest-cleanup-drains-saves`: queue a save, call the helper; the save is complete, no error, folder gone.
- **Pstack:** bug-fix playbook, tdd (row fails first), own scout for how; interrogate skipped (Low, test-only).
- **Assess:** None.
- **Expected time:** under an hour.
- **Must not change:** product code, atomic save, `.bak`, every existing check.
- **Scope questions:** None.
- **Failure rules:**
  - A real check failure must still fail; only folder cleanup is ignored.
  - The new row must fail without the drain.
- **Scenarios:** row 2.a fails with the drain left out, passes with it; held-file repro fails before, passes after (Claude runs it).
- **Test plan:** `--selftest`; hand test: none (not visible).
- **Gates:** gate (build, selftest, scope, format).
- **Run table:** one Approve yes covers every row.
  | Run | Model:effort | Notes |
  |---|---|---|
  | Build, fix (max 2) | gpt Terra:low | `quick` |
- **Needs from you:** Approve.

## Files
Codex:
- `product/AntiNotepad/SelfTest/UI.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`

## Contracts
- `selftest-cleanup-drains-saves` (new); `icon-disabled-fade` unchanged.

## Approve
"Approve" (2026-12-31)

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | Terra:low | After 2.a: row and helper without drain | `--selftest` fails `selftest-cleanup-drains-saves` |
| 1 | A | 2 | Terra:low | After 2: add drain, use helper | `--selftest` prints `SELFTEST PASS` |

## For Codex
Role: quick (`docs/agents.md`), a small fix in 2 known files. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files.
- **Read first:** `SelfTest/UI.cs:253-347` and `:825-835`; `Model/Store.cs` `QueueSave`/`Flush`.
- Build exactly the After lines. Build into `build/A52-selftest-icon-fade-lock-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A52-selftest-icon-fade-lock -Offline`.
- Never launch or kill AntiNotepad, run `--quit`, or edit STATUS or this card. Offline only.
- Post [STEP n START] and [STEP n DONE]. Stop if the Findings are wrong or a file outside Files is needed.
- Done: row shown failing then passing, build 0 warnings, `SELFTEST PASS`.
- Report `.coord/reports/A52-selftest-icon-fade-lock.md`, short: summary, changes, checks run.

## Check
- Gate: PASS at c841dc86 (build 0 warnings, `SELFTEST PASS`, 132 contracts, 58 tests, format, scope). Size WARN: `SelfTest/UI.cs`.
- Codex's own gate failed on the test project and format in its sandbox; both pass outside it (env).
- Held-file repro on the fixed code: 400 ms hold, save in flight at all 4 cleanups, `SELFTEST PASS` (before: 6 rows failed).
- Bounds: within plan. Only difference: comment moved by the item chat (justified, comment only).
- Noticed: none proposed.
- Misses: build | code | item chat diff read | Codex build | new method inserted under another method's doc comment.
- Codex use: 1 build run, 4.5 min.
- Tidy-up: card, one code commit, one check commit.
- Verdict: accepted
- fix runs: 0; rework verdicts: 0.

## Hand test
None: not visible.
