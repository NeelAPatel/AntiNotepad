# Loop44a-directors-table-r2: finish the partial build

Card: .coord/tasks/Loop44a-directors-table.md
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44a-directors-table

Rework round of `Loop44a-directors-table` (`docs/loop.md`). Read the card first: its Plan, Files, Contracts and
"For Codex" section still apply. The first build's edits are uncommitted in this folder; build on them. Its report is
`.coord/reports/Loop44a-directors-table.md`. Never commit; never launch AntiNotepad; never edit STATUS or the card.

Tier: Medium
Role: worker, because two Terra runs ended early and the rest spans the guard, its tests and shared state.

## Why this round
The run is not finished until every numbered line is done. Do not end after reading or after a partial edit.
1. `tools/merge-guard.ps1 -SelfTest` fails: it reads the live main checkout. Make the list root injectable and test with
   fixture lists, including retired, current, higher-than-current, non-director, sentence command, missing list, broken
   list with a committed copy, and neither readable.
2. A `/merge-task` that is not at the start of the prompt: never block; print the "send it alone" note on stdout (stderr
   with exit 0 is not seen), only in a director chat. A prompt that starts with `/merge-task` stays a typed command as on
   `dev`, whatever follows the item.
3. The unparseable-command path must behave as on `dev` (non-director refused; current director not refused by it);
   a retired director is refused.
4. `Get-ReadyDirector` in `tools/loop-common.ps1` still hardcodes titles. Use the list: card's director role at its
   current number, else the prefix owner; keep the card's session id only when its title is current. No names in code.
5. In `.coord/directors.json` Roadmap Hub and PStack Manager own no item prefixes (`[]`).
6. Update fixtures in `tools/loop-common.selftest.ps1` and `tools/merge-preflight.ps1`; validate the list in
   `tools/loop-lint.ps1`; add the replacement-director line to `tools/start-card.ps1` and its selftest.
7. Update the docs, skill and output style in Files: point at the list; no current director numbers outside it; a
   replacement director updates the list first.
8. No bootstrap code: the list arrives in the working tree in the same merge as the new guard, and the working copy is
   read first. Say in the report if you find this wrong.

## Change to the plan
None.

## Files
- `.coord/directors.json`
- `tools/loop-common.ps1`
- `tools/loop-common.selftest.ps1`
- `tools/merge-guard.ps1`
- `tools/merge-preflight.ps1`
- `tools/approve.ps1`
- `tools/catch-up.ps1`
- `tools/gate.ps1`
- `tools/loop-lint.ps1`
- `tools/start-card.ps1`
- `.claude/settings.json`
- `.claude/skills/merge-task/SKILL.md`
- `.claude/output-styles/antinotepad.md`
- `docs/loop-sessions.md`
- `docs/playbook.md`
- `docs/claude-hooks.md`
- `docs/dev-loop.md`
- `docs/wiki/Who-Does-What.md`

## Done means
Done means: selftests of merge-guard, loop-common, merge-preflight and start-card, loop-lint and `pwsh -NoProfile -File tools/gate.ps1 -Task Loop44a-directors-table-r2 -Offline` all pass; any that cannot run in the sandbox is named with its exact error.

Report: `.coord/reports/Loop44a-directors-table-r2.md`: changes, root cause, upstream, downstream, checked, not checked.
