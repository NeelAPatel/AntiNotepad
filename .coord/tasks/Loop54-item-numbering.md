# Loop54-item-numbering: the repo hands out item numbers per era and checks item names

Tier: Medium · shared name checks across loop scripts
State: pending
Branch: `chore/Loop54-item-numbering` in `.claude/worktrees/chore/Loop54-item-numbering` (created at Approve)
Overrides: build split into small runs after two fix runs (user, 2026-12-13: "Split it")
Rounds raised (user, 2026-12-13 and 2026-12-15, up to -r10): "Run it"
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
- **Current:**
  1. A director picks a number by reading STATUS, pending, cards and git.
  2. Scripts accept any `Prefix<digits>-slug`; rounds are `-rN`, first fix `-r2`.
- **After:** A sub-chat request gets the item its number from one command; one file shows the latest assigned and working-now items per era; bad or repeated names are refused; fix rounds are `-r1`, `-r2`, `-r3`.
  - 1. `.coord/directors.json` also holds `eras`, keyed by era name; per prefix (A, D, T, Loop): `last`, `skip` (A60), `working` (full names) and `items` (number to `{name, said}`). Era 1 is seeded from a source inventory; entries it cannot settle are listed in the report, and no number at or below `last` is ever handed out. `L` is not a counter.
  - 2. `tools/item-id.ps1 next <prefix> <slug> -Said "<user's words asking for the sub-chat>"` reserves the next number under a lock in the main checkout, records the words and adds the name to `working`. It refuses without `-Said`, an `L` or unknown prefix, a bad slug, and a full name used in any era.
  - 3. `item-id.ps1 done <name>` removes it from `working` (run by the merge-task skill); `loop-lint.ps1` fails when a `working` name is already archived as done. `item-id.ps1 show` prints latest assigned, next and working per prefix.
  - 4. `item-id.ps1 check <name>`, `approve.ps1 -Check` and `loop-lint.ps1` refuse a malformed name, a number never issued, and a number held by another slug. Names that exist today stay accepted. Steps and rounds are checked under their item's number.
  - 5. The current era is the last entry of `tools/roadmap/eras.json`. `item-id.ps1 new-era <name>` changes only that file (one write); an era with no counters starts at 1; earlier eras' counters stay as the record.
  - 6. An old-era item is written `E0:<name>` or `E1:<name>`; no tag means the current era. The tag is text only: file and branch names never carry it, and `check E1:<name>` resolves to the same files.
  - 7. Every fix run takes the next whole number, the first being `-r1`; no dotted names. A third needs the Rounds raised line. Old `-rN` and `-rN-review` names stay readable. A new round never reuses an existing card or report name.
  - 8. `gate.ps1` treats `-r1` as rework of the base item (today only `-r2` and up).
  - 9. Docs, sub-chat and round templates and the review-task and merge-task skills say the same: a director runs `next` before starting an item's sub-chat.
- **Pstack:** how (two Codex runs), interrogate (Plan review, 8 findings folded in), architect skipped (one small script and one shared parser), tdd through the Scenarios, lab skipped (nothing visible).
- **Assess:** None.
- **Expected time:** about an hour, mostly waiting on Codex and you (guess).
- **Must not change:** existing names and files, director ownership, the app.
- **Scope questions:** None open.
- **Failure rules:**
  - Two chats ask at once: they get different numbers.
  - The working `directors.json` is unreadable: fail; never allocate from the committed or a worktree copy. A worktree caller writes the main checkout's file.
  - A write fails partway: the old file stays whole.
  - A name that exists today is refused: not allowed.
  - The third fix run starts without a raise: not allowed.
  - Tests never reserve real numbers: they use a `-Root` test folder, which the command refuses when it is the main checkout.
- **Scenarios:**
  - On a test root copied from real data: `next A x -Said y` returns A48 and lists it in `working`; without `-Said` it fails; `done` removes it; two parallel calls differ.
  - `check A44-dev-copy-identity` passes; `check A45-other` and `check A5x-bad` fail with a reason.
  - After `new-era "Era 2"`: next A is A1 and `check E1:A44-dev-copy-identity` passes.
  - Fixtures through the real `gate.ps1` and preview script: `-r1` reads the base item's Files; `-r3` is refused without a raise.
- **Test plan:** `item-id.ps1 -SelfTest` on test roots; existing script self-tests; every name already in cards and tables still passes. No UI checks.
- **Gates:** `gate.ps1 -Offline` (scope, loop lint, self-tests).
- **Run table:**
  | Run | Model:effort | Notes |
  |---|---|---|
  | Plan review | terra:medium | read-only, done before Approve |
  | Build | terra:medium | role terra |
  | Fix (max 2) | terra:high | step-up rule |
  | Review | terra:medium | role reviewer, read-only |
- **Needs from you:** at hand test, read the seeded file and the listed unsettled entries.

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

Claude before launch:
- `.claude/skills/review-task/SKILL.md`
- `.claude/skills/review-task/phases.md`
- `.claude/skills/merge-task/SKILL.md`

## Contracts
None: no `CONTRACTS` row covers loop scripts.

## Approve
2026-12-13: "Approve"

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | terra:medium | Scenarios as `item-id.ps1 -SelfTest`, shown failing | it fails naming each missing behavior |
| 1 | A | 2 | terra:medium | After 1, 2, 3, 5, 6: file, hand-out, working, eras | self-test cases for next, done, lock, new-era pass |
| 1 | A | 3 | terra:medium | After 4: checks in approve and lint | every existing name passes; the bad samples fail |
| 1 | A | 4 | terra:medium | After 7, 8: rounds start at r1 | `item-id.ps1 -SelfTest` and script self-tests print PASS |
| 1 | A | 5 | terra:medium | After 9: docs and templates | `loop-lint.ps1` passes |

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
Stopped 2026-12-13 after the build and both fix runs ended incomplete (1.7, 1.4 and 1.7 minutes). Run 1 named a wrong sample, run 2 a missing skill sentence; runs 1 and 3 ended with no blocker. `tools/item-id.ps1` is an uncommitted stub. Re-plan with the user before any further run.

## Hand test
<filled after Check>
