# A40f-settings-kit-r5-review: lens review of A40f-settings-kit-r5

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A40f-settings-kit` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium

## Inputs
- Item card: `.coord/tasks/A40f-settings-kit.md` (Request, Plan with "After" and "Must not change", Files, Contracts, Approve), plus the round briefs `.coord/tasks/A40f-settings-kit-r2.md`, `-r3.md`, `-r4.md`, `-r5.md` (and the continuation briefs `-r3b`, `-r4b`, `-r5b`)
- Implementer reports: `.coord/reports/A40f-settings-kit.md` and `.coord/reports/A40f-settings-kit-r2.md` to `-r5.md`
- Earlier Codex review of the first build: `.coord/reports/A40f-settings-kit.review.md` (its one major was fixed)
- Gate report: `.coord/reports/A40f-settings-kit.gate.md` (PASS at this tip, not committed)
- Diff: `git diff refactor/A40-ui-library...HEAD -- product`. Focus on what the rework rounds added after the first review: tile selection fade (`SettingsTile`, `SettingsSelectionFade`), `LayoutMorph` (rows keyed by stable key, height morph), `LookFade` (snapshot cross-fade of the Settings window), the stack/slots toggle (`PadWindow.Bar.cs`, `Icons.Slots`), corner gap rule (`ButtonTokens.CornerGap`), pinned border geometry, Float below bar, pager width morph (`PadBar.cs`).

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. Hand test already passed by the user (rounds 2 to 5), so look for what a hand test cannot show: leaks and lingering overlays (`LookFade` snapshot disposal, `RenderTargetBitmap` lifetime), animation left running when a control is removed or the window closes, state captured across a page rebuild going stale, Reduce motion paths, focus restore after rebuild, accessibility names and tooltips of the new toggle, code on the window show or hide path (it must not build controls at show), duplicated corner-gap literals, comments that name items or history. You may build into `build/A40f-settings-kit-review` and run `--selftest`, or add a temporary probe there to prove a finding; delete that folder after. Never change files under `product/`.

## Write: `.coord/reports/A40f-settings-kit-r5.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
