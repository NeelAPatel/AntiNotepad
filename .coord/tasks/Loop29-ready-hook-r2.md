# Loop29-ready-hook-r2: stamp I/O must not change preflight, and a wrong-worktree call must not delete a valid stamp

Rework round of `Loop29-ready-hook` (`docs/loop.md`). Read the item card `.coord/tasks/Loop29-ready-hook.md` first: Plan and Files still apply. Also read `.coord/reports/Loop29-ready-hook.review.md` (the proven findings).

Tier: Medium (same as the card)
Role: terra, because two small, related fixes in one script plus fixtures.
The branch `chore/Loop29-ready-hook` is checked out here: never switch, merge or commit. Never edit the card, `.coord/STATUS.md` or `~/.claude/settings.json`. Offline checks only: no ports, servers or browser. The gate runs the built selftest exe by itself; do not launch AntiNotepad otherwise.

## Why this round
Codex review verdict `rework`, two proven major findings, both in `tools/merge-preflight.ps1`:
1. Stamp I/O (`New-Item` + `WriteAllText` after all checks pass) runs under `$ErrorActionPreference='Stop'` inside the outer try. If the stamp folder or file is unwritable, the catch prints `READY: no` and exits 1 where dev printed the READY block and exited 0. The item's Must-not-change says preflight output and exit codes stay identical.
2. `-Ready` called from the wrong worktree (problem `run -Ready from the item worktree`) still deletes the shared main-checkout stamp for that item although its tip and checks did not change, so a director quoting the earlier valid READY is blocked.

## Change to the plan
Plan step 1 wording becomes: write the stamp only after a pass, best effort (any write error is swallowed; print nothing, same exit code); delete it only when `-Ready` fails while run from the item's own worktree, never in the catch path and never when the failure list contains `run -Ready from the item worktree`. A missing stamp still makes the hook block.

## Files
- `tools/merge-preflight.ps1`
- `tools/ready-check.ps1` (only if a fixture there needs it)
- `.coord/reports/Loop29-ready-hook-r2.md` (your report)

## Done means
- Stamp write errors are swallowed: the pass output and exit 0 are byte-identical to dev. Add a `-SelfTest` fixture that makes the stamp path unwritable (for example a file where the `build/ready` folder should be) and asserts the same READY output and exit 0.
- Delete runs only when the failure comes from the item's own checkout. Remove the stamp-deletion from the catch block. Add one fixture: pass in item worktree X (stamp exists), run `-Ready` for X from another worktree (fails, run-from-item-worktree problem), the stamp is still there and still equals the tip. If building a second worktree in the fixture is heavy, run it from the fixture's main checkout while the item has a separate checkout.
- Existing fixtures still pass, including "failed -Ready removes the stamp" run from the item's own checkout.
- `pwsh -NoProfile -File tools/merge-preflight.ps1 -SelfTest` and `tools/ready-check.ps1 -SelfTest` pass; `pwsh -NoProfile -File tools/gate.ps1 -Task Loop29-ready-hook-r2 -Offline` passes.

Report: `.coord/reports/Loop29-ready-hook-r2.md` with Change list, Behavior changes, Plan deviations, Out-of-scope files, checks.
