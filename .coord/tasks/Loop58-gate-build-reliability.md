# Loop58-gate-build-reliability: merge and build checks behave the same every time

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · gate script guards every merge; lock holder cause unproven (row said Low)
State: pending
Branch: `chore/Loop58-gate-build-reliability` in `.claude/worktrees/chore/Loop58-gate-build-reliability` (created at Approve)
Director: Loop Hub 9 local_478f1acb-b38d-441e-927f-4179375fb3ac
Overrides: Medium's Codex Findings audit and Plan review skipped (user, 2027-01-01, at Approve)
Planned on: 173ea9a5461edc8b33aa096d4538c5e8165913be

## Request
- **Your words:** 2027-01-01 (to Master 9): "I agree with the Advisor's order. Merge the two gate ideas into one small item, put it before A46b-living-test-coverage in the Timeline, and hand it to Loop Hub 9. Don't start it until I say go." 2027-01-01 (to Loop Hub 9): "start loop 58".
- **Change:** gate builds leave no idle build worker; a file held by another command's worker is named clearly. The gate's test build gets through inside the Codex sandbox. · **Keep:** real test and compile failures still fail the gate.
- **Seen:** merge gates failed on a locked build file (Loop52-intent-library, A52-selftest-icon-fade-lock, Loop57-post-mortem-fixes; at Loop57 an idle `dotnet` MSBuild node with node reuse on, and it passed once that process was gone). Inside the sandbox the gate Tests build says `Build FAILED` with 0 errors, and `.coord/templates/item.md` then tells Codex to stop.
- **Findings first:** probe MSBuild node reuse off and `-m:1` in the sandbox (GUESS: idle or blocked build workers explain both).
- **Fallback, only if the sandbox build cannot be fixed:** report "not run in the Codex sandbox" for that exact 0-error signature, never as a pass; Claude runs Tests outside before acceptance; change both stop lines in `item.md` for a listed sandbox-only failure. If Findings find no cause, ship the honest report plus the wording.
- **Never:** stop processes the gate did not start.
- **You will see:** a real Codex sandbox run gets through Tests or reports that exact result; a planted failing test and a planted compile error still fail the gate; two gates in a row leave no build worker of their own.
- **Not in this item:** anything else; extras go to `.coord/pending.md`.

## Findings
- **Kind and why:** bug; three merge gates and a Codex build stopped on it.
- **Now** (probed 2027-01-01 on a copy of dev; `codex sandbox`, unelevated, workspace-write):
  - In the sandbox, the gate's test build says `Build FAILED`, 0 errors. Same with `-nodeReuse:false`. With `-m:1` it succeeds and the tests pass 58/58.
  - Outside it, a gate-like build leaves one idle `dotnet` worker (`tools/gate.ps1:310`, `:370` lack `-nodeReuse:false`). With `-m:1 -nodeReuse:false`: none, 3 of 3 runs.
  - Merge failures (A52, Loop57): `MSB3061` access denied deleting `third_party/AvaloniaEdit/obj/.../ref/AvaloniaEdit.dll`, which Avalonia's build target deletes every build. Holder not reproduced (GUESS: the idle worker).
  - Windows Restart Manager names the holder of a DLL that is loaded (delete: access denied) or opened (delete: in use by another process); both probed outside the sandbox.
  - Build time for both projects, 3 clean runs each: today 27-38 s, new flags 35-38 s.
- **Where / Risk:** `tools/gate.ps1` Build and Tests steps. Risk: a lock report hiding a real failure.
- **Source:** own scout (probes above).

## Plan
- **Current:**
  1. The gate builds the app, then the tests, with MSBuild's default parallel workers; one stays running.
  2. A locked file fails the gate with a raw MSBuild error naming no process.
  3. In the Codex sandbox the test build fails with 0 errors.
  4. -- Finish --
- **After:** Gate builds use one build worker that exits, and a held file names its holder.
  - 1. Both `dotnet build` calls in `tools/gate.ps1` add `-m:1 -nodeReuse:false`.
  - 2. When the Build or Tests step fails on a file in use or access denied, the gate adds, per file, the holder's process id, name and command line, or "holder not found" plus the running build workers. It covers both errors, "access denied" (a process loaded the DLL) and "in use by another process" (an open handle). It stops nothing and stays FAIL. Logic in `tools/lock-holders.ps1`, with `-SelfTest`.
  - 3. `tools/app-inputs.ps1` counts `tools/lock-holders.ps1` as an app input; its self-test covers it.
- **Pstack:** poteto-mode; tdd (holder check shown failing first). Skipped: how (own probes instead), interrogate, architect, reframe, lab.
- **Assess:** None.
- **Expected time:** about 1 hour.
- **Must not change:** test and compile failures fail as today; product code; `item.md` (no fallback needed).
- **Scope questions:** None.
- **Stop rule (user, 2027-01-01):** if `tools/lock-holders.ps1` needs a second fix round, drop After 2 and 3, record them in `.coord/pending.md`, ship After 1 alone. Keep the script small.
- **Failure rules:**
  - A holder lookup that errors or is blocked still reports the original failure; never PASS.
  - No process is ever stopped.
  - Other failures print as today.
- **Scenarios:**
  - Codex sandbox gate: `Tests: PASS` (today: `Build FAILED`, 0 errors).
  - Planted failing test, then planted compile error: `GATE: FAIL` (guard; reverted after).
  - Two gates in a row: no new `nodemode` dotnet process (today: one).
  - A stand-in process LOADS the ref DLL (LoadLibrary; a reference assembly cannot be loaded for execution): real gate fails with access denied, names its id, process still alive (today: no id).
  - A stand-in process holds an open handle on it: real gate fails with in-use, names its id, process still alive.
- **Test plan:** `lock-holders.ps1 -SelfTest`, app-inputs self-test, the scenarios. No UI check.
- **Gates:** full local gate; Codex review; director's re-gate on dev.
- **Run table:** one Approve yes covers every row.
  | Run | Model:effort | Notes |
  |---|---|---|
  | build | gpt-6.1-terra:medium | terra; its own gate is the sandbox proof |
  | fix (max 2) | gpt-6.1-terra:high | step-up rule |
  | review | gpt-6.1-terra:medium | reviewer |
- **Needs from you:** Approve.

## Files
Codex:
- `tools/gate.ps1`
- `tools/lock-holders.ps1`
- `tools/app-inputs.ps1`

## Contracts
None (no app behavior).

## Approve
2027-01-01: "Approve, including the Run table and skipping the Findings audit and Plan review, with two additions to the card first: 1. The stand-in process must cause the real error: "access denied" when deleting the DLL (the process loads it), not only "in use by another process" (an open handle). Test both, and the gate must name the holder for each. 2. Keep lock-holders.ps1 small. If it needs a second fix round, drop After 2 and 3, record them in pending, and ship After 1 alone."

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1: build flags | `gate.ps1 -Offline` in the sandbox prints `Tests: PASS` |
| 1 | A | 2 | terra:medium | After 2: holder report | `lock-holders.ps1 -SelfTest` names the holder for a loaded DLL and for an open handle, prints PASS |
| 1 | A | 3 | terra:medium | After 3: app input | `app-inputs.ps1 -SelfTest` prints PASS |

## For Codex
Role: terra (`docs/agents.md`), because this is a small script change with one new helper. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files.
- Read first: `tools/gate.ps1` Build and Tests steps; Microsoft docs for Restart Manager (`rstrtmgr.dll`: RmStartSession, RmRegisterResources, RmGetList).
- Build exactly the After lines. Run every changed script, or say which and why not. If the sandbox blocks the holder self-test, report it; Claude runs it outside.
- Keep `tools/lock-holders.ps1` small. Its self-test covers both real errors: a child that loads a DLL (delete: access denied) and a child with an open handle (delete: in use), naming each.
- Never stop a process you did not start. Never open, type into or close the app; a build's `--selftest` with a disposable `ANTINOTEPAD_DATA` is allowed. Offline only.
- Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task Loop58-gate-build-reliability -Offline`; report its Tests line.
- Stop if Findings or Plan are wrong, a change outside Files is needed, or a third major fix is needed.
Report `.coord/reports/Loop58-gate-build-reliability.md`, short: summary; changes by After line; behavior changes; out-of-scope files; deviations; lens review; checks run.
