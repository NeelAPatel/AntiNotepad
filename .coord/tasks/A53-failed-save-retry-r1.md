# A53-failed-save-retry-r1: gate failures and review findings

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\fix\A53-failed-save-retry
Card: .coord/tasks/A53-failed-save-retry.md
Goal: every failed save is retried and warned about correctly, and the gate passes.

Rework round of `A53-failed-save-retry` (`docs/loop.md`). Read the item card first: its Plan, Files, Contracts and "For Codex" section still apply unless this file says otherwise. This run is approved: do the work, do not ask for approval.

Tier: High
Role: worker, because the findings are about timing and shared state

## Why this round
Gate: selftest rows `store-unavailable-save-noop` and `store-folder-returns` fail; `UI/PadWindow.cs` is 726 lines, max 687. The size check stops at its first failure and hid two more: `SelfTest/Notes.cs` is 626 and `SelfTest/Contracts.cs` is 604, limit 600.
Review (`.coord/reports/A53-failed-save-retry.review.md`, read it): 5 proven majors.
1. `Store.Flush()` returns true when a previously available folder has disappeared (both returns). Fail there; the startup-unavailable no-op stays.
2. Move the save and retry code out of `PadWindow.cs` into a new partial `UI/PadWindow.Save.cs`. Do not raise any size limit.
3. A save in flight while the pad opens loses its warning (After 5). Decide visibility when the save completes, and keep a visible request when callers share one batch. Cover the in-flight-while-hidden and shared-batch cases.
4. An older result must never override a newer one, in both directions. An older success must not cancel a newer failure's retry. An older failure must not warn or start a retry after a newer save succeeded. Test both.
5. Card "Scenarios" requires a check that a blocked dirty note causes fewer writes under repeated failure and that retries stop after a success. The selftest only checks `SaveRetry` state.
6. Size (user, 2027-01-02): put the retry checks (existing and new) and the body of the `failed-save-retry` contract row in a new `SelfTest/SaveRetry.cs`; `Contracts.cs` keeps only the reference to it. `Notes.cs` and `Contracts.cs` must both end at 600 lines or fewer. Do not raise or add any size limit. Keep every other product `.cs` file you touch within its limit: 600, or its listed max in `tools/size-exceptions.tsv` (`PadWindow.cs` 687, `SelfTest/Store.cs` 697); `Model/Store.cs` is 559.
Also: show the hidden-then-open and folder-return journeys FAIL with their part of the fix temporarily disabled, then restore it, and say so in the report. Fix 3 and 4 with a test that failed first.

## Change to the plan
None.

## Computer rule
- **Computer rule (user, verbatim):** "Normal builds, tests, the gate, short repeats and the app's own background work are fine; don't stop to ask about them. Anything you start must have an end: a set number of runs or a time limit, and nothing left running when the step is done. Warn me with ⚠️⚠️ and wait for my yes only before something meant to strain the PC, or likely to keep it near full CPU or memory for more than a few minutes. This covers Codex and helpers too. The retry this ticket adds is part of the app, so this rule doesn't block it."

## Files
- `product/AntiNotepad/Model/SaveRetry.cs`
- `product/AntiNotepad/Model/Store.cs`
- `product/AntiNotepad/UI/PadWindow.cs`
- `product/AntiNotepad/UI/PadWindow.Save.cs`
- `product/AntiNotepad/UI/SaveTiming.cs`
- `product/AntiNotepad/SelfTest/Notes.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Store.cs`
- `product/AntiNotepad/SelfTest/SaveRetry.cs`
- `product/AntiNotepad.Tests/PadHarness.cs`
- `product/AntiNotepad.Tests/NoteSafetyJourneys.cs`
- `docs/testing.md`
- `docs/architecture.md`

## Done means
Offline checks only.
- The six points above are fixed; 1 to 5 each have their named test.
- Build 0 warnings and `SELFTEST PASS`. `pwsh -NoProfile -File tools/gate.ps1 -Task A53-failed-save-retry-r1 -Offline` passes.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | Move save code to PadWindow.Save.cs and retry checks to SelfTest/SaveRetry.cs; Flush fails on a disappeared folder | gate contract and selftest rows pass |
| 1 | A | 2 | main | Findings 3 and 4 (both directions), tests first | new tests fail before, pass after |
| 1 | A | 3 | main | Finding 5 and the two not-yet-red journeys | checks pass; red runs reported |
| 1 | A | 4 | main | Gate | gate PASS |

Report: `.coord/reports/A53-failed-save-retry-r1.md`, in the card's report format.
