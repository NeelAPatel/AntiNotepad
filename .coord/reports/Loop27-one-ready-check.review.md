# Loop27-one-ready-check review

## Findings

1. [major] `tools/merge-preflight.ps1:257` — The new tidy-up check rejects valid umbrella histories. `git log --no-merges Base..branch` includes the individual commits brought in by child merges; line 259 requires every one to start with the parent's task name. The supported umbrella flow preserves child commits with their own item names (`.claude/skills/merge-task/branches.md:4`), and line 276 explicitly permits umbrella merge commits. Consequently an otherwise complete parent fails both READY and the director's preflight, with instructions to rename valid child commits. Concrete repository evidence: the integrated Loop23 umbrella history contains `Loop23h-approve-cap-by-activity: check` and `Loop23d-chat-tree-template: check, report`, neither of which satisfies the Loop23 parent prefix. Restrict parent subject validation to its own commits, or validate retained child commits against the declared children's names.

2. [minor] `tools/loop-common.ps1:73` — A Director title without its ID silently becomes a bogus chat link instead of the promised missing-link fallback. Read-only probe: `Get-ReadyDirector 'Director: Loop Hub 5' 'Loop27-one-ready-check'` returns `Title=Loop Hub`, `Id=5`, `Fallback=false`. The READY renderer therefore prints `[Loop Hub](#local_5)` without a warning, losing part of the actual chat title. Use an unambiguous ID representation or validate the ID so a title alone takes the fallback path; add this case to the helper selftest.

## Checks

- `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest`: PASS.
- Reviewed `git diff dev...HEAD`, shared helpers, review/merge callers, card corrections and supplied reports. `/merge-task` text is unchanged; changed paths are within Files plus this item's task/report artifacts. No Loop15 logic was redone.
- The umbrella finding follows the exact commit-selection and prefix-check path; the director finding was reproduced in memory. No product launch, network access, checkout changes or edits outside this report.

VERDICT: rework
