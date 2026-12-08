# Loop42-checks-by-changed-files: run app checks only when the app changed

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB.

Tier: Medium · changes what the merge checks prove
State: accepted
Branch: `chore/Loop42-checks-by-changed-files` in `.claude/worktrees/chore/Loop42-checks-by-changed-files` (created at Approve)
Overrides: Approve file-overlap check (shared `tools/merge-preflight.ps1` with parked Loop33); user, 2026-12-07: "Yes, override"
Director: Loop Hub 6 local_6e1dee4c-d5ef-42c1-a590-52e274da751f

## Children
None.

## Request
User, 2026-12-07: "ive noticed that the final set of reviews and checks actually launch a version of antinotepad for testing. Shouldn't that review section be limited to the type of task? Loop and T would never touch actual antinotepad codebase"; then "Yes, Loop42 first".

- **Goal:** checks and app launches follow the **files changed**, not the item prefix.
- App code or build inputs changed: full checks. Dev copy only when there is something visible to hand-test.
- Only docs, hooks, loop scripts or `.coord/`: loop checks; build, self-test and app-only steps show SKIP with the reason; no app opens.
- Check scripts changed, change list unknown, or in doubt: full checks.
- **Must not change:** checks for app items; merge, ready and Codex guards; CI unless needed.
- **Done when:** a loop-only change passes the gate with no build or launch; an app change still runs everything.
- **Cost bounds:** one Codex build run, model and effort approved first; no Opus advisor, no Claude subagents.

## Findings
Detail for (a) to (e): `.coord/reports/Loop42-checks-by-changed-files-findings.md`.
- **Kind and why:** process; every loop item builds and runs the app several times for nothing.
- **Now:** the gate always builds and runs `--selftest`, which shows real windows (likely what the user sees). `next-task` opens the dev copy after any accepted Check. Codex briefs ask for build and self-test. Only preflight skips, and its list misses `third_party/`.
- **Where / Risk:** gate, preflight, briefs, docs. Risk: silently skipping checks on an app change (renames, gate run on dev, unknown list).
- **Source:** own scout; no Codex audit (cost bound).

## Plan
- **After:** One shared list decides whether a change is loop-only; then the gate skips build, self-test and app-only steps, runs Scope and LoopLint, and nothing opens.
  - `tools/app-inputs.ps1`: loop-only = `.coord/ .claude/ .codex/ .agents/`, `docs/` (not `shortcuts.md`, `design-contract.md`), root `*.md` and `LICENSE`, `tools/` (not check scripts or app tools, named in the report). Everything else is an app input. Used by gate and preflight; `-SelfTest`.
  - Gate: full on `-Ci`, `-Full`, empty or failed change list, or on the base branch with no merge in progress. Change list uses `--no-renames` and keeps `.coord/`. Skips: Build, Selftest, Seam, Tokens, Contract, Format, Size, each "SKIP - loop-only". Selftest SKIP passes only then.
  - Preflight: per-commit skip uses the same list; refuses a gate with skipped Build if the branch touches an app input.
  - Wording: dev copy only with UI checks; briefs and `merge-task` re-gate allow loop-only SKIP.
- **Expected time:** under an hour.
- **Must not change:** results for app changes; ready stamp, merge and Codex guards; CI workflows; product code.
- **Scope questions:** None.
- **Test plan:** `app-inputs.ps1 -SelfTest` (path table); `merge-preflight.ps1 -SelfTest` with loop-only READY and wrong-skip refusal; `umbrella-mock.ps1`; in the item worktree, `gate.ps1 -Base HEAD` with a temporary docs edit (SKIP, nothing built) then a product edit (full), both reverted. No `CONTRACTS` rows (no product code). Not visible.
- **Gates:** full gate (this item changes check scripts) catches broken checks; Codex review catches a wrong skip.
- **Needs from you:** approve, including models; then OK the launch preview.

## Files
- `tools/app-inputs.ps1`
- `tools/gate.ps1`
- `tools/merge-preflight.ps1`
- `tools/umbrella-mock.ps1`
- `.claude/skills/next-task/SKILL.md`
- `.claude/skills/merge-task/SKILL.md`
- `docs/loop-sessions.md`
- `docs/dev-loop.md`
- `docs/agents.md`
- `.coord/templates/item.md`
- `.coord/templates/round.md`
- `.coord/templates/review.md`

## Contracts
None (no product code).

## Approve
User, 2026-12-07: "Approve" (answer to: approve the plan with Terra medium to build and Sol medium to review).

## For Codex
Role: terra, because it is a normal fix across a few scripts and docs. Review: reviewer.
Work folder: `F:\LocalVSProj\Visual Studio Apps\AntiQuickPad\.claude\worktrees\chore\Loop42-checks-by-changed-files`. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, the findings report, then the Files.
- Build exactly the Plan's "After"; no drive-by changes. If the Findings are wrong, stop and report.
- Never launch or kill AntiNotepad. Offline checks only.
- Done means: the Test plan passes and `pwsh -NoProfile -File tools/gate.ps1 -Task Loop42-checks-by-changed-files -Offline` passes in full.
- Report: `.coord/reports/Loop42-checks-by-changed-files.md`, with "Change list", "Behavior changes", "Plan deviations".

## Check
Verdict: accepted
- Full gate PASS at the build commit (item chat); app-inputs, preflight self-tests and umbrella mock 12/12 PASS.
- Clone cases (dotnet removed): loop-only for docs, `.coord`, docs merge re-gate; full for product, move out of product, shortcuts doc, check script, `-Full`, plain gate on dev, app merge re-gate.
- Justified: umbrella mock expectations updated; it already failed on dev (brief missing row).
- Codex review (Sol medium): VERDICT accept, no proven findings. codex-use-check: no warnings.
- Bounds check: within plan; no product, CI, ready-stamp or merge-guard change.
- Noticed (proposal): self-test windows are visible for app items; hide them off screen (product change, own item).
- Tidy-up: card, build and check commits; branch up to date with dev.
- Misses: Build | plan | Codex report | Plan | card said never launch yet required a full gate; say which side runs it.

## Hand test
Not visible (loop tooling); no hand test needed. The next loop-only item is the live check.
