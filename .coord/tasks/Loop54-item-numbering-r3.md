# Loop54-item-numbering-r3: write the numbering command, one file

Card: .coord/tasks/Loop54-item-numbering.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering
Tier: Medium, same as the card
Role: terra, because this is a build with offline tests

## Why this round
Three runs that asked for the whole card ended early. This run asks for one file only. Everything you need is below;
the card's other After lines, seeding the real data, and the gate belong to later runs and are not yours.

## Change to the plan
None. The plan is split into smaller runs.

## Files
- `tools/item-id.ps1`

Replace the stub. Write the whole command first, then its self-test, then run the self-test until it prints PASS.

### Data
- Current era: the `name` of the last entry in `<root>/tools/roadmap/eras.json` (a JSON array).
- Counters: `<root>/.coord/directors.json`, key `eras`. Keep every other key unchanged (`directors`).

```json
{"directors": [], "eras": {"Era 1": {"A": {"last": 47, "skip": [60], "working": ["A46-living-test-coverage"],
  "items": {"46": {"name": "living-test-coverage", "said": "the user's words"}}}}}}
```

Prefixes are `A`, `D`, `T`, `Loop`. `L` is retired. A missing era or prefix starts with `last` 0 and empty lists.

### Commands
- `next <prefix> <slug> -Said "<words>"`: number is `last` + 1, skipping `skip`. Stores `last`, `items`, `working`; prints
  the full name (`A48-x`). Refuses: no or blank `-Said`, an unknown prefix or `L`, a slug not matching
  `^[a-z0-9]+(-[a-z0-9]+)*$`, a full name already held in any era.
- `done <name>`: removes the name from `working`.
- `show`: per prefix, latest assigned number, next number, working names.
- `check <name>`: exit 0, or exit 1 with the reason. A name is `[E<n>:]<prefix><number>[<letter>]-<slug>`; the `E<n>:` tag
  selects era `Era <n>` and is never part of a file name. Accept when: the number's item has this slug, or this slug
  plus `-rN` or `-rN-review`; or a step letter is present and the number is at most `last`; or
  `<root>/.coord/tasks/<name without tag>.md` exists. Otherwise refuse: malformed, never issued, or held by another slug.
- `new-era <name>`: appends `{"name": "<name>"}` to `eras.json` and writes nothing else.

### Rules
- `-Root <folder>` overrides the root and is refused when it is the main checkout. Without it, the root is the main
  checkout, found with `git rev-parse --path-format=absolute --git-common-dir` (also from a worktree).
- `next` and `done` hold an exclusive lock file, then write a temporary file and move it over the target.
- An unreadable `directors.json` fails the command. Never fall back to a committed copy.

## Done means
- `pwsh -NoProfile -File tools/item-id.ps1 -SelfTest` prints PASS and exits 0, using a temporary `-Root` folder. Cases:
  next gives A48 after the data above and lists it in `working`; no `-Said` refused; `done` removes it; two parallel
  `next` calls give different numbers; `check` passes a held name, fails `A46-other` and `A5x-bad`; after
  `new-era "Era 2"` the next A is A1 and `check E1:A46-living-test-coverage` passes.
- The real `.coord/directors.json` and `eras.json` are unchanged.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | `tools/item-id.ps1` with its self-test | `-SelfTest` prints PASS |

Report: `.coord/reports/Loop54-item-numbering-r3.md`: Summary; Change list; Checks run; anything left.
