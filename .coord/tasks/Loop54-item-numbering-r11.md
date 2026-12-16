# Loop54-item-numbering-r11: the checker uses counters only

Card: .coord/tasks/Loop54-item-numbering.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop54-item-numbering
Tier: Medium, same as the card
Role: terra, because this is a build with offline tests

## Why this round
Plan version 2 (card, "Plan", After 1-6): the registry must not grow with item count, and a name is checked by shape and
counter. Today `tools/item-id.ps1` stores every issued name in `items` and `check` passes any name with a card file.

## Change to the plan
None.

## Files
- `tools/item-id.ps1`
- `.coord/directors.json`

## Change
### Registry
Each `eras.<era>.<A|D|T|Loop>` holds only `last`, `latest`, `skip`, `working`. Remove every `items` key from
`.coord/directors.json`; leave the `directors` part and all other values unchanged. Set `latest`: A `ui-logic-split`,
D `coord-public-audit`, T `visual-rail-no-frames`, Loop `item-numbering`. Keep the file's existing JSON style.

### Names
`[E<n>:]<Prefix><N>[<step letter>][-<part digits>]-<slug>[-r<1-9>][-review]`, Prefix one of `Loop`, `A`, `D`, `T`, `L`.
Slug: `[a-z0-9]+(-[a-z0-9]+)*`. Examples that must parse: `Loop54a-x`, `Loop44b-2-limit-resume`, `A35a-data-safety-r2-review`.
The "base slug" is the slug without a trailing `-rN`, `-review` or `-rN-review`. A "step name" has a step letter or part.

### `check <name>`
In this order:
1. Malformed: refuse `Malformed name.`
2. Tag `E<n>:`: if `Era <n>` is not in `tools/roadmap/eras.json`, refuse `Unknown era.` If it is not the current era, accept (history).
3. Prefix `L`: accept only if `.coord/tasks/<untagged name>.md` or a card with the same number and base slug exists; else
   refuse `L is retired.`
4. Number: accept the number when 1 <= N <= `last`, or N is in `skip` and some card `.coord/tasks/<Prefix><N>*.md`
   (N not followed by another digit) exists. Else refuse `Number was never issued.`
5. One slug per number, only for names that are not step names: look at the cards with the same prefix and number that are
   not step cards. Two base slugs are related when equal or one starts with the other plus `-`. If such cards exist and
   none is related to the name's base slug, refuse `Number held by another slug: <one of them>`.
No card is needed to accept a number at or below `last`.

### `next <prefix> <slug> -Said`
Same refusals for prefix, slug and `-Said`. Refuse `Name already held: <name>` when any card base name or `working` name
(any era, any prefix) has that base slug as `<Prefix><N>-<slug>`. Then `last` = next number past `skip`, `latest` = slug,
add the name to `working`. Do not store the `-Said` words.

### Other commands
- `new-era` takes the same lock as `next` around reading and writing.
- `-Root` pointing at the main checkout is refused only for `next`, `done` and `new-era`; `check` and `show` allow it
  (lint will call `check -Root`).
- `show` prints latest number and its `latest` slug, next, and working.

### Self-test
Update the fixtures to the new shape and cover: `A47-ui-logic-split`, `Loop54a-x`, `Loop54a-x-r1`, `E0:A12-old-thing`, an
`L6-...` name with its card all pass; `A99-x`, `A47-other` (with a card `A47-ui-logic-split`), `L7-nothing`, `E9:A44-x`,
`A5x-bad` fail with their reasons; a helper card `A45-release-e2e-audit` beside `A45-release-e2e` does not refuse either;
`A60-version-0-7-2` passes only with its card; `next Loop y` gives the next number and sets `latest`; no `items` key is
ever written; parallel `next` calls differ; after `new-era`, next A is A1.

## Done means
- `pwsh -NoProfile -File tools/item-id.ps1 -SelfTest` prints `ITEM ID SELFTEST PASS`.
- A sweep: run `check` (with `-Root` this folder) on every base name of `.coord/tasks/*.md` and list each refusal with its reason.
- Nothing else changed.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | the checker, registry and self-test | self-test passes and the sweep is listed |

Report: `.coord/reports/Loop54-item-numbering-r11.md`, short: Summary; Change list; Checks run; Sweep refusals.
