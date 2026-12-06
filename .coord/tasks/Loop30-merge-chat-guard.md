# Loop30-merge-chat-guard: /merge-task runs only in a director chat, on the user's typed command

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium (enforcement hook plus tracked settings; no product code)
State: plan (waiting for Approve)
Branch: created at Approve (`approve.ps1`)
Overrides: none
Director: Loop Hub 5 local_ab8dc5f2-7905-4613-990f-8f8cb1ff8abd

## Children
None.

## Request
User, 2026-12-05 (to Loop Hub 5): "We start with reliability and make atomic changes instead of bulk"; "launch the merge-chat guard" item from the retro list (`.coord/research/chat-retro-2026-12-05.md`, pattern 5: "`/merge-task` refuses outside the item's director; demo/helper chats only on your word"). 2026-12-06: "can loop 30 be kicked off?".
- **Problem:** the house rule says only directors merge, on the user's own typed `/merge-task`. Nothing enforces it. An item chat, helper or demo chat could run the merge steps, or run them on a peer message or a button instead of the user's typed command.
- **Goal:** `/merge-task` (and its merge steps: merge to dev, push, branch delete) stops with a clear message that names the right chat when it runs in an item chat, helper chat or demo chat, or when the command was not typed by the user. In a director chat it runs as today.
- **Approach:** `/pstack:correct` levels: structure first (a check the skill runs first, for example an entry check in the skill or `tools/merge-preflight.ps1`, or a hook on the skill call), then a message that names the fix, then a test, docs last. Findings picks the hook point and proves the check fails on a real case (an item chat running the merge steps; Loop29's `tools/ready-check.ps1` hook shows how a hook reads the chat). Say honestly what a script cannot prove (that the user typed the command).
- **Must not change:** the `/merge-task` steps and READY line format; Loop29's stamp and ready check (now on dev); locked list (phase cards, status line, output style, ID rules, item card, STATUS and roadmap, Approve). Never edit `~/.claude/settings.json` without the user's yes.
- **Out of scope** (separate atomic items): Loop31-codex-launch-preview, Loop32-chat-start-rule, Loop33-review-one-command.
- **Nearby:** Loop31 (building) edits `.coord/tools/codex-run.sh`, `.coord/tools/codex-preview.ps1`, `docs/agents.md`; Loop33 (not started) will edit `tools/merge-preflight.ps1`: avoid that file or say so in Findings. `.claude/settings.json` and `docs/claude-hooks.md` are free now that Loop29 is merged.
- **Constraints:** Codex builds (house rules); checks offline; every Codex brief names its work folder; the user approves each Codex launch after seeing the exact work. Sub-chat reports to the parent only at READY or a major task done.

## Findings
- **Chat kind:** hook JSON gives `transcript_path`; its `custom-title` is the chat title. Directors: `Master N`, `Loop Hub N`, `Roadmap Hub N`, `PStack Manager`; items: `<ID-slug>`. cwd cannot tell them apart (item chats start in the main checkout too).
- **Typed vs relayed is readable:** each transcript user entry has a host-written `origin`. All 78 typed `/merge-task` entries are `origin.kind=human`; peer messages are `peer`, host notes `host_synthetic`, SDK `sdk`. A model cannot forge it.
- **Real case:** nothing stops an item chat today. `guard-bash.ps1` allows `git merge` and `git push origin dev` in the main dev checkout for any chat (old item chat A44a ran `git merge --no-ff` there). Its settings matcher is `Bash` only, so PowerShell-tool git (allowed by the skill) is unseen (verify in build).
- **Hook point:** `PreToolUse` on `Bash|PowerShell` for merge steps (`git merge` in main dev, `git push` to dev, `push --delete`, `branch -d`) is the wall; `UserPromptSubmit` on `/merge-task` gives the early message. Not `merge-preflight.ps1` (Loop33; a skipped script is no wall).
- **Rule:** allow only if the title is a director AND the turn began from a `human` `/merge-task <ID-slug>`. Else block: "Go to Loop Hub 5 / Master 8 / Roadmap Hub 2 and type /merge-task <ID-slug>." Unreadable transcript fails open (as Loop29). Scratch `worktree remove` stays allowed.
- **A script cannot prove:** a button sending that text also reads `human`; titles are user-editable; the transcript may lag the hook (checked in build). It proves "not a peer, host note or model call", not "the user's fingers".
- **Avoid:** `merge-preflight.ps1` (Loop33); `codex-run.sh`, `codex-preview.ps1`, `docs/agents.md` (Loop31).

## Plan
1. Codex adds `tools/merge-guard.ps1` (reads the transcript as `ready-check.ps1` does) with `-SelfTest`: item+human, director+human, director+peer, unreadable, PowerShell tool, scratch worktree remove.
2. Wire it in `.claude/settings.json` and `docs/claude-hooks.md`; touch `guard-bash.ps1` only if sharing its parser is smaller.
3. Proof in the report: failing case first (this chat blocked), then passes (Loop Hub 5 human command allowed, peer blocked); same commit as the fix.
4. Hand test: type `/merge-task Loop30-merge-chat-guard` in Loop Hub 5 (runs) and here (refused, names Loop Hub 5).
Unchanged: merge steps, READY line, Loop29 stamp, `~/.claude/settings.json`. Rollback: revert the settings rows.

## Files
Only these files may change (exact paths; `tools/gate.ps1` reads this list).
- `tools/merge-guard.ps1`
- `.claude/settings.json`
- `docs/claude-hooks.md`

## Approve
User, 2026-12-06: "Approve" (plan as written: merge-guard hook, settings wiring, proof on real transcripts, hand test in Loop Hub 5 and here). Codex model and effort to be confirmed before launch.

## For Codex
Role: terra (`docs/agents.md`), because one new hook script plus two small edits, reasoning across a few files. Work folder: this worktree (`.claude/worktrees/chore/Loop30-merge-chat-guard`). Never switch, merge or commit. Read `AGENTS.md`, `tools/ready-check.ps1` (transcript reader, log, fail-open, selftest style) and `tools/guard-bash.ps1` (tokenizer, `ANTINOTEPAD_LOOP` opt-in), then the Findings.
- Files: new `tools/merge-guard.ps1`; edit `.claude/settings.json`, `docs/claude-hooks.md`. Do not touch `tools/merge-preflight.ps1`, `.coord/tools/codex-run.sh`, `codex-preview.ps1`, `docs/agents.md`, `guard-bash.ps1`.
- `merge-guard.ps1 -Mode Tool|Prompt [-SelfTest]`, hook JSON on stdin; exit 0 allow, exit 2 + stderr reason block; any error fails open and logs to `build/merge-guard.log`. Opt-in like guard-bash (`ANTINOTEPAD_LOOP=1`, except selftest).
- Director = last `custom-title` in `transcript_path` matching `^(Master|Loop Hub|Roadmap Hub) \d+` or `^PStack Manager`. Typed = a transcript `user` entry with `origin.kind=human` whose text has `<command-name>/merge-task</command-name>`. Tool results are `user` entries with null origin: ignore them.
- Prompt mode: `prompt` starts with `/merge-task` and title is not a director: block. Reads only the title (no transcript lag).
- Tool mode (tool_name Bash or PowerShell): merge step = `git merge` (not `--abort`) when cwd is the main dev checkout, `git push` to `dev` or with `--delete`/`:ref`, `git branch -d/-D` of a name matching `$loopBranchPattern` (`tools/loop-common.ps1`). Allow only if director AND, walking back over `human` entries, the first one holding a `<command-name>` is `/merge-task`. Plain-text human replies in between are skipped. Scratch `worktree remove` and everything else: allow.
- Block message: say what ran, that merges run only in a director chat on your typed `/merge-task <ID-slug>`, and name the chat from the ID prefix (A, D: Master; Loop, T, L: Loop Hub; roadmap: Roadmap Hub), see `docs/loop-sessions.md`.
- Settings: add `PreToolUse` matcher `Bash|PowerShell` (-Mode Tool) and a `UserPromptSubmit` entry (-Mode Prompt), same `pwsh -NoProfile -File "$env:CLAUDE_PROJECT_DIR/tools/..."` style as Loop29's. Leave guard-bash's `Bash` matcher alone. Add a row to the hook table in `docs/claude-hooks.md`.
- Selftest (fixture transcripts in a temp dir): item title+human command in Tool mode blocked; director+human allowed; director+peer origin blocked; director with only plain human text blocked; unreadable transcript allowed; PowerShell tool name handled; Prompt mode item blocked, director allowed; scratch `worktree remove` allowed.
- Proof (paste in report): real transcripts in `C:\Users\Neel\.claude\projects\F--LocalVSProj-Visual-Studio-Apps-AntiQuickPad\*.jsonl` (read only): a chat titled `Loop30-merge-chat-guard` + `git merge --no-ff x` in main dev blocked, then a copy cut at a human `/merge-task` line of a `Master`/`Loop Hub` chat allowed (copy under `build/`). Failing case before the code, passing after, one commit.
- Never launch AntiNotepad; offline only; never edit this card or STATUS. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task Loop30-merge-chat-guard -Offline`.
- Done means: selftest passes, gate passes, proof pasted, rows wired.
Report `.coord/reports/Loop30-merge-chat-guard.md`, short, sections 1-9 as in `.coord/templates/item.md`.
