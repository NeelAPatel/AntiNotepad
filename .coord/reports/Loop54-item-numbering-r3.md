# Loop54-item-numbering-r3 report

## Summary
Implemented the item-numbering command and its isolated self-test.

## Change list
- `tools/item-id.ps1`: allocation, locking and atomic replacement, completion, display, name checks, eras, and temporary-root self-test.
- `.coord/reports/Loop54-item-numbering-r3.md`: this report.

## Checks run
- `pwsh -NoProfile -File tools/item-id.ps1 -SelfTest`: PASS. Covers reservations, working state, missing words, concurrent calls, name checks, era reset and old-era lookup, and rejection of an unreadable directors file during new-era.
- Lens review found that new-era did not read directors.json; fixed and self-test rerun. The new check also exposed and fixed JSON array handling across eras.
- Real directors.json and eras.json were not modified; the test uses its own temporary fixture.

## Anything left
- Later runs own real data seeding, integrations, other card changes, and the gate.
- The brief says a step letter is accepted whenever its number is at most `last`, but also requires `A5x-bad` to fail against a fixture with `last` 47 and no item 5. The implementation requires an item record for the number as well; this satisfies the required test but narrows the literal step rule for unrecorded numbers.
