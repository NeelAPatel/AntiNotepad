# T23-ci-gate-warn: Run the CI gate once and add a warn-only trigger

Item card (`docs/loop.md`).

Tier: Low · tooling (.github workflows, no product code)
State: accepted
Branch: created at Approve (`approve.ps1`)
Overrides: none

## Request
User, 2026-11-28 (to Loop Hub 5): "Start the Loop23 follow-ups and any remaining items that we need to run post loop23 deployment". Earlier (2026-11-27): CI and PRs stay informational only.
- **Goal:** follow `.coord/research/Loop23f-ci-research.md`: dispatch the existing `gate` workflow once (it has never run), then add a push-to-`dev` trigger that can only warn. No branch protection, no required checks.
- **Open for the user at Plan:** Dependabot (on or off, and for what); anything else in that report's "Open questions".
- **Constraints:** pushing and dispatching workflows are outward-facing: the item chat asks the user before each. Codex checks stay offline; the online run is the chat's own step. Never make CI block.

## Findings
Tier: Low (one workflow file, no product code). Source: `.coord/research/Loop23f-ci-research.md`, rechecked 2026-11-28.
- `gate.yml` is `workflow_dispatch` only; `gh run list --workflow gate` is still empty, so `-Ci` on a runner is untested (does `.coord/reports/ci.gate.md` appear where the upload looks; does .NET 10 install).
- `dev` is already on origin (`dev...origin/dev`), so a dispatch on `dev` runs the current gate.
- Repo is public: runner minutes are free. No secrets needed. Actions are SHA-pinned.
- Nothing blocks: no branch protection, no required checks (user, 2026-11-27).
- A red push run only reddens the commit. To make it truly silent, `continue-on-error` on the gate step is an option (see Plan).
- Dependabot security updates are off today; no config file exists in `.github/`.

## Plan
1. **Dispatch once (online, chat's own step, needs the user's yes):** `gh workflow run gate --ref dev`, then watch it; record result, duration and whether the artifact appeared. No file change.
2. **If it fails for a CI-only reason:** fix `gate.ps1`/`gate.yml` as a small change; otherwise note the failure and stop. Do not make it block.
3. **Add the warn-only trigger** to `gate.yml`: `push: branches: [dev]` with `paths-ignore: ['.coord/**', 'docs/**']`, plus `concurrency` (cancel in progress). Keep `workflow_dispatch` and `contents: read`. Not a required check.
4. **Offline checks (Codex-safe):** YAML parse, `gate.ps1 -Offline` on the item, LoopLint. Codex is not needed for a ~10-line YAML change; the chat edits it (tooling, no product code).
5. **Push of the branch/merge and the first push-triggered run:** only on the user's yes each time; the director merges via `/merge-task`.
6. **Dependabot: none** (user, 2026-11-28: too much to maintain). No `dependabot.yml`; a yearly look at the pinned Actions is enough.
7. **Red runs stay red** (default, informational); no `continue-on-error`.
Decided by the user 2026-11-28: "small version" = one dispatch + one warn-only push trigger, no Dependabot.

Open for the user:
- **Dependabot:** off, Actions versions only (3 pinned actions), or Actions + NuGet (2 packages)? Recommended: Actions + NuGet, weekly; it only opens PRs and blocks nothing. Security-update toggle is a repo setting the user flips.
- **Red-run behavior:** let red runs show red (recommended, informational), or `continue-on-error` so the commit stays green?

## Files
- `.github/workflows/gate.yml`
- `.coord/tasks/T23-ci-gate-warn.md`

## Approve
User, 2026-11-28: "Approve" (plan as written: one dispatch, warn-only push trigger, no Dependabot).

## Result
- Dispatch on `dev` (user's yes, 2026-11-28): run 46193436234, **green in 1m17s**, `gate-report` artifact uploaded. So `-Ci` works on a runner and .NET 10 installs via `setup-dotnet`.
- Only note: a Node 20 deprecation warning on `checkout` and `upload-artifact` (forced to Node 24, harmless now); fix by bumping the pinned actions in a later look, no Dependabot.
- Offline gate on the branch: PASS. Push trigger is not yet live; it starts once the director merges and pushes `dev`.

## Check
- Gate (offline, at tip 64f42af): PASS; no product code, no Codex review needed (Low).
- CI run 46193436234 on dev: green, 1m17s. `codex-use-check.ps1`: no output (Codex not used; the YAML edit is ~10 lines, below the handoff floor).
- Diff vs plan: `gate.yml` +10 lines (push to dev, paths-ignore `.coord/**` and `docs/**`, concurrency, informational comment) = **within plan**. No Dependabot = **within plan** (user, 2026-11-28). Red runs stay red = **within plan**.
- Noticed: pinned `checkout` and `upload-artifact` target Node 20 (GitHub forces Node 24 for now); bump them in a later look. Not added as a row.
- Hand test: none needed (CI file only, not visible).
- Tidy-up: 3 commits (card, trigger, result), each message says what changed, already on dev tip; no fold needed.
- Misses: none.
- Verdict: accepted.

## Hand test
None (not visible: CI file only).
