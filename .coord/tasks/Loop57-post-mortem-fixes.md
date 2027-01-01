# Loop57-post-mortem-fixes: Codex runs check their own formatting, tests and claims

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB.

Tier: Medium · codex wrapper and shared gate logic (you said Low; Medium confirmed at Approve)
State: accepted
Branch: `chore/Loop57-post-mortem-fixes` in `.claude/worktrees/chore/Loop57-post-mortem-fixes`
Director: Loop Hub 9 local_478f1acb-b38d-441e-927f-4179375fb3ac
Planned on: 8440c09177b5518da7f6fa684b505412bb8daff4

## Request
- **Your words:** 2026-12-31 (to Master 9): "Add one Loop item to pending [...] It absorbs the brief-wording-check idea. Source: the A51 post-mortem, checked by the Advisor." then "Start it". 2027-01-01 (to Loop Hub 9): "yes, double check with" Master 9 and the Advisor "if all aspects of Loop 57 is covered and refine properly --> explain me --> start ticket".
- **Change** (refined with the Advisor and Master 9; their probe results are claims to re-check):
  1. After any Codex run that can write and changed product C#, `codex-run.sh` checks formatting outside the sandbox (from `finish_run`), sharing the gate's changed-line logic, not copying it. Fixes whitespace in files added since the item's base, unless they hold moved lines; reports the rest. Result says the outcome, or "not checked"; Codex's exit code never changes. Pass: bad new file fixed; older file reported, byte-identical; moved-lines file left alone; read-only run skipped; formatter failure shows "not checked"; gate Format results unchanged.
  2. `global.json`: `"test": { "runner": "Microsoft.Testing.Platform" }`. Pass: `dotnet test` runs more than 0 tests; a filter matching nothing exits nonzero (before: shown); full local gate passes; release packaging works without publishing; dev CI gate passes after merge. Check `tools/app-inputs.ps1` counts `global.json`.
  3. `item.md`, `findings.md`, `docs/agents.md`: never open, type into or close the app; a build's `--selftest` with `ANTINOTEPAD_DATA` set to a disposable folder is allowed (if the run's mode allows a build) and is not launching it. `item.md` also: run every changed script before reporting, or say which and why not; the brief says which steps are Claude's. Pass: no line bans launching without that exception.
  4. `docs/planning.md` (Plan and Approve): a Plan line about how Windows, a library or a tool behaves names its probe or says "guess"; the Plan review flags neither. Behavior shared by several controls: one shared table test plus one basic check per control; shared part first, then controls in slices by family. Pass: a Plan review using the text flags A51's old rule "capture loss means off".
- **Absorbs:** idea: brief-wording-check, idea: build-run-runs-scripts.
- **Tier:** you said Low; the Advisor now suggests Medium (every Codex run goes through `codex-run.sh`). Confirm at Approve.
- **Not in this item:** `idea: gate-build-servers-off`; Codex runs ending early with no blocker; the item chat's blocked worktree write.

## Findings
- **Kind and why:** process; four misses from A51-hover-helper.
- **Now:** (1) `codex-run.sh` never checks format; only the gate does, and inside the sandbox it could not run (A51 report). (2) Probed on a copy of dev: `dotnet test` restores, runs no tests, exits 0. With the setting: 58 tests pass; a filter matching nothing exits 8; app builds with 0 warnings. (3) `item.md`, `findings.md`, `docs/agents.md` and `.codex/agents/lens-reviewer.toml` ban launching with no `--selftest` exception. (4) `docs/planning.md` has neither rule; A51's first card (commit f24a0277) said capture loss means off.
- **Where / Risk:** wrapper, gate Format step. Risk: rewriting the wrong file, or a changed gate result.
- **Source:** `.coord/reports/Loop57-post-mortem-fixes-audit.md` and the probes above.

## Plan
- **Current:**
  1. A Codex run ends; the wrapper writes its result. Format errors surface later, at the gate.
  2. `dotnet test` exits 0 with no tests.
  3. Briefs ban launching; some runs skip `--selftest` or their own scripts.
  4. Unprobed claims pass Plan review.
  5. -- Finish --
- **After:** Codex runs check formatting, `dotnet test` runs the tests, and briefs and Plans say what was checked.
  - 1. After a writable run whose work folder (`CODEX_WORKDIR`) has product C# differing from the item's base (merge-base with dev), the wrapper, outside the sandbox, adds one Format line to the result: clean, fixed, problems left, or "not checked" with why. This covers success, failure, timeout and a finished resume; no run snapshot is needed. Read-only runs skip.
  - 1.a. Gate and wrapper share one changed-line routine in `tools/format-lines.ps1`; gate Format results stay the same.
  - 1.b. Only whitespace is fixed, only in files absent from the base, not in one holding a line (with a letter or digit) removed elsewhere, and never when the work folder is on dev or main. Other problems are reported.
  - 1.c. Codex's exit code never changes; the formatter has a time limit. A usage-limit stop or limit-handling error says "not checked" and edits nothing (resume compares the files). A changed C# file in no checked project is named "not checked", never counted as clean.
  - 2. `global.json` selects Microsoft.Testing.Platform.
  - 2.a. `tools/app-inputs.ps1` self-test covers `global.json` and counts the new routine as an app input.
  - 3. The four ban lines allow `--selftest` with `ANTINOTEPAD_DATA` set to a disposable folder, where the run can build.
  - 3.a. `item.md`: run every changed script or say why not; name Claude's steps.
  - 4. `docs/planning.md`: a Plan line on how Windows, a library or a tool behaves names its probe or says "guess"; the Plan review flags a line with neither.
  - 4.a. Same file: behavior shared by several controls gets one shared table test plus a basic check per control; shared part first, then control families.
- **Pstack:** how (Codex audit), interrogate (Codex Plan review), tdd (failing first for After 1 and 2). Skipped: architect, reframe, lab (one small routine, nothing visible).
- **Assess:** None.
- **Expected time:** about 1 hour.
- **Must not change:** gate results, Codex exit codes, product code.
- **Scope questions:** one linear branch (recommended) or split by point; tier Medium or Low.
- **Failure rules:**
  - A file that exists on dev, or holds moved lines, is never rewritten.
  - A formatter failure or timeout says "not checked", never "clean", and the result is still written.
  - The gate gives the same Format status, counts and lines before and after the move, on a fixture with new, older and moved lines.
- **Scenarios:** `codex-format.ps1 -SelfTest` drives the real wrapper in a temporary repo and worktree with a stand-in `codex` and formatter: badly spaced new file fixed; older file reported, byte-identical; moved-lines file untouched; read-only skipped; broken and hung formatter "not checked"; failed, timed-out, resumed and usage-limit runs keep their exit code and result (all fail today). `dotnet test --project` before: 0 tests, exit 0; after: more than 0, and `-- --filter-class NoSuchClass` exits nonzero. A Plan review with the new text flags A51's old rule.
- **Test plan:** the self-test above plus one real `dotnet format` case, app-inputs self-test, gate Format comparison, `tools/package-release.ps1` without publishing. No UI check.
- **Gates:** full local gate (Format, Scope, LoopLint); Codex review for coupling; dev CI gate after merge (director).
- **Run table:** one Approve yes covers every row.
  | Run | Model:effort | Notes |
  |---|---|---|
  | build | gpt-6.1-terra:medium | terra |
  | fix (max 2) | gpt-6.1-terra:medium | high only by the step-up rule |
  | review | gpt-6.1-terra:medium | reviewer |
  | rule check | gpt-6.1-terra:medium | read-only: After 4 against A51's first card |
- **Needs from you:** Approve, tier, linear or split.

## Files
Codex:
- `.coord/tools/codex-run.sh`
- `.coord/tools/codex-format.ps1`
- `tools/format-lines.ps1`
- `tools/gate.ps1`
- `tools/app-inputs.ps1`
- `global.json`
- `.coord/templates/item.md`
- `.coord/templates/findings.md`
- `docs/agents.md`
- `docs/planning.md`
Claude before launch:
- `.codex/agents/lens-reviewer.toml`

## Contracts
None (no app behavior).

## Approve
"Plan approved" (2027-01-01), to "Approve the Plan at Medium tier, as one branch?"

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1.a: shared routine, gate uses it | gate Format line unchanged |
| 1 | A | 2 | terra:medium | After 1, 1.b, 1.c: post-run check | `codex-format.ps1 -SelfTest` prints PASS (Claude runs it) |
| 1 | A | 3 | terra:medium | After 2, 2.a: test runner setting | empty filter exits nonzero; app-inputs self-test prints PASS |
| 1 | A | 4 | terra:medium | After 3, 3.a: brief wording | no ban line without the exception |
| 1 | A | 5 | terra:medium | After 4, 4.a: planning rules | both rules present |

## For Codex
Role: terra (`docs/agents.md`), because the change is scripts and docs with one shared routine. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files.
- Claude's steps, not yours: the `.codex` line, real `dotnet format` and `dotnet test` runs, packaging, the rule check. Your self-test takes a stand-in formatter so it runs offline.
- Launch note: Claude runs the wrapper from a copy beside `codex-run.sh`.
- Build exactly the After lines. Run every changed script, or say which and why not.
- Never open, type into or close the app; a build's `--selftest` with a disposable `ANTINOTEPAD_DATA` is allowed. Offline only. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task Loop57-post-mortem-fixes -Offline`.
- Stop if Findings or Plan are wrong, a change outside Files is needed, or a third major fix is needed.
Report `.coord/reports/Loop57-post-mortem-fixes.md`, short: summary; changes by After line; behavior changes; out-of-scope files; deviations; lens review; checks run.

## Check
- Miss: found at build; cause env/code, Codex ended early with no blocker (run 1 on the missing self-test, run 2 on a sandbox-only Tests failure; the gate passes outside); caught by run result; should have been caught by the brief saying do not stop; lesson: name expected failures in the build brief. Fix 1 of 2 started at High.
- Review (reviewer, Terra medium): rework, 2 majors (verify failure counted as checked; no reason on query failure); plus 3 found by Claude checks (self-test not on the wrapper, limit-error exit code, unchanged lines reported). Cause code; caught by review and real runs. Fix 2 of 2 at High.
- Fix 2 (Terra high): all six items done; self-test fails on its own assertion (byte array from an if expression). A throwaway copy with that line changed prints CODEX FORMAT SELFTEST PASS.
- Claude checks: gate PASS pre-fix-2; dotnet test 58 passed, empty filter exit 8; app-inputs self-test PASS; real format: new file fixed, older file untouched and reported, moved-lines file untouched; gate Format old vs new identical (8 problems, 0 older; older branch not exercised); local release package built, nothing published; rule check FLAGGED: yes.
- Proven gap: the wrapper omits a problem the gate reports on the line before a changed line (moved-line fixture: gate 8, wrapper 7). Repeated entries are not merged in the result line.
- Fix limit reached: asked the user who makes the three one-line fixes.
- User, 2027-01-01, to "Shall I make the fixes, then have Codex re-review them?": "Yes, you fix". Claude edited (Advisor advice): byte[] assertion; one shared Test-FormatLineTouched for gate and wrapper; repeats merged; 3 s limit only for the hung case. New cases seen failing first, then CODEX FORMAT SELFTEST PASS.
- Gate comparison with older problems (throwaway clone): old and new gate both PASS, 5 older ignored.
- Re-review (reviewer, Terra medium): VERDICT: accept, no proven findings; saved as the -r2 review because it covers that round and the fixes after it.
- codex-use-check: no output.
- Difference: the formatter check keeps `exit 3` on a limit-handling error, as before this item (within plan). `CODEX_FORMAT_TOOL` and `CODEX_FORMAT_TIMEOUT_SEC` are test-only hooks (justified). The `-r2` fix used a shared `Test-FormatLineTouched` in format-lines.ps1 for gate and wrapper (within plan).
- Noticed (proposal, not started): Codex builds stop early because the sandbox fails the gate Tests step and `.coord/templates/item.md` says to stop on it; fix before A46b.
- Verdict: accepted.

## Hand test
none needed (nothing visible in the app).
