# Loop57-post-mortem-fixes-r2: review findings and the real-wrapper self-test

Card: .coord/tasks/Loop57-post-mortem-fixes.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop57-post-mortem-fixes

Rework round of `Loop57-post-mortem-fixes` (`docs/loop.md`). Read the item card first; its Plan, Files and "For Codex" section apply unless this file says otherwise. This is the last automatic fix run, so finish everything here in one turn.

Tier: Medium (same as the card)
Role: terra, High effort by the step-up rule.

## Why this round
Review `.coord/reports/Loop57-post-mortem-fixes-review.review.md` (VERDICT: rework) plus Claude's checks.

1. **Self-test does not drive the wrapper** (card, Scenarios). `codex-format.ps1 -SelfTest` only mocks functions in its own process.
2. **Exit code changed.** The limit-handling-error path in both the run and resume branches of `codex-run.sh` now exits with Codex's code. It exited 3 before this item; restore `exit 3` and keep the "not checked" result line.
3. **Pre-existing problems reported.** `codex-format.ps1` lists every diagnostic in a checked file; `$n` is computed and unused. Keep only diagnostics on lines in `$touched` for that file, as the gate does. Keep the line short: at most 5 entries as `relative/path.cs:line CODE`, then `and N more`.
4. **Review 1.** A nonzero `--verify-no-changes` exit counts as complete whenever one diagnostic matches. Accept only the exit code that means "changes needed" (2 for `dotnet format`) with diagnostics; any other nonzero exit is `not checked` and restores the backups.
5. **Review 2.** A missing project or a failed or unreadable Compile query must say why next to the affected files.
6. In `format-lines.ps1`, a failed `git diff` (nonzero exit) must throw, not yield an empty line set. The gate's results for successful diffs stay the same.

## The real-wrapper self-test
You cannot start bash in your sandbox. Write it anyway and read it through carefully; Claude runs it outside.
- Build a temporary repo (branch `dev`, then an item branch in a `git worktree`). Copy into it the real `codex-run.sh`, `codex-format.ps1` and `tools/format-lines.ps1`.
- Put stand-in `.coord/tools/codex-preview.ps1` (exits 0) and `codex-feed.ps1` in the temp repo. The feed stand-in handles the modes the wrapper calls (`retire`, `result`, `limit`, `resume`, `resume-failed`, `clear`); an env variable picks the `limit` exit code (0 usage limit, 1 not a limit, 2 handling error), and `resume` writes the nine NUL-separated plan fields the wrapper reads.
- A stand-in `codex` is a bash script in a temp folder that you put first on `PATH` inside the bash call. An env variable sets its exit code.
- Start the wrapper with Git's bash, found from `Get-Command git` (`<Git>\bin\bash.exe`), never plain `bash` (that can be WSL). Use forward-slash paths.
- Stand-in formatter: `codex-format.ps1` may read `CODEX_FORMAT_TOOL` (a `.ps1` run with `pwsh` in place of `dotnet`) and `CODEX_FORMAT_TIMEOUT_SEC` (default 120). These are test hooks only.
- Scenarios, each asserting the result file's Format line and the wrapper's exit code: badly spaced new file fixed; older file reported and byte-identical; problem on an untouched older line not reported; moved-lines file untouched; read-only skipped; broken formatter, hung formatter (short timeout), and verify failing with a diagnostic and another exit code give `not checked`; failed run, timed-out run (stand-in exits 124), resumed run, usage limit, and limit-handling error (exit 3).
- On failure print which scenario failed and the wrapper's output. On success print `CODEX FORMAT SELFTEST PASS`. Clean up the temp folder.

## Change to the plan
None.

## Files
Required: every file this round may change.
- `.coord/tools/codex-run.sh`
- `.coord/tools/codex-format.ps1`
- `tools/format-lines.ps1`

Never touch `.coord/tools/codex-run.loop57-copy.sh`: it is the wrapper running you.

## Done means
Offline checks only.
- All six items above are done and every scenario is written.
- `codex-format.ps1` and `format-lines.ps1` parse without errors. A self-test that fails only because bash cannot start in the sandbox is expected; say so and carry on.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop57-post-mortem-fixes-r2 -Offline` passes, apart from the sandbox-only Tests "Build FAILED" with 0 errors.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | Items 2 to 6 | code changed |
| 1 | A | 2 | main | Item 1: real-wrapper self-test | every listed scenario written |

Report: `.coord/reports/Loop57-post-mortem-fixes-r2.md`, in the card's report format.
