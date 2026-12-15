# Loop54-item-numbering-r10: loop.md, glossary and AGENTS.md say the new numbering

Card: .coord/tasks/Loop54-item-numbering.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering
Tier: Medium, same as the card
Role: terra, because this is a build with offline tests

## Why this round
The numbering command and checks are built. Three docs still describe the old rules (`L` prefix, first fix `-r2`, no
per-era counters). Text only; no script changes. Keep every added word short: `docs/loop.md` is already over its size
budget, so its net growth must be at most 150 bytes (removing the `L` row helps).

## Change to the plan
None.

## Files
- `docs/loop.md`
- `docs/glossary.md`
- `AGENTS.md`

## Change
Keep every other line exactly as it is. No new headings.
1. `docs/loop.md`, section "IDs and numbering":
   - Delete the table row for `L` (`| `L` | Level 4/5 loop automation | `L6-lv4-docs-diet` |`).
   - Replace the bullet that starts `A number is given only on the user's confirmation` with:
     `A number is given only when the user asks for the item's sub-chat: a director runs `tools/item-id.ps1 next <prefix> <slug> -Said "<the user's words>"`. Until then it is an unnumbered `idea: <slug>` row. `L` is retired; old `L` items keep their names.`
   - In the last bullet, change `Rework rounds add `-r<N>`.` to `Fix rounds add `-r1`, `-r2`, `-r3` (whole numbers; the third needs the user's go).`
     and change `Numbers are never reused within an era (`docs/decisions.md`);` to
     `Counters live per era in `.coord/directors.json`; the current era is the last in `tools/roadmap/eras.json`; an old-era item is written `E0:<name>`; numbers are never reused within an era (`docs/decisions.md`);`
2. `docs/glossary.md`:
   - Round line: change `A1-list-commands-r2` to `A1-list-commands-r1`.
   - Era line: replace it with `- **Era**: the time between two counter resets. Era 0 ran 2026-10-17 to 2026-10-29; Era 1 is current and untagged. An old-era item is written `E0:<name>`.`
   - Idea line: change `it gets an ID only when the user confirms its scope.` to `it gets an ID only when the user asks for its sub-chat.`
3. `AGENTS.md`, the `Name items` rule line: change `T non-AI tooling, L Level 4/5 loop automation. Steps A1a; rework -r2. See docs/loop.md.` to
   `T non-AI tooling (L retired). Steps A1a; fix rounds -r1, -r2, -r3. A director runs `tools/item-id.ps1 next` for a number when you ask for the sub-chat; an old-era item is written `E0:<name>`. See docs/loop.md.`

## Done means
- `pwsh -NoProfile -File tools/loop-lint.ps1` prints `LOOP-LINT: PASS`. Show its last lines.
- Byte sizes before and after for the three files (`docs/loop.md` net growth at most 150).
- `git diff` shows only the edits above. Show it.
- Nothing else in the repo changed.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | the text edits in three files | lint passes and the diff matches |

Report: `.coord/reports/Loop54-item-numbering-r10.md`: Summary; the diff; sizes; the lint output.
