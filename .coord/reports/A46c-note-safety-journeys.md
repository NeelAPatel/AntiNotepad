# A46c-note-safety-journeys: build report (built by the item chat, claude-sonnet-5-6 medium)

## Change list
- `product/AntiNotepad.Tests/PadHarness.cs`: seed, open, restart, key, click, waits, disk reading and reload.
- `product/AntiNotepad.Tests/NoteSafetyJourneys.cs` (new): six journeys.
- `product/AntiNotepad.Tests/DeleteUndoJourney.cs`, `HoverJourney.cs`: use the helper; assertions unchanged.
- `docs/testing.md` (new); `AGENTS.md` links to it.

## Behavior changes
None. `git diff dev -- product/AntiNotepad` is empty.

## Plan deviations
- Blocked save (After 7): the test holds the note's body file as well as `index.json`. With only the index held, the app writes the new body text first, so "disk still has the old text" (added at Approve) would be false. The handles allow reading and block replacing.

- `Reload` loads a new Store on a copy of the folder, not on the live one. A plain read of `index.json` blocks the pad's file replace (probe: 48 of 97 replaces failed; 0 of 97 with full sharing).

## Review fixes
- Autosave journey waits for the text and its index entry (it could read between the two writes).
- Blocked save: a second step holds only `index.json` and expects the prompt again.
- `docs/testing.md`: Delete-then-Undo no longer listed as proof of saving; blocked save means Quit; timing note added.
- A failed disk wait now prints the last save error.
- Reload reads every note body from its copy, then gives the note-text hooks back to the open pad.
- Blocked save waits for the second prompt after the first Retry, then checks the disk has the new text. Before, it could match the first prompt before Retry had run, so that step proved nothing.
- The disk check alone cannot tell Retry from the autosave (a version that waited on the disk passed with Retry disconnected); the second prompt is what shows Retry ran.

## Open
- One run under full CPU load timed out on "move later". Unexplained; not seen at normal load and not chased.

## Noticed
- A failed save of order-only changes (such as a move) shows a toast and is not retried until the next edit or quit (`PadWindow.SaveTimerTick`). Read, not run. No app change here.
- `HoverControlTests.BrushTransitionReversesFromCurrentPaint` fails under full CPU load (existing test).

## Out-of-scope files
None.

## Proof
- Tests: 64 of 64, 10 runs one after another at normal load, 12.4 to 13.0 s, build 0 warnings. Version run: the test folder `product/AntiNotepad.Tests` at Git tree b71ec940 (all review follow-ups in).
- Retry disconnected again on that test code: only the blocked save failed, waiting for the second prompt.
- Each app action disconnected for one run, then restored:

| Disconnected | Journeys that failed |
|---|---|
| autosave write | typed text, delete forever, move, slot undo |
| restore from Trash | restore after restart, delete and Undo |
| delete forever removal | delete forever |
| move earlier | move (at "one place earlier") |
| move later | move (at "one place later") |
| slot undo | slot undo |
| Retry | blocked save |
