# A40-ui-library-review: lens review of A40-ui-library

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A40-ui-library` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium (umbrella)

## Inputs
- Item card: `.coord/tasks/A40-ui-library.md` (umbrella structure plan, Children, Approve) and board `.coord/tasks/A40-ui-library-board.md`. Child cards `.coord/tasks/A40?-*.md` hold each child's Plan, Must not change and Approve.
- Implementer report: `.coord/reports/A40-ui-library.md` (roll-up). Child reports and reviews: `.coord/reports/A40?-*`.
- Prior Codex test sweep: `.coord/reports/A40-ui-library-testsweep.md` (its P2/P3 findings were fixed in A40l; verify they are fixed, do not re-list them as new).
- Gate report: `.coord/reports/A40-ui-library.gate.md`
- Diff: `git diff dev...HEAD -- product`. It also contains A39a and A39b (cut point, approved); review them only for plan-bounds, not as new findings.

## Focus (umbrella-level, not re-reviewing each child line by line)
- The structure plan is met: tree, layers (Controls and UI/Motion do not reference feature UI or Model; Motion and Theme do not reference UI), palette-only themes, one timing source.
- Cross-child seams: duplicated helpers, inconsistent specs, leftovers from retired Kit or SettingsParts.
- Show/hide path: no control construction added to pad show/hide.
- The A40l fixes are actually in effect.

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. You may build into `build/A40-ui-library-review` and run `--selftest`, or add a temporary probe there to prove a finding; delete that folder after. Never change files under `product/`. Do not run tools/gate.ps1.

## Write: `.coord/reports/A40-ui-library.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
