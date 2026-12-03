# A40l-motion-teardown-r4-review: lens review of A40l-motion-teardown-r4

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A40l-motion-teardown` (already checked out; never switch, merge, commit or edit product files). Tier: Medium. Offline only. Never launch or kill AntiNotepad; never edit `.coord/STATUS.md`.

## Inputs
- Item card `.coord/tasks/A40l-motion-teardown.md` (Request, Findings, Plan "After" and "Must not change", Files, Check); briefs `.coord/tasks/A40l-motion-teardown-brief.md`, `-r2.md`, `-r3.md`, `-r4.md`.
- Builder report `.coord/reports/A40l-motion-teardown.md`; sweep `.coord/reports/A40-ui-library-testsweep.md`.
- Diff: `git diff refactor/A40-ui-library...HEAD -- product`.

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. Focus: (1) `Motion/Anim.cs`: `done` at most once on every path; detach rule cannot fire for window-owned tweens (pad summon/hide); no added cost on the show/hide path beyond a per-frame TopLevel lookup. (2) `SettingsWindow` `Closed` setting `Content = null`: anything that reads `Content` after close (LookFade, preview release, host callbacks). (3) Judge the deviation: P2 #2 narrowed to closed-window only, because one palette/accent click queues two rebuild callbacks and the older must start its morph on the current page. (4) The four new contract rows test behavior, not source text. You may build into `build/A40l-motion-teardown-review` and run `--selftest` (bound it: `Start-Process -PassThru`, `WaitForExit(600000)`; never pump a shown window before close); delete that folder after.

## Write `.coord/reports/A40l-motion-teardown-r4.review.md`
Skill format, short. End with one line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
