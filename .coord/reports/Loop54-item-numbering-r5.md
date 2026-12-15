# Loop54-item-numbering-r5

## Summary

Wired the item name check into approval. Two requested outcomes are blocked by existing prerequisites: `-Task` is mandatory for the parser self-test, and the main checkout has neither the Loop54 card nor issued-number counters in `.coord/directors.json`. The checker therefore refuses Loop54 before approval can proceed. Neither prerequisite is within this round's permitted changes. Lens review found no proven defects.

## Change

- `tools/approve.ps1:249` | Capture both streams from `item-id.ps1 check` and refuse nonzero exits with its trimmed output.

## Checks

`pwsh -NoProfile -File tools/approve.ps1 -ParserSelfTest` (exit 1):
```text
approve.ps1: Cannot process command because of one or more missing mandatory parameters: Task.
```

`pwsh -NoProfile -File tools/approve.ps1 -Task A99-never-issued -Check` (exit 1):
```text
APPROVE: FAIL (item name refused: Number was never issued.)
```

`pwsh -NoProfile -File tools/approve.ps1 -Task Loop54-item-numbering -Check` (exit 1):
```text
APPROVE: FAIL (item name refused: Number was never issued.)
```

Additional diagnostic: `pwsh -NoProfile -File tools/approve.ps1 -Task Loop54-item-numbering -ParserSelfTest` exits 0 and prints `Uncited After 1.a: - 1.a. Recover state; add it to a Steps row.` followed by `APPROVE PARSER SELFTEST PASS`. Running `item-id.ps1 check Loop54-item-numbering` directly also exits 1 with `Number was never issued.`
