# Loop44a-directors-table-r3: four faults found by probing the built guard

Card: .coord/tasks/Loop44a-directors-table.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44a-directors-table

Rework round of `Loop44a-directors-table` (`docs/loop.md`). Read the card first: its Plan, Contracts and "For Codex"
section still apply. Rounds one and two are committed on this branch. Never commit; never launch AntiNotepad; never edit
STATUS or the card. Use short commands with `login:false`; PowerShell has no `{a,b}` path expansion.

Tier: Medium
Role: worker, because the fixes are in the merge guard and shared title matching.

## Why this round
The run is not finished until every numbered line is done. Do not end after reading or after a partial edit.
Each fault below was reproduced by running `tools/merge-guard.ps1` with fake transcripts.
1. Safety. With a broken working list and a readable committed copy, a chat titled `Master list review` ran a guarded
   `git push origin dev` (exit 0). Cause: `Get-DirectorTitleMatch` matches a numbered role with no number. A numbered role
   is a director title only when a space and digits follow the role name, then a word boundary (as on `dev`:
   `^(Master|Loop Hub|Roadmap Hub) \d+`). With the list healthy the same chat is wrongly told "retired director"; it must
   get the ordinary non-director refusal. `PStack Manager` (number null) still matches by name. Add selftests for both
   list states, including a title such as `Loop Hub notes`.
2. The broken-list warning is never seen: it goes to stderr and the guard exits 0, which Claude Code shows to nobody.
   When the committed copy is in use and the guard allows a guarded step or a `/merge-task` prompt, print one JSON object
   `{"systemMessage":"<warning>"}` on stdout. When it blocks, put the warning in the stderr reason. Prompts and commands
   the guard does not guard stay silent. Add selftests that read stdout of a child process.
3. `tools/merge-preflight.ps1 -Ready` fails when neither list copy is readable, which is true for this item until it
   merges (the main checkout has no list yet; `Get-ReadyDirector` throws). The READY block must still print, with a WARN
   that the list cannot be read and the card's `Director:` text (title and link as written) marked unverified. The guard
   itself keeps refusing when neither copy is readable. Add a preflight fixture.
4. `tools/playground/loop-map.html` still states director numbers (the "Which director" card). Point it at
   `.coord/directors.json` with no numbers, keeping the page's card format.

Small wording fix with 1: the retired-director refusal says "send /merge-task alone"; include the item ID when known,
else `<ID-slug>`.

## Change to the plan
None. `tools/playground/loop-map.html` is added to Files under the card's contract "No script or current doc states a
director number outside the list".

## Files
- `tools/loop-common.ps1`
- `tools/loop-common.selftest.ps1`
- `tools/merge-guard.ps1`
- `tools/merge-preflight.ps1`
- `tools/playground/loop-map.html`
- `docs/claude-hooks.md`

## Done means
Done means: selftests of merge-guard, loop-common, merge-preflight and start-card, loop-lint and `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44a-directors-table-r3 -Offline` all pass with new cases for faults 1 to 3; any check that cannot run in the sandbox is named with its exact error.

Report: `.coord/reports/Loop44a-directors-table-r3.md`: changes, root cause, upstream, downstream, checked, not checked.
