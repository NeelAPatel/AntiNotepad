# Loop50-spiral-stop-r2 report

## 1 Summary
Implemented both requested review fixes. Preview self-test passes; the offline gate failed in the build, so this round is not ready for acceptance.

## 2 Change list
- `tools/merge-preflight.ps1` | compare limits numbers with the selected review's numbered major/blocker findings; add exact, unknown and missing-number fixtures | After 4.
- `.coord/tools/codex-preview.ps1` | identify rounds relative to the resolved card; refuse ambiguous round briefs without a Card line; exercise suffixed item and round through preview | After 3.a.
- `.coord/tools/codex-preview.ps1` | make the existing effort fingerprint self-test independent of the initial effort | verification support.

## 3 Behavior changes
Limits require the exact set of numbered major/blocker findings. A card ending in `-r4` is its own item; its `-r4` round requires a raise. A distinguishable round brief without Card must name its card before preview.

## 4 Out-of-scope files
No source files outside the two requested files. The gate wrote its report and kept build output after failure.

## 5 Plan deviations
No plan change. The missing-Card refusal closes an ambiguity found during the lens review.

## 6 Lens review
Independent lens review found one major: a round brief without Card could bypass the guard. Added a fail-closed check and regression case; preview self-test passes afterward. Reviewer recheck: no further proven major (accept).

## 7 Checks
- Preview `-SelfTest`: PASS after changes.
- Preflight parser: PASS; `-SelfTest` not run because it creates Git repositories. Item chat must run it, including the new fixtures.
- `git diff --check`: PASS.
- Offline gate: FAIL, MSB3883 in AvaloniaEdit build; selftest skipped; other gate checks passed. A separate build with the gate's telemetry setting reproduced MSB3883 and reported access denied to a local dotnet named pipe. This is not a .NET first-run setup failure. The gate output does not include that detail; item chat must rerun the gate in a suitable environment.

## 8 Hand checks
None requested; loop scripts only. Item chat: run preflight SelfTest and rerun offline gate before review.
