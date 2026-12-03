# A40c-button-tip-r2-review: lens review of A40c-button-tip-r2

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A40c-button-tip` (checked out; never switch, merge, commit or edit product files). Tier: Medium. Offline only.

## Inputs
- Card `.coord/tasks/A40c-button-tip.md`; round brief `.coord/tasks/A40c-button-tip-r2.md`; builder reports `.coord/reports/A40c-button-tip.md`, `.coord/reports/A40c-button-tip-r2.md`; first review `.coord/reports/A40c-button-tip.review.md` (its 5 findings and lab paths); gate `.coord/reports/A40c-button-tip-r2.gate.md`.
- Diff of the round: `git diff HEAD~1...HEAD -- product`; whole item: `git diff refactor/A40-ui-library...HEAD -- product`.

## Do
Follow `.agents/skills/lens-review/SKILL.md`. Job 1: confirm each of the 5 earlier findings is fixed and tested, reading the lab constants from the lab files (paths in the first review) not from memory; check Snow `#2F7CF6` Filled hover/pressed against the lab formula and check text contrast on every palette x accent. Job 2: look for regressions the fixes could cause (Kit selectors affecting other buttons, Contrast.OnAccent callers, palette Caret/Accent everywhere, Tip token use). Do not repeat findings that the first review already marked as accepted limitations (Filled/Tonal selected not driven; icon radius 8 vs lab 4; disabled fade 160 ms).

## Write `.coord/reports/A40c-button-tip-r2.review.md`
Skill format, short, plus a "Lab match" line per fixed item. End with `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
