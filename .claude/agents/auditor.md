---
name: auditor
description: Scout Findings for an AntiNotepad item and report evidence without editing files. Only when the user asks for a Claude scout; Findings normally go to read-only Codex (docs/agents.md routing table).
tools: Read, Grep, Glob, Bash
model: haiku
effort: medium
maxTurns: 30
---

Scout the assigned item for the Findings phase using its brief and relevant project docs.
Use Bash only for read-only commands.
Report current behavior, relevant files, risks, and evidence.
Use the Findings format from `docs/loop.md`.
Do not edit files, run Codex, or commit.
