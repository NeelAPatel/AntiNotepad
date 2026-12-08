# Loop42-checks-by-changed-files

## Change list
- `tools/app-inputs.ps1`: shared conservative path classifier and path self-test (Plan: shared list).
- `tools/gate.ps1`: changed-file selection, full-check overrides and loop-only skips (Plan: Gate).
- `tools/merge-preflight.ps1`: shared per-commit selection, wrong-skip refusal and fixtures (Plan: Preflight).
- `tools/umbrella-mock.ps1`: fixture dependencies and current hook/card expectations (Plan: test plan).
- `.claude/skills/next-task/SKILL.md`, `.claude/skills/merge-task/SKILL.md`, `docs/loop-sessions.md`, `docs/dev-loop.md`, `docs/agents.md`, `.coord/templates/item.md`, `round.md`, `review.md`: launch and check wording (Plan: Wording).

## Behavior changes
Loop-only changes skip app-only gate steps; unknown paths, check scripts, CI, explicit full mode and a base branch without an active merge require full checks. Preflight refuses a skipped build if the branch includes an app input. Dev copies are opened only when UI checks are planned.

## Plan deviations
Full gate and real app self-test were not run: this card explicitly says never launch AntiNotepad, while the required full gate launches it. The app-input fixture instead verifies full-path selection with dotnet unavailable; it intentionally fails Build and does not prove a full gate passes. Tests ran in an isolated fixture rather than temporarily modifying product files in this worktree. An initial fixture accidentally included an untracked shim, selecting the full path; the run was interrupted during build before a runnable executable was produced. No app launch was observed.

## Checks
- `app-inputs.ps1 -SelfTest`: PASS.
- `merge-preflight.ps1 -SelfTest`: PASS, including loop-only READY and wrong-skip rejection.
- `umbrella-mock.ps1`: PASS (12/12).
- Isolated docs-only gate: PASS, app-only steps SKIP, LoopLint PASS, Scope WARN (fixture has no card).
- Isolated app-input gate: full path selected; Build deliberately failed because dotnet was unavailable; app checks did not run.
- `git diff --check`: PASS.

## Remaining
The required full offline gate and app self-test remain unverified. Independent review and item-side Check remain outstanding. No product contracts changed.
