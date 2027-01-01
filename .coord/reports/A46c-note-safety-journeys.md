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

## Out-of-scope files
None.

## Proof
- Tests: 64 of 64, 10 runs in a row, 11.9 to 12.2 s, build 0 warnings.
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
