# Loop30-merge-chat-guard-r3

## 1 Summary
Closed the three reviewed parser bypasses and added the requested tokenizer-failure rule.

## 2 Change list
- `tools/merge-guard.ps1:20` | Local tokenizer handles single `&`, word-start comments and multiline quotes | Rework tokenizer.
- `tools/merge-guard.ps1:94` | Git global options and qualified refs; tokenizer failure handling | Rework option, binding and failure rules.
- `tools/merge-guard.ps1:165` | Regression and control selftests | Rework selftest.
- `docs/claude-hooks.md:60` | Describe parse failure exception | Rework limits.

## 3 Behavior changes
Previously missed direct commands are detected. Qualified branch refs bind to the typed item. Tokenizer failure with the specified Git command pattern blocks non-directors; other errors still log and fail open. Director authorization, editable titles and transcript timing retain their existing limitations.

## 4 Out-of-scope files
This report and the gate report are requested workflow artifacts. Replay and probe fixtures under `build/` are ignored. No product files or Git metadata were changed.

## 5 Plan deviations
The requested old review folder cleanup was rejected by automatic approval (`approval request failed`); `build/Loop30-merge-chat-guard-review` remains. No commit or live hook test.

## 6 Contracts
No product CONTRACTS rows changed.

## 7 Lens review
Self-reviewed parser boundaries, ref normalization, error handling and director controls. Independent review remains for the item chat.

## 8 Checks run
- Before and after external-hook probes: item `echo ok & git push origin HEAD:dev`, comment with apostrophe, multiline quoted string, `git --no-optional-locks push origin HEAD:dev`, attached `git -C"<main path>" merge ...`, and director `git merge --no-ff refs/heads/chore/Loop31-other-item` all changed from exit 0 to exit 2. Direct push, leading call operator, separated `-C`, same-item director merge and director push controls passed. No Git operation was executed by the probes.
- `pwsh -NoProfile -File tools/merge-guard.ps1 -SelfTest`: MERGE GUARD SELFTEST PASS, including global option variants, qualified same and different refs, and tokenizer failure.
- `python build/replay.py`: before and after 40 cases, 23 allowed, 17 blocked; the same item-mismatch reasons, no new blocks. Python emitted its existing invalid escape sequence warning.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop30-merge-chat-guard-r3 -Offline`: GATE PASS; build 0 warnings and errors, SELFTEST PASS. Loop lint reported existing card and lessons budget warnings.
- `git diff --check`: pass.

## 9 Hand checks for the user
In Loop Hub 5 type `/merge-task Loop30-merge-chat-guard`; confirm the guarded steps work. In the item chat type the same command and confirm refusal names Loop Hub 5. Live hook delivery and timing were not tested.
