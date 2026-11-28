# Loop23e-codex-use-r1: Windows-path selftest case, network paragraph from the probe results

Rework round of `Loop23e-codex-use` (`docs/loop.md`). Read the item card `.coord/tasks/Loop23e-codex-use.md` first: Plan, Files and "For Codex" still apply unless this file says otherwise.

Tier: Medium (same as the card)
Role: quick, because two small edits in two known files.

## Why this round
Codex review `.coord/reports/Loop23e-codex-use.review.md` found that the subagent-edit selftest only uses forward-slash paths. Real transcripts hold JSON-escaped Windows paths. The code is correct (the chat proved it with a real `ConvertTo-Json` path), but nothing in the selftest guards it. Separately, the online probes ran: with `CODEX_NETWORK=1` plain HTTP works (`http://example.com/` returns 200); without it every connection fails through a dead proxy (127.0.0.1:9); HTTPS fails even with the flag in both `curl.exe` (schannel `SEC_E_NO_CREDENTIALS`) and .NET (`The SSL connection could not be established`).

## Change to the plan
None except the network paragraph text (the probe settled it).

## Files
- `tools/codex-use-check.ps1`
- `docs/agents.md`

## Do
1. In `tools/codex-use-check.ps1` `-SelfTest`, add one case: build the tool_use line with `ConvertTo-Json -Compress` from a hashtable whose `file_path` is a real Windows path made with `[char]92` separators (for example `F:\repo\.claude\worktrees\chore\A1-test\product\AntiNotepad\Program.cs`), so the JSONL holds doubled backslashes; expect exactly one warning. Keep the existing forward-slash case. Do not change the matching code.
2. In `docs/agents.md` replace the network bullet by one that says: network is off by default (the sandbox points to a dead proxy); `CODEX_NETWORK=1` opens plain HTTP only, tested 2026-11-28; HTTPS fails under the `unelevated` sandbox (schannel credentials) even with the flag, so package restore and doc lookups stay with the Claude chat; Codex checks remain offline. Two sentences at most.

## Done means
Offline checks only. Both `-SelfTest`s pass; `loop-lint.ps1` passes (existing warnings only); do not run the gate (the chat does). Report `.coord/reports/Loop23e-codex-use-r1.md`: Summary, Change list, Checks run.
