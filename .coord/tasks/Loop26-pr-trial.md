# Loop26-pr-trial: Trial one review-only PR per the Loop23g research

Item card (`docs/loop.md`).

Tier: Low · loop process (no product code)
State: approved, parked (until the user names a Medium item at hand test)
Branch: created at Approve (`approve.ps1`)
Overrides: none

## Request
User, 2026-11-28 (to Loop Hub 5): "Start the Loop23 follow-ups and any remaining items that we need to run post loop23 deployment". Earlier (2026-11-27): CI and PRs stay informational only.
- **Goal:** follow `.coord/research/Loop23g-pr-roadmap-research.md` option B as a trial: on one Medium item at hand test, open a review-only PR into `dev`, the director still merges locally `--no-ff` on typed `/merge-task`, then close the PR. Record what it added and cost.
- **Ask the user at Plan:** that report's open questions (is a review surface wanted at all; does the item chat open the PR on the user's yes each time). Also check GitHub's docs on how a PR shows after a local merge (report section "Unverified").
- **Must not change:** the merge path (never `gh pr merge`, never a merge button); Approve; locked list. Roadmap PR badge only if the user wants it after the trial.
- **Constraints:** opening a PR is outward-facing: only on the user's yes.

## Findings
Tier: Low (process trial, no product code, no repo file change). Reason: the trial itself edits nothing; it only observes one PR.

- **Now:** zero PRs in the repo; CI is manual-only (`gate.yml`); the only merge path is the director's local `--no-ff` on typed `/merge-task` (`.coord/research/Loop23g-pr-roadmap-research.md`, option A is today's flow, option B is this trial).
- **GitHub docs check (the report's "Unverified" item), read 2026-11-28:**
  - [About pull request merges](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/incorporating-changes-from-a-pull-request/about-pull-request-merges), "Indirect merges": an open PR is marked **Merged** when its head commits become reachable from the base outside that PR, for example by pushing straight to the base. A local `--no-ff` merge pushed to `dev` fits.
  - So the report's guess was wrong in a useful way: the PR probably shows **Merged**, not Closed, after the director's normal push, and the `gh pr close` step may be unnecessary.
  - Not stated in the docs: what happens if the PR was **closed before** the push, or if the head branch was **deleted first**. Unverified; the trial settles it.
  - [Closing a pull request](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/incorporating-changes-from-a-pull-request/closing-a-pull-request) covers closing without merging only.
- **Still unverified (from the report):** `gh pr list --json` field names; pstack watcher on Windows; Actions minutes. None blocks the trial (roadmap column is out of scope).
- **Risk:** someone clicks GitHub's Merge button, which would make a second merge path. Guard: house rules and this card say never; `gh pr merge` is not run by any chat.

## Plan
**After:** one Medium item that reaches hand test gets a review-only PR into `dev`; the director's local merge stays the only merge; we record what the PR added and what it cost.

**Scope questions for the user (asked at Approve, in this order, one at a time):**
1. Do you want a review surface at all, or is the card plus hand test enough? (If "enough", the trial is dropped, option A stays.)
2. If yes: may the item chat open the PR on your yes each time, or never unless you name the item?
3. Should `gate.yml` also run on `pull_request`? Default no; it overlaps `Loop23f-ci-research` and `T23-ci-gate-warn`.

**Answers (2026-11-28):** Q1 yes, trial a review surface. Q2 only when the user names the item (the item chat never offers or opens a PR on its own). Q3 no, `gate.yml` stays manual-only. So in the steps below, "on your yes" means "when you name the item".

**Trial steps (no repo file changes; every outward step needs your yes):**
1. Pick the item: the next Medium item at hand test (you name it). Candidate now: none at hand test (A39b is Low).
2. Item chat pushes the branch (allowed by `branches.md`) and, on your yes, runs `gh pr create --base dev` with the card's Why/What as body.
3. You review on desktop or phone; the item chat reads comments in one pass (no polling).
4. You type `/merge-task <ID-slug>` as usual; the director merges `--no-ff` and pushes `dev`.
5. **Leave the PR open through that push**, then look at its state. If GitHub shows Merged, nothing more. If it still shows open, close it with a comment naming the merge commit (`gh pr close`, never `gh pr merge`).
6. Optional second observation on a throwaway branch: close first then push, to learn the closed-before-push case.
7. Write a short result on this card: did the PR add anything the card did not; extra steps and time; how it displayed. Then you decide: keep (add roadmap PR badge as its own item), repeat, or drop.

**Test plan:** no code, so no selftest. Evidence = the PR page state after the push, plus the one-paragraph result.
**Gates:** none beyond the normal merge gates of the trial item.
**Files:** this card only (result section). No workflow, ruleset, roadmap or `merge-task` change.
**Stays unchanged:** merge path, Approve, locked list, ruleset, no auto-merge.
**Blocker:** the trial cannot start until a Medium item reaches hand test; this card waits parked until then.

## Approve
User, 2026-11-28: "Q2: only when I name the item. Q3: no. Approve; park until a Medium item reaches hand test."
Approved and parked. No branch or worktree made (the trial edits only this card); the trial runs when the user names a Medium item at hand test.
