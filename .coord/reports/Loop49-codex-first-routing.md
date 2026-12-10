# Loop49-codex-first-routing report

## Summary
Partial: offline gate and script selftests pass, but two proven lens-review majors remain. Do not mark the item done.

## Change list
- `.coord/tools/codex-run.sh:116` | Append effort to fresh and resumed ledger rows | After 5.
- `.coord/tools/codex-preview.ps1:125` | Remove usage notice; test old/new ledger counts and High approval | After 2, 5.
- `.coord/tools/codex-feed.ps1:380` | Remove usage-left output; retain reset and resume handling; update tests | After 2.
- `tools/chat-guard.ps1` | Remove size hook script | After 2.
- `.coord/templates/findings.md:5`, `.coord/templates/scan.md:3` | Route Findings and scan briefs to quick; scan reports in final message | After 3.
- `docs/agents.md:23`, `docs/loop.md:68` | Routing table and step-up rule | After 1, 4, 6.
- `docs/loop-sessions.md:47`, `docs/claude-hooks.md:58`, `docs/playbook.md:34`, `docs/wiki/Who-Does-What.md:38`, `docs/wiki/Glossary.md:51` | Align scan, hooks and role descriptions | After 2, 3, 6.

## Behavior changes
Previews and results omit usage-left output; limit stops retain reset timing. Ledger rows append effort. Backlog scan brief covers all selected ideas in one read-only run. Old ledger rows remain countable.

## Out-of-scope files
None intentionally edited. The gate wrote its allowed report. `.claude/` and `.codex/` edits were already present and untouched by this run.

## Deviations
Scenario (c) was exercised in the isolated PowerShell approval fixture, not the real wrapper; the item chat must run the real-wrapper check. Full scenario (a) and real mixed ledger runs were not independently exercised. No per-item cost comparison performed; item chat owns Check.

## Lens review
One review: rework. Major 1: `.claude/skills/next-task/SKILL.md:57` still launches `director` for Findings despite quick in the template and table; this run is forbidden to edit `.claude/`. Major 2: a pending limit stop recorded before role-model changes cannot pass the current model-dependent fingerprint on resume (`.coord/tools/codex-feed.ps1:332`, `.coord/tools/codex-preview.ps1:36`); safely preserving original model approval requires resolving the instruction to leave the approval check unchanged. A third issue in scan template (missing valid task and Work folder) was fixed in this run.

## Checks run
- Preview selftest: PASS, including High approval refusal and acceptance, and mixed ledger row counting.
- Feed selftest: PASS, including limit, resume and result cases with current role model.
- `pwsh -NoProfile -File tools/gate.ps1 -Task Loop49-codex-first-routing -Offline`: PASS; loop lint reports existing budget warnings for loop, lessons and card.
- Lens review: rework, two majors remain.
