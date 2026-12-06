# T30-headless-visual-selftest-b5

## Summary
Applied the review rework to the visual rail self-test.

## Change list
- Observe the fade through rest for up to 1000 ms; only require an intermediate sample when no gap exceeds 60 ms, and report a skipped intermediate after a stall.
- Replace throwing sidebar and face lookups with actionable setup errors.
- Restore animation globals before best-effort window close.
- Poll the expected button hit-test result using a monotonic 1-second deadline.

## Checks
- `AVALONIA_TELEMETRY_OPTOUT=1 dotnet build product/AntiNotepad -c Debug -o build/T30-headless-visual-selftest-check`: passed, 0 warnings, 0 errors.
- `git diff --check`: passed.
- No app launch or runtime self-test performed.

## Deviations
None.
