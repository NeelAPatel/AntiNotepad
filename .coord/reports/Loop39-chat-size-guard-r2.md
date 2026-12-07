# Loop39-chat-size-guard-r2 report

## Summary
Reworked shared state, transcript scanning and new-chat advice in the guard.

## Change list
- Added per-session cross-process locking, atomic state replacement and best-effort event logging; prepare override output before clearing saved messages.
- Filter transcript entries in a compiled scanner with a 9.5-second scan deadline; use generic advice if the deadline is near or advice fails.
- Handle a missing transcript silently, correct director note lookup and first-user extraction, include error reasons in the event log, and omit empty new-chat fields. Updated hook documentation.

## Behavior changes
Parallel refusals retain both messages; an unavailable event log no longer interrupts hand-back. A missing transcript means zero usage; a garbage transcript produces the broken-guard notice. The guard falls back to generic advice if advice cannot be prepared.

## Out-of-scope files
No product source changes. The offline gate generated its normal report and build outputs.

## Deviations
The scanner traverses the transcript forward rather than seeking backward and stopping at the latest usage. It filters and retains only relevant entries and passed the requested synthetic timing check, but does not stop as early as possible. Its deadline is checked between lines, not during a single very large line or a blocking filesystem operation; advice filesystem calls are not independently interruptible. These limits need review before relying on a strict overall deadline.

## Checks run
- Guard self-test: PASS, including parallel calls, locked event log, missing and garbage transcript, director title, reminder/meta handling, empty fields, and 600,000 trailing entries under 10 seconds. Temporary self-test folder removed by the test.
- Offline round gate: PASS on retry. First run failed the product visual-rail exit fade check; retry passed. Loop lint reported the existing card budget warning.

## Hand checks
No live checks performed; offline-only instruction. No installed app interaction, branch switch, merge or commit.
