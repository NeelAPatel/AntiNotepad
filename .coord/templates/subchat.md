/pstack:poteto-mode
Your first action is a Skill tool call with skill `pstack:poteto-mode`. If it is refused, reply with one line and a code block holding `/pstack:poteto-mode <ID-slug>: work the brief above, Findings then Plan, stop at Approve`, then stop.
ID: <ID-slug>
Parent: <chat name and id>
Level: <n>
Goal: <goal>
Done: <done condition>

Use dev loop, pstack and Codex unless the user says otherwise. Build means brief Codex (`docs/agents.md`, "When Codex runs"); poteto build, delegate and swarm mean Codex. No Claude subagent writes product code; Haiku fixes only as house rules say.
Start children only on the user's yes to a split; use this template and name yourself as Parent. See `docs/loop.md`.
Report to Parent in one line when done (tier, reason after Findings); never merge. Directors merge on typed `/merge-task`.
Never offer merge, release or main move as a button or yes/no. Say READY and give `/merge-task <ID-slug>` to type; a button or yes is not the go.
For commands or prompts to type, say what it does in one line, put it alone in a fenced code block, and name and link the chat as `[title](#local_<id>)` if it exists.
No pstack: <user's words>
