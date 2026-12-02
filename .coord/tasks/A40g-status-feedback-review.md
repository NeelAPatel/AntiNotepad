# A40g-status-feedback-review: lens review of A40g-status-feedback

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A40g-status-feedback` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium

## Inputs
- Item card `.coord/tasks/A40g-status-feedback.md` (Plan "After" and "Must not change", Approve: toast and save prompt take the lab look, saved label unchanged, shortcut-take dialog out of scope), findings and lab match table `.coord/reports/A40g-status-feedback-findings.md`, round briefs `-b1`, `-b1b`, `-b2`, `-b3a`, `-b3b`, `-b4` in `.coord/tasks/`.
- Reports `.coord/reports/A40g-status-feedback.md` and `-b*.md`; gate `.coord/reports/A40g-status-feedback.gate.md` (all steps PASS except Survival, which lists lines earlier children replaced).
- Diff: `git diff refactor/A40-ui-library...HEAD -- product`.
- Lab source for comparison: `.coord/scratch/a40g-lab/`.

## Focus (in order)
1. Pad toast (`PadWindow.Layout.cs` Toast/HideToast, `UI/Controls/Dialogs/Toast.cs`): Ctrl+Z undo and `_withdrawToastUndoOnEdit` still correct; stale handles; timers and key handlers leaking after dismiss or palette change; Esc not swallowed; nothing built before the first toast.
2. Save-failure prompt on `Dialog` (`PadWindow.Layout.cs`, `PadWindow.cs` quit path, `PadWindow.Keys.cs` key routing): data-loss paths (Retry, Quit anyway, Esc, Deactivated), repeated prompts, focus return, key handling while open.
3. Lab match: Badge, BadgePaint, ProgressBar, ProgressRing, Dialog, Toast numbers against the lab copies; progress keeps motion under Reduce motion.
4. Pad-chrome speed: any control or timer added to show/hide or startup.
5. Plan bounds: anything outside "After"; coding.md violations in new files.

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. You may build into `build/A40g-status-feedback-review` and run `--selftest`, or add a temporary probe there to prove a finding; stop any process you start and delete that folder after. Never change files under `product/`.

## Write: `.coord/reports/A40g-status-feedback.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
