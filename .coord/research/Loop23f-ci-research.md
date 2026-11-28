# Loop23f-ci-research: what CI adds over `tools/gate.ps1`

Research only, read 2026-11-27. No workflow or tracked file was edited.

## Summary
1. CI adds little we lack today. The gate steps are all offline file checks plus a build and selftest, and CI would run the same script (`gate.yml` already calls `tools/gate.ps1 -Ci`).
2. What CI does add: a clean-machine build, drift detection (local vs remote), and a second place that records results.
3. Cost is about $0. The repo is already public (`gh api`, 2026-11-27) and standard runners are free for public repos ([billing doc](https://docs.github.com/en/billing/concepts/product-billing/github-actions)).
4. Release-on-tag CI already exists and works: `release.yml` packages, selftests the staged exe and publishes; v0.7.2 ran green in 1m55s (`gh run list`).
5. Recommendation: keep it informational. Dispatch the existing `gate` workflow once (it has never run), then add a push-to-`dev` trigger that can only warn.

## What local gate checks (`tools/gate.ps1`)
Build (Debug, zero warnings), Selftest, Seam, Tokens, Contract, Format (changed lines), Scope (vs the brief's Files list), LoopLint, Size; Survival with `-Umbrella` (`tools/gate.ps1:267-609`). With `-Ci`: Format is skipped, Scope only warns, LoopLint always runs (`gate.ps1:371-372, 442, 569`). Scope needs an item brief, so in CI it is noise.

## (a) What CI catches that the local gate cannot
| Gap | Real or small? | Evidence |
|---|---|---|
| Clean-machine build (no leftover `obj`, no local SDK or env vars) | Real, small. This machine has the installed copy, dev slots and env vars; gate strips three of them (`gate.ps1:288`) but not all machine state | gate.ps1:288 |
| Local vs remote drift (unpushed or dirty files, a path-dependent script) | Real. Gate marks `-dirty` heads; CI tests only what was pushed | gate.ps1:43-47 |
| Release zip and tag checks | Already covered by `release.yml` (tag must equal stamped version, zip built, staged exe selftested) | release.yml:19-30, package-release.ps1:9-11 |
| Secrets scan | Already on: secret scanning and push protection are enabled; Dependabot security updates are disabled | `gh api repos/NeelAPatel/AntiNotepad`, 2026-11-27 |
| Dependency check (T19-style: outdated or vulnerable packages) | Real gap. Only two packages (Avalonia 12.1.4, `product/AntiNotepad/AntiNotepad.csproj:48-49`). A `dotnet list package --vulnerable` step or Dependabot would cover it. I found no T19 card in `.coord` (see Unverified) | csproj |
| Multiple OS or .NET versions | Not useful. The app is Windows-only, `net10.0-windows10.0.19041.0` (csproj:5) | csproj |
| Installer build | No installer exists; the first release is a portable zip (memory `no-dev-commits-without-permission`) | package-release.ps1 |
| Flaky selftest | CI does not fix it; it would only show it more often. A34 failed once, passed on retry (`.coord/lessons.md:39`); T20 saw a one-off `index.json.tmp` lock (`.coord/tasks/T20-install-selftest-root.md:42`) | lessons.md |

## (b) Cost
- **Money:** free on public repos for standard runners ([billing](https://docs.github.com/en/billing/concepts/product-billing/github-actions)). If the repo went private again: Free plan gives $12 a month; Windows 2-core is $0.010 a minute, so about 1,200 minutes (derived, same page).
- **Time:** release run 1m55s including a self-contained publish (`gh run list`). A gate run is likely 2 to 4 minutes (guess, no gate run exists).
- **Runner:** public-repo Windows runners get 4 vCPU, 16 GB ([runners](https://docs.github.com/en/actions/reference/runners/github-hosted-runners)).
- **Secrets:** none needed. `gate.yml` has `contents: read` only; `release.yml` uses the built-in token.
- **Maintenance:** the three pinned actions in `gate.yml` and `release.yml` (checkout, setup-dotnet, upload-artifact) need occasional bumps; Dependabot for `github-actions` could do it.
- **Flakiness:** the selftest already ran green on a runner in the release workflow. Flakes will show up as red runs; cure is rerun, not a rule.
- **Limits:** a `schedule` trigger is disabled after 60 days of repo inactivity and can run late ([events](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows), from a summary). `[skip ci]` in a commit message skips push runs ([skip doc](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/skip-workflow-runs)).

## (c) Options
Sketches are a few lines, not files.

| Option | What runs | When | Blocks? | Cost | Catches that local gate misses |
|---|---|---|---|---|---|
| 1. Keep manual (today) | `gate.yml`, `workflow_dispatch` | User clicks Run | No | $0, never used yet | Same as the others, but only when someone remembers |
| 2. Push to `dev`, warn only | `gate.ps1 -Ci` + artifact | Each director merge to `dev` (one per item) | No. A red run blocks nothing: `main` has no branch protection (`gh api .../branches/main/protection` = 404) | $0; about 1 run per item | Clean build, drift, a merge that broke what the item branch passed |
| 3. Pull request | Same | PR open or update | Only if made a required check | $0 | Same as 2, earlier; but we have no PRs. See `Loop23g-pr-roadmap-research` |
| 4. Nightly | Same, plus `dotnet list package --vulnerable` | Cron | No | $0 | Dependency rot and flake rate over time; late or disabled after 60 quiet days |
| 5. Release on tags (exists) | `release.yml` | `v*.*.*` tag | Fails the release | $0 | Zip and tag mismatch, selftest on clean machine |

Sketch, option 2:
```yaml
on:
  push: { branches: [dev], paths-ignore: ['.coord/**', 'docs/**'] }
  workflow_dispatch:
concurrency: { group: gate-${{ github.ref }}, cancel-in-progress: true }
# same steps as gate.yml: checkout (fetch-depth 0), setup-dotnet 10.0.x, pwsh tools/gate.ps1 -Ci, upload report
```
Sketch, option 4: add `schedule: [{ cron: '17 5 * * *' }]` and a step `dotnet list product/AntiNotepad package --vulnerable --include-transitive`.

## (d) Fit with our rules
- **Codex offline:** unaffected. CI runs on GitHub, not in Codex; Codex still runs only `gate.ps1 -Offline` locally (`AGENTS.md` roles line, gate.ps1:269-272).
- **Directors merge:** the push to `dev` happens at the director's merge, so the run is the director's check afterwards, not a gate before. If it is red, the director decides; nothing auto-reverts.
- **Flexibility:** a push-triggered workflow only turns the commit red. It becomes blocking only if someone adds branch protection or a required check. We recommend not doing that without the user's say.
- **Item reports:** `.coord/reports/*.gate.md` stay the local record; the CI artifact (`ci.gate.md`) is a second copy.
- **Public repo:** run logs are public. The gate prints only paths and summaries; no personal data was seen in `gate.ps1` output code (not audited against real logs).

## Recommendation
Smallest first step: click **Run workflow** on the existing `gate` workflow once on `dev` (no file change) and record result and duration. If green and under about 5 minutes, add the option 2 trigger as a one-line change in a later item (a `Loop23`-numbered child or a `T` item), plus a nightly dependency check only if the user wants T19. Do not make any CI check required.

## Open questions for the user
1. Should a red CI run ever block (branch protection on `main`), or stay information only? Recommended: information only.
2. Is a run per item merge on `dev` wanted, or only a nightly and on tags?
3. Add Dependabot (Actions versions, NuGet) now that the repo is public? Security updates are disabled today.

## Unverified
- `gate.yml` has never run (`gh run list --workflow gate` was empty), so `-Ci` mode on a runner is untested, including whether `-Ci` leaves a `ci.gate.md` where the upload step looks.
- Whether the .NET 10 SDK is preinstalled on `windows-latest` (the runner doc does not say; `setup-dotnet` handles it either way). Image readme not read.
- The T19 dependency-check idea: no card found under `.coord`; I used the idea as described in the brief.
- Whether `continue-on-error` or a red job affects required checks: the docs read do not say. Moot while no checks are required.
- `schedule` and fork-PR behavior come from a model summary of a truncated page.
- Windows runner rate ($0.010 a minute) is from the billing page as read today; other doc versions differ ([search result](https://docs.github.com/en/billing/reference/actions-runner-pricing) showed $0.016 elsewhere).
- Gate run time of 2 to 4 minutes is a guess; no Codex scout was used (about 5 files, below the handoff floor).

Sources, read 2026-11-27: billing page above; runners page above; events page above; skip page above; `gh api` on NeelAPatel/AntiNotepad.
