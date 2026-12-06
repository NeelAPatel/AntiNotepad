---
name: ready-task
description: Check an item for merge readiness and show the result.
shell: powershell
allowed-tools: PowerShell(pwsh *)
argument-hint: <ID-slug>
---

# /ready-task <ID-slug>

From the item worktree, run `pwsh -NoProfile -File tools/merge-preflight.ps1 -Task <ID-slug> -Ready`.
Paste its output verbatim: the READY block, or `READY: no` with its problems and what to fix.
