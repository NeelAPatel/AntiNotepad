# Loop27-one-ready-check-r2 report

## 1 Summary
Fixed the umbrella commit-prefix and Director fallback review findings.

## 2 Change list
- `tools/merge-preflight.ps1:159` | Exercise valid and missing Director IDs, child-prefixed umbrella commits, and squash rejection; render the full ID. | Rework findings 1 and 2.
- `tools/merge-preflight.ps1:263` | Reuse the umbrella test for commit-subject validation; retain the item-specific rule for other cards. | Rework finding 1.
- `tools/loop-common.ps1:73` | Require a local ID and retain the full Director title on fallback. | Rework finding 2.
- `tools/loop-common.selftest.ps1:14` | Check valid ID and title-only fallback. | Rework finding 2.

## 3 Behavior changes
Umbrellas accept item-prefixed child commits while fixup/squash subjects still fail. A Director without a valid local ID produces a warning and full-title fallback; a valid ID is used directly in the READY link.

## 4 Out-of-scope files
None. This report and the generated gate report are item artifacts.

## 5 Plan deviations
None.

## 6 Contracts
No product contracts changed; regression cases cover both fixes.

## 7 Lens review
Independent lens review: accept, no proven findings.

## 8 Checks run
- `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest`: PASS.
- `pwsh -NoProfile -File tools/loop-common.selftest.ps1`: PASS.
- `pwsh -NoProfile -File tools/loop-lint.ps1`: PASS; existing item-card size warning.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop27-one-ready-check-r2 -Offline`: PASS; offline NuGet audit disabled and same card-size warning. Gate ran on the uncommitted worktree.
- `git diff --check`: PASS.

## 9 Hand checks for the user
None required for these offline script fixes.
