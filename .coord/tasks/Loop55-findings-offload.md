# Loop55-findings-offload: early Findings work goes to Codex before Claude spends on it

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB.

Tier: Medium · launch script and loop rules
State: accepted
Branch: `loop/Loop55-findings-offload` in `.claude/worktrees/loop/Loop55-findings-offload` (created at Approve)
Overrides: none
Director: Loop Hub 9 local_478f1acb-b38d-441e-927f-4179375fb3ac
Planned on: 775f7877a3abe1264759bb89e27642b4576e4987

## Request
- **Your words:** 2026-12-30 (in the T32 chat): "Claude model should have been smart enough to offset this to Codex early on to prevent wasting claude's usage%." 2026-12-30: "Hand it over. Auto start once T32 is merged". 2026-12-30 (to Loop Hub 9): "Start it".
- **Reported by the pstack chat as your words, 2026-12-30:** "i am open to compacting if the chat itself recommends i compact. it shouldn't be a case where every chat blindly asks to compact after approving the plan"; "yes, add both clauses and tell loop hub 9".
- **Change:** as in `.coord/research/findings-offload-plan-2026-12-30.md`: a one-command scout, the Codex yes given at the start, a throwaway test before an unproven fix, a chat that recommends compacting or a sub chat only when it pays, proof size stated at Plan.
- **Never:** a block on early digging or any hook on every tool call; a chat opening a sub chat by itself; a recommendation on a timer or every reply.
- **You will see:** an item chat's first reply is a ready scout preview; a compact or sub chat tip only at the two moments.
- **Not in this item:** the starting size of each chat; "ask per fix" (`idea: codex-ok-from-approve`).

## Findings
- **Kind and why:** process; T32 spent about 860k cost units before its first Codex launch (plan's weights, a guess).
- **Now:** no `scout` mode; `findings.md` is read-only, has no `Work folder:` and forbids builds; an OK can only be recorded once the brief exists; the "add a Card: line" refusal does not say `-audit` names are exempt.
- **Where / Risk:** `codex-preview.ps1` is called by `codex-run.sh` and `approve.ps1 -Check`. Riskiest: nothing enforces that a `repro` run writes only under `build/`; sandbox builds have failed before (Loop53, A45).
- **Early yes:** one yes for two runs, typed in this chat: first record accepted 2026-12-30. Second record, for the Plan review brief written later: also accepted and run 2026-12-30. A yes relayed from another chat was refused on T32.
- **Source:** `.coord/reports/Loop55-findings-offload-audit.md`; Plan review `-plan.md` said `READY: no`; its 4 majors and 2 minors are applied below, not re-reviewed.

## Plan
- **Current:**
  1. The item chat scouts by itself, then hand-writes the brief and retries the preview.
  2. The Codex yes is asked after the scouting.
  3. An unproven fix can go straight to a build run.
  4. Nothing tells the chat when compacting or a sub chat pays.
  5. -- Finish --
- **After:** Codex gets the digging in the item chat's first reply, and the chat suggests compacting or a sub chat only when it pays.
  - 1. `codex-preview.ps1 scout <ID-slug>` writes the `-audit` brief (Card, Work folder, role) and prints the preview plus the exact `ok` and run lines. Read mode by default (`quick`); `-Repro` for `workspace-write` in a throwaway detached `dev` worktree the chat removes after; `-Unclear` for `terra`. An existing brief is never overwritten.
  - 1.a. `findings.md` has `Work folder:`, both modes, and first asks whether backlog, lessons or a report already covers this. `repro` writes only inside that worktree (build output, its own data folder) besides the wrapper's logs, stops at two failures or a stated limit; no failures means "sandbox does not show it".
  - 1.b. The Files refusal says `-audit`, `-plan` and `-review` names are exempt.
  - 2. The item chat's first reply is the scout preview and one yes for that run and the Plan review (model, effort, mode named), before any digging. Another model, effort or mode needs a new yes; a refused record means asking again.
  - 3. An audit `READY: no`, an unshown cause or a failed fix run: test that one idea cheaply before a build run. An unreproduced bug still stops and asks. Reproduced but cause unshown and no cheap test: Approve says "this fix is a guess".
  - 4. Every Approve request prints both post-approval lines (compacting, sub chat: Yes or No, with a reason); a sub chat Yes has its own approval. After a failed build or fix run: at most one recommendation; no context reading, no compact tip. Compact needs all of: over 200k (the app's reading), a build run plus check left, clean point, decisions on the card, losses nameable; show keep / lose lists and the `/compact` line in a code block. Sub chat needs a named benefit: two failed fixes, separately shippable work, or heavy reading Codex cannot do. The chat never opens it itself; neither fits: say nothing.
  - 4.a. `AGENTS.md`, `docs/loop.md`, `docs/loop-sessions.md` and `subchat.md` say a yes to that recommendation is "the user's word".
  - 5. Plan states why the proof's run count is what it is; for two goals that ship apart, or an extra found in Build, offer a split.
- **Pstack:** in-your-own-words, sharpen, how (Codex), interrogate (Codex). No lab (nothing visible), no architect (no new structure), tdd only in the script self-test.
- **Assess:** None
- **Expected time:** about 1 hour after Approve (guess).
- **Must not change:** existing `preview`, `ok`, `check` results and fingerprints; no new hook or setting.
- **Scope questions:** where the yes is given. Pick: the item chat's first reply (works here). The plan had it in the director's Start offer, but that yes reaches the item chat second-hand.
- **Failure rules:**
  - `scout` must not record an OK or launch Codex.
  - A `repro` run that changes anything in the main checkout besides logs counts as failed.
  - A blocked sandbox build is reported as "could not run", never as "no failure".
- **Scenarios:** `scout` on a card with no brief prints an approvable preview first time (fails today: unknown mode). Tips on paper: T32 at Approve says compact, T32 after its second failed fix says sub chat, a Low item says nothing; A50's result is recorded.
- **Test plan:** `codex-preview.ps1 -SelfTest` runs read, repro and unclear end to end (`scout`, printed `ok`, `check` passes, changed setting refused), no overwrite, no OK written by `scout`. One real `repro` run on a deliberately broken check in its throwaway worktree, compared with a desktop run.
- **Gates:** gate (lint, scope); Codex review (script logic, rules that contradict each other).
- **Run table:**
  | Run | Model:effort | Notes |
  |---|---|---|
  | Findings (done), Plan review | terra low, terra medium | read-only |
  | Build, fix (max 2), review | gpt-6.1-terra:medium | step-up rule applies |
  | Repro proof | gpt-6.1-terra:low | workspace-write |
- **Needs from you:** the scope question above.

## Files
Codex:
- `.coord/tools/codex-preview.ps1`
- `.coord/templates/findings.md`
- `.coord/templates/subchat.md`
- `AGENTS.md`
- `docs/planning.md`
- `docs/loop.md`
- `docs/loop-sessions.md`
- `docs/agents.md`
Claude before launch:
- `.claude/skills/next-task/SKILL.md`
- `.claude/skills/next-task/phases.md`
- `.claude/skills/review-task/SKILL.md`
- `.claude/output-styles/antinotepad.md`

## Contracts
None (no app code).

## Check
- Build run 1 stopped before any change. Misses: found at build; cause `plan` (card did not say who runs `git worktree`, and pointed at a moved report); caught by Codex; lesson: say which steps are Claude's.
- Gate on build: PASS; script self-test PASS. Codex review: `rework`, 4 majors.
- Misses: found at review; cause `code` (failed scout leaves a worktree and brief; `-Repro` refused once a read brief exists); caught by Codex review.
- Misses: found at review; cause `plan` (scan inputs and the existing split-offer threshold not in the Plan); caught by Codex review; lesson: search callers of a rule before changing it.
- Fix run `-r1` at Terra high (step-up, code cause). Re-review: `accept`. Gate: PASS.
- Repro proof (quick, Terra low): desktop `--selftest` with a deliberately broken check failed (exit 1, the line shown). Codex in the throwaway worktree: build blocked, `MSB3883` denied named pipe, selftest not run, reported "could not run". Main checkout unchanged except two hook logs. So repro mode cannot yet reproduce an app bug here.
- Docs-only, by Claude: tip reading source, sub chat limits, removal on a no, sandbox build note (peer findings via the pstack chat).
- After the scope change (docs-only, by Claude): post-approval lines; repro SDK note. Not Codex-reviewed (one review and one re-review were used).
- Cheap test, no model run: under `codex sandbox`, SDK 11.0.101 reproduced the pipe denial (old flags and T32 flags); SDK 10.0.405 built 0 warnings, and the broken check failed as on the desktop (exit 1, same line).
- Scenarios: scout preview first time, seen 2026-12-30. Tip walk-through on paper: T32 at Approve compact Yes; T32 after its second failed fix sub chat Yes; a Low item No and No; A50 at 975k units before launch: compact depends on its context reading, not recorded.
- codex-use-check: 
- Bounds: within plan, plus the approved scope change. Gate PASS. Hand test: nothing visible in the app.
- Verdict: accepted

## Approve
2026-12-30: "Approve" (to the Approve block with the yes-in-the-item-chat choice).
2026-12-30: "Yes, add it" (scope change: two post-approval lines on every Approve request, a separate approval for a sub chat, and the reply style exception).

## Hand test
none needed

## Steps
| Set | Part | Step | Model:effort | What it is about | Pass scenario |
|---|---|---|---|---|---|
| 1 | A | 1 | gpt-6.1-terra:medium | After 1, 1.a, 1.b: scout mode, template, refusal, self-test | `pwsh -NoProfile -File .coord/tools/codex-preview.ps1 -SelfTest` prints PASS |
| 1 | A | 2 | gpt-6.1-terra:medium | After 2, 3, 4, 4.a, 5: rule text in docs, AGENTS, subchat template | `pwsh -NoProfile -File tools/gate.ps1 -Task Loop55-findings-offload -Offline` passes |

## For Codex
Role: terra (`docs/agents.md`), because this is one script, one template and short rule text. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- **Read first:** `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.coord\research\findings-offload-plan-2026-12-30.md` ; here `.coord/reports/Loop55-findings-offload-audit.md` and `.coord/lessons.md`.
- Replace text where possible; add no new page. Claude has edited the `.claude/` files; they call `scout <ID-slug> [-Repro] [-Unclear]` and point to a section `Compact or sub chat tip` in `docs/loop-sessions.md`: write both exactly so. Read them.
- **You write the code that creates the repro worktree; you never run it.** `scout -Repro` is run later by the chat, outside your sandbox. `-SelfTest` must not run `git worktree` or write any `.git`: stub that one step there. The real repro proof run and its desktop comparison are Claude's, after the build; they are not part of your Steps.
- Never launch or kill AntiNotepad, never edit `.coord/STATUS.md` or this card. Offline checks only.
- Done means: the two Pass scenarios pass; loop-only checks may show SKIP - loop-only.
- Stop if Findings or plan are wrong or a change outside Files is needed. Post [STEP n START] and [STEP n DONE] as short updates. Fix proven majors after one lens review, up to 2.

Report `.coord/reports/<ID-slug>.md`, short: Summary; change list; behavior changes; out-of-scope files; deviations; checks run; hand checks.
