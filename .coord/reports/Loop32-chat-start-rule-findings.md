# Loop32-chat-start-rule: Findings evidence (2026-12-07, dev 34390202)

- Start rule: `.coord/templates/subchat.md:10` and `docs/loop-sessions.md` "Split or linear" cover only children from a split. Neither covers demo, helper or test chats. The T26 case (3 demo chats) is the user's account on the card; no lessons row found.
- Reports: `.coord/templates/subchat.md:11` "when done (tier, reason after Findings)". Also: `docs/loop.md:30`; `docs/loop-sessions.md` "One item chat per item" ("tells the director in one line") and "Split or linear" ("Each chat reports to its starting parent in one line"); `.claude/skills/next-task/SKILL.md` section 1a.
- Rename: `docs/loop-sessions.md` "Item chat titles" says chats set their own title but not how. Tested in this chat: ToolSearch `select:mcp__ccd_session_mgmt__set_session_title`, `session_id: "self"` renamed it.
- Start folder: stated in `docs/loop.md:9` and next-task 1a; absent from the template and from "Split or linear". Template line 2 (refused skill) does not mention the folder. A40d was started from a worktree (2026-11-30, pending row).
- Opt-out leak: `tools/poteto-gate.ps1` opts out on `^No pstack:\s*(?!<)\S`. "No pstack: none." matches (tested). This chat's brief had that line; `build/poteto-gate.log` shows `Brief opt-out` at 2026-12-07T00:27.
- Start card: this chat, started in the main checkout, got "START CARD: director" from the SessionStart hook.
- Review skill: `.claude/skills/review-task/phases.md` still says "tell the director" at conflict, noticed items and hand test. Loop33 owns that skill.
- Baseline on dev: `tools/loop-lint.ps1` PASS (71 files); `tools/poteto-gate.ps1 -SelfTest` PASS; `docs/loop.md` 8126 of 8192 bytes.
