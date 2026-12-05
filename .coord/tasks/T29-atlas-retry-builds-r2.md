# T29-atlas-retry-builds-r2: restart order, Stop during restart, spare-port proxy

Rework round of `T29-atlas-retry-builds` (`docs/loop.md`). Read the item card `.coord/tasks/T29-atlas-retry-builds.md` first: its Plan, Files, Contracts and "For Codex" section still apply unless this file says otherwise. The branch is checked out: never switch, merge or commit.

Tier: Medium (same as the card)
Role: terra, because three small, known fixes in two files with process timing; terra built round 1 in 3 minutes.

## Why this round
Codex review `.coord/reports/T29-atlas-retry-builds-review.review.md`, VERDICT: rework, three proven findings:
1. `atlas_server.py` `shutdown(restart=True)` spawns the new process before the old listener is shut down and closed; with `SO_REUSEADDR` on Windows both can listen on one port.
2. POST `/api/stop` during a restart's build wait returns at the `stopping` check, and the replacement still spawns after the build, so Stop leaves an atlas running.
3. `roadmap-serve.ps1` forwards `/atlas/` (including POST refresh and live) to `$AtlasPort`, default 47813, even when `$manageAtlas` is false, so a spare-port Roadmap can drive the live atlas.

## Change to the plan
None (fixes within Plan steps 4-6 and the For Codex port rule).
- Fix 1 and 2: keep a `restart` intent separate from `stopping`. The watcher sets restart intent and starts shutdown; an explicit stop clears restart intent (also while a restart waits on a build). `main()`'s cleanup, after `server_close()`, spawns the replacement only if restart intent is still set. Keep the bind retry.
- Fix 3: when `$manageAtlas` is false, `/atlas` and `/atlas/...` requests get a short 404 or 503 text response ("Work Atlas is not managed by this Roadmap port; pass -AtlasPort.") and are never forwarded.

## Files
- `tools/atlas/atlas_server.py`
- `tools/roadmap-serve.ps1`

## Done means
Offline checks only (no ports, servers or browser; never run `roadmap-serve.ps1`).
- Code shows: replacement spawn happens only after `server_close()`; a stop during a restart's build wait ends with no replacement; no `/atlas/` forward when `$manageAtlas` is false.
- `python -I tools/atlas/atlas_server.py --selftest` prints `PASS: atlas selftest` (set TEMP/TMP to a new folder under `build/T29-atlas-retry-builds-r2-check`; if Windows denies that folder, say so and do not retry more than once). PowerShell parse check clean. `pwsh -NoProfile -File tools/gate.ps1 -Task T29-atlas-retry-builds-r2 -Offline` passes.

Report: `.coord/reports/T29-atlas-retry-builds-r2.md`, in the card's report format (sections 2 Change list, 3 Behavior changes and 5 Plan deviations required).
