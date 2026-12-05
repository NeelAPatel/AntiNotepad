# A39d-padview-split-s1-review: lens review of Stage 1

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A39d-padview-split` (already checked out; never switch, merge, commit or edit product files).
Tier: High

## Inputs
- Item card: `.coord/tasks/A39d-padview-split.md` (Request, Findings, Plan with layout, Rule, principles and "Must not change", Files, Approve). Stage 1 is everything except the document cache, which stays in `PadView` for Stage 2 on purpose.
- Round briefs and reports: `.coord/tasks/A39d-padview-split-b1.md`, `-b1-r2.md`, `-b2.md`, `-b2-r2.md`, `-b3.md`, `-b4.md` and the matching `.coord/reports/A39d-padview-split-*.md`.
- Gate report: `.coord/reports/A39d-padview-split.gate.md` (PASS).
- Diff: `git diff refactor/A39-modularity-audit...HEAD -- product`.

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. Focus: behavior equivalence of every moved method against the base (`git show refactor/A39-modularity-audit:product/AntiNotepad/Editor/PadView.cs`), especially the typing path (key handling, analysis scheduling and publication order, document `Changed` subscription order relative to Bind), the switch-note path (Bind, NoteMotion, Release cleanup order), paste staleness and serialization, fold uninstall-before-swap, event subscriptions that may now leak or double-subscribe, and whether the new checks would fail if the behavior they pin broke. Also judge seam width against the card's principles (one job per class, small seams, no copied logic, no needless interfaces); name any class that takes the whole `PadView` without need.
You may build into `build/A39d-padview-split-review` with `AVALONIA_TELEMETRY_OPTOUT=1` and run `--selftest` with `ANTINOTEPAD_DATA` set to a temp folder, or add a temporary probe there to prove a finding; delete that folder after. Never change files under `product/`. Never launch AntiNotepad other than `--selftest`, never run `--quit`.

## Write: `.coord/reports/A39d-padview-split-s1.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
