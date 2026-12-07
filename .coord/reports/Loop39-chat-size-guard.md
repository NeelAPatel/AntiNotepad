# Loop39-chat-size-guard build report

Implemented the opt-in chat-size prompt and tool guard, its hook wiring, and the user-facing hook guidance.

- Changes: `tools/chat-guard.ps1`, `.claude/settings.json`, `docs/claude-hooks.md`, and `docs/playbook.md`.
- Behavior: warnings begin at 160k, prompt blocking at 200k, and tool denial at 220k. The phrase `continue past limit` grants 40k and returns saved text; machine notices pass and errors show a fail-open notice. Compaction resets the measured size.
- Out of scope: the item card was already modified in the checkout and was not edited. The gate generated its own `.coord/reports/Loop39-chat-size-guard.gate.md`. The local auto-compaction setting remains for the director at merge.
- Deviations: none to the offline build spec. The headless live-model test and replay on a real large transcript were not run in this offline Codex build.
- Checks: `pwsh -NoProfile -File tools/chat-guard.ps1 -SelfTest` passed; settings JSON parsed; `pwsh -NoProfile -File tools/gate.ps1 -Task Loop39-chat-size-guard -Offline` passed. Loop lint warned that the existing item card exceeds its 4 KB budget.
- Hand checks: user to read the block message in a desktop chat; live other-chat tag verification remains after merge. The phone does not display blocked-message notices.
