# A46b-steady-hover-tests: build report (built by Claude, no Codex run)

## Summary
The hover fade tests no longer fail on a slow moment and now catch a jump; the guard skips one file by path.

## Change list
| file | what | Plan line |
|---|---|---|
| `product/AntiNotepad.Tests/HoverControlTests.Toggles.cs` | toggle-family fade stepped by hand; error 0.005 | After 1 |
| `product/AntiNotepad.Tests/HoverControlTests.cs` | row and toast: 600 ms fade in the test, sample at 200 ms, 700 ms waits, error 0.01 | After 2 |
| `product/AntiNotepad.Tests/HoverWiringGuard.cs` | skip `UI/Controls/PointerState.cs` by path | After 3 |

## Behavior changes
None in the app. Test program takes about 9.4 s on this PC (about 6 s before).

## Out-of-scope files
None.

## Plan deviations
None in code. The `A46b` row stays in `.coord/pending.md` (brief: edit only the item's STATUS row); the director removes it at merge.

## Checks run
- New tests, one plant at a time (all removed, diff unchanged after):
  - 60 ms stall in both fade tests: all pass (5 fade cases, plus the guard).
  - jump in toggle, segmented, chips: that case fails (3 plants).
  - `face.Transitions = null` before the reversal: row and toast fail.
  - second `UI/Controls/Buttons/PointerState.cs` with pointer wiring: guard fails.
- Before the change, in a copy of dev: 70 ms stall failed toggle, segmented, chips, row and toast; a 40% segmented jump passed 3 of 3.
- Limit (same numbers, throwaway copy): 250 ms stall passes, 300 ms fails for row and toast.
- Full test program 10 times in a row: 58 of 58 each.
- Gate: PASS.

## Hand checks for the user
None (nothing visible).
