# T29-atlas-retry-builds-review: lens review of T29-atlas-retry-builds

Role: reviewer (fresh run, read-only for code). No product code in this item; it is tooling under `tools/`.
Branch: `chore/T29-atlas-retry-builds` (already checked out; never switch, merge, commit or edit any tracked file).
Tier: Medium

## Inputs
- Item card: `.coord/tasks/T29-atlas-retry-builds.md` (Request, Findings, Plan steps 1-8, Files, Approve)
- Implementer report: `.coord/reports/T29-atlas-retry-builds.md`
- Gate report: `.coord/reports/T29-atlas-retry-builds.gate.md` (GATE: PASS)
- Diff: `git diff 48a2371d...HEAD` (two commits: the cherry-picked T28 first-start fix and the T29 build)

## Do
Follow `.agents/skills/lens-review/SKILL.md` exactly, including the plan-bounds item. Offline only: no ports, servers or browser; never run `roadmap-serve.ps1`; never touch `tools/atlas/graph/` or `tools/atlas/cache/`. You may run `python -I tools/atlas/atlas_server.py --selftest` with TEMP and TMP set to a new folder under `build/T29-atlas-retry-builds-review`, then delete it.

Claude already ran the live checks on spare ports (fresh start, auto build on a missing map, Retry after a failed build, Live default, restart on a code change with Live kept off, `-Stop` with and without Roadmap running; live 47811/47813 untouched). Focus on what those checks cannot show:
- Restart in `Atlas.shutdown(restart=True)`: the new process is started before the old server socket closes. Python's `HTTPServer.allow_reuse_address` sets SO_REUSEADDR, which on Windows can let two sockets bind one port. Is a double listener possible, and should the spawn move after `server_close()`?
- Races between `request_build`, `stopping` and `run_builds` during shutdown; SSE threads on exit.
- `roadmap-serve.ps1`: any path where a default (no `-AtlasPort`) reaches 47813 other than `-Port 47811`; the self-restart argument line.
- `index.html`: `retryGraph`, `buildFailure` and `missingBuildRequested` flag logic; any loop of build requests.

## Write: `.coord/reports/T29-atlas-retry-builds-review.review.md`
In the format the skill gives. End with one verdict line: `VERDICT: accept`, `VERDICT: rework` or `VERDICT: ask-user`.
