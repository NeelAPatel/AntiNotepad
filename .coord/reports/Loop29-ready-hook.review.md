# Loop29-ready-hook lens review

## Findings (proven)
1. [major] tools/merge-preflight.ps1:320 - Stamp I/O changes the preflight result, violating the explicit output/exit-code contract. Proof by exact path: after all checks pass, New-Item and WriteAllText (320-321) run under ErrorActionPreference=Stop, inside the outer try. An unwritable main-checkout build/ready directory or stamp makes either throw; the catch at 336-345 then prints READY: no plus the exception and exits 1, replacing the previously successful READY block and exit 0. Neither operation existed in dev. Smallest fix: isolate stamp maintenance from the existing preflight result and output, and add an inaccessible-stamp fixture asserting identical output and exit code to the pre-change command. Keep a missing stamp rejected by the hook.
2. [major] tools/merge-preflight.ps1:313 - A call from the wrong worktree destroys another item's valid readiness evidence. Proof by exact path: first pass -Ready for item X, producing its tip stamp. Invoke this script from worktree Y with -Task X -Ready. Lines 220-223 still select the shared main-checkout stamp for X; line 239 adds 'run -Ready from the item worktree' to problems; line 313 deletes X's stamp even though X's tip and checks have not changed. A director subsequently quoting the previously valid READY for X is blocked at tools/ready-check.ps1:77, and X must rerun preflight. This also happens to an item deliberately checked from the main checkout. Smallest fix: validate the invocation's item checkout before permitting shared-stamp invalidation; cover pass-in-X, rejected-call-in-Y, then quoted-READY-in-director as one fixture. This follows the plan's blanket 'on fail delete' wording but introduces the false block the review brief asks to prevent.

## Behavior changes check
Report's list vs the diff: missing the stamp-I/O-induced output and exit-code change in finding 1. The described shared stamp creation/deletion, opt-in checking, turn-wide assistant scanning, fail-open errors and post-reply Stop timing otherwise match.

Callers checked: /review-task's final command and the new /ready-task both invoke -Ready and paste its output; finding 1 changes their result. /merge-task's director and child preflights omit -Ready, so stamp maintenance does not run for those calls. tools/umbrella-mock.ps1 exercises preflight as a fixture caller. Hook callers are the new Stop and PreToolUse(SendMessage) settings entries; both use the project script and correct Mode values. Existing PreToolUse(Bash), UserPromptSubmit and SessionStart entries compare equal to dev after JSON parsing.

## Scope and plan check
All five implementation files serve the approved After steps. No product, poteto-gate or user-level settings edits; READY formatting and merge instructions are unchanged on successful stamp I/O. Finding 1 breaks Must not change. Finding 2 exposes a coupling in the approved invalidation rule, rather than an unrelated hunk.

The diff also includes the item's approval/card updates and implementer report. These are item coordination artifacts; the card records Findings/Plan/Approve, not an unrelated implementation change. The implementation report's 'None' under Plan deviations does not disclose finding 1. The supplied current gate is PASS at HEAD 67e56891; the implementer report still describes an earlier gate FAIL and is stale on that point.

## Unproven risks
- A merged item whose local branch remains but whose stamp is absent/stale is still blocked when quoted: ready-check.ps1:72-78 does not inspect ancestry. No retained merged item branch was available here to replay that lifecycle.
- Very large individual JSONL records repeatedly rescan/copy the accumulated partial line (ready-check.ps1:22-25,44); the reported 21 MB transcript with a short latest turn does not establish behavior within the 15-second timeout for a large current-turn record.
- Hook settings are valid JSON and follow existing command-hook structure; actual Stop/PreToolUse dispatch and live hook JSON were not exercised. Sample local SendMessage transcript inputs include a message field, but that is not verification of hook dispatch.

## Checks run
- Read-only git diff dev...HEAD, changed-file context, item card, implementer report, current gate, and preflight callers inspected; findings above use the skill's exact-code-path proof option.
- pwsh -NoProfile -File tools/ready-check.ps1 -SelfTest: READY-CHECK SELFTEST PASS. Fixtures cover the three historical READY texts, matching/stale stamps, valid director quotation, SendMessage, READY: no, active Stop guard, missing transcript, no matching branch, and opt-out.
- Existing hook entries compared structurally against dev: PreToolUse=True, UserPromptSubmit=True, SessionStart=True; settings JSON parses successfully.
- CRLF trimming and UTF-8 decoding inspected: decoding occurs after complete byte lines are assembled, including across 64 KB boundaries. No defect proven there.
- Stamp lookup uses the first worktree consistently in writer and reader; tip comparisons are case-sensitive. Branch suffix matching ignores absent local branches (explicitly covered by the selftest) and rejects multiple matches. stop_hook_active intentionally skips validation under the approved plan; the correction turn is consequently not revalidated.
- Tracked working tree was clean before writing this report; the supplied untracked review brief was left untouched. No port binding, AntiNotepad launch, branch switch, merge or repository commit performed. Gate and merge-preflight selftest were not rerun.

VERDICT: rework
