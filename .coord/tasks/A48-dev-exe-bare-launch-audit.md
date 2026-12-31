# A48-dev-exe-bare-launch-audit: findings for A48-dev-exe-bare-launch

Card: .coord/tasks/A48-dev-exe-bare-launch.md

Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad
Role: quick (gpt-6.1-terra low), read-only. Never launch or kill AntiNotepad, switch, merge or commit.
Read `AGENTS.md`, then the item card `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.coord\tasks\A48-dev-exe-bare-launch.md`. First check whether backlog, lessons or an existing report already covers this.
Read mode: do not write files or run builds; describe probes for the chat.

## Answer these (this is the Findings phase of `docs/loop.md`)
1. **Kind and why**: bug, feature, polish or process. What about today's behavior justifies the request?
2. **Now**: what the app does today in the area, with evidence (file:line, a probe or selftest result). For anything
   visible, say in plain words what the user would see on dev today. If dev already does what the Request asks, say so first.
3. **Reproduction (bugs)**: give an exact code path quoted step by step and use the selected mode for probes. If you cannot, say "not reproduced"
   and what you would need from the user. Do not guess a cause.
4. **Where**: the files that would change, their callers, and shared state, timers or caches the change can reach.
5. **Risk**: the riskiest part, and which gate in .claude/skills/next-task/phases.md ("Gates menu") would catch it.
6. **Tier**: confirm or raise the card's tier, with the reason.
7. **Recommendation**: the smallest change that meets the Request, the "After" state, the code tests and UI checks that
   would prove it, open scope questions for the user, and whether to split the item.

## Final message: the report
Your final message is the report; never write it to a file. Use sections 1-7 above, short, each claim with its evidence.
End with `READY: yes` or `READY: no - <what is missing>`.

## Also answer (no subagents)
- List every effect a bare start of a dev build (`AntiNotepadDev=true`, no `ANTINOTEPAD_DATA`) has on the installed app: instance lock and show/quit signals, notes folder, app home and settings, log, run-at-startup registry value, hotkeys, tray and taskbar identity, `--quit` and `--hidden`. Give file:line for each.
- Which build commands set `AntiNotepadDev` (dev scripts, IDE/plain `dotnet build` in Debug and Release, publish, install, release)? Could a developer build WITHOUT the flag, run bare, do the same harm? Say if that is out of this item's reach.
- Compare refusing to start with isolating itself (own dev identity and data folder): what each breaks for `tools/dev.ps1`, `tools/dev.sh`, slot copies, `--selftest`, `--design-dump`, UI tests and release checks. Recommend one.
- Propose a way to show the bug failing before and passing after without launching a bare app and without reading or writing real data (for example a pure identity and data-folder function checked by `--selftest`).
