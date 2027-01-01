# Loop57-post-mortem-fixes-plan: pitfall review of the Plan

Card: .coord/tasks/Loop57-post-mortem-fixes.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad
Role: terra (gpt-6.1-terra medium), read-only. Do not edit files or run builds. Never open, type into or close the app.

## Do
Read `AGENTS.md`, the card, `.coord/reports/Loop57-post-mortem-fixes-audit.md`, `.coord/tools/codex-run.sh`, `.coord/tools/codex-feed.ps1` (result, limit and resume parts), the Format step of `tools/gate.ps1` and `tools/app-inputs.ps1`.

Try to break the Plan before it is built. Look for:
- contradictions between Request, Findings, After lines, Files and Steps;
- ways the post-run format check rewrites a wrong file, reports "clean" when nothing was checked, changes Codex's exit code or loses the result;
- run paths it misses (failed, timed out, resumed, usage-limit stop, worktree against main checkout);
- a Files list that misses a file the change needs, and Scenarios that would pass while the behavior is broken;
- any Plan line about how Windows, a library or a tool behaves that names no probe and does not say "guess".

## Final message
Your final message is the report; never write it to a file. List findings as major or minor, each with its card line and evidence (`file:line`). No rewrites of the card. End with `VERDICT: ready` or `VERDICT: change`.
