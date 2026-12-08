# Loop44a-directors-table-r4: two review faults and one indentation slip

Card: .coord/tasks/Loop44a-directors-table.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44a-directors-table

Rework round of `Loop44a-directors-table` (`docs/loop.md`). Read the card first, then findings 1, 2 and 4 in
`.coord/reports/Loop44a-directors-table-r3.review.md`. Never commit; never launch AntiNotepad; never edit STATUS or the
card. Use short commands with `login:false`.

Tier: Medium
Role: worker, because the first fault lets a non-director's merge step through.

## Why this round
The run is not finished until every numbered line is done. Both faults were reproduced by the item chat.
1. Safety. With a healthy list, a chat titled `item chat` that typed `/merge-task A2-test` ran a guarded
   `git push origin dev` (exit 0) when `.coord/tasks/A2-test.md` was locked by another program, or was a folder. Cause:
   the guard has already decided to refuse, then reads the card to word the refusal; the read throws and the outer catch
   allows the step. Fix the pattern: after the refusal is decided, nothing used for its wording may let the step through.
   Any error while choosing the director to name gives the generic refusal. Check the whole of `Get-Reason` for the same
   shape. Leave the outer fail-open rule for other errors as it is (Loop44r owns it). Selftest both cases through a child
   process.
2. `Get-ReadyDirector` given `Director: Loop Hub 6 local_abc123` for item `A1-test` returned the A owner. Required: when
   the card names a role in the list at another number, return that role's current title with no session id; only a card
   with no listed role falls back to the prefix owner. The selftest line that asserts the prefix owner for a stale card
   is wrong; correct it.
3. Fix the mis-indented `$item = Get-RequestItem` line in the parse-failure branch of `tools/merge-guard.ps1`.

Review finding 3 (the dirty-list allowance also applies in an item checkout) is not to be changed: it matches how STATUS
and settings are already treated.

## Change to the plan
None.

## Files
- `tools/merge-guard.ps1`
- `tools/loop-common.ps1`
- `tools/loop-common.selftest.ps1`
- `tools/merge-preflight.ps1`

## Done means
Done means: selftests of merge-guard, loop-common, merge-preflight and start-card, loop-lint and `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44a-directors-table-r4 -Offline` all pass with new cases for faults 1 and 2; any check that cannot run in the sandbox is named with its exact error.

Report: `.coord/reports/Loop44a-directors-table-r4.md`: changes, root cause, upstream, downstream, checked, not checked.
