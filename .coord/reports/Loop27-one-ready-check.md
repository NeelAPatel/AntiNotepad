# Loop27-one-ready-check implementation report

## 1 Summary
Added a shared item-side merge preflight and a `-Ready` output path.

## 2 Change list
- `tools/merge-preflight.ps1:133` | temporary-repository command fixtures | Test plan
- `tools/merge-preflight.ps1:207` | aggregate item-side checks and READY output | Shape, New checks, Failure output, READY block
- `tools/loop-common.ps1:73` and `tools/loop-common.selftest.ps1:14` | director resolution and checks | Which chat
- `.claude/skills/review-task/SKILL.md:45` | record design verdict and run ready check | Text changes
- `.coord/templates/item.md:9` | director field | Which chat
- `docs/loop.md:56` | READY meaning | Text changes

## 3 Behavior changes
`-Ready` checks the committed item card, main checkout STATUS, reviews, scope, commits, ancestry, gate, tracked-file cleanliness and builds; it prints all detected failures or the command and destination. Plain preflight shares these checks and additionally checks the director checkout. `-SkipBuilds` labels the READY output. Missing director link warns and uses a named fallback.

## 4 Out-of-scope files
None. This report and the gate report are requested generated reports.

## 5 Plan deviations
The temporary-repository tests exercise grouped failures, rather than every planned check in isolation. The requested Loop24 branch invocation was not run: the brief restricts execution to this worktree and `-Ready` requires the item worktree. The main-checkout STATUS and this item card were not edited. The existing merge-task text remains unchanged as directed, including its manual scope instruction.

## 6 Contracts
None (tools and process text).

## 7 Lens review
Self-review only; no separate reviewer was requested for this terra implementation. Medium-tier Codex review remains an item-chat gate.

## 8 Checks run
`merge-preflight.ps1 -SelfTest`, `loop-common.selftest.ps1`, `loop-lint.ps1`, and `gate.ps1 -Task Loop27-one-ready-check -Offline` passed. Lint warns that the existing item card exceeds its size budget. Gate ran on an uncommitted worktree and therefore must be rerun after commits for merge readiness.

## 9 Hand checks for the user
After the item chat records acceptance and hand test, commits the work and runs the gate on a clean tree, run `-Ready` in the item worktree and verify the destination and command. Check a missing Director field and a rejected review in a disposable item fixture.
