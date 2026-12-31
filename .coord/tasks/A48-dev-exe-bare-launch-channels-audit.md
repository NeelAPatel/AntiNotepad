# A48-dev-exe-bare-launch-channels-audit: findings for isolating Production, Pre-release and Developer builds

Card: .coord/tasks/A48-dev-exe-bare-launch.md

Work folder: F:/LocalVSProj/Visual Studio Apps/AntiQuickPad
Role: terra (gpt-6.1-terra medium), read-only. No subagents. Never launch or kill AntiNotepad, switch, merge or commit. Do not write files or run builds.
Read `AGENTS.md`, the card (its "Scope change" lines replace the old Plan) and the earlier report `.coord/reports/A48-dev-exe-bare-launch-audit.md`. Do not repeat what that report already proves.

Draft design to test, not settled: a build is Developer unless the install or release step marks it Production or Pre-release.

## Scope now (card "Scope set")
Define the three-kind standard; build only: unmarked means Developer, the Production mark, the block protecting Production notes, a check that install and release builds carry the mark, and a safe upgrade of the installed copy. The Pre-release installer is left for app-updates: answer question 6 only as far as the standard must leave room for it.

## Answer these
1. Every identity or storage name that two installed or running builds could share: install folder, backups, Start menu shortcut, uninstall entry, instance lock and signals, app home, notes default and `location.json`, first-run migration, settings, log, Run registry value, default hotkeys, tray and taskbar identity, window class, temp and recovery folders, environment variable names. file:line for each.
2. Every path by which a non-Production build could read, write, move or delete Production's notes, settings or app home, including pointers, DATA values, installer steps and in-app folder moves. Say what guard would close each.
3. Every script, workflow and check that builds or publishes, and what each must pass to mark a channel. What breaks if unmarked means Developer (selftests, gate, merge-preflight, install, package-release, release workflow, README build steps).
4. The riskiest upgrade case: the user's installed Production copy upgrading to the marked build. What must stay the same so no note, setting or startup entry is lost, and how to roll back.
5. What a later self-updater from GitHub releases needs from the channel mark (release vs pre-release). Check the backlog and `docs/decisions.md` for earlier choices.
6. How Pre-release could be installed beside Production: the smallest installer and packaging change.
7. Size in product and tool lines, a split into lettered steps inside this one item with each step safe to stop after, the Files per step, and which questions only the user can answer.

Final message: the report, short, each claim with evidence. End with `READY: yes` or `READY: no - <what is missing>`.
