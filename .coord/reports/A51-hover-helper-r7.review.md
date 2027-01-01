# A51-hover-helper lens review

## Findings (proven)
1. [major] product/AntiNotepad.Tests/HoverWiringGuard.cs:30 - The guard excludes every file whose basename is `PointerState.cs`, rather than just the shared helper. A new `UI/Controls/Inputs/PointerState.cs` containing `control.PointerEntered += ...` is filtered out before the regex and allowlist comparison, so the test passes without seeing that new subscription. This breaks card Plan After 1: the guard must fail on new hover wiring under `UI/Controls` and an unlisted site. Limit the exclusion to the exact relative path `PointerState.cs` at the controls root.

## Pending rows
- None.

## Behavior changes check
The whole-item report lists the toast pressed/drag-off fix, disabled toggle wash, disabled dropdown preview and selected-row initial paint. These match the relevant changes; no other proven user-visible behavior change found. The earlier stopped-build report is superseded by the whole-item section.

## Scope and plan check
The product changes serve After 1–8. The missing shared-table cases and toggle fade gap are explicitly accepted in the card and r7 report. No unrelated product hunk or unlisted plan deviation found. The guard exclusion above falls short of After 1.

## Unproven risks
- Selector rows have observers on both the highlight and its containing item; event ordering in native pointer capture and reattachment merits the planned hand check.
- Native number-button hold and slider capture/drag remain for the planned hand test; the headless suite does not establish those paths.

## Checks run
- Read the card, round briefs, implementer and gate reports, product diff, helper consumers, guard, and relevant state/timer paths; compared the existing self-test diff and plan bounds.
- `dotnet build product/AntiNotepad.Tests/AntiNotepad.Tests.csproj -c Debug -o build/A51-hover-helper-review -m:1 -p:NuGetAudit=false -p:UseSharedCompilation=false`: passed, 0 warnings, 0 errors.
- `build/A51-hover-helper-review/AntiNotepad.Tests.exe`: 58 total, 0 failed, 0 skipped.
- Gate report records build, self-test, seam, tokens, contract, format and scope passing; not independently rerun. Screen and native interaction checks not run.
- Removed the review build folder. No product files edited.

VERDICT: rework
