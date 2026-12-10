# Loop51b-launch-check: on "launch <ID>", show what changed since planning and reopen only what it touches

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · loop process and one script
State: accepted
Branch: `chore/Loop51b-launch-check` in `.claude/worktrees/chore/Loop51b-launch-check` (created at Approve)
Overrides: none
Director: Loop Hub 8 local_bbeeb7d1-c673-4074-82ea-dfeb2de1c2be
Planned on: 963f6f601124c94afa678e17af07b4c2b7ce1db3

## Children
None.

## Request
Sharpened 2026-12-10 (user typed `/pstack:sharpen`).
- **Your words:** "a ticket is well planned out and written in Roadmap [...] when im ready, i launch the ticket, it checks against current codebase [...] plan out the ticket with me --> I approve" (2026-12-09). "Plan Loop52, then 51b", "Start Loop51b" (2026-12-10).
- **Change:** on "launch <ID>", tell whether the waiting plan still holds: what changed on dev since Planned on in what the plan edits or relies on, and which Plan lines to redo; nothing changed goes straight to Approve. · **Keep:** Approve is the user's word.
- **Never:** the check edits, commits or creates anything.
- **You will see (guess):** "nothing changed" and the Approve question, or the changed files with the Plan lines to redo.
- **Method:** start from dev's real history and real cards. Prototype in a throwaway repo what an experiment can settle (net diff vs commit list; renames, deletes, uncommitted and new files; how a changed file maps to Plan lines) and recommend from what was seen. Proof: planted changes with known answers, `git status` identical before and after. Product choices stay the user's.
- **Scope add (user in Loop Hub 8, 2026-12-10, "Fold into Loop51b"; relayed by the Hub):** write down how a chat runs a pstack skill. Plan line: `docs/planning.md` and `.coord/templates/subchat.md` get one rule: the Skill tool refuses pstack skills (except the first-line `/pstack:poteto-mode`); to run one, look up its `SKILL.md` under the versioned pstack plugin folder (never hard-code the version), read it and follow it. Matches pstack's own `docs/harness/claude-code.md` (verified). Files: those two.
- **Sheet** (user 2026-12-10, "Sheet is right"): watch edited files and sources the card names; edit-then-undo is no change; uncommitted edits count; a change no Plan line names means reread the whole plan.
- **Not in this item:** launching by itself; building Loop52; changing planning before Approve; Roadmap page changes.

## Findings
- **Now (own scout, 2026-12-10):** the launch check is three git commands typed by hand (`docs/planning.md` "Wait and launch"). `tools/approve.ps1 -Check` already parses `## Files` and checks that Planned on is an ancestor of dev; it does not list changes.
- **Codex** (`.coord/logs/Loop51b-launch-check-audit.quick.last.md`): plans rely on files outside `## Files`; After lines often name no file; manual `git status` describes whatever branch is checked out. Planted cases not run (read-only).
- **Planted in a throwaway repo (item chat):** net diff hides edit-then-revert, the log shows it; a renamed file shows as deleted under its listed name; an ignored new file is hidden from status without `--ignored`.
- **Real cards:** backticked tracked paths on Loop52 pick up `docs/design-contract.md`, `docs/decisions.md`, `docs/glossary.md` (plus boilerplate names); only 6 of its 16 Files appear in an After line.

## Plan
- **Current:**
  1. The user types "launch <ID-slug>" for a waiting card.
  2. The chat types the three git commands in `docs/planning.md` against the card's Files.
  3. The chat judges the Plan and asks Approve.
  4. -- Finish --
- **After:** one read-only launch check that says what moved since planning and which Plan lines name it
  - 1. `tools/approve.ps1 -Task <ID-slug> -Launch` reads the card, dev and the working tree of the main checkout, wherever the script file sits. It refuses (exit 1, reason named): main checkout not on `dev`; card or `## Plan` missing; invalid `## Files`; `Planned on:` missing or not an ancestor of dev ("redo Findings"); used with any switch other than `-Task`; any git command failing.
  - 2. Watched as "edits": every path in `## Files`, both headers, with everything under it if it is a folder.
  - 3. Watched as "relies on": in `## Request`, `## Findings` and `## Plan` only, a backticked token that is exactly one path in the Files-line form, optionally `:N` or `:N-M`, naming a file tracked at Planned on or at dev, not in Files; under `.coord/` only `templates/` and `tools/`. Nothing else is taken, and the output ends its list with "not watched: sources named in words, folders, logs and reports".
  - 4. Changed means: net difference from Planned on to dev (renames off), or any staged, unstaged, untracked or ignored entry for a watched path.
  - 5. Output: the relies-on list; per changed path its kind (edits or relies on), what happened, for a dev difference the subjects of the first-parent commits since Planned on that touch it (else "not committed"), and the After numbers whose text holds that full path, else "no After line names it: reread the whole plan". Last line `LAUNCH CHECK: nothing changed` or `LAUNCH CHECK: <n> changed`; exit 0.
  - 6. `docs/planning.md` "Wait and launch" runs this instead of the three commands: a refusal stops; nothing changed goes to the card check and Approve; otherwise redo the affected lines (whole plan if unnamed), set Planned on to dev, card check, Approve. `-Check` and normal approval unchanged.
  - 7. `docs/planning.md` (opening) and `.coord/templates/subchat.md` say: the Skill tool refuses pstack skills (except the first-line `/pstack:poteto-mode`); to run one, find its `SKILL.md` under the pstack plugin folder (look the version up, never hard-code it), read it and follow it.
- **Pstack:** sharpen, in-your-own-words, how (Codex), interrogate (Codex plan review). Skipped: tdd (no bug), lab (nothing visible in the app), reframe (words clear), architect (one switch).
- **Assess:** None (one stage).
- **Expected time:** under an hour from Approve.
- **Must not change:** `-Check`, normal approval, gate, merge and ready scripts, launch preview.
- **Failure rules:**
  - The check writes no file, ref or index entry, on a result or a refusal.
  - A git error never reads as "nothing changed".
  - An unchanged card says so even when other files in the repo moved or are dirty.
- **Scenarios** (item chat, throwaway repo; before the build every call fails on the unknown `-Launch`): exit 0 and `nothing changed` for: a. nothing watched changed, while other files moved and are dirty; d. edit then undo. Exit 0 and listed for: b. an edited file under each Files header, with After number and commit subject; c. a source named `path:12` deleted: "relies on", "reread the whole plan"; e. staged, unstaged, untracked and ignored watched paths: "not committed"; r. an edited file renamed: shown deleted; k. a new file under a Files folder. Exit 1 with the reason for: f. other branch checked out; non-ancestor or missing Planned on; invalid Files line; no `## Plan`; `-Launch` with `-Check` or `-ParserSelfTest`; a failing git command (damaged index). w. the script run from a linked worktree reads the main checkout. g. files, index bytes and refs identical before and after every call. h. real repo: `-Task Loop52-intent-library -Launch` lists `docs/design-contract.md`, `docs/decisions.md`, `docs/glossary.md` as relied on and not bare "glossary" or labs; shown to the user before READY.
- **Test plan:** Codex adds pure fixtures for After 3 and 5 (where a section ends, token forms refused) to `-ParserSelfTest`. The item chat runs the Scenarios and reads After 6 and 7 in the diff. UI: none.
- **Gates:** offline gate (Files scope, loop-lint); separate Codex review. Merge uses no changed script.
- **Plan review** (Terra medium, 2026-12-10): rework, 6 majors and 3 minors, all plan wording and scenarios, fixed here.
- **Run table:**
  | Run | Model:effort | Notes |
  |---|---|---|
  | plan review | terra:medium | read-only, before Approve |
  | build | terra:medium | one run |
  | fix (max 2) | terra:high | by the step-up rule |
  | review | terra:medium | read-only |
- **Needs from you:** Approve.

## Files
Codex:
- `tools/approve.ps1`
- `docs/planning.md`
- `.coord/templates/subchat.md`

## Contracts
None (loop-only).

## Approve
User, 2026-12-10: "Approve" (covers the Run table: build Terra medium, up to 2 fix runs Terra high, review Terra medium).

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | After 1, 2, 3, 4, 5: the `-Launch` switch and fixtures | `pwsh -NoProfile -File tools/approve.ps1 -Task Loop51b-launch-check -ParserSelfTest` prints APPROVE PARSER SELFTEST PASS |
| 1 | A | 2 | terra:medium | After 6, 7: the two docs | `Select-String -Path docs/planning.md,.coord/templates/subchat.md -SimpleMatch 'SKILL.md'` finds both |
| 1 | A | 3 | terra:medium | After 6: gate | `pwsh -NoProfile -File tools/gate.ps1 -Task Loop51b-launch-check -Offline` passes |

## For Codex
Role: terra, because one script and two docs. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- Build exactly the Plan's "After" lines; no drive-by changes. If the Findings are wrong, stop and report.
- Git: only the read-only commands the script itself runs; do not create repositories (the item chat runs the planted scenarios). Loop-only: no app build. Never launch or kill AntiNotepad, never edit `.coord/STATUS.md` or this card.
- Stop and hand back if the gate still fails after a fix, a change outside Files is needed, or a third major fix is needed. Post [STEP n START] and [STEP n DONE] as short updates.
- Report `.coord/reports/Loop51b-launch-check.md`, short: summary; change list; behavior changes; out-of-scope files; deviations; checks run.

## Check
Claude left at start: 5-hour 64%, weekly 14%.
Misses: plan; this chat asked the user to start sharpen instead of reading its `SKILL.md`; caught by the user; should have caught: planning doc.
At Approve: 5-hour 59% left, weekly 14%; user decision stops: 4 (sharpen, runs, sheet, Approve); card check faults: 0; Codex runs: 2 read-only.

- Verdict: accepted
- Gate: PASS (loop-only; scope and loop-lint). Item chat: 16 planted cases (Scenarios a-g, r, k, w) failed before the build (14) and all pass after; byte-identical repo before and after each.
- Scenario h (before merge, dev 963f6f60): `-Task Loop52-intent-library -Launch` relies on decisions, design-contract, glossary; `LAUNCH CHECK: nothing changed`; shown to the user.
- Codex review (Terra medium): accept, no findings. codex-use-check: no output.
- Bounds: within plan; no limits accepted; no hand test (nothing visible in the app).
- Tidy-up: card, build and check commits.
- Counts: rework verdicts 0; fix runs 0; majors open 0; user decision stops 4 to Approve, 0 after; card check faults 0; builds stopped by a card fault 0; Codex runs 4.
- Claude left at READY: 5-hour 57%, weekly 13%.

## Hand test
Not needed: loop-only, nothing visible in the app.
