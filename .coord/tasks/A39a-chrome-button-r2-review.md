# A39a-chrome-button-r2-review: lens review of A39a-chrome-button-r2

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A39a-chrome-button` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium

## Inputs
- Card `.coord/tasks/A39a-chrome-button.md`; round brief `.coord/tasks/A39a-chrome-button-r2.md`; round report `.coord/reports/A39a-chrome-button-r2.md`
- Round 1 review (the findings to verify): `.coord/reports/A39a-chrome-button.review.md`
- Gate report: `.coord/reports/A39a-chrome-button-r2.gate.md`
- Diff: `git diff refactor/A39-modularity-audit...HEAD -- product docs` (base is the umbrella branch)

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. Round 2 only: verify both round 1 findings are fixed (Text, Count and Dot variants built by `ChromeButton` from `ButtonSpec` and used by the pager count, the nine dots and the toast and save-prompt actions; a non-pin icon with `filled: true` gets no underlay) and that appearance, sizes, names, actions and tooltip behavior are unchanged from the umbrella base. Check new `ButtonTokens` values equal the old literals. You may build into `build/A39a-chrome-button-r2-review` and run `--selftest`; delete it after. Never change files under `product/`.

## Write: `.coord/reports/A39a-chrome-button-r2.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
