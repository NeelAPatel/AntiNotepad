# Loop44a-directors-table lens review

## Findings (proven)
1. [major] tools/merge-guard.ps1:204 - A non-director can get a guarded command allowed when the referenced card exists but cannot be read. `Test-Path` accepts a directory, then `ReadAllText` throws; the outer catch at line 436 logs and exits 0. A fixture with a healthy directors list, title `item chat`, typed `/merge-task A1-test`, a directory at `.coord/tasks/A1-test.md`, and `git push origin dev` returned exit 0. An unreadable file has the same exception path. Catch card-read errors locally and return a generic refusal, or require a readable leaf and refuse on read failure.
2. [major] tools/loop-common.ps1:154 - A retired card director is discarded instead of resolving that director's role to its current title. With the shipped list, `Get-ReadyDirector 'Director: Loop Hub 6 local_abc123' 'A1-test' <fixture>` returned `Master 8`, although the approved r2 brief requires the card's role at its current number, `Loop Hub 7`, with the stale link removed. This sends READY to a different director for cross-area work. If the title matches a retired role, return that row's current title before trying prefix ownership.
3. [major] tools/merge-preflight.ps1:322 - The new dirty-list exception also applies to the item checkout, although the plan allows the main checkout's list to ride the next merge. An uncommitted item-branch change to `.coord/directors.json` passes this check; `tools/gate.ps1:47` also omits it from the dirty head marker. READY can therefore refer to a passing gate and committed branch that exclude the tested local list change. Restrict the exception to the primary checkout and treat item-checkout list changes as dirty.
4. [minor] tools/merge-guard.ps1:179 - The `$item` assignment is indented one level less than the surrounding retired-director branch. Align it with the return for readability.
5. [minor] .coord/reports/Loop44a-directors-table-audit.md:76 - `git diff dev...HEAD --check` reports a new blank line at EOF. Remove the extra blank line.

## Behavior changes check
The r2 and r3 reports cover the principal shared-reader, guard, READY, lint and dirty-list changes. Missing: item-checkout dirty-list changes are ignored by preflight and gate, as distinct from the planned primary-checkout exception. The original incomplete report's bootstrap concern was superseded by r2's working-copy-first explanation; the old guard handles the first merge, and the new guard reads the newly merged working list afterward.

## Scope and plan check
The script, settings and documentation hunks serve the approved plan or r3's added loop-map file. The item-checkout dirty-list exception deviates from the main-checkout allowance (finding 3). The READY fallback also deviates from r2's card-role requirement (finding 2). Item cards and reports in the diff are workflow artifacts.

## Unproven risks
- A live Claude hook-host session and the first actual merge were not exercised; warning display and merge sequencing were assessed from code and prior reports.
- Unreadable list recovery was assessed from the local catches and reported fixture tests; OS-level access-denied list fixtures were not run.

## Checks run
- Fixture probe: healthy list, non-director and ordinary missing card: guarded push refused, exit 2; directory in place of card: exit 0 (finding 1). No Git push was executed.
- Fixture probe: retired Loop Hub card for A item returned `Master 8` and no link (finding 2).
- `git diff dev...HEAD --check`: failed on audit report blank line (finding 5).
- Read full item diff, card, r2/r3 briefs and implementation/gate reports; traced shared reader and title-matcher callers. Existing r3 gate reports PASS; no app, build, selftest, real merge, push or branch command was run in this review.
- The failing guard probe appended one diagnostic to the existing ignored `build/merge-guard.log`; the guard writes there in its outer catch. Cleanup of `build/Loop44a-directors-table-review` was rejected by the execution approval system, so the temporary folder remains.

VERDICT: rework
