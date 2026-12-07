# Loop30-merge-chat-guard

## 1 Summary
Added opt-in prompt and tool guards for director-only merge actions.

## 2 Change list
- `tools/merge-guard.ps1` | Transcript, command and checkout checks, fail-open logging, selftest | Plan 1.
- `.claude/settings.json` | Prompt and Bash/PowerShell hook wiring | Plan 2.
- `docs/claude-hooks.md` | Hook and limits | Plan 2.

## 3 Behavior changes
With `ANTINOTEPAD_LOOP=1`, item prompts and merge steps without a director and human command are blocked. Peer, host and SDK turns invalidate earlier human commands; ordinary human replies do not. Errors fail open. Titles are editable, button submissions may appear human, and transcript writes may lag. Shell parsing is inherited from guard-bash and is not a security boundary against arbitrary indirect shell execution.

## 4 Out-of-scope files
This report is the requested deliverable; no other files outside the brief were edited.

## 5 Plan deviations
No commit: Codex is forbidden to write Git metadata. The existing guard's parser is loaded without running its hook; guard-bash itself is unchanged. A peer turn after a human command invalidates it to prevent stale authorization.

## 6 Contracts
No product CONTRACTS rows touched.

## 7 Lens review
No independent lens requested in this brief; item chat owns review.

## 8 Checks run
- Before fix: existing guard, main dev checkout, `git merge --no-ff x`: exit 0 (allowed).
- After fix, real `Loop30-merge-chat-guard` transcript, same command: exit 2, `git merge blocked. Merges run only in a director chat on your typed /merge-task <ID-slug>. Go to Loop Hub 5 and type /merge-task Loop30-merge-chat-guard.`
- After fix, real Loop Hub 5 transcript copied to `build/Loop30-director-transcript.jsonl` and cut at a human merge command: exit 0. Copy with an appended peer merge command, PowerShell tool: exit 2.
- `pwsh -NoProfile -File tools/merge-guard.ps1 -SelfTest`: pass.
- `git diff --check`: pass.
- Offline gate: **FAIL** at Scope: item card has no `## Files` section. Build (0 warnings), product selftest, seam, tokens, contract, format, loop lint and size passed. Loop lint warned that the item card and lessons exceed their budgets. Card edits are forbidden to Codex; the item chat must resolve the scope failure and rerun the gate.

## 9 Hand checks for the user
In Loop Hub 5 type `/merge-task Loop30-merge-chat-guard` and confirm it proceeds; in the item chat type the same command and confirm it refuses and names Loop Hub 5. Live hook behavior has not been verified.
