# Loop56-codex-sandbox-sdk-pin: build this project with .NET 10 everywhere, so Codex can build it

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB.

Tier: Medium · changes what builds the app
State: accepted
Branch: `loop/Loop56-codex-sandbox-sdk-pin` in `.claude/worktrees/loop/Loop56-codex-sandbox-sdk-pin` (created at Approve)
Overrides: none
Director: Loop Hub 9 local_478f1acb-b38d-441e-927f-4179375fb3ac
Planned on: e597729895c7ca0e3219cd92da2bfdb49d9b631a

## Request
- **Your words:** 2026-12-30 (to Loop Hub 9): "start codex-sandbox-sdk-pin". 2026-12-30 (here): "Yes" to "Build this project with .NET 10 everywhere, including your PC?"
- **Change:** the repo picks the .NET 10 SDK. · **Keep:** app behavior; CI and release on 10.
- **Never:** install, upgrade or stop the installed copy; uninstall SDK 11.
- **You will see:** nothing in the app. Your next upgrade is built with 10.
- **Not in this item:** wrapper changes, app code.

## Findings
- **Kind and why:** process; Codex cannot build app items here.
- **Now:** this PC picks SDK 11.0.101 (10.0.405 also installed); no `global.json`. CI and release use 10.0.x. `tools/setup.ps1` fails today: "must be 10.x (found: 11.0.101)".
- **Cause (shown):** in `codex sandbox`, a net10.0 exe reads a child's output on runtime 10; on 11 `Process.Start` is denied the pipe (`CreateAnonymousPipe`). SDK 11 build fails `MSB3883` there (inferred same cause).
- **Probe with a pin:** sandbox gate on a fresh worktree: build and selftest pass; Scope fails only if `global.json` is not in Files. No real Codex model run yet.
- **Where / Risk:** SDK is picked from the current folder, not the project path. `install.ps1:218` and `package-release.ps1:15,24` run `dotnet` without setting it, so from elsewhere they would use 11.
- **Source:** `.coord/reports/Loop56-codex-sandbox-sdk-pin-audit.md` (`READY: yes`) and chat probes, 2026-12-30.

## Plan
- **Current:**
  1. A build on this PC uses SDK 11.
  2. In Codex's sandbox that build fails.
  3. Install and packaging pick the SDK by the caller's folder.
  4. The repro instruction has the chat write a temporary pin.
  5. -- Finish --
- **After:** the project builds with .NET 10 on this PC, in Codex's sandbox and in CI.
  - 1. Root `global.json`, plain JSON: version `10.0.100`, `rollForward` `latestFeature`, `allowPrerelease` false. Any released 10.0 SDK is accepted.
  - 2. Inside Codex's run, `gate.ps1 -Full` shows `[PASS] Build` and `[PASS] Selftest`.
  - 3. `install.ps1` and `package-release.ps1` run their `dotnet` calls from the repo root and restore the caller's folder, also on failure.
  - 4. `next-task` skill: drop the temporary pin and restore step; say dev's `global.json` selects .NET 10 because SDK 11 is blocked in the sandbox; rebase an older worktree first.
- **Pstack:** in-your-own-words, sharpen, how and interrogate (Codex). tdd: the failing probes are the repro. No architect, lab or reframe.
- **Assess:** None
- **Expected time:** under an hour after Approve (guess).
- **Must not change:** app code, gate, wrapper, CI files, machine SDK installs.
- **Scope questions:** repo pin or worktrees only: repo pin (answered).
- **Failure rules:**
  - Any released 10.0 SDK is accepted; never one exact patch.
  - Install or packaging called from another folder still uses 10 and returns the caller there.
  - Nothing runs a real install.
- **Scenarios** (all seen failing 2026-12-30): (a) `tools/setup.ps1` (real entry point) ends with a passing selftest. (b) sandbox gate build passes. (c) `.coord/research/Loop56-script-folder-check.ps1 <worktree>` prints PASS twice: it runs both real scripts from another folder with a stub `dotnet`, so nothing is built or installed.
- **Test plan:** Codex: gate `-Full`. Claude: (a) and (c). Not tested: a real install, another PC's SDKs (only one 10.0 SDK here). UI: none (not visible).
- **Gates:** gate (build, selftest, scope); Codex review (script location handling). Plan review said `READY: no`; its 3 majors, 2 minors are applied, not re-reviewed.
- **Run table:**
  | Run | Model:effort | Notes |
  |---|---|---|
  | Findings (done), Plan review | terra low, terra medium | read-only |
  | Build, fix (max 2), review | gpt-6.1-terra:medium | step-up rule |
- **Needs from you:** Approve. Open items in other worktrees get the pin when rebased.

## Files
Codex:
- `global.json`
- `tools/install.ps1`
- `tools/package-release.ps1`
Claude before launch:
- `.claude/skills/next-task/SKILL.md`

## Contracts
None (no app code).

## Approve
2026-12-30, user: "Then Approve the plan" (with the /compact command); then "Plan is approved". Covers the Run table, up to two fix runs and the review.

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | gpt-6.1-terra:medium | After 1, 2: add the pin. After 4 is already done by Claude | `dotnet --version` prints 10.x |
| 1 | A | 2 | gpt-6.1-terra:medium | After 3, 2: script folders, gate | `pwsh -NoProfile -File tools/gate.ps1 -Task Loop56-codex-sandbox-sdk-pin -Offline -Full` shows Build, Selftest and GATE PASS |

## For Codex
Role: terra (`docs/agents.md`), because this is one config file and two small script edits. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files.
- Claude has already done After 4; do not edit `.claude/`.
- Add `global.json` first; every build before it fails here.
- Never run `install.ps1` or `package-release.ps1`, never launch or kill AntiNotepad. Claude runs scenarios (a) and (c). Offline checks only.
- Done means: both Pass scenarios pass.
- Stop if the Plan is wrong or a change outside Files is needed. Post [STEP n START] and [STEP n DONE]. Run one lens review; fix proven majors, up to 2.

Report `.coord/reports/Loop56-codex-sandbox-sdk-pin.md`, short: summary; change list; behavior changes; out-of-scope files; deviations; checks run.

## Check
- Verdict: accepted.
- Gate (`-Full`, outside the sandbox): PASS; also PASS inside Codex's run. Codex review: `VERDICT: accept`, no findings. `codex-use-check`: no output.
- Scenarios: (a) `tools/setup.ps1` ends `SELFTEST PASS`; (b) sandbox gate build and selftest pass; (c) script-folder check PASS for both scripts (run from the main checkout; the probe in `.coord/research` is untracked and not part of this item).
- Differences: within plan. Not tested: a real install, another PC's SDKs.
- Commits: build report folded into this check commit.

## Hand test
Not needed: nothing visible.
