# Loop23e-codex-use report

## 1. Summary
Implemented Codex-use guidance, informational Check and prompt hooks, and the opt-in network flag. Offline verification is incomplete: the gate would launch AntiNotepad, and Git Bash could not start in this sandbox.

## 2. Change list
- `docs/agents.md:3` | When Codex runs, optional plan partner and long-run prompt | Plan 1, 4
- `docs/agents.md:39` | Sandbox reason and network opt-in | Plan 3, 4
- `.coord/tools/codex-run.sh:11` | Opt-in flag and dry-run display; example ID | Plan 3, 4
- `tools/codex-use-check.ps1:4` | Fail-open ledger and subagent edit warnings, fixtures | Plan 2
- `tools/codex-nudge.ps1:4` | Fail-open 10-message prompt, fixtures | Plan 1
- `.claude/settings.json:44` | UserPromptSubmit hook | Plan 1
- `.claude/skills/review-task/SKILL.md:48` | Run warning check after other gates and record it | Plan 2

## 3. Behavior changes
Medium and High Check warns for absent successful build or review runs and detected Claude subagent product edits. The prompt hook suggests asking at each tenth user message when no item run is recorded. Network remains off unless explicitly enabled.

## 4. Out-of-scope files
No intentional changes. The gate began its offline build before it was stopped.

## 5. Plan deviations
The requested gate invokes `AntiNotepad.exe --selftest`, conflicting with the instruction never to run AntiNotepad; stopped before completion. Git Bash failed with CreateFileMapping access denied, so the requested wrapper dry run could not be verified. The online probe remains for the item chat, as planned.

## 6. Checks run
Both script selftests passed; JSON parse, diff whitespace and loop-lint passed (existing budget warnings). Historical ledger predictions: A18 and A19 Medium have successful builds but no recorded successful reviews, so each should warn once; both did. A21 High has successful build and review, so should be silent; it was. The offline gate was started and interrupted; no gate pass is claimed. Dry run failed before script startup due to sandbox access denied.

## 7. Hand checks for the user
No visible hand test. Item chat: run the wrapper dry run in a working Git Bash environment; resolve the gate instruction conflict and complete the gate and Codex review. Run the separately planned online probe and remove the option if it fails.
