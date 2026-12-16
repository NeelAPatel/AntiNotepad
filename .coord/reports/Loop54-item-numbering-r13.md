## Summary

Implemented After 9-11. The four round-specific Done checks pass. The separate card-wide offline gate failed during the app build; see Checks run.

## Change list

- `.coord/directors.json`: removed director item lists and recorded Era 0.
- `tools/loop-common.ps1`, `tools/loop-common.selftest.ps1`, `tools/merge-guard.ps1`: use the card's director or generic routing; tolerate legacy item properties.
- `tools/item-id.ps1`: ignore cards present at the era boundary in the one-slug check, reject every unrelated current card, fail on an unreadable boundary, and record HEAD for new eras; expanded self-test.
- `tools/roadmap/eras.json`: set the Era 0 end and Era 1 boundary to `a2b7b5e4`.
- `docs/claude-hooks.md`, `docs/loop-sessions.md`, `docs/playbook.md`, `docs/wiki/Who-Does-What.md`, `docs/decisions.md`: describe prefixes as usual areas open to any director; tag the six historical names.
- Preserved the existing r12 `tools/loop-lint.ps1` change. Lens review found a matching current card could mask another conflicting card; fixed and covered by a mixed-card fixture.

## Checks run

- `pwsh -NoProfile -File tools/item-id.ps1 -SelfTest`: PASS, including a temporary copy issuing and checking A48-A55, old and new conflicting cards, missing and unreadable boundaries, and new-era HEAD.
- `pwsh -NoProfile -File tools/loop-common.selftest.ps1`: PASS.
- `pwsh -NoProfile -File tools/merge-guard.ps1 -SelfTest`: PASS.
- `pwsh -NoProfile -File tools/loop-lint.ps1`: PASS (84 files); existing documentation budget warnings.
- `pwsh -NoProfile -File tools/roadmap-data.ps1 -Root . -Check`: PASS, one reported warning.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop54-item-numbering -Offline`: FAIL at app build (MSB3883); app self-test skipped. Other gate checks passed. A separate build exposed sandbox-denied access to Avalonia's `BuildServices/buildtasks.log`; an escalated gate retry was rejected by automatic approval review, so the complete gate remains unverified.
