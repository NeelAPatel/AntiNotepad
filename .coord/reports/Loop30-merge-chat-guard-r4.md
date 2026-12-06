# Loop30-merge-chat-guard-r4

## 1 Summary
Untitled readable transcripts now count as non-director chats and are blocked for guarded merge prompts and steps.

## 2 Change list
- `tools/merge-guard.ps1:72` | Return an empty title when none exists | Revised transcript rule.
- `tools/merge-guard.ps1:182` | Check untitled Prompt and Tool reasons and process exit codes | Revised selftest rows.

## 3 Behavior changes
An untitled chat with a human merge command exits 2 in both modes and is directed to the chat for its item. Unreadable or malformed transcripts retain the existing fail-open and logging path.

## 4 Out-of-scope files
This report and the gate report are requested workflow artifacts. No product files or Git metadata changed.

## 5 Plan deviations
None. The hooks limits text does not say untitled chats pass, so no documentation edit was needed.

## 6 Contracts
No product CONTRACTS rows changed.

## 7 Lens review
Self-reviewed the title default, exception path and both message sources. Independent review remains for the item chat.

## 8 Checks run
- `pwsh -NoProfile -File tools/merge-guard.ps1 -SelfTest`: PASS, including untitled process exit 2 and item-specific message in both modes, plus unreadable transcript control.
- `python build/replay.py`: 23 allowed of 40; existing Python invalid escape warning.
- Offline gate: PASS; build 0 warnings, `SELFTEST PASS`. Loop lint reported existing lessons and item card budget warnings.
- `git diff --check`: PASS.

## 9 Hand checks for the user
In an untitled item chat, type `/merge-task Loop30-merge-chat-guard` and confirm refusal names Loop Hub 5. Live hook delivery and timing were not tested.
