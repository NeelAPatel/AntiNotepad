# Loop30-merge-chat-guard-r2: stop blocking legit director merges after peer or host entries

Rework round of `Loop30-merge-chat-guard` (`docs/loop.md`). Read the item card `.coord/tasks/Loop30-merge-chat-guard.md` first: its Plan, Files, Contracts and "For Codex" section still apply unless this file says otherwise. Work folder: this worktree. Never commit.

Tier: Medium (same as the card)
Role: terra, because a small rule change in one script plus its selftest.

## Why this round
Round 1 works but clears the typed command when a `peer`, `host_synthetic`, `sdk` or `task-notification` user entry follows it. Replaying real Master/Loop Hub transcripts (`build/replay.py`, cuts each transcript at every `git merge --no-ff` / `git push origin dev` after a typed `/merge-task`): 16 of 40 legit director merges would be blocked, because peer notes and host reminders routinely arrive mid-merge (user, 2026-12-06: Approve of the plan; item chat's replay finding).

## Change to the plan
- Only a later human-origin entry with a `<command-name>` replaces the remembered command. Peer, host_synthetic, sdk, task-notification and plain human text leave it unchanged.
- Bind the command to the item: remember its `<command-args>` ID. In Tool mode, if the merge step names a ref (`git merge <ref>`, `git branch -d/-D <ref>`, `git push --delete <ref>` or `:<ref>`) that matches `$loopBranchPattern` and does not end with the typed ID, block with a message naming the typed ID. `git push origin dev` and refs that are not item branches stay allowed. Empty args: no binding.
- Selftest: replace "peer after human command blocked" with "peer after human command allowed"; add "different item ref blocked", "same item ref allowed", "later human `/review-task` then merge blocked".
- Proof: rerun `build/replay.py` (Python if it runs in your sandbox, else port the loop to pwsh). Report: cases, allowed count, and for every block the reason. Expect blocks only where the director's latest typed command is not `/merge-task` or names another item.

## Files
- `tools/merge-guard.ps1`
- `docs/claude-hooks.md` (only if the limits text needs the new rule)

## Done means
Offline checks only (`docs/agents.md`).
- Replay shows no block caused by peer or host entries; selftest passes.
- Build 0 warnings, `SELFTEST PASS`, `pwsh -NoProfile -File tools/gate.ps1 -Task Loop30-merge-chat-guard-r2 -Offline` passes.

Report: `.coord/reports/Loop30-merge-chat-guard-r2.md`, in the card's report format.
