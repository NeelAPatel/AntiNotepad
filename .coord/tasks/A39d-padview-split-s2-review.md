# A39d-padview-split-s2-review: lens review of Stage 2

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A39d-padview-split` (already checked out; never switch, merge, commit or edit product files).
Tier: High

## Inputs
- Item card: `.coord/tasks/A39d-padview-split.md` (cache Findings, Plan "Stage 2" and "Must not change", Files, Hand test).
- Brief and report: `.coord/tasks/A39d-padview-split-s2.md`, `.coord/reports/A39d-padview-split-s2.md`; Claude design review `.coord/reports/A39d-padview-split-s2.design.md`.
- Diff: `git show 8483cbd3` (Stage 2 only). Base for the old static cache: `git show 8483cbd3~1:product/AntiNotepad/Editor/PadView.cs`.

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. Focus: `DocumentCache` equals the removed static cache (undo limit 400, attach before the TextChanged handler, recency order, eviction rule first `keep` plus on-screen plus dirty, Detach on Forget and Evict); exactly one cache per PadWindow shared by both panes, with every former static caller now on that instance; private pads (MotionPreview, selftests) never reach the window cache; any path that ran before PadWindow existed or outlives it (startup, search, trash, slot Undo toast, clipboard, OCR) and now could see a different or missing cache; event-handler lifetime (documents and notes detached the same way as before); the chip and fold cleanups unchanged in behavior; whether the new `SelfTest/DocumentCache.cs` and `PadBoundaries.cs` checks fail if the behavior they pin broke.
You may build into `build/A39d-padview-split-review` with `AVALONIA_TELEMETRY_OPTOUT=1` and run `--selftest` with `ANTINOTEPAD_DATA` set to a temp folder, or add a temporary probe there to prove a finding; delete that folder after. Never change files under `product/`. Never launch AntiNotepad other than `--selftest`, never run `--quit`.

## Write: `.coord/reports/A39d-padview-split-s2.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
