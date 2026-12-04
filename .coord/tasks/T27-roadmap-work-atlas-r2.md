# T27-roadmap-work-atlas-r2: one port, one site (Roadmap home, Work Atlas under /atlas/)

Rework round of `T27-roadmap-work-atlas` (`docs/loop.md`). Read the item card `.coord/tasks/T27-roadmap-work-atlas.md` first: its Plan, Files,
Contracts and "For Codex" section still apply unless this file says otherwise.

Tier: Medium (same as the card)
Role: terra, because it is a streaming reverse proxy in roadmap-serve.ps1 plus small page edits across a few files

## Why this round
Hand test, user, 2026-12-04: "I was hoping it would be one port, one site with Roadmap / Workatlas button at the top to switch back and forth, or Roadmap as home, with Work atlas having a bcak button." "Did not want to use two ports" / "one port should be sufficient".
Cause: plan (the Plan chose a second public port, 47813).

## Change to the plan
After:
- The user opens only `http://localhost:47811/`. Roadmap is home. `http://localhost:47811/atlas/` is the Work Atlas.
- `roadmap-serve.ps1` forwards every `/atlas/...` request to the atlas Python server on `127.0.0.1:47813`, which becomes internal only (no doc or link names it to the user). `/atlas` redirects to `/atlas/`.
  - Plain requests (GET page, script, `graph/map.json`, `api/status`; POST `api/refresh`, `api/live` with their JSON body): forward method, body and Content-Type; copy status, Content-Type and Cache-Control back.
  - `api/events` (SSE) streams: handle it off the main request loop (a runspace or a .NET task) so Roadmap keeps answering while a stream is open; copy the upstream stream to the response with flushes as bytes arrive; end cleanly when either side closes. Allow POST only for `/atlas/api/refresh` and `/atlas/api/live` (besides `/prefs`).
  - Atlas not answering: `/atlas/` returns a short 503 page saying the Work Atlas is starting, with a link back to Roadmap; roadmap-serve's existing start-if-missing step stays.
- Roadmap header link "Work Atlas" points to `/atlas/` (plain relative link; drop the port-building script line).
- Work Atlas page: one "Roadmap" back button at the left of its top bar, before the "Work Atlas" title, linking to `../` (styled like the bar's existing ghost buttons, Lucide `arrow-left` icon). No other change to `tools/atlas/index.html`; `reuse-alloc.js` stays byte-identical.
- Docs (roadmap skill, Roadmap-Portal wiki): one site on 47811, Atlas at `/atlas/`; drop the "opens port 47813" wording. Keep the note that `-Stop` leaves the Atlas process running.
Must not change: Roadmap's existing routes, data, prefs, health, stop and restart behavior; the atlas server's API and allowlist.

UI checks (Claude, after the run, on spare port 47822 with the atlas on an internal test port; never 47811): Roadmap link opens `/atlas/`; back button returns; Refresh and Live through the proxy (SSE event arrives through 47822); Roadmap keeps answering while an SSE stream is open.

## Approve
User, 2026-12-04, in the item chat: "Approve r2 terra medium" (this plan; one Codex terra run, gpt-6.1-terra medium).

## Files
- `tools/roadmap-serve.ps1`
- `tools/roadmap/index.html`
- `tools/atlas/index.html`
- `tools/atlas/atlas_server.py`
- `.claude/skills/roadmap/SKILL.md`
- `docs/wiki/Roadmap-Portal.md`
- `.coord/tasks/T27-roadmap-work-atlas-r2.md`
- `.coord/reports/T27-roadmap-work-atlas-r2.md`

`atlas_server.py` may change only if the proxy needs it (for example an internal-port argument for the test); say why in the report.
The atlas port roadmap-serve forwards to comes from one variable in roadmap-serve.ps1 (default 47813) and an optional `-AtlasPort` parameter, so Claude can test on spare ports.

## Done means
Offline checks only (`docs/agents.md`, "What Codex can and cannot check"). Do not bind ports or start servers.
- `tools/atlas/index.html` differs from the previous commit only by the back button (show the `git diff --stat` and the hunk in the report).
- `roadmap-serve.ps1` parses (`[System.Management.Automation.Language.Parser]::ParseFile` with no errors) and has the `/atlas/` forward, the SSE stream path off the main loop, the 503 page, the `/atlas` redirect, the POST allowlist and `-AtlasPort`.
- `python -I tools/atlas/atlas_server.py --selftest` still passes if you can run it (the sandbox may block temp folders; then say so).
- `pwsh -NoProfile -File tools/gate.ps1 -Task T27-roadmap-work-atlas-r2 -Offline` passes.

Report: `.coord/reports/T27-roadmap-work-atlas-r2.md`, in the card's report format.
