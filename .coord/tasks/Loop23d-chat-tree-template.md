# Loop23d-chat-tree-template: one pstack start template for every chat, and a tree-of-chats rule

Item card (`docs/loop.md`). Child of `Loop23-dev-loop-neostack`.

Tier: Medium · docs-tools (hook script, shared template, rule text)
State: pending (plan ready, waiting for Approve)
Branch: `chore/Loop23d-chat-tree-template` cut from the umbrella branch `chore/Loop23-dev-loop-neostack`, in `.claude/worktrees/chore/Loop23d-chat-tree-template` (created at Approve; `approve.ps1` rejects `loop/`)
Overrides: none

## Children
None.

## Request
User, 2026-11-27 (via Loop Hub 5): we are evolving from one layer of sub-chats to a tree of sub-chats of sub-chats when time calls for it.
1. Master or director to item chat starts with `/pstack:poteto-mode` properly and reliably. The Brief gate only checks prompts containing "You are the item chat": widen it or add a text template so any chat that starts a sub-chat uses the template.
2. A first-level sub-chat's own sub-chats also use pstack unless the user prompts otherwise.
3. Keep the AGENTS.md rule that item chats do not start other chats unless the user or an umbrella says so. Propose how a tree is allowed: who may start, who reports to whom, who merges (only directors merge).
User, 2026-11-28, added via Loop Hub 5: "Happens too frequently. Add this as a fix in loop23." Problem: directors offer a "Yes, merge" button or ask "merge now?", but a merge needs the typed `/merge-task <ID-slug>`.
User, 2026-11-28, on a READY message that showed the command alone in a fenced block: "perfect format. Going forward if theres a command or prompt you need me to type, this is the format i expect it in. It would be even better if you explictly stated and/or linked which chat i should type that in assuming that chat thread exists".
Also (Master 8, relayed): every chat uses the dev loop, pstack and Codex unless the user says otherwise.
Must address: pstack's feature playbook builds with Claude subagents, we build with Codex; every sub-chat template says building means briefing Codex. Locked, not edited away: phase cards, status line, output style, ID rules, item card, STATUS/roadmap, Approve, `/merge-task`. Checks default to warn; block only installed copy, `main`, merge without typed `/merge-task`.

## Findings
- **Kind and why:** process. The tree starts now (this chat was started by a session), and the one hard start check misses most briefs.
- **Now (evidence):**
  - `tools/poteto-gate.ps1:29` returns `unrelated` unless the prompt contains "You are the item chat". 669 of 1198 log lines are `unrelated`; 5 `bad-brief`, 2 `missing-row` (`build/poteto-gate.log`; Loop23b). A brief worded "sub-chat", "helper", "scout" or "you are a child chat" is never checked.
  - Brief mode **blocks** (exit 2) on a bad brief or a missing STATUS row (`:160-161`). `docs/playbook.md:30` says "log-only until you say block": stale. Stop mode blocks once when the first turn shows no skill launch (`:162`), and then cannot loop (`stop_hook_active`).
  - The hook is registered in `~/.claude/settings.json` (user level) for `mcp__ccd_session__start_session` only. `hand_off_to_session` is not matched. The user-level hook fires in every project; today only the text marker keeps it from touching other repos.
  - The only template is prose in `.claude/skills/next-task/SKILL.md:42` (director step 1a). Sub-chat starters other than a director never read it. Update after Loop23c merged into the umbrella: step 1a now has a Codex line ("Build means brief Codex"); the gap that remains is that only `/next-task` carries it, other starters have no template file. The plan moves that line into `subchat.md` and makes step 1a point to it.
  - Stop mode detects an item chat by the session wrapper `Task:\n/pstack:poteto-mode` in the first user turn (`:71`). That wrapper is added for any started chat, so Stop already works for chats of chats.
  - Rules that say "one level": `AGENTS.md:16`, `docs/loop.md:40`; `docs/loop-sessions.md:3` says a session-started child cannot start children. This chat's own start card says a session-started chat may start sessions on the user's word. So the app limit looks lifted; **unverified**, the rule text is stale either way.
  - pstack's feature playbook step "delegate code to a Claude subagent" conflicts with Codex-builds (precedence map, conflict 3). Only the user-level house rules resolve it, and a Codex-run or Haiku helper never reads them.
- **Where the tree breaks:** (1) a first-level chat's start of a child is unchecked (wording); (2) no template exists outside `/next-task`; (3) no Codex line, so a grandchild may build with Claude subagents; (4) no rule on reports and merges above level 2; (5) `hand_off_to_session` skips the gate.
- **Options for the gate** (user rule: warn by default, block only safe invariants; a missing pstack start is not a safe invariant):

| Option | What it checks | Level | Cost |
|---|---|---|---|
| A. Add marker words | more phrases beside "item chat" | warn | Still misses new wording; same blind spot |
| **B. Gate every start in this repo (recommended)** | any `start_session` / `hand_off_to_session` whose cwd is in this repo: line 1 `/pstack:poteto-mode`, line 2 Skill call, a Codex line, a parent line; opt-out line `No pstack: <user's words>` | warn (brief fix shown to the model; exit 0). Missing STATUS row warn. Log every verdict | One hook script change, one template file, one matcher line |
| C. Keep blocking | same as B but exit 2 | block | Breaks "flexible"; blocks a user-requested non-pstack chat |
| D. Log only | write verdicts, show nothing | log | The failure that started this item goes unseen |

  Stop mode: keep the one-time nudge (self-healing, fails open, already working: 40 clean passes). Not a new block. Its 415 wasted `past-first-turn` runs get a cheap early exit.
- **Where / Risk:** `tools/poteto-gate.ps1`, a user-level settings matcher (outside the repo), five text files. Riskiest part: the hook is user-level, so a wrong cwd test could warn in other projects. Mitigation: act only when the start's cwd or project dir is this repo's root or a worktree of it; otherwise exit 0 silently.
- **Source:** own reading plus Loop23a/Loop23b research.

## Plan
- **After:**
  1. **Template** `.coord/templates/subchat.md`: line 1 `/pstack:poteto-mode`; line 2 the Skill call and its fallback; then slots `<ID-slug>`, `Parent: <chat name and id>`, `Level: <n>`, goal and done condition, and fixed lines: "Building means briefing Codex (`docs/agents.md`): poteto-mode's build, delegate and swarm steps mean Codex; no Claude subagent writes product code; a few-line fix may go to a Haiku subagent only as the house rules say." "Start no chat unless your card or the user says so; any chat you start uses this template and names you as Parent." "Report to your Parent in one line when done (tier, reason after Findings); never merge; only a director merges, on a typed `/merge-task`." The `/next-task` step 1a points to this file instead of repeating the text.
  2. **Gate**: Brief mode checks every start in this repo (option B), warns instead of blocks, covers `hand_off_to_session` (matcher line in `~/.claude/settings.json`, shown to the user to apply). Opt-out line for "unless the user prompts otherwise". Stop mode early exit; no new block. Verdicts logged as today.
  3. **Tree rule** (text in `docs/loop.md`, `docs/loop-sessions.md` § Umbrellas; the `AGENTS.md` line is a card note, below):
     - **Who may start (offer, default linear):** a director starts item chats. An item chat or umbrella chat never starts a child on its own. When its Plan shows about 3 or more independent paths (different files, no shared result, each worth its own branch), it offers the user the split once, at Plan, as the card's one scope question: "split into child chats (own worktrees and branches, merged back by a director) or go linear?", with the extra cost stated (each child loads its own context). Linear is the default. Only the user's yes (at Approve, or the user's words in the chat) starts children. Depth: up to 3 levels under a director; a 4th needs the user's word. Parent and child rows follow the existing rule (`Child of <ID>:`, board file).
     - **Who reports to whom:** each chat reports to the chat that started it (one line, no progress FYIs); the user may talk to any level directly. Output style and status card unchanged at every level.
     - **Who merges:** only directors, on the user's typed `/merge-task`, deepest first (child into its parent branch, then the umbrella into dev). A non-director parent suggests the merge with `READY: <ID-slug>...` and never merges. This replaces "a parent merges a child" in `loop-sessions.md:3`.
     - **Default tools:** every chat uses the dev loop, pstack and Codex unless the user says otherwise (Master 8's ask), written once in the template.
  4. **No merge go on a button** (user, 2026-11-28), written once in `docs/loop.md` (merge rule) and as a fixed line in the template, other files point to it: "Never offer a merge, release or main move as a button or a yes/no question. Say READY and give the exact command `/merge-task <ID-slug>` for the user to type; a button click or 'yes' is not the go." Next to it, the **command format** (user, 2026-11-28): for any command or prompt the user must type, give one line saying what it does, the command alone in a fenced code block, and the chat to type it in, named and linked as `[title](#local_<id>)` when that chat exists. Both are fixed lines in the template. Text only: a warn hook on `wrap_up` is outside my Files, so it goes to Loop23e or a later item as a proposal.
  5. `docs/claude-hooks.md:54` gate line updated; `docs/playbook.md` is already rewritten by Loop23c, so only a matching trim if still stale. The template's Codex line points to `docs/agents.md` "When Codex runs" (Loop23e owns it; no AGENTS.md pointer).
- **Expected time:** about 1.75 h (the merge-go rule adds about 15 min) request to merge (Codex build 30-40 min, Check and hand test the rest).
- **Must not change:** `docs/agents.md` (Loop23e owns its "When Codex runs" section; the template only points to it). The locked list (phase cards, status line, output style, ID rules, item card, STATUS and roadmap, Approve, `/merge-task`); hard blocks stay only for the installed copy, `main` moves, merge without typed `/merge-task`; Stop mode's one-time nudge; nothing outside this repo's cwd is warned about. Loop23c owns the Codex-builds sentence in poteto text, Loop23e the build-with-Claude warning; this item only places that sentence in the template.
- **Scope questions:** one, asked at Approve (below). The split-or-linear offer is the same kind of question and is never started without a yes.
- **Test plan:** `poteto-gate.ps1 -SelfTest` gains cases: template brief passes; "sub-chat" wording without line 1 warns (exit 0, message); missing Codex line warns; missing STATUS row warns; `No pstack:` opt-out passes; grandchild brief with `Parent:` passes; start outside the repo is ignored; `hand_off_to_session` input checked; log-only still silent; Stop early exit on a later turn. All offline (Codex can run them). `CONTRACTS`: none (not product code). Rule checks: `loop-lint` passes; grep shows the merge-go sentence in `docs/loop.md` and the template only, others point to it. Hand test: after merge, one real sub-chat start from a director with a deliberately bad brief shows the warning and the corrected brief starts cleanly; done by the item chat and the user together.
- **Gates:** `tools/gate.ps1 -Task Loop23d-chat-tree-template` (loop-lint catches dead file references and the hot-file budgets), the gate's `-SelfTest`, Codex review. Tier Medium: no design review.
- **Needs from you:** Approve. Applying the one `~/.claude/settings.json` line is yours (it is outside the repo); I show the exact line at Check.

## Files
Only these files may change (exact paths; `tools/gate.ps1` reads this list).
- `tools/poteto-gate.ps1`
- `.coord/templates/subchat.md`
- `.claude/skills/next-task/SKILL.md`
- `docs/loop.md`
- `docs/loop-sessions.md`
- `docs/playbook.md`
- `docs/claude-hooks.md`

## Director lands at umbrella wrap-up
`AGENTS.md` is not in Files (paused A39b also edits it). The director replaces the "One chat per item" bullet with:
`- One chat per item: it does Findings, Plan, Approve, build, check and hand test, and the user answers it; Codex runs in it. It starts a child chat only when the user says yes to the split-or-linear offer at Plan (docs/loop.md "One chat per item"); every chat it starts uses .coord/templates/subchat.md. A second chat only if it sat idle over an hour with a large context, or on the user's word.`
and adds to the Roles bullet: `Only directors merge; never offer a merge as a button or yes/no: say READY and give the typed /merge-task command.`

## Contracts
None (no product code).

## Approve
User, 2026-11-28: "Approved" (after the split-or-linear offer rule was added).

## For Codex
Role: terra (`docs/agents.md`), because a hook script with selftests plus text edits across a few files. Files are the list above (no `AGENTS.md`, no `docs/agents.md`). The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- Findings correction: `next-task` step 1a already holds a Codex line (Loop23c); keep its wording in `subchat.md` and shorten step 1a to a pointer. This is not a reason to stop.
- Build exactly the Plan's "After" for the Files above; no drive-by changes. If the Findings are wrong, stop and report that.
- Run `pwsh -NoProfile -File tools/poteto-gate.ps1 -SelfTest` and `pwsh -NoProfile -File tools/gate.ps1 -Task Loop23d-chat-tree-template -Offline`.
- Template `.coord/templates/subchat.md` (under 1.2 KB): line 1 `/pstack:poteto-mode`; line 2 the Skill-call line as in `.claude/skills/next-task/SKILL.md` step 1a; then slots `<ID-slug>`, `Parent:`, `Level:`, goal, done; fixed lines: building means briefing Codex per `docs/agents.md` "When Codex runs" (no Claude subagent writes product code; Haiku fix only as the house rules say); start no chat unless the user said yes to the split-or-linear offer, and any chat started uses this template naming you as Parent; report to Parent in one line, never merge; never offer a merge, release or main move as a button or yes/no, say READY and give the exact `/merge-task <ID-slug>`; any command the user must type: one line saying what it does, the command alone in a fenced code block, the chat to type it in named and linked as `[title](#local_<id>)` when it exists; `No pstack: <user's words>` as the opt-out line.
- Gate: warn means exit 0 with the message on stderr or hook JSON `additionalContext`; keep exit 2 only for the Stop first-turn nudge; log every verdict; ignore starts whose cwd is outside this repo or a worktree of it; add selftest cases from the Plan; keep existing cases passing (update those that expected exit 2 for Brief).
- Rule text: `docs/loop.md` "One chat per item" gets the split-or-linear offer (about 3+ independent paths, default linear, only the user's yes starts children, up to 3 levels, only directors merge) and the no-merge-button rule once; `docs/loop-sessions.md` Umbrellas, `next-task` step 1a, `docs/playbook.md` gate row and `docs/claude-hooks.md` point to them.
- Never touch `~/.claude/settings.json`, `.coord/STATUS.md` or this card. Offline checks only.
- Done means: template file exists with the three fixed lines; gate warns (exit 0) on the new cases; selftest passes; loop-lint passes; the three rules sit in one place each and the other files point to them.

Report `.coord/reports/Loop23d-chat-tree-template.md`, short: 1 Summary; 2 Change list; 3 Behavior changes; 4 Out-of-scope files; 5 Plan deviations; 6 Contracts; 7 Lens review; 8 Checks run; 9 Hand checks.

## Check
Codex terra (second run; first stopped on a stale Finding, corrected). Reviewed by the item chat; no separate lens review.
- Selftest `poteto-gate.ps1 -SelfTest` PASS (new cases: template, sub-chat wording, missing Codex, opt-out, hand-off, outside repo). `loop-lint` PASS; WARN budgets: `docs/loop.md` 9,013 B (budget 8,192), this card over 4 KB.
- Gate scope step fails only because the branch's base is the umbrella, not `dev` (seven inherited files); not this item's change.
- One fix by me: Codex's warn used stderr with exit 0, which the model never sees. Now `Write-Warn` prints hook JSON `additionalContext`; verified with a real hook input (WARN text and exit 0).
- Bounds: within plan. Not done: Stop-mode extra early exit (existing one stays); live hand-off test.
- **User step:** replace the matcher in `~/.claude/settings.json` Brief hook with `mcp__ccd_session__(start_session|hand_off_to_session)` after this merges.

## Hand test
Not yet (after merge: one director start with a bad brief shows the WARN, a template brief starts clean).
