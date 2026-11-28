# Loop23h-approve-cap-by-activity: the Approve cap counts active work, not waiting items

Child of `Loop23-dev-loop-neostack`.

Tier: Low · tools/script plus text, no product code
State: pending (plan ready, waits for Approve)
Branch: `chore/Loop23h-approve-cap-by-activity` in `.claude/worktrees/chore/Loop23h-approve-cap-by-activity` (created at Approve)
Overrides: none

## Children
None.

## Request
User, 2026-11-28 (via Loop23e-codex-use, confirmed to the director): the cap of 3 counts hand test and waiting items, so idle items block new starts. Count active work only (building, rework, checking, Codex running); items waiting on the user only WARN at about 6. Fold in Loop23b #1: one shared branch-prefix rule so `loop/` and `D/` work.

## Findings
- **Kind and why:** process; today 4 rows past Approve, only Loop23e has Codex running.
- **Now:** `approve.ps1:63` and `loop-card.ps1:23` count the same 8 states (approved, building, rework rN, checking, accepted, ask-user, hand test, hand-tested). Approve blocks at `>= Cap` (default 3, user-only `-Cap`); the hook only warns above 3. The prefix list `feat|fix|refactor|docs|chore` is in `approve.ps1:6` and 4 other scripts (Loop23b #1); `D/D5-public-prep` does not fit.
- **Active vs waiting:** active = `building`, `rework rN`, `checking`, or Codex running for that item. Waiting on the user = `approved`, `accepted`, `ask-user`, `hand test`, `hand-tested`.
- **Codex running:** `usage.tsv` is appended only after a run ends (`codex-run.sh:50`), so it cannot show a live run. Live signal: `.coord/logs/<ID-slug>*.<role>.log` written within 15 min with no ledger row for that task and role at or after its last write.
- **Where / Risk:** Approve is the only block; a wrong count blocks a start or lets a 4th build. Leak: `approved` items no longer count, so many could be approved before any builds; the waiting WARN at 6 bounds it.
- **Options:** (A, chosen) block at active >= Cap, WARN at waiting >= 6. (B) count `approved` as active: A39c-style items keep blocking. (C) warn only: drops the user-owned cap.
- **Source:** own scout; `.coord/research/Loop23b-hook-lint-audit.md` (#1).

## Plan
- **After:** new `tools/loop-common.ps1` (dot-sourced): `Get-LoopCounts` (active, waiting from STATUS lines plus running slugs), `Test-CodexRunning`, and one prefix rule `^[A-Za-z][A-Za-z0-9]*/<ID-slug>$`. `approve.ps1` blocks on active >= Cap and prints a WARN at waiting >= 6; `-Prefix` takes any such word. `loop-card.ps1` prints `WARNING: N items active (cap 3).` and a waiting WARN at 6. The four other scripts use the shared prefix rule; the ID-slug part stays strict. `-Cap` is untouched; no env or file raises it.
- **Expected time:** about 1 hour, request to merge.
- **Must not change:** the Approve step and card checks, `-Cap` default 3 and user-only bypass, overlap check, STATUS format, phase cards, `/merge-task`, exit codes and messages other than the count lines.
- **Scope questions:** None.
- **Test plan:** `tools/loop-common.selftest.ps1`: (1) 3 hand test + 1 approved = active 0, pass; (2) 3 building = `cap` fail; (3) umbrella rows and the `-Task` row skipped; (4) fresh log with no ledger row = running, with row or stale = not; (5) waiting 6 = WARN only; (6) prefix accepts `feat/A1-x`, `D/D5-x`, rejects `x/y`; (7) `loop-card.ps1 -Root <fixture>` lines; (8) `merge-preflight.ps1 -SelfTest` passes; then `approve.ps1 -DryRun` on real STATUS.
- **Gates:** `tools/gate.ps1 -Task Loop23h-approve-cap-by-activity -Offline` (scope, loop-lint); Codex runs the selftest offline.
- **Needs from you:** Approve; later, nothing visible to hand test.
- **Left for later:** `loop-lint.ps1` feat-only rule, item template branch line, `merge-task/branches.md:17`, wiki, selftest in the gate, Loop23e's Codex marker.

## Files
- `tools/loop-common.ps1` (new)
- `tools/loop-common.selftest.ps1` (new)
- `tools/approve.ps1`
- `tools/loop-card.ps1`
- `tools/merge-preflight.ps1`
- `tools/files-overlap.ps1`
- `tools/catch-up.ps1`
- `tools/worktree-check.ps1`
- `docs/loop.md` (cap sentence; shared)
- `docs/playbook.md` (cap row; shared)
- `docs/decisions.md` (dated note on item 13)

## Contracts
None (no product code).

## Approve
"Approve" (user, 2026-11-28)

## For Codex
Role: terra (`docs/agents.md`), because a normal multi-file script change with fixture tests. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- Build exactly the Plan's "After" for the Files above; no drive-by changes. If the Findings are wrong, stop and report that.
- Offline checks only (no ports, servers, browser). Never edit `.coord/STATUS.md` or this card. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task Loop23h-approve-cap-by-activity -Offline`.
- Done means: the Test plan cases exist and pass; `-Cap` is never read from env or files.

Report `.coord/reports/Loop23h-approve-cap-by-activity.md`, short.

## Check
Gate PASS against base `chore/Loop23-dev-loop-neostack` (one earlier product selftest FAIL was a tmp-file lock in `shortcut-map`, unrelated; rerun PASS). `loop-common.selftest.ps1` PASS, `merge-preflight.ps1 -SelfTest` PASS. Real STATUS count: active 0, waiting 1; live hook prints no warning. Bounds: within plan (11 files). Noticed: approve.ps1 cannot dry-run from a worktree, so the director runs it from the main checkout. Misses: None.

## Hand test
None (not visible); director checks one real `approve.ps1 -DryRun`.
