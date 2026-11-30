# A40c-button-tip-r4-review: lens review of A40c-button-tip-r4

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A40c-button-tip` (checked out; never switch, merge, commit or edit product files). Tier: Medium. Offline only.

## Inputs
- Card `.coord/tasks/A40c-button-tip.md`; round brief `.coord/tasks/A40c-button-tip-r4.md`; locked colors `.coord/reports/A40c-button-tip-colors-locked.md` (section 2 table is the expected output); builder report `.coord/reports/A40c-button-tip-r4.md`; gate `.coord/reports/A40c-button-tip-r4.gate.md`; earlier reviews `.coord/reports/A40c-button-tip*.review.md`.
- Round diff (uncommitted): `git diff -- product docs tools` plus new file `product/AntiNotepad/Theme/FilledFill.cs`. Reference math (git-ignored): `build/a40c-colors-ref/` (`core.js`, `app.js`).

## Do
Follow `.agents/skills/lens-review/SKILL.md`. Job 1: independently recompute the 22 locked Filled rows from `FilledFill.cs` (do not trust the product selftest) and check every state is at least 4.5:1 against `#111111`; check that Filled text never changes between states; check a custom accent; check the 25% pastel lift and the Pink 6% start follow the locked spec; check raw accent elsewhere (focus ring, caret, link) is unchanged and Paper `#AF5B00` / Ink `#FFA554` are the only palette changes. Job 2: re-read the lab constants for icon radius 4, icon 20 px, 83 ms Tab-only focus ring, selected tint .30/.24, tooltip ShowOnDisabled and keyboard focus, shortcut gap 16, disabled 50% / 160 ms, and compare with the Lab match table in the builder report. Job 3: look for regressions (Kit selectors, `Contrast.OnAccent` callers, other buttons' radius or icon size changes that were not meant, Tip token use, size maxima raised, speed-sensitive work added to the show/hide path).

## Write `.coord/reports/A40c-button-tip-r4.review.md`
Skill format, short, plus a "Lab match" line per item. End with `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
