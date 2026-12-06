# T30-headless-visual-selftest-review: lens review of T30-headless-visual-selftest

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `T/T30-headless-visual-selftest` (already checked out; never switch, merge, commit or edit product files). Tier: Medium.
Card: .coord/tasks/T30-headless-visual-selftest.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\T\T30-headless-visual-selftest

## Inputs
- Card (Findings, Plan, Check), briefs b1-b4, reports b1-b4 in `.coord/`.
- Diff: `git diff dev...HEAD -- product docs`. Skill `.agents/skills/lens-review/SKILL.md`.

## Do
Check that: (1) the diff is test and docs code only (`SelfTest/Visual.*.cs`, `Contracts.cs`, `docs/dev-loop.md`), no product behavior or look change, runner contract and exit codes untouched; (2) the rail check is deterministic enough for repeated runs on a loaded machine: the fade rule, the 1 s hit-test poll, the 8/255 pixel tolerance, `SLOW FRAME` never failing; (3) the window, `Anim.Reduced`, `FrameDriverForTesting` and fixtures are always restored and the window closed in `finally`, also on failure; (4) every failure text names a plausible fix; (5) the plan-bounds item: nothing outside the Plan (no extra checks, no new package). Run nothing that launches or types into AntiNotepad; you may read build outputs only if they exist.

## Write: `.coord/reports/T30-headless-visual-selftest.review.md`
In the skill's format. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
