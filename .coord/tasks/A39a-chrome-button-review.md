# A39a-chrome-button-review: lens review of A39a-chrome-button

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A39a-chrome-button` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium

## Inputs
- Item card: `.coord/tasks/A39a-chrome-button.md` (Request, Plan, Files, Approve)
- Audit: `.coord/reports/A39a-chrome-button.md`; implementer report: `.coord/reports/A39a-chrome-button-build.md`
- Gate report: `.coord/reports/A39a-chrome-button.gate.md` (PASS)
- Diff: `git diff refactor/A39-modularity-audit...HEAD -- product docs` (base is the umbrella branch, not dev)

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. The change must be behavior-preserving. Check especially: (1) every old `Kit.IconButton` / `Kit.Plain` behavior is kept (wash timings, press immediate, caller background override, disabled fade and wash reset, hover-highlight glyph fade, tooltip delay 450, accessible names, `plain` class, `Content` a `Border`, focus adorner); (2) the Pin toggled state matches the old filled look and the `Icons.KeepOnTop` reference check is gone, and the new `filled` behavior for non-pin icons (the report flags this); (3) Slots swap and PagerBar, Delete, New and overflow menu parity with the old code; (4) every literal moved into `ButtonTokens` equals the old value; (5) the spec lacks explicit Text, Count and Dot variants: say whether that is a gap against the Plan. You may build into `build/A39a-chrome-button-review` and run `--selftest`; delete that folder after. Never change files under `product/`.

## Write: `.coord/reports/A39a-chrome-button.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
