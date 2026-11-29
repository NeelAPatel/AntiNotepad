# Loop27-one-ready-check-r2: fix two proven review findings

Rework round of `Loop27-one-ready-check` (`docs/loop.md`). Read the item card `.coord/tasks/Loop27-one-ready-check.md` first: its Plan, Files and "For Codex" section still apply unless this file says otherwise. Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop27-one-ready-check` (checked out; never switch, merge or commit).

Tier: Medium, same as the card.
Role: terra, two small fixes in two scripts.

## Why this round
Codex review `.coord/reports/Loop27-one-ready-check.review.md`, VERDICT rework, two proven findings:
1. [major] `tools/merge-preflight.ps1` tidy-up check requires every non-merge commit in `Base..branch` to start with the item's own `<ID-slug>: `. For an umbrella, child commits keep their own item names, so a valid umbrella fails. Fix: when the card is an umbrella (has `## Children` with a child item, same test as the merge-commit check), accept subjects starting with any item slug (`^[A-Z][A-Za-z0-9]*(-[a-z0-9]+)+: `); a non-umbrella still needs its own `<ID-slug>: `. `fixup!` and `squash!` subjects fail in both.
2. [minor] `Get-ReadyDirector` in `tools/loop-common.ps1` takes `Director: Loop Hub 5` as title `Loop Hub`, id `5`. Fix: the id must match `^local_[0-9a-f-]+$`; anything else takes the fallback path (title kept whole, `Fallback = true`). The READY link is then `[title](#<id>)` (id already carries `local_`); update the self-test fixture (`Director: Loop Hub 5 local_abc123`, hex-safe id) and the expected link text, and add both cases to `tools/loop-common.selftest.ps1` and the preflight `-SelfTest` (umbrella fixture with a child-prefixed commit passes; title-only Director falls back).

## Change to the plan
None.

## Files
- `tools/merge-preflight.ps1`
- `tools/loop-common.ps1`
- `tools/loop-common.selftest.ps1`

## Done means
Offline checks only.
- `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest` and `tools/loop-common.selftest.ps1` pass with the new cases; `loop-lint.ps1` passes.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop27-one-ready-check-r2 -Offline` passes (commit nothing; the gate runs on the worktree).

Report: `.coord/reports/Loop27-one-ready-check-r2.md`, in the card's report format.
