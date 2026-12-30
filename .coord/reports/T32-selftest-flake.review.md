# T32-selftest-flake lens review

## Findings (proven)
None.

## Pending rows
None.

## Behavior changes check
Matches: the report covers the refusal details, director fixture, shortcut cleanup, and clock-driven rail sampling. `Assert-SelfTestResult` is called by `Invoke-CommitSelfTest`, whose production caller is `Test-CommitBuilds`; its fixture also exercises that runner. No product API contract changed.

## Scope and plan check
In plan: the four changed files are listed on the card. The director expectation matches the approved After 2.a; cleanup matches After 3.b. The fade checks full initial alpha, an intermediate alpha, positive alpha near the end, zero at the end, and monotonicity. The approved plan explicitly drops the screen-drew-the-fade claim. The report records the unproved forced-stall scenario and the build 4 sandbox limitation, followed by external mutation and 100-run results.

## Unproven risks
- The reflected Avalonia internal clock may change in a future dependency version; missing members fail the check explicitly.
- The forced old-stall versus new-clock comparison in the card was not demonstrated; the reported external evidence instead covers two mutations and 100 passing runs.

## Checks run
- Reviewed card, round briefs b1–b4, implementation and gate reports, full product/tools diff, surrounding code and relevant callers.
- `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest`: PASS (exit 0).
- Did not rebuild or run product self-tests in this review; the gate report records a passing build and self-test, and the implementer's report records the external mutation and 100-run proof.

VERDICT: accept
