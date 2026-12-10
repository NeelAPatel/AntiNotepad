# Loop50-spiral-stop build report

## 1 Summary
Implementation is present; handback is required. The offline gate failed before compilation in .NET first-run setup. This diff includes merge-preflight, so the gate requires the full app build and would launch AntiNotepad for selftest if the build succeeded; the card forbids launching it. S1, S3 real run and S5 require the item chat. Not ready for review or merge.

## 2 Change list
- `docs/stop-rules.md:1` | review, stop, user decisions and limits | After 3, 3.a, 4.a, 4.b, 7.
- `docs/loop.md:60`, `docs/agents.md:29`, `docs/loop-sessions.md:82` | links and accepted-limits handoff | After 3, 4.a, 7.
- `.coord/templates/review.md:21`, `.coord/templates/item.md:37` | review scope, numbered After, scenarios and counts | After 1.a, 1.b, 2, 8.
- `tools/merge-preflight.ps1:214` | limits handoff and S1 cases | After 4.
- `.coord/tools/codex-preview.ps1:22` | launch bounds and S2/S4/S6 cases, preserving check fingerprints | After 3.a, 6.
- `tools/approve.ps1:31`, `tools/files-overlap.ps1:34` | After parser and merged-clean overlap guard with fixtures | After 5, 5.a.

## 3 Behavior changes
Reviews use the card scope and stop rules; user-recorded limits can permit READY on a non-accept review. Preview checks bounded round raises and restricted Files on launch; existing approval checks retain their fingerprint. Approve requires every numbered After line in Steps. Overlap skips only a merged branch clean in its declared files, and fails on Git errors.

## 4 Out-of-scope files
None edited other than this expressly requested report and the gate-generated report. Card and STATUS untouched. Claude-owned files were not edited.

## 5 Plan deviations
The prior run wrote some implementation before the scenarios. Gate could not pass and a successful full gate would launch the app contrary to the card. Limits checking validates the presence and syntax of the stated finding numbers; it does not compare them with the review report. The user quote's authorship likewise requires the item chat to verify.

## 6 Lens review
Applied the lens checklist as a self-review, not a separate reviewer. Found and fixed preview selftest's dependency on this card being present when copied into another fixture. A separate review remains for the item chat; no acceptance verdict claimed.

## 7 Checks run and left for the item chat
- Preview `-SelfTest`: PASS; includes S2, S4 and unchanged approval check. Approve `-Task Loop1-demo -Prefix chore -ParserSelfTest`: PASS, reports uncited 1.a and accepts the template example.
- PowerShell parsing of preflight and overlap: PASS. `git diff --check`: PASS. Old stop wording absent and loop.md smaller than dev.
- Gate: FAIL, .NET first-run setup could not create a file; app build and selftest not completed. Seam, tokens, contract, format, scope, loop lint and size passed. Gate report has details.
- Read-only overlap entry point: FAIL, shared `tools/merge-preflight.ps1` with Loop33-review-one-command; hot-file warning also reported.
- Item chat must run S1, S3 real run, S5, the full gate in an authorized environment, and the separate review. S5 fixture makes a temporary Git worktree; it was not run here.

## 8 Hand checks
Item chat: verify user's exact limits quote and open findings before accepting a non-accept review; resolve the full gate and the reported overlapping item before continuing.
