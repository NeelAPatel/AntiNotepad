# A53-failed-save-retry-r2: one write per retry wait, and the quiet show

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\fix\A53-failed-save-retry
Card: .coord/tasks/A53-failed-save-retry.md
Goal: a blocked save is written once per retry wait, and every way of showing the pad tries it again.

Rework round of `A53-failed-save-retry` (`docs/loop.md`). Read the item card first; its Plan and "For Codex" still apply unless this file says otherwise. This run is approved: do the work, do not ask for approval.

Tier: High
Role: worker, because the findings are about timing and shared state

## Why this round
Re-review `.coord/reports/A53-failed-save-retry-r1.review.md` (one major) and the design review (two small items).
1. Major: a shared save batch keeps only the first caller's note schedules (`UI/PadWindow.Save.cs` around lines 176-194), so a failed batch leaves a later edit's deadline armed. Store the schedules on `SaveObservation` and overwrite them beside `Generation` and `Warn`. Say on `QueueSave` that the same task means the same batch. An edit made after the last queued save keeps its own normal save time: clear only the times the failed save covered (user, 2027-01-02).
2. The synchronous `Save` failure keeps note schedules while the queued one removes them. Use one shared failure method.
3. `ShowQuietly` (`UI/PadWindow.cs`) does not try the failed save. Do what the normal show does (After 5), without taking focus.

Failing scenarios, each shown failing first:
- Saving blocked; edit a note, save queued; edit again and queue inside the same batch; the batch fails. Before the shared retry is due there is no further write, and the wait doubles once.
- Saving blocked; a save is queued, then the note is edited again and no further save is queued; the queued save fails. The later edit keeps its own normal save time.
- The same after a synchronous `Save` fails with a note scheduled.
- Saving blocked, pad hidden, long save delay; the pad is shown quietly: a save is tried at once and the warning shows.

## Change to the plan
None.

## Computer rule
- **Computer rule (user, verbatim):** "Normal builds, tests, the gate, short repeats and the app's own background work are fine; don't stop to ask about them. Anything you start must have an end: a set number of runs or a time limit, and nothing left running when the step is done. Warn me with ⚠️⚠️ and wait for my yes only before something meant to strain the PC, or likely to keep it near full CPU or memory for more than a few minutes. This covers Codex and helpers too. The retry this ticket adds is part of the app, so this rule doesn't block it."

## Files
- `product/AntiNotepad/UI/PadWindow.cs`
- `product/AntiNotepad/UI/PadWindow.Save.cs`
- `product/AntiNotepad.Tests/NoteSafetyJourneys.cs`
- `docs/testing.md`

## Done means
Offline checks only.
- The scenarios fail before their fix and pass after; the later-edit one guards behavior that must stay, so show it fails if that time is cleared too.
- The item chat then runs the A53 tests 5 times in a row; do not do that yourself.
- No product `.cs` file over its limit (600, or its listed max; `PadWindow.cs` 687). Do not raise any limit.
- Build 0 warnings and `SELFTEST PASS`. `pwsh -NoProfile -File tools/gate.ps1 -Task A53-failed-save-retry-r2 -Offline` passes.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | main | The scenario tests | new faults fail |
| 1 | A | 2 | main | The three fixes | all pass |
| 1 | A | 3 | main | Gate | gate PASS |

Report: `.coord/reports/A53-failed-save-retry-r2.md`, in the card's report format.
