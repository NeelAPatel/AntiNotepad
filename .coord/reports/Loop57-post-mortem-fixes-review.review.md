# Loop57-post-mortem-fixes-review lens review
## Findings (proven)
1. [major] .coord/tools/codex-format.ps1:70 - A failed verification is treated as a completed check whenever its output contains even one matching diagnostic. For example, if `dotnet format` prints a normal C# diagnostic and then fails before completing, the nonzero exit is ignored, lines 71-79 report only `problems left`, and any earlier fixes remain. This violates the card's formatter-failure rule (.coord/tasks/Loop57-post-mortem-fixes.md:53) and After 1's outcome requirement (line 36). Distinguish the expected verify-no-changes exit from an incomplete formatter execution and report `not checked` on failure.
2. [major] .coord/tools/codex-format.ps1:43 - When the Compile-item query fails or its output cannot be parsed, lines 44-46 add file names to `$unchecked` but discard the reason; line 78 returns only `not checked: <files>`. A missing project at line 42 is handled the same way. Thus an unavailable project or failed query does not say why it could not be checked, contrary to After 1 (.coord/tasks/Loop57-post-mortem-fixes.md:36). Include the project-specific reason alongside the affected files.
## Pending rows
- None.
## Behavior changes check
Report's list vs the diff: missing that a failed Compile-item query reports affected files without a reason, and that a failed verification with matching diagnostics is reported as problems left.
## Scope and plan check
The functional hunks serve the Plan and the listed Files; the report discloses the incomplete real-wrapper self-test. The card's gate comparison, real formatter, test/filter, packaging and rule checks remain unverified as the report states. Known issues supplied in the review brief are excluded from these findings.
## Unproven risks
- A moved line reindented while moving may evade the exact text comparison in tools/format-lines.ps1:29-35; confirm the intended definition of a moved line and exercise it with a real formatter.
- A failed Git diff in the shared routine is not checked for a nonzero exit; assess whether it can lead to unsafe classification in the supported environment.
## Checks run
- Read the complete wrapper and formatter, shared routine, gate extraction, remaining diff, card, brief, report and stop rules; traced both callers of the shared routine and the wrapper result and limit paths.
- Bash could not start in this sandbox, as stated in the brief; no real-wrapper execution was attempted. Real formatter and gate comparison were not run.
VERDICT: rework
