# Loop54-item-numbering-r4: fill in the real counts

Card: .coord/tasks/Loop54-item-numbering.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering
Tier: Medium, same as the card
Role: terra, because this is a build with offline tests

## Why this round
The command `tools/item-id.ps1` is built and its self-test passes. The real registry has no counts yet.
This run does two small things only. The card's other After lines and the gate belong to later runs.

## Change to the plan
None.

## Files
- `.coord/directors.json`
- `tools/item-id.ps1`

## Task 1: refuse a name that already has a card
In `tools/item-id.ps1`, `next` must also refuse when `<root>/.coord/tasks/<new name>.md` exists. Add one self-test case.

## Task 2: seed `.coord/directors.json`
Add the key `eras` with one entry, `Era 1`. Keep `directors` as it is. Shape per prefix (`A`, `D`, `T`, `Loop`):
`{"last": <int>, "skip": [], "working": [], "items": {"<number>": {"name": "<slug>", "said": "seeded"}}}`

**What counts as Era 1.** Era 1 starts at commit `8d18f72` (2026-10-29). Era 0 cards are still in `.coord/tasks/`
and use the same numbers, so never seed from the folder listing alone.
- Cards first added since then, including ones deleted later:
  `git log --format= --name-only --diff-filter=A 8d18f72^..HEAD -- .coord/tasks`
  You may run this read-only git command from a throwaway PowerShell script outside the repo.
- Rows in `.coord/STATUS.md`, `.coord/pending.md` and the Era 1 parts of `.coord/status-archive.md`.
- These Era 1 cards exist only in the main checkout, not in your folder: Loop37-codex-run-brake, Loop41-chat-parts,
  Loop43-audit-required-at-approve, Loop44b-3-sets-and-parts, Loop44c-model-rules, Loop44z-2-brief-block,
  Loop44z-check-scope, Loop48-chat-split-rule, T28-atlas-first-build.

**Rules.**
- One item per number. The slug is the base item's: `A35-ux-pass`, not a step such as `A35a-data-safety`. If a number
  has only lettered steps, use the slug of the first step. Round, brief, audit and review files are not items.
- `last` is the highest number assigned in Era 1. `A` has `skip: [60]` (A60 is already used).
- `working` holds only `Loop54-item-numbering` (under `Loop`). Planned, parked and paused items are not working.
- `L` is retired: no counter. Rows that start with `idea:` or `step:` have no number.
- If two different slugs claim one number and you cannot tell which is the base item, keep the earliest and list both.
- If your `last` is below A 47, D 14, T 31 or Loop 54, you missed a source.

## Done means
- `pwsh -NoProfile -File tools/item-id.ps1 -SelfTest` prints PASS.
- `pwsh -NoProfile -File tools/item-id.ps1 show -Root "<work folder>"` prints the four prefixes.
- `tools/roadmap/eras.json` is unchanged.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | card-file refusal in `next` | `-SelfTest` prints PASS |
| 1 | A | 2 | terra:high | seed `.coord/directors.json` | `show` prints the latest numbers |

Report: `.coord/reports/Loop54-item-numbering-r4.md`: Summary; `show` output; latest number per prefix with its source;
every entry you could not settle; Checks run.
