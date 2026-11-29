# Loop27-one-ready-check-r2 review

## Findings

None. Both original findings are fixed; no new bug proven in the r2 changes.

- Umbrella subjects: `tools/merge-preflight.ps1:263` uses the same umbrella detection for subject validation and merge-commit permission. Line 267 accepts item-prefixed child subjects for umbrellas and retains the exact task prefix for other items. Both rules reject `fixup!` and `squash!` subjects.
- Director fallback: `tools/loop-common.ps1:74` requires a `local_` ID with the specified hexadecimal/hyphen suffix. A title-only Director retains `Loop Hub 5` and returns `Fallback=true`. `tools/merge-preflight.ps1:322` renders valid IDs directly, without duplicating `local_`.

## Checks

- `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest`: PASS, including child-prefixed umbrella commits, squash rejection, title-only fallback and valid READY links.
- In-memory helper probes: title-only Director returns the complete title and fallback; fixture and actual card IDs return the complete title and valid ID.
- Reviewed `git diff dev...HEAD` for tools and text against the card, corrections, original findings and r2 brief/report. The fixes remain in the shared item-check body; they introduce no difference between READY and the director's plain run.
- Changed paths remain within the approved Files plus this item's task/report artifacts. `/merge-task` text is unchanged; no button or merge offer added; Loop15 logic was not redone. `git diff --check dev...HEAD`: PASS.
- Offline review only. Repository edits are limited to this report; the authorized selftest used its temporary fixture repository.

VERDICT: accept
