# Loop54-item-numbering: the repo hands out item numbers per era and checks item names

Tier: Medium · shared name checks across loop scripts
State: accepted
Branch: `chore/Loop54-item-numbering` in `.claude/worktrees/chore/Loop54-item-numbering` (created at Approve)
Overrides: build split into small runs after two fix runs (user, 2026-12-13: "Split it")
Rounds raised (user, 2026-12-13 and 2026-12-15, up to -r13): "Run it"; 2026-12-15, -r11 and -r12: "Approve"; -r13: "Run it"
Claude data fix (user, 2026-12-13): "You fix it"
Director: Loop Hub 9 local_478f1acb-b38d-441e-927f-4179375fb3ac
Planned on: 0d72cf6a1e0dcfb295a5992d7e44ba84f203383a

## Children
None.

## Request
- **Your words:** 2026-12-10: "we keep losing track of our ticket numbers. Era 0 has its own set of ticket numbers. Era 1 reuses numbers to some extent. When Era 2 happens we'll start from A1, T1, D1, and Loop1 again." 2026-12-13: "A = app, D = Docs, T = Tooling (Roadmap/WorkAtlas), Loop/L = Loop"; "if a ticket finds bugs to fix during review phase: r1, r2, r3.. etc. if r2 needs multiple attempts/fixes until its complete, r2.1, r2.2, r2.3 etc ... .z ... a super minor thing to fix"; "Retire L"; "Did you account for Eras?"; "Tag old ones"; "Current Era is E1, so no prefixes. Next item will be A46, which i assume is the testcase discussion". Lead: "we have a current-directors file right? can we use that file?"
- **Your words, added 2026-12-13:** "the goal of this item is to establish which is the latest item we're working on currently (A46 in the next 30 min or so) and whats the latest assigned number. We also need to enforce what stays an idea until explicitly planned. Work with Master 9 to understand what that means. I also want to see an example of the file you'll be using to enforce these principles"
- **When an idea gets a number (user, 2026-12-13):** "when i request for a subchat to be made for it". Until then it is `idea: <slug>` with no number. Numbers already given stay.
- **Rounds (user, 2026-12-13):** "no its r1, r2 for different fixes. but if the same fix you're working on doesnt pass the review, you increase it by .1 To be honest the number is completely arbritary and if its easier we can just scrap it and only stick to rX values the entire way through". Dots are much more work, so: plain `rX` only; this replaces the earlier `.y` and `.z` words.
- **Change:** numbers come from one command per era, given only when the user asks for the item's sub-chat; the file shows the latest assigned number and what is being worked on; bad or repeated names are refused; every fix run is the next `-rN`, starting at `-r1`, with no dotted numbers · **Keep:** old names, step letters (`A1a`), parts (`Loop44b-2`)
- **Never:** hand out a number twice in one era; rename old items or files; change the app.
- **You will see:** the file shows the latest assigned (A47, Loop54) and working-now names; the next app number is A48; a reused or malformed name is refused with the reason; the first fix run is named `-r1`.
- **Not in this item:** renaming history, moving old cards, a roadmap page change.

## Findings
- **Kind and why:** process; no file says what is next, so chats guess from history.
- **Now:** `.coord/directors.json` holds roles and prefix owners only. Name checks reject dots. `gate.ps1:466` treats only `-r2` and up as rework. `codex-preview.ps1` asks for a raise from `-r4`. A46 and A47 are already assigned (cards and pending rows).
- **Where / Risk:** the riskiest part is seeding Era 1 from an incomplete inventory.
- **Source:** `.coord/logs/Loop54-item-numbering.quick.last.md` (two runs, both marked incomplete; full per-era inventory and replay not done), plus Claude's own checks.

## Plan
Version 2 (user, 2026-12-15: "pause and re-assess/re-plan this ticket top to bottom"; schema: "yep this should be good"). It replaces the per-number `items` lists of version 1.
- **Current (on the branch):** `item-id.ps1`, the approve check, round rules and docs exist, but the registry stores every issued name, and `check` passes any name that has a card file.
- **After:** a name is valid by its shape and a counter; the registry never grows with item count.
  - 1. `.coord/directors.json` `eras.<era>.<A|D|T|Loop>` holds only `last`, `latest` (slug of the last number issued), `skip` (numbers above `last` already taken, e.g. A60) and `working` (full names). No `items`, no stored `-Said` words.
  - 2. Name: `[E0:|E1:]<Prefix><N>[step]-<slug>[-rN[-review]]`. A tag for an era other than the current one is history: accepted unchecked (an era that does not exist is refused). The current era is checked.
  - 3. Current-era A, D, T, Loop: valid when N is at most `last`, or N is in `skip` and its card exists. Above that: never issued. A step (`Loop54a-x`, `Loop44b-2`) is valid whenever its number is, takes no number and does not change `last` or `latest`.
  - 4. One slug per number: refused when a card with the same number has an unrelated slug (one that neither equals nor extends the other with `-`).
  - 5. `L` is never issued; an `L` name is accepted only when its card exists.
  - 6. `next <prefix> <slug> -Said` still requires the words, raises `last` past `skip`, sets `latest`, adds to `working`, and refuses a slug already on a card or in `working`. `new-era` runs under the same lock as `next`.
  - 7. `loop-lint.ps1` runs the same check over STATUS item rows and `working` names (not every old card: Era 0 cards share numbers). Approve already calls it.
  - 8. Unchanged and already built: `done`, `show`, rounds from `-r1`, the gate and preview changes, templates, docs.
  - 9. (user, 2026-12-15) Director rows carry no `items`; prefixes are a usual area, and any director may open any prefix. The merge guard no longer reads them.
  - 10. (user, 2026-12-15) The registry records Era 0 (dates and last numbers); no check reads it. Era 0 ends at `a2b7b5e4`.
  - 11. The one-slug rule ignores cards that existed in the current era's `from` commit; `new-era` records it. A stays at 47.
- **Pstack:** tdd through the Scenarios; lens review once; lab and architect skipped (one small script, nothing visible).
- **Expected time:** two Codex runs and a gate, about 30 minutes plus your replies (guess).
- **Must not change:** existing names and files, the `directors` list, the app.
- **Failure rules:**
  - Two chats ask at once, or during an era change: different numbers, stored under one era.
  - Unreadable registry or a failed write: fail, old file stays whole.
  - A STATUS row name that exists today is refused: not allowed.
  - Tests use a `-Root` test folder only.
- **Scenarios:**
  - `A47-ui-logic-split`, `Loop54a-x`, `Loop54a-x-r1`, `E0:A12-old-thing`, `L6-lv4-docs-diet` pass.
  - `A99-x`, `A47-other`, `L7-nothing`, `E9:A44-x`, `A5x-bad` fail with a reason.
  - `next Loop y -Said z` gives Loop55 with `latest` = y; a step does not change it.
  - After `new-era`, next A is A1.
- **Test plan:** `item-id.ps1 -SelfTest`; a lint case on a temp copy; every STATUS row and current card name run through `check`, refusals listed.
- **Gates:** `gate.ps1 -Offline`.
- **Run table:**
  | Run | Model:effort | Notes |
  |---|---|---|
  | r11 | terra:high | `item-id.ps1` and the registry (After 1-6) |
  | r12 | terra:high | lint (After 7) |
  | Review | terra:medium | role reviewer, read-only |
- **Needs from you:** at hand test, read the registry.

## Files
Codex:
- `.coord/directors.json`
- `tools/item-id.ps1`
- `tools/loop-common.ps1`
- `tools/loop-common.selftest.ps1`
- `tools/approve.ps1`
- `tools/gate.ps1`
- `tools/loop-lint.ps1`
- `tools/roadmap/eras.json`
- `.coord/tools/codex-preview.ps1`
- `.coord/templates/round.md`
- `.coord/templates/subchat.md`
- `docs/stop-rules.md`
- `docs/loop.md`
- `docs/glossary.md`
- `AGENTS.md`

- `tools/merge-guard.ps1`
- `docs/claude-hooks.md`
- `docs/loop-sessions.md`
- `docs/playbook.md`
- `docs/wiki/Who-Does-What.md`
- `docs/decisions.md`

Claude before launch:
- `.claude/output-styles/antinotepad.md`
- `.claude/skills/review-task/SKILL.md`
- `.claude/skills/review-task/phases.md`
- `.claude/skills/merge-task/SKILL.md`

## Contracts
None: no `CONTRACTS` row covers loop scripts.

## Approve
2026-12-13: "Approve" (version 1). Version 2: 2026-12-15: "Approve"

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:high | r11: counters only, no `items` (After 1-6) | self-test prints PASS with the Scenarios |
| 1 | A | 2 | terra:high | r12: lint name check (After 7) | a bad STATUS row on a temp copy fails lint |

## For Codex
Role: terra (`docs/agents.md`), because this is a build with offline tests. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- Build exactly the After lines in the Files above. If the Findings are wrong, stop and report that. Search for any name check this card missed and report it.
- The `.claude/skills` edits are already on the branch. `merge-preflight.ps1` and `codex-feed.ps1` were checked: they accept `-r1` and untagged names, so they need no change.
- An incomplete history is not a reason to stop: seed from the cards, STATUS, pending, status-archive and git, and list what you cannot settle. Cards from Era 0 share numbers with Era 1 (A45-dev-build-badge is Era 0).
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md`, `.coord/pending.md` or this card. Offline checks only. Codex runs no git itself; scripts it runs may run read-only git.
- Done means: the Scenarios pass; `pwsh -NoProfile -File tools/gate.ps1 -Task Loop54-item-numbering -Offline` passes (app checks may show SKIP, loop-only).
- Stop if a scenario cannot run offline, a change outside Files is needed, or a third major fix is needed.
- Order: Scenarios failing, build, run them and the gate, lens review once, fix proven majors, rerun, report. Post [STEP n START] and [STEP n DONE] as short text updates.

Report `.coord/reports/Loop54-item-numbering.md`, short: Summary; Change list (`file:lines | what | Plan line`); Behavior changes; Out-of-scope files; Plan deviations; Lens review; Checks run; D and T next numbers with their source.

## Check
Version 1: gate passed offline; review (`.coord/reports/Loop54-item-numbering.review.md`) said rework with 5 findings. Re-planned as version 2.
Version 2 (2026-12-15): review (`.coord/reports/Loop54-item-numbering-r13.review.md`) found one major, rounds of 10 and higher refused; fixed by Claude (user: "You fix it", `315352a4`). Self-test and offline gate pass after the fix; not re-reviewed.

Limits accepted (user, 2026-12-15, Loop54-item-numbering-r13): "Accept it"; findings: 1
Verdict: accepted (limits accepted: Loop54-item-numbering-r13)

## Hand test
At merge the director also writes `E0:` before these old names in the main checkout: in `.coord/pending.md` A43b-notes-session, A45-dev-build-badge, A46-motion-timings, A47-hotkey-recorder, A48-answers-toggle-clarity, A49-large-note-perf, A51-recovered-folder-always-open, A52-move-old-folder-rename-warning, A53-split-divider-height, A54-link-hover-click, A55-split-view-clip; in `.coord/STATUS.md` A44b-interop-guards.
Hand test: read `.coord/directors.json` (the registry) and confirm the latest and working entries. Passed 2026-12-15: "Looks right".
