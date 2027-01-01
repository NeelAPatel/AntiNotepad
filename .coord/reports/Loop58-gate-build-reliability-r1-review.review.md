# Loop58-gate-build-reliability-r1 lens review

## Findings (proven)
1. [major] `tools/lock-holders.ps1:45` - A single-quoted file in an MSBuild error is parsed incorrectly if the unquoted project suffix contains an apostrophe. A probe with `error MSB3061: Unable to delete file 'C:\obj\ref.dll'. Access is denied. [C:\Users\O'Brien\project.csproj]` returned `Lock: C:\obj\ref.dll'. Access is denied. [C:\Users\O`, so Restart Manager is queried for the wrong path and cannot name the holder of `C:\obj\ref.dll`. The first single-quote alternative does not apply to this wording; the final alternative treats the apostrophe in the project suffix as the closing quote. This breaks Plan After 2, card line 41, which requires holder details or a fallback per held file. Recognize the end of the quoted file independently of apostrophes in the project suffix, and cover this error wording in the parsing checks.

## Pending rows
- None.

## Behavior changes check
The report accurately describes the covered apostrophe examples and initialization fallback, but the changed parser does not retain the correct path for the proven error above. The prior double-quoted apostrophe example and the specified single-quoted .NET wording are covered by the added checks; the broader file-attribution finding remains open for the changed parsing path. The helper-load finding is closed: the gate catch reports the error and either workers, none found, or that enumeration is unavailable.

## Scope and plan check
The changed hunks serve After 2; no unrelated changes or unlisted scope deviations found. The two gate callers preserve failure: Build records the original key error lines before adding diagnostics and records FAIL; Tests includes the original test-build output in its failure exception. The helper-load catch catches worker enumeration failure as well. Neither changed path stops a process; the self-test cleanup targets its own child. No product layering or visible UI changes apply. No shared state, deferred work or new resource lifetime was introduced by the fix.

## Unproven risks
- None.

## Checks run
- Read the card, fix brief and report, previous review, stop rules, fix diff, changed helper, both gate callers and surrounding failure paths.
- Ran `Get-LockHolderReport` on the MSB3061 line above: the malformed `Lock:` line reproduced the finding; sandbox holder lookup then failed with a device error. No process was started or stopped by the probe.
- Relied on the user-provided outside-sandbox lock self-test and real-gate checks; did not rerun them. The implementer reported forced helper-load failure and worker-unavailable output. The hover test is out of scope.

VERDICT: rework
