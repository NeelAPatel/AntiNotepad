# Loop44a-directors-table-r4 lens review

## Findings (proven)
None.

## Behavior changes check
The r4 report matches the fix diff. Finding 1 is fixed: the card lookup and director wording are caught locally, and the guard child-process selftest refuses both a directory and an exclusively locked card. Finding 2 is fixed: a stale card role resolves to its current title without the old session ID; the shared-reader selftest reached and passed that assertion. Finding 4's indentation is corrected. Current directors retain the existing typed-command and item-ref checks; the r4 diff does not alter their allowed path, including the parse-failure path.

## Scope and plan check
In plan: the r4 changes implement the approved refusal and READY behavior, with corresponding fixture checks. Earlier finding 3 is retained as within plan by the item chat's explicit decision; no new deviation found. The map addition was documented in r3. Item cards and reports are workflow artifacts.

## Unproven risks
- Missing, unreadable or malformed transcripts and other pre-existing outer-catch errors fail open on dev; Loop44r owns fail-closed behavior.
- Live hook-host presentation and the first actual merge were not exercised.

## Checks run
- `merge-guard.ps1 -SelfTest`: PASS, including child-process locked and directory card cases and current-director checks; no Git push, merge or branch was executed.
- `loop-common.selftest.ps1`: stale-role and current-role assertions passed; the later `card waiting warning` assertion failed. Its temporary directory was placed inside this worktree as required for review probes, so `loop-card.ps1` resolved that fixture to the parent Git checkout instead of reading fixture STATUS. The r4 gate reports the original check passed.
- Read the r4 fix and full item diff, earlier review, card, briefs, reports and gate; traced list-reader, title-matcher and READY callers and compared guard failure paths to dev. Existing r4 gate reports PASS at f0b5832e; no app or full gate was run in this review.
- `git diff dev...HEAD --check`: PASS. The guard selftest's existing missing-transcript case appended a diagnostic to ignored `build/merge-guard.log` outside the designated probe folder; no other intentional workspace edits were made apart from this report.

VERDICT: accept
