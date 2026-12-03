# A40f-settings-kit-r6-review: lens review of A40f-settings-kit-r6

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A40f-settings-kit` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium

## Inputs
- Item card `.coord/tasks/A40f-settings-kit.md`, round brief `.coord/tasks/A40f-settings-kit-r6.md`, report `.coord/reports/A40f-settings-kit-r6.md`
- The previous review: `.coord/reports/A40f-settings-kit-r5.review.md` (verdict rework: one major, one minor)
- Diff of the fixes: `git show HEAD -- product` (the r6 changes are the last parts of the rework commit; compare `UI/SettingsParts.cs` `PaletteChips` and `UI/Motion/LayoutMorph.cs` `AddRemovedRows`)

## Do
Follow `.agents/skills/lens-review/SKILL.md`. Only decide whether the two earlier findings are fixed, and whether the fix introduced a regression: check the palette chip label color on every chip palette against the chip canvas (contrast at least the card text rule), selected and unselected, and that the leaving row keeps its place (the row below slides, no jump to the end). Do not re-review the whole item. You may build into `build/A40f-settings-kit-review` and run `--selftest` or a temporary probe there; delete it after. Never change files under `product/`.

## Write: `.coord/reports/A40f-settings-kit-r6.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
