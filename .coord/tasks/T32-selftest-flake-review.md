# T32-selftest-flake-review: lens review of T32-selftest-flake

Card: .coord/tasks/T32-selftest-flake.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\fix\T32-selftest-flake

Role: reviewer (Terra medium, fresh run, read-only for product code), because a Medium item needs a separate review.
Branch `fix/T32-selftest-flake` is checked out: never switch, merge, commit or edit product files.
Tier: Medium

## Inputs
- Item card (Request, Plan "After" and "Must not change", Files, Approve), round briefs `-b1` to `-b4`
- Report `.coord/reports/T32-selftest-flake.md`; gate report `.coord/reports/T32-selftest-flake.gate.md`
- Diff: `git diff dev...HEAD -- product tools`

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | reviewer:medium | Lens review of the diff, including plan bounds | report ends with one VERDICT line |

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. Look hard for a check that became
weaker: `visual-rail` now steps a test-driven clock, and preflight's self-test changed one expected message. Never change
files under `product/`. Do not restore packages or add a `global.json` if a build fails on restore.

## Severity
Follow `docs/stop-rules.md`: list every proven in-scope major and its card line. Off-card findings go under
`## Pending rows`.

## Write: `.coord/reports/T32-selftest-flake.review.md`
In the format the skill gives. End with `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
