# Loop44a-directors-table: one directors list; right refusal wording; retired directors cannot merge

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · changes who may merge (Hub evaluation, 2026-12-07)
State: accepted
Branch: `chore/Loop44a-directors-table` (created at Approve)
Overrides: user, 2026-12-07: Loop44 uses a grouped interview chat plus one build chat per item (overrides "one chat per item"); no umbrella branch; items land on `dev` one by one in letter order; loop version 6.1.0. Order: interview, walkthrough/spike demo, rethink, finalize, user approves, interview chat starts build chats.
Director: Loop Hub 7 local_1ff250bf-1e9d-4c1e-bc09-a2814ac43300

## Children
None.

## Request
User, 2026-12-07, verbatim:
- "Needs to include numbers. When moving from one Hub chat to another, that list has to be explicitly updated so even if i switch Hubs in one place, the change of the .md ensures that even if i wake up RoadmapHub 5 days later, it immediately references the new file (assuming all hubs are on same page about the file)"
- "Block retired. I will be creating new Hub/Directors for everyone (Loop, Master, Roadmap)) once Loop 44 is done"

Wanted:
1. One directors list naming each role, the items it owns and the **current chat number**. Scripts, guards and docs read it; no hardcoded director names. Replaces Loop35.
2. Switching a Hub means explicitly updating the list; every chat reads the same copy.
3. A retired director is **blocked** from merging; the refusal names the current one.
4. Refusal wording is right: correct director for the item, and a `/merge-task` inside a sentence says to send it alone (merge-guard-refusal-wording).
5. Claude asks the user before editing the list (user, 2026-12-07: "Yes, ask me"). Told to the user: a terminal command could likely still change it.

Written unless the user objects (stated in chat, no objection):
- All chats and worktrees read the one copy in the main checkout.
- A new Hub updates the list as its first step.
- Missing or broken list: any director-titled chat may merge, with a loud warning (no lock-out, no hardcoded name; Hub, 2026-12-07). Possible clash with Loop44r (merge guard fails closed): Hub raises it at 44r.

- **Must not change:** merges still need the user's typed `/merge-task`; non-director chats stay blocked.
- **Known limit, told to the user:** an agent able to edit the list could name itself; the typed command still gates.
- **Until new directors exist:** the list names today's chats, so Loop Hub 7 can merge the rest of Loop44.
- **Findings must answer:** where names are hardcoded or stale (code falls back to Loop Hub 5, STATUS says Loop Hub 6, live is 7); current number per role; whether the list is tracked and how an uncommitted edit in the main checkout is treated; PStack Manager (unnumbered).
- **Done when:** one list; a retired number is refused naming the current one; the current one passes; nothing else hardcodes a director.

## Findings
Audit: `.coord/reports/Loop44a-directors-table-audit.md` (gpt-6-luna medium). Chat checks, 2026-12-07:
- Reproduced: `Loop Hub 5` + typed command is allowed. `/merge-task` inside a sentence in `Loop Hub 7`: silent at the prompt; the git step is refused with "Go to the Roadmap Hub ... <ID-slug>". Cause: no command is recorded, so no item, and unknown item defaults to Roadmap.
- Titles live now: Master 8, Loop Hub 7, Roadmap Hub 2, PStack Manager. Loop Hub 6 is still open and could merge. STATUS says Hub 6; docs and the fallback in `tools/loop-common.ps1` say Hub 5.
- Four tools refuse an uncommitted edit to a new tracked file: approve, catch-up, gate, merge-preflight.
- Audit correction: an `Edit(path)` ask rule also covers Write (Claude Code changelog). Terminal writes bypass it.

## Plan
- **Now:** any number of a director role may merge; names hardcoded in guard, fallback and docs.
- **After:** `.coord/directors.json` is the one list of current directors and every script reads the main checkout's copy.
- **List:** Master 8 (A, D), Loop Hub 7 (Loop, T, L), Roadmap Hub 2, PStack Manager (no number). Tracked; an uncommitted edit is allowed by the four tools and rides the next merge commit.
- **Guard:** current number passes. Same role, other number: refused, naming the current one. Non-directors stay blocked. Any current director may merge any item (as today).
- **Wording:** point at the director on the card, else the prefix owner, never a guess. In a current director chat without a typed command: say to send `/merge-task <ID>` alone. A `/merge-task` inside a sentence also adds that note at the prompt (no block).
- **Broken or missing list:** loud warning; use the last committed copy's role names, any number. If that is unreadable too, refuse and say to fix the list.
- **Ask:** `Edit(.coord/directors.json)` in settings. Director start card says a replacement updates the list first. READY text names the current number when the card names a retired one.
- **Must not change:** typed `/merge-task` still required; non-director chats stay blocked; git-command detection.
- **Gates:** selftests of merge-guard, loop-common, merge-preflight, start-card (fixture lists); loop-lint checks the list parses; gate; Codex review; probes against the worktree guard.
- **Hand test:** before merge, the chat shows probe output. After merge, user types `/merge-task Loop0-none` in Loop Hub 6 and sees the refusal.
- **At merge (director):** replace the names in STATUS "Working rules" with a pointer to the list. The new guard is live from the merge step on.
- **Not here:** fail-closed guard (Loop44r), playbook prompt list (Loop44c), atlas title display, wiki worked examples, version bump.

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
- `tools/playground/loop-map.html`

## Contracts
- A director number not in the list cannot merge while the list is readable.
- A director chat is never told to go to another role for lack of a typed command.
- No script or current doc states a director number outside the list.

## Approve
User, 2026-12-07: "Approve"
User, 2026-12-07, after approve.ps1 refused on files shared with Loop33: "Consider Loop33's work stale, you have authority to build". Branch and worktree made by hand with the same steps; Loop33 left untouched.

## For Codex
Role: terra, a normal fix across a few scripts.
Work folder: F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop44a-directors-table
- This is a build run: reading alone is a failure. End only when the edits, selftests and report exist; if something truly blocks you, name the exact blocker in the final message.
- A first run (2026-12-07) read files and ended with no edits. Use short commands with `login:false`; PowerShell has no `{a,b}` path expansion.
- Build the Plan within Files. Never commit; never launch AntiNotepad. Selftests use fixture lists, not the live numbers.
- The list is read from the main checkout (git common dir), also from a linked worktree.
- Keep "director" as the Codex role name untouched. Do not edit STATUS.
- Done means: the listed selftests, loop-lint and `tools/gate.ps1 -Task Loop44a-directors-table` pass; selftests cover retired, current, higher-than-current, non-director, sentence command, missing and broken list.
- Report `.coord/reports/Loop44a-directors-table.md`: changes, root cause, upstream, downstream, checked, not checked.

## Check
- Misses: Approve · judgment · approve.ps1 · Plan · user override: files shared with parked Loop33; second time (see Loop42); parked items have no exemption.
- r2 (2026-12-08): selftests, lint, offline gate pass. Chat probes: rework (r3 brief lists the four faults).
- Misses: Check · code · chat probe · selftest · broken list let a non-director titled "Master ..." merge.
- Misses: Check · code · chat probe · selftest · broken-list warning printed where nobody sees it.
- Misses: Check · plan · chat probe · Plan · READY check throws until the list is in the main checkout.
- Misses: Check · code · chat grep · Files · loop map page still states director numbers.
- r3 (2026-12-08): selftests, lint pass; probes show all four faults fixed.
- Gate r3: FAIL once, then PASS on one rerun, same head. codex-use-check: no review run yet.
- Misses: Check · env · gate · gate · app selftest `shortcut-map` hit a locked `index.json.tmp`; no product change here.
- Noticed: Codex also saw `visual-rail: exit fade` fail once. Two flaky app selftests: propose a T item.
- Review r3 (terra): rework. Findings 1, 2 reproduced by the chat; 4 and 5 minor (5 fixed by the chat).
- Review finding 3: within plan; matches STATUS and settings handling. Not changed.
- Misses: Check · code · Codex review · chat probes · unreadable card let a non-director push (guard fails open).
- Misses: Check · test · Codex review · selftest · READY named the prefix owner for a retired card director.
- r4 (2026-12-08): selftests, lint pass; chat probes show both review faults fixed.
- Gate r4: PASS. Review r4 (terra medium): accept, no findings. Its one selftest failure came from running inside the worktree; the chat's run passes.
- Merge order read against merge-task: the list reaches the main checkout at step 3, before the push the new guard reads it for.
- codex-use-check: `WARN: no successful Codex review run found.` (it counts only the `reviewer` role; reviews ran as terra).
- Tidy-up (2026-12-08): branch folded to three commits (card, build, reports and check); not pushed before.
- Files: loop-map.html added from the r3 brief (user approved that launch with it flagged), under the no-numbers contract.
- Misses: Ready check · judgment · merge-preflight · Check · a file added by a round brief was not added to the card's Files.
- Verdict: accepted.

## Hand test
Shown before merge: probe results of the worktree guard with fake chats. User, 2026-12-08: "Pass"
After merge (open): type `/merge-task Loop0-none` in Loop Hub 6 and expect a refusal naming Loop Hub 7.
