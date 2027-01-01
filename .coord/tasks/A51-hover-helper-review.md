# A51-hover-helper-review: lens review of A51-hover-helper

Card: .coord/tasks/A51-hover-helper.md

Role: reviewer (fresh run, read-only for product code). Product `product/AntiNotepad`.
Branch: `refactor/A51-hover-helper` (already checked out; never switch, merge, commit or edit product files).
Tier: Medium
Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\refactor\A51-hover-helper`

## Inputs
- Item card: `.coord/tasks/A51-hover-helper.md` (Request, Plan with "After" and "Must not change", Files, Contracts, Approve), plus
  any round briefs `.coord/tasks/A51-hover-helper-rN.md`
- Implementer report: `.coord/reports/A51-hover-helper.md` and, after a rework, `.coord/reports/A51-hover-helper.md`
- Gate report: `.coord/reports/A51-hover-helper.gate.md`
- Diff: `git diff dev...HEAD -- product` plus uncommitted changes (`git diff -- product`)

## Scope agreed by the user
The card records cuts the user made (see Plan "Dropped" and "Listed gap" and the last Approve entry): do not report those missing tests as findings. Judge coupling and latches: any press or highlight that stays when it must clear, or clears when it must stay, keyboard and hold-to-repeat behavior, and checks that were weakened.
On this project `dotnet test` runs no tests: build the test project into your build folder and run `AntiNotepad.Tests.exe`.

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. For app inputs you may build into
`build/A51-hover-helper-review` and run `--selftest`, or add a temporary probe there to prove a finding; delete that folder
after. Never change files under `product/`.

## Severity
Follow [stop rules](../../docs/stop-rules.md): the first review lists every proven in-scope major and its card line; a re-review checks the fixes and the lines and paths they changed. A new major elsewhere counts only for data loss, acting without the user or a safety break. Put off-card findings under `## Pending rows` for the item chat to copy as unnumbered rows to `.coord/pending.md`; they never start a fix.

## Write: `.coord/reports/A51-hover-helper.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
