# Loop24-loop-check-fixes: Loop check fixes left from Loop23b

Item card (`docs/loop.md`).

Tier: Medium · tools (loop scripts and hooks, no product code)
State: accepted
Branch: created at Approve (`approve.ps1`)
Overrides: none

## Request
User, 2026-11-28 (to Loop Hub 5): "Start the Loop23 follow-ups and any remaining items that we need to run post loop23 deployment".
- **Goal:** land the loop-script fixes Loop23b-hook-lint-audit proposed and Loop23 left open.
- **Scope (from `.coord/research/Loop23b-hook-lint-audit.md` sections 3-4 and the Loop23 card's Noticed line):**
  - `tools/files-overlap.ps1`: a card with no `## Files` is treated as missing (PowerShell empty-array becomes `$null`).
  - Card-section check before the last report (proposal 4: reuse the `merge-preflight.ps1` card parser as a `-Check`), WARN only.
  - One shared hook error log (proposal 8: `Write-HookError` into `build/hook-errors.log` in empty catches).
  - `loop-lint.ps1`: drop the `feat-only` rule; `stale-version` compares against `docs/loop.md` "Loop version".
  - poteto Stop hook: quick exit before JSON parsing on past-first-turn calls.
  - Stale text in script headers (`catch-up.ps1`, `files-overlap.ps1`, `codex-run.sh` example id).
  - Ask the user at Plan (do not decide): per-rule `guard.mode` (section 4 first bullet).
- **Not in scope:** `director-notes.ps1` (Loop22-handover-orchestrator owns it), `docs/loop.md` and `.coord/lessons.md` (Loop25-doc-budgets), `docs/playbook.md` and `docs/loop-sessions.md` (Loop22).
- **Constraints:** checks warn, block only safe invariants; fail-open hooks; offline Codex checks; `-SelfTest` per changed script. Codex builds.

## Findings
Read the audit sections 3-4 against the live scripts (Medium tier: six small script fixes, no product code; fail-open hooks and the WARN-only rule limit risk).
- `tools/files-overlap.ps1:25-27`: `Get-CardFiles` returns `@()` when `## Files` is missing or empty; PowerShell unrolls it to `$null`, so line 36 throws "No card" for a card that exists. Fix: return the array with a leading comma and keep `$null` only for a missing file.
- Card-section check: `tools/merge-preflight.ps1:169-181` already parses Request, Plan, Approve, Check, Hand test via `Test-UnfilledSection`, but only at merge and by throwing. A `-Check` mode that prints WARN lines (exit 0) and runs before the last report needs the parser factored into a shared function in `tools/loop-common.ps1` (it has a selftest file).
- Hook error log: empty catches at `guard-bash.ps1:224`, `loop-card.ps1:11`, `session-where.ps1:54`, `start-card.ps1:65`, `title-hint.ps1:215` (`install.ps1:175` is not a hook; leave it). `poteto-gate.ps1` already logs to its own file. Plan: `Write-HookError` in `loop-common.ps1`, itself wrapped so it can never throw; hooks that do not load loop-common get a 3-line inline copy.
- `tools/loop-lint.ps1:51` `feat-only` rule: drop. `stale-version` (line 49) is a fixed regex for v1/v2; change to flag `loop vX.Y` text whose version differs from `docs/loop.md` line 7 "Loop version: v6.0.0". Note `loop-lint.allow` may hold entries for the removed rule.
- `tools/poteto-gate.ps1` Stop mode (lines 66-85): it parses every transcript line with `ConvertFrom-Json` before it can return `past-first-turn`. Plan: a raw-string pre-scan that counts real user turns (user type, not tool_result, not isMeta) and exits 0 on the second one, before any JSON parsing; keep the current path as the fallback; extend the selftest ("later turn" case).
- Stale text: `catch-up.ps1:2` ("Loop v5.3.0"), `files-overlap.ps1:2` ("Loop v3.1"), `.coord/tools/codex-run.sh:9` example id `A1-function-contract-separation` (an old-style name). Drop version numbers from headers so they cannot go stale.
- `guard.mode` today is one file, `tools/guard.mode`, for all rules; the hard blocks are `guard-bash.ps1:96-104` (merge in a worktree, switch to main/dev in a worktree) plus installed-copy and push-to-main walls.
- No overlap with Loop22 (`director-notes.ps1`, playbook, loop-sessions), Loop25 (`docs/loop.md`, lessons), T23 (CI). `loop-common.ps1` is shared; the only other item likely to touch it is none in flight.

## Plan
Files (one Codex run, steps in this order, each ends with its `-SelfTest`):
1. `tools/files-overlap.ps1`: empty-Files fix, header text; add a selftest case (card without `## Files` passes).
2. `tools/loop-common.ps1` (+ `loop-common.selftest.ps1`): `Write-HookError`; shared `Get-CardSectionProblems`.
3. Five hook scripts: empty catch calls `Write-HookError`.
4. `tools/merge-preflight.ps1`: use the shared parser; add `-Check` (WARN only, exit 0); call it from the existing last-report step only if one exists, else document the command on the card.
5. `tools/loop-lint.ps1` (+ `loop-lint.allow` cleanup): drop `feat-only`; version-aware `stale-version`.
6. `tools/poteto-gate.ps1`: quick exit before JSON parsing; selftest.
7. `tools/catch-up.ps1`, `.coord/tools/codex-run.sh`: header text.
Check: `-SelfTest` for each changed script, `loop-lint.ps1` clean for the touched files, gate run, `files-overlap` against in-flight items. No product code, so no hand test beyond running the scripts; Codex checks stay offline. Open question below is not in this build.

## Approve
User answered (2026-11-28): keep one `guard.mode`; per-rule split deferred. Evidence: `build/guard.log` (225 lines, log-only) has 35 merge and 18 installed-copy would-be BLOCKs, several false positives, plus 75 guard crashes; fix the rules before splitting modes. `guard-bash.ps1` and `guard.mode` stay untouched.
Approved by the user 2026-11-28 (Stop hook quick exit kept in).

## Check
Item chat review (2026-11-28), read the full diff and re-ran checks myself (Codex checks were offline):
- `-SelfTest` PASS: files-overlap (new), poteto-gate (new later-turn case), merge-preflight; `loop-common.selftest.ps1` PASS. `loop-lint.ps1` PASS (budget WARNs only: loop.md, lessons.md, this card; Loop25 owns the first two).
- `files-overlap.ps1 -Task Loop24-loop-check-fixes` PASS; `merge-preflight.ps1 -Check` prints WARN lines and exits 0.
- Reviewed: hooks stay fail-open (every `Write-HookError` call is guarded or loop-common is already loaded); `guard.mode` and guard rules untouched; merge-time throwing behaviour unchanged.
- Not run: live hooks in a real session (poteto Stop quick exit is selftested on a synthetic transcript only); the first real use shows in `build/poteto-gate.log` and `build/hook-errors.log`.
- Codex review (reviewer, `.coord/reports/Loop24-loop-check-fixes.review.md`): VERDICT rework, two findings. (1) major: the Stop pre-scan trusted raw text, so JSON-escaped `isMeta` or `tool_result` records counted as a second user turn and skipped first-turn enforcement. (2) minor: `stale-version` rejects legitimate history lines. Rework r2 (brief `-r2`, Codex quick, report `.coord/reports/Loop24-loop-check-fixes-r2.md`): the pre-scan falls back to the JSON path on any unicode escape or unfamiliar user layout, with two regression selftests; `stale-version` skips lines containing since, introduced, history, changelog, formerly, before or until. Re-ran: poteto-gate `-SelfTest` PASS, loop-lint PASS.
- Verdict: accepted.

## Hand test
No UI. Hand test: none (scripts only). Optional: after merge, watch `build/hook-errors.log` for entries from the five hooks.

## Files
- `tools/files-overlap.ps1`
- `tools/loop-common.ps1`
- `tools/loop-common.selftest.ps1`
- `tools/guard-bash.ps1`
- `tools/loop-card.ps1`
- `tools/session-where.ps1`
- `tools/start-card.ps1`
- `tools/title-hint.ps1`
- `tools/merge-preflight.ps1`
- `tools/loop-lint.ps1`
- `tools/loop-lint.allow`
- `tools/poteto-gate.ps1`
- `tools/catch-up.ps1`
- `.coord/tools/codex-run.sh`

## Codex brief
Role: terra, shell fixes across several scripts that need some reasoning. Goal: land the Loop23b loop-script fixes in this worktree; fail-open hooks, checks WARN only, no product code.
Work in the order of `## Plan` (steps 1-7); do NOT touch `tools/guard-bash.ps1` rules or `tools/guard.mode` (user declined the per-rule split), but the empty catch at `guard-bash.ps1:224` may call `Write-HookError`.
Details:
- `files-overlap.ps1`: `Get-CardFiles` must return an empty array (not `$null`) for a card with no or empty `## Files`; only a missing file returns `$null`. Add a selftest. Drop version numbers from the header.
- `loop-common.ps1`: add `Write-HookError` (appends `<time>\t<script>\t<message>` to `build/hook-errors.log`; never throws) and a shared card-section parser moved out of `merge-preflight.ps1`; extend `loop-common.selftest.ps1`.
- Hooks `loop-card`, `session-where`, `start-card`, `title-hint`, `guard-bash`: empty catches call `Write-HookError`; behaviour and exit codes unchanged. Hooks that cannot load loop-common get a 3-line inline copy.
- `merge-preflight.ps1`: use the shared parser; add `-Check` (prints WARN lines for missing or unfilled Request/Plan/Approve/Check/Hand test, always exit 0). Do not change the merge-time throwing behaviour.
- `loop-lint.ps1`: remove `feat-only`; `stale-version` flags `loop vX.Y.Z` text whose version differs from the "Loop version" line in `docs/loop.md` (read at run time); clean `loop-lint.allow` entries for removed rules. Do not edit `docs/loop.md`.
- `poteto-gate.ps1` Stop mode: before any `ConvertFrom-Json`, raw-string pre-scan the transcript and exit 0 once a second real user turn is seen (user line, not tool_result, not isMeta); keep the existing path as fallback; extend selftest ("later turn").
- `catch-up.ps1` header: remove the version number; `.coord/tools/codex-run.sh` line 9 example id: use a current-style id such as `Loop24-loop-check-fixes`.
Done means (offline only): `-SelfTest` passes for each changed script that has one; `pwsh tools/loop-lint.ps1` shows no new problems in touched files; `tools/files-overlap.ps1 -Task Loop24-loop-check-fixes` PASS; `git diff --stat` stays inside the card's `## Files`. Do not run git writes. Report at `.coord/reports/Loop24-loop-check-fixes.md`: per step what changed, selftest output, anything skipped.

Before the last report, run `pwsh -NoProfile -File tools/merge-preflight.ps1 -Check -Task Loop24-loop-check-fixes` for WARN-only card section checks; no existing last-report step was found.
