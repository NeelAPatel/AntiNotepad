# Loop30-merge-chat-guard-r4: an untitled chat is not a director

Rework round of `Loop30-merge-chat-guard` (`docs/loop.md`). Read the item card `.coord/tasks/Loop30-merge-chat-guard.md` first: Plan, Files, Contracts and "For Codex" still apply. Work folder: this worktree. Never commit.

Tier: Medium (same as the card)
Role: terra, because one rule change in one script plus selftest rows.

## Why this round
The item chat probed a transcript with no `custom-title` entry: Prompt mode `/merge-task ...` exits 0, log line `Missing chat title`. `Get-Transcript` throws, the catch fails open. A freshly started, not yet renamed item chat therefore bypasses the guard. Directors are always titled, so an untitled chat must count as not a director.

## Change to the plan
- `Get-Transcript`: no title is not an error; return an empty title, which fails the director test. The unreadable-transcript and bad-JSON paths still fail open and log.
- Selftest rows: untitled + human `/merge-task` in Prompt mode blocked; untitled + merge step in Tool mode blocked; the block message still names the chat from the item ID.
- Check `docs/claude-hooks.md` limits text; update only if it says untitled chats pass.

## Files
- `tools/merge-guard.ps1`
- `docs/claude-hooks.md` (only if needed)

## Done means
Offline checks only (`docs/agents.md`).
- Untitled transcript probe exits 2 in both modes; selftest passes; `build/replay.py` still 23 allowed of 40.
- Build 0 warnings, `SELFTEST PASS`, `pwsh -NoProfile -File tools/gate.ps1 -Task Loop30-merge-chat-guard-r4 -Offline` passes.

Report: `.coord/reports/Loop30-merge-chat-guard-r4.md`, in the card's report format.
