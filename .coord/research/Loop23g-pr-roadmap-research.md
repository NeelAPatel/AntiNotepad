# Loop23g-pr-roadmap-research: pull requests beside the roadmap (research, report only)

Date 2026-11-27. Child of `Loop23-dev-loop-neostack`. No PR, push or setting was changed; only read-only `gh` was run.

## Summary
1. Yes, PRs can sit beside our loop. The safest form: **one PR per item, opened at hand-test time, closed unmerged**. The PR is a review and CI window only; the director still merges locally with `--no-ff` after `/merge-task`.
2. pstack's PR flow (open, babysit, ship) assumes the PR is the merge path. That clashes with Approve plus director-only merge, so we take only its PR-body format and its "babysit = report, never merge" part (`playbooks/opening-a-pr.md`, `babysit.md`).
3. The roadmap can show PR state by adding one read-only `gh pr list --json` call with a short cache; it does not read GitHub today (`tools/roadmap-data.ps1`, `roadmap-serve.ps1`).
4. Today there is nothing to migrate: the repo has zero PRs, CI is manual-only (`.github/workflows/gate.yml`), and the branch rules block only delete and force-push.
5. Recommendation: keep the loop as is (A); trial option B on one Medium item at hand test, no repo change (smallest step below).

## Options
| Option | Flow in one line | Who merges | Roadmap change | Gains | Costs | Fits locked rules? |
|---|---|---|---|---|---|---|
| A Keep as is | Branch, hand test, `/merge-task` | Director, local `--no-ff` | None | Nothing new to learn; fastest | No GitHub review surface, no phone view | Yes |
| B PR per item, local merge | Open PR at hand test, review there, close it unmerged after the local merge | Director, local | Add PR column (state, checks, review) | Review and CI surface, phone view, comments from Codex or Claude | One extra step per item; PR shows "closed", not "merged", so GitHub history looks odd; needs a guard so nobody clicks Merge | Yes, if the guard holds |
| C PR per umbrella or release | One PR for an umbrella (like A39) into `dev`, or `dev` into `main` | Director, local, then close | Same column, fewer rows | Few extra steps; good for big reviews | Children get no PR view; umbrella PR is large | Yes |
| D PRs only for `main` | Open `dev`→`main` PR at release; CI runs `release.yml`-style checks | Director fast-forwards `main` locally | Release row shows PR | Matches "releases only"; tiny cost | `main` must stay a fast-forward, so a GitHub merge button cannot be used (it would make a merge commit) | Yes |
| E Full PR-first | Item branch → PR → GitHub merge (squash or merge) | GitHub button | Roadmap would read GitHub | Standard flow, branch protection works | Breaks `/merge-task`, STATUS-in-merge-commit, tidy commits plus one `--no-ff`; squash kills the commit history the user asked to keep | **No** |

Rule evidence: `.claude/skills/merge-task/SKILL.md` steps 3-7 (local `--no-ff`, STATUS in the merge commit, push); `branches.md` lines 5-7 ("No pull requests for now; they come back with the release pipeline"), 28-31 (why tidy commits plus a merge commit); `AGENTS.md` ("main is releases only, fast-forwarded on user go"); `docs/loop.md` rule "only a director merges".

## (a) How pstack's PR flow works, and the clashes
- **Open:** worktree off trunk, tidy commits, `/deslop`, title `type(scope): subject`, body with `## Why / What changed / Scope / Tradeoffs / Blast Radius / Verification`, open ready (not draft) via `gh pr create` (`pstack/0.15.48/skills/poteto-mode/playbooks/opening-a-pr.md`). Runs "at the end of every other playbook".
- **Babysit:** declare a mode (`drive`, `threads-only`, `check`), order conflicts then threads then CI, never rebase or force-push, "Babysitting never authorizes merging" (`playbooks/babysit.md`). A watcher exists at `skills/poteto-mode/scripts/watch-pr/` (GitHub only).
- **Ship:** verify each PR with an agent that did not write it, land bottom-up with `gh pr merge --squash`, arm auto-merge only after a verdict (`playbooks/shipping.md`).
- **Clashes:**
  1. Opening a PR at the end of a playbook happens before our Approve/hand-test/merge words; ours runs Build, Check, Hand test first (`docs/loop.md` phases).
  2. Shipping merges with `gh pr merge --squash`; ours is director-only `--no-ff` on the user's typed `/merge-task`. The house rules already say ours wins (`C:\Users\Neel\.claude\rules\pstack-house-rules.md`, "The repo's merge and branch rules also override pstack's Opening a PR, Babysit and Shipping steps").
  3. Babysit "drive" loops to merge-ready and the item chat would hold a long loop; ours is one chat per item, no polling (`docs/loop.md` rule on progress checks; Claude Code desktop tells us not to poll CI).
  4. Babysit also forbids rebasing, while our catch-up step rebases (`branches.md` lines 53-55). Rebase happens before the PR, so only a conflict after opening would clash.
  5. Shipping step 1 uses Cursor cloud agents as verifiers; there is no equivalent here (`docs/harness/claude-code.md`, "Cursor-only features").
- **What is usable as is:** the PR body headings (the item card already holds the same facts), and `check` mode (one status pass, report only).

## (b) Walk-throughs, Request to Merge
- **A (today):** Request → Findings → Plan → Approve (branch + worktree) → Build → Check → Hand test → `/merge-task` → merge commit on `dev`, push (`docs/loop.md`).
- **B:** same through Hand test. Then the item chat pushes the branch and runs `gh pr create --base dev` with the card's Why/What as body. CI runs if we add `pull_request` to the workflow. Review comments land on the PR; the chat reads them in `check` mode. The user says merge; the director runs `/merge-task`, then `gh pr close --comment "merged locally in <hash>"` and the branch is deleted as today. Cost: one push (already allowed, `branches.md` line 27) and one `gh` call.
- **C:** children merge into the umbrella branch as today (`SKILL.md` "Into an umbrella"). When the umbrella is ready, one PR `loop/<umbrella>` → `dev` is opened for review; the director merges locally and closes it.
- **D:** at release, `main` is fast-forwarded and tagged (`docs/dev-loop.md` "Release"). A PR `dev`→`main` may be opened first only to run checks; `main` still moves with `git branch -f main dev` and `release.yml` fires on the tag.
- **E:** not walked through; it replaces steps 3-7 of `/merge-task`.

## (c) Roadmap PR state: what changes
- Today the roadmap's data comes from files and git only: `Get-RoadmapGitData` and `Get-RoadmapData` (`tools/roadmap-data.ps1` lines 532, 1004) and a change stamp built from file sizes, git refs and worktrees (`tools/roadmap-serve.ps1` lines ~100-130). Nothing calls GitHub.
- Change for B: add `Get-RoadmapPrData` that runs `gh pr list --state all --json number,headRefName,state,isDraft,statusCheckRollup,reviewDecision,url --limit 50` (fields come from `gh pr list --help`, checked locally), maps `headRefName` (`prefix/ID-slug`) to the item row, adds a `prs` key to the object returned at roadmap-data.ps1 line ~1060, and renders a small badge (open, checks pass/fail, review state).
- Needed guards: cache the call about 60 s and run it outside the file-change stamp (otherwise every refresh hits GitHub); treat a missing or logged-out `gh` as "PR data unavailable" through `Add-RoadmapWarning` (line 65), never an error. This also keeps the page fully usable offline.
- Size guess: about 60-80 lines of PowerShell plus a badge in the page; an item card of its own (Low, tooling).

## (d) Gains versus costs
| Gain | Cost |
|---|---|
| A review surface with inline comments, readable on the phone | One extra step per item; the item chat must remember to open and close the PR |
| History and discussion kept on GitHub beside the commits | Closed-not-merged PRs look like abandoned work to a reader; a note on each PR fixes that |
| Codex or Claude review comments can be posted there (pstack babysit reads them as data; `babysit.md` line 9) | Posting needs permission each time; a comment is outward-facing, so it stays an explicit user step |
| CI on the PR (gate runs on `windows-latest`, `gate.yml`) | `gate.yml` is `workflow_dispatch` only today; adding `pull_request` costs Actions minutes and a new failure mode (see Loop23f) |
| Branch rule can require checks later | Current ruleset only blocks delete and non-fast-forward on `main` and `dev`, no bypass actors (`gh api repos/NeelAPatel/AntiNotepad/rulesets`); a "require PR" rule would block our direct `git push origin dev`, so do not add it |
| Phone visibility | `gh` auth is already set up on this machine (keyring, scopes `repo`, `workflow`; `gh auth status`) but a second machine would need `gh auth login` |

Rigidity risk: the more steps hang off the PR, the closer we get to blocking work. Keep every PR step optional (warn, never block), matching the umbrella's "no rigid blocking" request (`Loop23-dev-loop-neostack.md` line 14).

## Recommendation
Stay on **A** for the loop itself. Try **B** on one Medium item, opt-in per item, with these limits: the PR is a view, `--no-ff` local merge stays the only merge, no rule or ruleset change, no auto-merge. If the user likes it, add the roadmap column (c). Keep **D** as a later cheap add at the next release. Skip **E**.

**Smallest first step:** on the next Medium item that reaches hand test, the item chat (with the user's go) runs `gh pr create --base dev` and later `gh pr close` after the local merge. Nothing in repo files changes. Measure: did the PR add anything the card did not?

### Worked example for B (a hypothetical Medium item `A41-example-slug`)
1. Normal flow through Build and Check; branch `feat/A41-example-slug` in its worktree.
2. Hand test starts. Item chat pushes the branch (`branches.md` line 27 allows it) and, on the user's yes, opens a ready PR into `dev` with `## Why` and `## What changed` copied from the card.
3. User reviews on phone or desktop, adds a comment. Item chat reads it (`check` mode style, one pass) and answers in chat; user reports the hand test.
4. User types `/merge-task A41-example-slug`. Director merges `--no-ff`, gates, pushes (`SKILL.md` steps 3-7).
5. Director runs `gh pr close <n> --comment "Merged locally in <hash>"` and deletes the branch as step 7 already does.
6. Roadmap row shows "PR closed, merged locally" once (c) exists; until then nothing changes on the page.

## Open questions for the user
- Do you want a review surface at all, or is the item card plus the hand test enough? (Decides whether B is worth one trial.)
- Should the trial PR be opened by the item chat on your yes each time, or never without you naming it?
- Should `gate.yml` also run on `pull_request`? (Overlaps with `Loop23f-ci-research`.)

## Unverified
- GitHub docs on PR behaviour (a closed-unmerged PR after a local `--no-ff` merge is shown as "closed", not "merged"; GitHub auto-marks merged only when the PR head commit is reachable from the base) were not fetched; the second part may mean the PR shows as merged automatically when the branch is pushed. Check at https://docs.github.com/en/pull-requests before the trial.
- `statusCheckRollup` and `reviewDecision` as `gh pr list --json` field names: assumed from the gh manual (https://cli.github.com/manual/gh_pr_list); only the `--json` flag itself was seen in local help.
- Whether the pstack watcher (`scripts/watch-pr`) runs on Windows without Bun or Node was not tested.
- Actions minutes and cost on this repo (public, so likely free) not checked.
- No Codex scout was used; the scripts were small enough to read with grep.
