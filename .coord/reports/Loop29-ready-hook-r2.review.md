# Loop29-ready-hook-r2 lens review

## Findings (proven)
None. Both earlier major findings are fixed:

1. Stamp write failure preserves preflight output and exit code. In tools/merge-preflight.ps1:331-335, tip lookup, directory creation and WriteAllText are inside a silent local try/catch. Failure continues into the original READY formatter and exit 0. The formatter through the success exit compares equal to dev after newline normalization. The fixture at :185-188 places a regular file at build/ready, forcing directory creation to fail; it asserts exit 0 and case-sensitive equality of all captured output lines against the successful baseline. It passed. This is runtime output-line evidence plus exact-code-path proof; raw output bytes were not independently compared against a dev executable.
2. A wrong-worktree call preserves the item's stamp. tools/merge-preflight.ps1:251 adds the literal 'run -Ready from the item worktree'; :325 tests that exact string before deletion. The fixture at :178-184 first verifies the passing stamp equals the item tip, invokes the copied script in a separate detached checkout, requires a nonzero exit and that specific problem, then verifies the original stamp still exists and equals the item tip. It passed. The outer catch at :350-354 contains no stamp deletion.

## Behavior changes check
Report's list vs the diff: matches. Stamp writes are best effort, wrong-worktree failures preserve stamps, ordinary failed READY checks in the item checkout invalidate them, and unexpected outer exceptions retain them as explicitly required by the round brief.

The List[string].Contains call is exact element equality, not substring matching. An in-memory probe returned True for the emitted literal and False for 'run -Ready'. The producer and consumer literals match exactly. Other failures accompanying a wrong-worktree error still preserve the stamp, as required.

The fixtures do not pass merely because the second checkout has missing reports: they require the wrong-worktree diagnostic as well as failure. The blocked-directory fixture repeats the same command against unchanged fixture inputs, without another Run-Fixture amendment between baseline and comparison. The subsequent restore assertion and failed-item-checkout deletion assertion (:190-194) prevent absence of an initial stamp from making invalidation coverage vacuous.

Callers inspected: /review-task and /ready-task invoke -Ready; /merge-task invokes ordinary preflight, including its child workflow; tools/umbrella-mock.ps1 invokes preflight in fixtures. Their command interfaces and existing output paths remain intact. Stop and SendMessage hook registrations use the matching modes. Existing Bash, UserPromptSubmit and SessionStart hook entries compare structurally equal to dev.

Stamp reader and writer still select the first worktree as the shared location. tools/ready-check.ps1:72-78 resolves the current branch tip and requires a matching stamp. Retaining a stamp after the newly exempted failures does not make an old-tip stamp pass: the unchanged reader rejects it, verified in both Stop and Send fixtures. A retained matching-tip stamp remains evidence of the earlier successful run, consistent with the approved tip-based contract.

## Scope and plan check
In plan. Reviewed git diff dev...HEAD and the isolated round-two implementation diff. The round-two implementation changes only tools/merge-preflight.ps1 and its fixtures; the cumulative hook, skill and documentation hunks serve the original approved plan. Coordination cards and reports describe this item. No unrelated implementation hunks or unlisted deviations found; no product or user-level settings changes.

## Unproven risks
- Actual Claude Stop/SendMessage dispatch remains unverified; offline fixtures establish script behavior, not installed hook integration.

## Checks run
- pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest: exit 0; MERGE PREFLIGHT SELFTEST PASS. Includes obstructed stamp directory, wrong-checkout preservation, successful stamp restoration and ordinary failure invalidation.
- pwsh -NoProfile -File tools/ready-check.ps1 -SelfTest: exit 0; READY-CHECK SELFTEST PASS. Includes missing stamps, matching stamps, director quotation and stale stamps in Stop and Send modes.
- Read-only comparison: original READY formatter/success block matches dev; exact Contains semantics confirmed; settings JSON parses and existing hook entries compare equal.
- Supplied round-two gate report inspected: GATE: PASS at 6de507f49523c58d41b66ed21cedbf9132a8952b. Gate was not rerun because this review prohibits AntiNotepad launch.
- Working tree was clean before the report. Only this review report was edited; selftests used isolated temporary repositories. No ports, AntiNotepad launch, branch switch, merge or repository commit performed.

VERDICT: accept
