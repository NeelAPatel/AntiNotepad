# A40f-settings-kit-review: lens review of A40f-settings-kit

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A40f-settings-kit` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium

## Inputs
- Item card: `.coord/tasks/A40f-settings-kit.md` (Request, Plan with "After" and "Must not change", Files, Contracts, Approve)
- Implementer reports: `.coord/reports/A40f-settings-kit.md` (final, lab match table), `-b1` to `-b6`; findings `.coord/reports/A40f-settings-kit-findings.md`
- Gate report: `.coord/reports/A40f-settings-kit.gate.md` (GATE PASS without `-Umbrella`)
- Diff: `git diff refactor/A40-ui-library...HEAD -- product`
- Lab source copies: `.coord/scratch/a40f-lab/`

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. Focus: (1) search results and expanders (control with two parents, lost rows, open state); (2) sidebar focus restore on page change and `Selected = -1` in search; (3) Reduce motion paths and disabled .5 / 160 ms; (4) icon remap: any caller still sizing or font-picking for Segoe, pad chrome visuals; (5) no hard-coded 32/40 or duration literals; (6) deleted `SettingsParts`/`Kit` code with remaining references. You may build into `build/A40f-settings-kit-review` and run `--selftest`, or add a temporary probe there; delete that folder after. Never change files under `product/`.

## Write: `.coord/reports/A40f-settings-kit.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
