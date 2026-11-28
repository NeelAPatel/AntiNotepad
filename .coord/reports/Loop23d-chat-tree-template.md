# Loop23d-chat-tree-template

1. **Summary:** Shared chat start template, repository-scoped brief warnings and tree/merge rules implemented.
2. **Change list:** `tools/poteto-gate.ps1`, `.coord/templates/subchat.md`, `.claude/skills/next-task/SKILL.md`, `docs/loop.md`, `docs/loop-sessions.md`, `docs/playbook.md`, `docs/claude-hooks.md`.
3. **Behavior changes:** Briefs warn and exit 0; worktrees are identified by their Git common directory. Opt-out, Codex and Parent checks added. Stop retains its one-time nudge.
4. **Out-of-scope files:** No intentional edits. The offline gate generated its own `.coord/reports/Loop23d-chat-tree-template.gate.md`; this requested report is also generated. User settings were read only.
5. **Plan deviations:** Stop already exits on the second user turn; no additional early-exit optimization was implemented. The gate scope check fails on seven changes inherited relative to dev from the umbrella, not edits made in this run. The template is 1188 bytes. User-level matcher remains to be updated by the user.
6. **Contracts:** None; no product code changed.
7. **Lens review:** Not performed; independent reviewer not dispatched in this run.
8. **Checks run:** Poteto gate selftest PASS; offline gate FAIL on scope (seven inherited files), with build, product selftest and loop lint PASS; loop lint reports existing budget warnings and the enlarged loop file; `git diff --check` PASS.
9. **Hand checks:** Live director start and handoff warning/corrected start not tested; perform after merge with user. Replace the existing user-level matcher with `mcp__ccd_session__(start_session|hand_off_to_session)`.
