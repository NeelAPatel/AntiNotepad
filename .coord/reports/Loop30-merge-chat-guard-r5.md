# Loop30-merge-chat-guard-r5

## 1 Summary
Merge refusals name the director role without a chat number and retain the item ID in the command.

## 2 Change list
- `tools/merge-guard.ps1:160` | Map item prefixes to director roles | r5 message change.
- `tools/merge-guard.ps1:185` | Update message checks and cover role mappings | r5 selftest change.
- `docs/claude-hooks.md:71` | Describe title patterns and role-based messages | r5 documentation change.

## 3 Behavior changes
Refusals direct Loop, T and L items to the Loop Hub director chat; A and D items to the Master director chat; others to the Roadmap Hub director chat. Director title matching is unchanged.

## 4 Out-of-scope files
This report and the gate report are requested workflow artifacts.

## 5 Plan deviations
None.

## 6 Contracts
No product CONTRACTS rows changed.

## 7 Lens review
Self-reviewed the message mapping, retained title fixtures, and unchanged title regex. Independent review remains for the item chat.

## 8 Checks run
- Item-chat Prompt probe: exit 2 and role-only Loop Hub message with the item ID.
- Merge guard selftest: PASS, including role mappings and untitled Prompt and Tool messages.
- `python build/replay.py`: 23 allowed of 40; existing Python invalid escape warning.
- Offline gate: PASS; build 0 warnings, `SELFTEST PASS`; existing lessons and item card budget warnings.
- `git diff --check`: PASS.

## 9 Hand checks for the user
In the item chat, type `/merge-task Loop30-merge-chat-guard` and confirm the refusal names the Loop Hub director chat without a number. Live hook delivery and timing were not tested.
