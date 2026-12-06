# Loop30-merge-chat-guard: /merge-task runs only in a director chat, on the user's typed command

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium (enforcement hook plus tracked settings; no product code)
State: accepted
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
Role: terra (`docs/agents.md`): one hook script plus two small edits. Work folder: this worktree; never switch, merge or commit. Build the Plan in `tools/merge-guard.ps1`, wire `.claude/settings.json`, document in `docs/claude-hooks.md`; rules and director/typed tests as in Findings. Offline only; never edit this card or STATUS. Rounds: `-r2` (peer/host entries keep the command; item binding), `-r3` (parser bypasses). Report `.coord/reports/<round>.md`, sections 1-9 as in `.coord/templates/item.md`.

## Check
- Gate: PASS (r3, offline; build 0 warnings, SELFTEST PASS). Loop lint warns only on lessons and card budgets.
- Codex review r2 (Sol): 3 proven majors (single `&`/comments/multiline quotes, git global options, `refs/heads/` refs): rework. r3 closed all three; I re-ran them on this chat's transcript: every bypass exits 2, `git status` and scratch `worktree remove` exit 0. Replay of 40 real director merges: 23 allowed, 17 blocked (16 old bare-ID chats, 1 real A19/A20 mismatch), none from peer or host entries.
- r4 (found by me, not the review): an untitled chat failed open; now treated as not a director. Probe: untitled transcript exits 2 in Prompt and Tool mode; selftest passes; replay still 23/40; gate PASS.
- Bounds: within plan (3 files); justified addition: block on unparseable git merge/push/branch text in non-director chats.
- Noticed: `guard-bash.ps1` matcher is `Bash` only, so its older merge wall never sees PowerShell-tool git (proposal, not done here).
- Misses: found at Codex review; cause code (parser gaps); caught by Codex review; should have caught: build selftest; lesson: probe operators, option forms and ref forms, not only the happy path.
- Not proven by a script: live hook delivery and timing; a button click reads as human; titles are editable.

- Round 5 (2026-12-06): refusal names the director role, no chat number. Selftest PASS, replay 23/40, gate PASS at tip after catch-up.
- Noticed: guard-bash matcher is Bash-only; Loop35-directors-registry (pending) makes merge-guard read a registry.

- Verdict: accepted (round 5 review skipped by the user)

## Hand test
- User, 2026-12-06 (fresh chat, round 4 code): "It refused and named Loop Hub 5". Round 5 (role name, no number) was built after that test; the refusal path is the same code.

- Round 5 Codex review skipped: User, 2026-12-06: "Skip review".
