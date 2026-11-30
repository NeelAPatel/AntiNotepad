# A40c-button-tip-review: lens review of A40c-button-tip

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A40c-button-tip` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium

## Inputs
- Item card: `.coord/tasks/A40c-button-tip.md` (Request, Plan, Files, Approve); plan detail `.coord/reports/A40c-button-tip-findings.md`
- Implementer report: `.coord/reports/A40c-button-tip.md` (section 10 is the Lab match table)
- Gate report: `.coord/reports/A40c-button-tip.gate.md`
- Diff: `git diff refactor/A40-ui-library...HEAD -- product`

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. You may build into `build/A40c-button-tip-review` and run `--selftest`, or add a temporary probe there; delete that folder after. Never change files under `product/`. Offline only.

Extra job (user's standing rule): re-run the Lab match. Do NOT trust section 10. Read the constants yourself from the files, never from memory: lab record `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\docs\research\control-library\` (`rules\LOCKED-DECISIONS.md`, `principles\BUTTON-PRINCIPLES.md`, `principles\TOOLTIP-PRINCIPLES.md`, `matrices\STATE-MATRIX-button.md`, `matrices\STATE-MATRIX-tooltip.md`) and lab source `C:\Users\Neel\AppData\Local\Claude-Data\claude_pzs8sxrjxfjjc\side-session-notes\local_fdc34f74-a5e0-4f81-8dcc-558ec877a463\control-lab\lab\Proposed\` (`ProposedPaint.cs`, `ActionButton.cs`, `ActionButton.States.cs`, `SpecialButton.cs`, `Tip.cs`). For every constant in section 10 and for any constant in `UiButton.cs`, `ButtonPaint.cs`, `Tip.cs`, `ButtonTokens.cs`, `TooltipTokens.cs` not listed there (sizes, radii, alphas, steps, durations, colors), compare product vs lab and say match or mismatch with file:line on both sides. Also check: disabled and focus behavior, the toggled pin, and that no `Win11Fast` 167 ms hover remains in the button path.

## Write: `.coord/reports/A40c-button-tip.review.md`
In the skill's format, plus a section "Lab match (independent)" with a table. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
