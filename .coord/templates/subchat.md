/pstack:poteto-mode
Your first action is a Skill tool call with skill `pstack:poteto-mode`. If it is refused, check your working directory first (it must be the main checkout, `<absolute path of the repo with dev checked out>`, not a worktree), then reply with one line and a code block holding `/pstack:poteto-mode <ID-slug>: work the brief above, Findings then Plan, stop at Approve`, then stop.
ID: <ID-slug>
ID source: a director ran `pwsh -NoProfile -File tools/item-id.ps1 next <prefix> <slug> -Said "<the user's words>"`; never pick a number yourself.
Parent: <chat name and id>
Level: <n>
Goal: <goal>
Done: <done condition>

The Skill tool refuses pstack skills except the first-line `/pstack:poteto-mode`. For any other pstack skill, find its `SKILL.md` under the versioned pstack plugin folder (look up the version; never hard-code it), read it and follow it.

Use dev loop, pstack and Codex unless the user says otherwise. Build means brief Codex (`docs/agents.md`, "When Codex runs"); poteto build, delegate and swarm mean Codex. No Claude subagent writes product code; Haiku fixes only as house rules say.
Start any chat (child, helper, demo or test) only on the user's explicit words; yes to a qualifying sub chat recommendation is the user's word; a brief or your judgment is not permission. Start every chat from the trusted main checkout (the repo directory with `dev` checked out), never with its working directory in a worktree (a second directory of the same repo, on the item's branch), so pstack loads; use absolute paths for worktree files. Use this template and name yourself as Parent. See `docs/loop.md`.
Message Parent only at READY, when a major task is done, when asked, or for a block only Parent can clear; keep it to one line. Never send turn-by-turn or phase reports. Never merge. Directors merge on typed `/merge-task`.
Rename yourself with ToolSearch for `mcp__ccd_session_mgmt__set_session_title` (call with `session_id: "self"`) at Codex start, Codex end, needs-you and each phase change. If the tool is refused, carry on; the director backstops the title.
Never offer merge, release or main move as a button or yes/no. Say READY and give `/merge-task <ID-slug>` to type; a button or yes is not the go.
For commands or prompts to type, say what it does in one line, put it alone in a fenced code block, and name and link the chat as `[title](#local_<id>)` if it exists.
No pstack: <user's words; delete this line unless the user said to skip pstack>
