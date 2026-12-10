# Loop46-reply-format-lock-review: lens review of Loop46-reply-format-lock

Card: .coord/tasks/Loop46-reply-format-lock.md

Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/.claude/worktrees/docs/Loop46-reply-format-lock

Role: reviewer (fresh run, overwrite only the one report file named below; edit nothing else). Text-only item: no product code.
Branch: `docs/Loop46-reply-format-lock` (already checked out; never switch, merge, commit or edit tracked files).
Tier: Medium

## Inputs
- Item card `.coord/tasks/Loop46-reply-format-lock.md` (Request, Plan, Files)
- Diff: `git diff dev...HEAD` (docs, skills, one output-style file)
- Gate report: `.coord/reports/Loop46-reply-format-lock.gate.md`

## Do
This is review round 4 of the same diff: commits b1b45fc1, 356792cd and the newest (role field in the status line) fixed earlier findings (private detail, Approve restatement, Codex status A2, READY exception in phases.md, example Background); round 1's fourth finding (research paths exist only in the main checkout) is accepted as is. Research files are not in this worktree; do not look for them.
Review for text problems only: (1) every rule in the Request is in `.claude/output-styles/antinotepad.md`, and the style file has no rule the Request did not ask for; (2) no changed doc or skill still restates the old status-card format or contradicts the style file (`rg -n "status card|Every reply opens"`); (3) every link points to a file that exists; (4) nothing outside the card's Files list changed; (5) no private notes, no phone or Tailscale wording. Do not restyle prose.

## Steps
| Set | Part | Step | Who | What | Done when |
|---|---|---|---|---|---|
| 1 | A | 1 | codex | Review the diff against the checklist | report written |

## Write: `.coord/reports/Loop46-reply-format-lock.review.md`
List findings with evidence (file and line), or "none". End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
