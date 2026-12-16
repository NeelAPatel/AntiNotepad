# Loop54-item-numbering-r13: no director item lists, Era 0 record, old cards ignored

Card: .coord/tasks/Loop54-item-numbering.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering
Tier: Medium, same as the card
Role: terra, because this is a build with offline tests

## Why this round
User, 2026-12-15: any director may open any prefix, so the per-director `items` lists go; Era 0 is recorded in the
registry; anything after its end is Era 1. Also a proven defect: the "one slug per number" rule reads Era 0 cards, so
`pwsh -File tools/loop-lint.ps1` fails today on `A42-pin-inset` (cards `A42-padview-commands-*` are Era 0) and `next`
numbers A52-A55 and A59 would be refused. `tools/loop-lint.ps1` already has an uncommitted change from r12: keep it.

## Change to the plan
None beyond the card's After 9-11.

## Files
- `.coord/directors.json`
- `tools/item-id.ps1`
- `tools/roadmap/eras.json`
- `tools/loop-common.ps1`
- `tools/loop-common.selftest.ps1`
- `tools/merge-guard.ps1`
- `tools/loop-lint.ps1`
- `docs/claude-hooks.md`
- `docs/loop-sessions.md`
- `docs/playbook.md`
- `docs/wiki/Who-Does-What.md`
- `docs/decisions.md`

## Change
1. `.coord/directors.json`: remove `items` from every `directors` row. Add, before `Era 1` under `eras`:
   `"Era 0": { "from": "2026-10-17", "to": "2026-10-29", "last": { "A": 78, "C": 30, "D": 1, "M": 11, "N": 3, "P": 16, "S": 114 } }`
   It is a record only; no script reads it. Keep every other value.
2. `tools/loop-common.ps1` and `tools/merge-guard.ps1`: stop requiring, validating or reading director `items`. Where the
   owner was looked up by prefix (`Get-ReadyDirector`, the "Go to" message), use the card's `Director:` line and otherwise
   the existing generic text. A leftover `items` property must not cause an error. Update both self-tests.
3. `tools/roadmap/eras.json`: change `8d18f72` to `a2b7b5e4` in both places (8d18f72 is Era 1's first commit; its parent is
   Era 0's last). Check the other readers of this file still work with the value.
4. `tools/item-id.ps1`: in `check`'s one-slug rule, ignore cards whose file exists under `.coord/tasks` in the current
   era's `from` commit (`git -C $PSScriptRoot ls-tree --name-only <from> .coord/tasks/`). No `from`: ignore nothing. A
   `from` git cannot read: fail with a reason. `new-era` records `from` as the short `HEAD` hash in the new eras.json entry.
   Self-test: with Era 1 `from` `a2b7b5e4`, a fixture card `A42-padview-commands-plan.md` does not refuse
   `A42-pin-inset`; an unrelated newer card with the same number still refuses; after `new-era` the entry has `from`.
5. Docs: in the five docs listed, say that director prefixes are a usual area, not ownership (any director may open any
   prefix) and remove statements that `directors.json` holds item-prefix ownership. In `docs/decisions.md` also write
   these old names with the `E0:` tag: `A35-bar-insets`, `C1-remove-archive`, `C2-stale-branch-cleanup`,
   `C26-item-card-loop`, `C28-loop-cheap-checks`, `C13-dev-loop-kit`. Do not touch `.coord/STATUS.md` or
   `.coord/pending.md`, and do not edit anything under `.claude/`.

## Done means
- `pwsh -NoProfile -File tools/item-id.ps1 -SelfTest` prints `ITEM ID SELFTEST PASS`.
- `pwsh -NoProfile -File tools/loop-common.selftest.ps1` passes, and the merge-guard self-test (see its switch) passes.
- `pwsh -NoProfile -File tools/loop-lint.ps1` prints `LOOP-LINT: PASS`.
- On a temp copy used as `-Root`, `next A` up to 55 then `check` of each new name passes.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | registry, guard, checker, docs | all four Done lines hold |

Report: `.coord/reports/Loop54-item-numbering-r13.md`, short: Summary; Change list; Checks run.
