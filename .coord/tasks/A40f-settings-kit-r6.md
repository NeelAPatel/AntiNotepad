# A40f-settings-kit-r6: fix the two findings of the r5 review

Rework round of `A40f-settings-kit` (`docs/loop.md`). Findings: `.coord/reports/A40f-settings-kit-r5.review.md` (one major, one minor). Done by a Haiku helper as few-line fixes (house rules), already in the branch.

Tier: Medium (same as card)
Role: Haiku subagent (tiny fix), because the change is 3 lines in 2 files plus two test expectations

## Why this round
- Major: palette chip labels used the window ink against the chip's own canvas and could be unreadable.
- Minor: a leaving row (Tint) was reinserted at the end of its card because the neighbor lookup used an old control.

## Change to the plan
None.

## Files
- `product/AntiNotepad/UI/SettingsParts.cs`
- `product/AntiNotepad/UI/Motion/LayoutMorph.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.Window.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `docs/design-contract.md`

## Done means
Build 0 warnings, `SELFTEST PASS`, gate PASS. Report: `.coord/reports/A40f-settings-kit-r6.md`.
