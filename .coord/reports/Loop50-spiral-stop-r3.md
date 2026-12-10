# Loop50-spiral-stop-r3 report

## 1 Summary
Reserved `-r<N>` for rounds at Approve and made preview resolve rounds by task name and their named item card.

## 2 Change list
- `tools/approve.ps1:30,51,74` | Refuse reserved item endings and exercise the parser | After 3.a, r3 step 1.
- `docs/loop.md:78` | Document the reservation | After 3.a, r3 step 1.
- `.coord/tools/codex-preview.ps1:74,216,284` | Require the matching card for rounds, remove the heading guess, and cover round and item examples | After 3.a, r3 step 2.

## 3 Behavior changes
Approve refuses an item ID ending in `-r` plus digits and names the rename fix. Preview treats a task ending in that suffix as a round, requires a Card line naming the item before the suffix, and requires a bounded raise from r4 onward. Other endings are not rounds. Existing check/resume fingerprints retain their prior treatment.

## 4 Out-of-scope files
None edited by this round. The gate wrote its requested report and retained its build/data folders after failure.

## 5 Plan deviations
The gate failed on the app build; its filtered output identifies MSB3883 in AvaloniaEdit but does not show the underlying exception. No claim about its cause is supported by that output.

## 6 Lens review
Independent lens review remains for the item chat; no separate reviewer was launched in this run. Inspected the diff and the parser call paths locally; this is not an independent lens review.

## 7 Checks run and left for the item chat
- Approve parser self-test: PASS; actual `-DryRun` with `Loop1-demo-r4`: refused with rename instruction before Git.
- Preview self-test: PASS, including the requested item, r2, r4, bounded raise and review cases, plus wrong-card refusal.
- Heading search: only `## Request` in a self-test fixture; no heading test in round logic.
- `git diff --check`: PASS.
- Offline gate: FAIL only at app build (MSB3883); app self-test skipped. Seam, tokens, contract, format, scope, loop lint and size passed. See `.coord/reports/Loop50-spiral-stop-r3.gate.md`. Item chat should check the build outside this sandbox and arrange the independent re-review.

## 8 Hand checks
None for this script and documentation change.
