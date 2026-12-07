# Loop32-chat-start-rule-r2

## 1 Summary
Repaired the start instruction, restored the opt-out placeholder, and removed repeated umbrella wording.

## 2 Change list
- `.claude/skills/next-task/SKILL.md:42-43` | removed stray “send”; use “any chat” and “working directory” | Plan 1, 4, 5
- `.coord/templates/subchat.md:2,10,15` | clarified the start directory, defined main checkout/worktree, restored final opt-out line | Plan 4, 5
- `docs/loop-sessions.md:3,5,79` | state the umbrella start directory once, retain the explicit-words rule once, use “working directory” | Plan 1, 4, 5

## 3 Behavior changes
None; documentation wording only.

## 4 Out-of-scope files
None changed.

## 5 Plan deviations
None.

## 6 Contracts
None.

## 7 Lens review
Not run; text-only rework.

## 8 Checks run
- `pwsh -NoProfile -File tools/loop-lint.ps1` — PASS
- `pwsh -NoProfile -File tools/poteto-gate.ps1 -SelfTest` — PASS
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop32-chat-start-rule-r2 -Offline` — PASS
- `git diff --check` — PASS

## 9 Hand checks for the user
None; no UI changes.
