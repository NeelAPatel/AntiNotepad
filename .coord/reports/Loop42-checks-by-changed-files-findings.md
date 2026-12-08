# Loop42-checks-by-changed-files: findings detail

Source: own scout, 2026-12-07, read-only. Nothing was built or run.

## (a) Every place that builds or launches the app

| Place | Builds | Runs the app | Follows files changed? |
|---|---|---|---|
| `tools/gate.ps1` (Check, tidy-up, merge re-gate) | always (`:282-312`) | `--selftest` (`:314-331`) | No. This is the gap |
| `tools/merge-preflight.ps1` per commit | yes | `--selftest` | Yes (`:61`), but its list misses `third_party/` |
| ready check (`tools/ready-check.ps1`) | no | no | n/a, compares a stamp to the branch tip |
| `/ready-task`, preflight `-Ready` | via preflight | via preflight | as preflight |
| `/review-task` | via gate | dev copy only "With UI checks" (SKILL §5) | partly |
| `/next-task` §5 | no | `tools/dev.ps1` after any accepted Check (`SKILL.md:91`) | No |
| `/merge-task` steps 1 and 4 | preflight + re-gate on dev | `--selftest` | re-gate: No |
| `docs/loop-sessions.md:94` | no | `dev.ps1` after acceptance | reads as unconditional |
| Codex wrapper (`.coord/tools/codex-run.sh`) | no | no | n/a |
| Codex briefs (`.coord/templates/item.md:46`, `round.md`, `review.md`, `docs/agents.md:76`) | tell Codex to build | `--selftest` | No |
| CI `.github/workflows/gate.yml` | `gate.ps1 -Ci` | `--selftest` | no change list (see e) |
| `release.yml`, `install.ps1`, `package-release.ps1`, `setup.ps1`, `dev.ps1` | yes | some | user or release actions; out of scope |

## (b) What counts as app or build input

The safe way to write it is the reverse list: a path is **loop-only** only if it is on this list; anything else is an app or build input.

Loop-only:
- `.coord/`, `.claude/`, `.codex/`, `.agents/`
- `docs/`, except `docs/shortcuts.md` (read by the self-test, `SelfTest/UI.cs:731`) and `docs/design-contract.md` (read by `check-design-contract.ps1:6`)
- root `*.md` and `LICENSE`
- `tools/`, except the check scripts and app tools below

Therefore app or build input (full checks):
- `product/`, `third_party/` (project reference in the csproj; the self-test reads its source)
- `.editorconfig`, `.gitattributes`, `Directory.*`, `global.json`, `NuGet.config`
- check scripts and data: `tools/gate.ps1`, `merge-preflight.ps1`, `app-inputs.ps1` (new), `check-platform-seam.ps1`, `check-design-tokens.ps1`, `check-design-contract.ps1`, `design-exceptions.tsv`, `size-exceptions.tsv`, `survival.py`
- app tools: `tools/dev.ps1`, `dev.sh`, `install.ps1`, `uninstall.ps1`, `setup.ps1`, `package-release.ps1`, `make-icon.ps1`, `make-dev-icon.ps1`
- every unlisted path (`.github/`, `.gitignore`, a new top folder, a quoted non-ASCII path)

Existing hole: preflight's pattern `^(product/|Directory\.|global\.json$|nuget\.config$)` skips a commit that changes only `third_party/`. One shared function closes it.

## (c) Which launch the user sees

- **Self-test windows (most likely; inferred from code and docs, not observed).** `--selftest` shows real windows: the Settings window and small frame-test windows, non-activated and not in the taskbar (`SelfTest/Motion.Teardown.cs:62,112,246`, `Visual.Rail.cs:37`; `docs/dev-loop.md` "Checks" says "shows a real, non-activated window"). The gate's `CreateNoWindow` hides only a console. A loop item gets the gate at Check, at tidy-up and at the merge re-gate. Loop40's gate report shows Build and Selftest PASS.
- **Dev copy.** `next-task` tells the chat to open it after any accepted Check. Cards for Loop31 and Loop39 say no hand test or no dev copy, so no evidence it opened for recent loop items.
- **App items:** yes, their self-test opens visible windows. Hiding them is a product change; proposal below.

## (d) Ready stamp and merge with skipped steps

- `Write-GateReport` (`gate.ps1:244-245`) fails the gate when Selftest is anything but PASS. This must allow SKIP only in loop-only mode.
- Preflight reads `GATE: PASS` and `Head:` only (`:308-310`). Ready check reads only the stamp. Roadmap reads only `GATE:`. All accept SKIP lines.
- `merge-task` step 4 says "build, selftest and seam must pass": needs "or show SKIP, loop-only".

## (e) How the merge re-gate picks files

- On dev, `dev...HEAD` is empty. The merged files come from `git diff --cached` (`merge --no-ff --no-commit`), plus unstaged and untracked files in the shared checkout (`gate.ps1:225-232`). Another chat's stray product edit forces full checks: the safe side.
- Trap: a plain gate on dev with no merge in progress (release step 2, `docs/dev-loop.md`) would see only stray `.coord` and `docs` files and skip. Rule: on the base branch without `MERGE_HEAD`, run full.
- Trap: `git diff --name-only` shows only the new name of a move, so moving a file out of `product/` would look loop-only. Use `--no-renames`.
- Trap: `Get-ChangedFiles` drops `.coord/`. The classifier needs the unfiltered list; an empty list means unknown, so full.
- CI: `-Ci` forces full. No workflow change.

## Proposal (not in scope)

Make self-test windows invisible (off screen) for app items. Product code; its own item. T30 notes an off-screen host gave unreliable results, so it needs a test.
