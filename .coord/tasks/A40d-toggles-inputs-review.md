# A40d-toggles-inputs-review: lens review of A40d-toggles-inputs

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A40d-toggles-inputs` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium

## Inputs
- Item card: `.coord/tasks/A40d-toggles-inputs.md` (Request, Plan "After" and "Must not change", Files, Contracts, Approve)
- Implementer report: `.coord/reports/A40d-toggles-inputs.md` (section 10 Lab match), findings `.coord/reports/A40d-toggles-inputs-findings.md`
- Gate report: `.coord/reports/A40d-toggles-inputs.gate.md`
- Diff: `git diff refactor/A40-ui-library...HEAD -- product docs tools`
- Lab source (final out101): `.coord/scratch/a40d-lab/proposed/*.cs`; decisions `.coord/scratch/a40d-lab/record/rules/LOCKED-DECISIONS.md`, `ROUND-L1-L16-USER-ANSWERS-2026-11-29.md`; principles in `record/principles/` for toggles, slider-number, text-input.

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. You may build into `build/A40d-toggles-inputs-review` and run `--selftest`, or add a temporary probe there; delete that folder after. Never change files under `product/`. Offline only; never launch AntiNotepad.
Also, specifically:
1. **Lab match, independent re-run.** Re-read the lab constants (sizes, radii, margins, alphas, durations, easing, key handling, focus and disabled rules) from `lab\Proposed` copies and compare each with the product line the report cites for Switch, Segmented, Chip, TextField, NumberField, Slider. List every mismatch with both file:lines. The report says contrast helpers "strengthen some enabled text and mark colors": list exactly which palette/state combinations change versus the lab's raw colors and whether the change is needed to meet 4.5:1 text / 3:1 marks or is avoidable.
2. **Decision 9**: segment and chip width is identical selected or not (read the code, not only the selftest).
3. **Plan bounds**: report's out-of-scope files (`ButtonTokens.cs`, `UiButton.cs`, `PadWindow.Keys.cs`, `SelfTest/Design.cs`) and deviation (`Kit` TextBox styles kept for `SearchOverlay`). Anything beyond Must not change (show/hide path, SearchOverlay, palette values, stored settings)?
4. **Speed**: no control construction added to ShowResident/HideResident; the `settings-open` log line is dev-only.
5. Reduced motion, Tab-only focus rings, disabled 50 percent fade 160 ms, arrow keys, preview page reachable only in dev-slot builds.

## Write: `.coord/reports/A40d-toggles-inputs.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
