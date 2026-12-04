# T27-roadmap-work-atlas-r2

## 1 Summary
Roadmap exposes Work Atlas under `/atlas/` through an asynchronous streaming proxy. Offline implementation only; live behavior awaits the item chat's spare-port checks.

## 2 Change list
- `tools/roadmap-serve.ps1:6` | Configurable internal Atlas port and propagation to starts/restarts | r2 port.
- `tools/roadmap-serve.ps1:298` | Async proxy streams responses and forwards methods, bodies and headers; unavailable page | r2 forwarding and SSE.
- `tools/roadmap-serve.ps1:459` | POST allowlist, redirect and proxy routing | r2 routes.
- `tools/roadmap/index.html:214` | Relative Atlas link | r2 Roadmap header.
- `tools/atlas/index.html:96` | Roadmap back button | r2 Atlas header.
- `.claude/skills/roadmap/SKILL.md:9`, `docs/wiki/Roadmap-Portal.md:29` | Single site and stop note | r2 docs.

## 3 Behavior changes
Roadmap serves Atlas via `/atlas/`; `/atlas` redirects there. The proxy copies upstream status, content type and cache policy and streams event bytes asynchronously. Atlas remains a separate internal process, including after Roadmap `-Stop`; test ports do not auto-start it. Atlas port defaults to 47813 and is configurable with `-AtlasPort`. When unavailable the proxy returns a 503 starting page. These behaviors need live verification.

## 4 Out-of-scope files
None intentionally edited. `atlas_server.py` already accepts a port argument and was unchanged; `reuse-alloc.js` was unchanged.

## 5 Plan deviations
None in implementation. Atlas selftest could not complete due to sandbox temporary-directory permissions; a temporary directory in the system temp folder was left inaccessible by that failure.

## 6 Contracts
No contract changes specified for this tooling rework.

## 7 Lens review
Not run: the approved brief specifies one Codex run and the original plan reserves a separate reviewer for a user request.

## 8 Checks run
- PowerShell parser: PASS; embedded proxy C# compilation: PASS.
- `python -I tools/atlas/atlas_server.py --selftest`: blocked by sandbox permission denied writing and cleaning its temporary directory.
- `git diff --check`: PASS.
- Offline gate: PASS (build, selftest, seam, tokens, contract, scope, loop lint, size, cleanup); existing budget warnings for lessons and the original card.
- Atlas page diff against HEAD (only the back button):

```text
 tools/atlas/index.html | 2 +-
 1 file changed, 1 insertion(+), 1 deletion(-)
```

```diff
diff --git a/tools/atlas/index.html b/tools/atlas/index.html
index 0869487c..24d41147 100644
--- a/tools/atlas/index.html
+++ b/tools/atlas/index.html
@@ -96 +96 @@ body.atlas-live .atlas-tools{width:auto}
-<div class="atlas-leading"><a href="index.html" class="header-title"><span class="brand-mark"><i data-lucide="git-fork"></i></span>Work Atlas</a><div class="lane-search"><label class="input input-md text-[13px] leading-5 gap-2"><i data-lucide="search"></i><input id="lane-search" type="search" placeholder="Find lanes Â· this range" aria-label="Find a lane by name, in selected dates" autocomplete="off" role="combobox" aria-expanded="false" aria-controls="lane-options" aria-autocomplete="list" data-needs-data disabled><kbd class="kbd kbd-xs">/</kbd></label><div id="lane-results" class="dropdown-content bg-base-200 rounded-box" hidden><ul id="lane-options" class="menu" role="listbox"></ul><button id="search-all-dates" type="button" class="btn btn-sm btn-ghost" hidden>Search all dates</button></div><span id="search-status" class="sr-only" role="status"></span></div></div>
+<div class="atlas-leading"><a href="../" class="btn btn-ghost btn-sm"><i data-lucide="arrow-left"></i> Roadmap</a><a href="index.html" class="header-title"><span class="brand-mark"><i data-lucide="git-fork"></i></span>Work Atlas</a><div class="lane-search"><label class="input input-md text-[13px] leading-5 gap-2"><i data-lucide="search"></i><input id="lane-search" type="search" placeholder="Find lanes Â· this range" aria-label="Find a lane by name, in selected dates" autocomplete="off" role="combobox" aria-expanded="false" aria-controls="lane-options" aria-autocomplete="list" data-needs-data disabled><kbd class="kbd kbd-xs">/</kbd></label><div id="lane-results" class="dropdown-content bg-base-200 rounded-box" hidden><ul id="lane-options" class="menu" role="listbox"></ul><button id="search-all-dates" type="button" class="btn btn-sm btn-ghost" hidden>Search all dates</button></div><span id="search-status" class="sr-only" role="status"></span></div></div>
```

## 9 Hand checks for the user
The item chat should use Roadmap port 47822 and a separate internal Atlas test port: follow both navigation links, exercise Refresh and Live, confirm an SSE event arrives, and confirm Roadmap responds while the stream is open. Confirm the unavailable page with Atlas stopped. Do not use port 47811 for testing.

## Item chat follow-up (Claude, 2026-12-04)
- One-line fix by the item chat (manager one-line rule): the proxy did not forward Content-Length on POST, so the Python server read an empty body and `api/live` answered "on must be true or false". `roadmap-serve.ps1` now sets the request content length from the incoming request.
- Live checks (Roadmap 47822, internal Atlas 47823): `/atlas` 302 to `/atlas/`; Atlas down gives the 503 starting page; page, script and map 200 through the proxy, `/atlas/model.py` 404; Roadmap answers in 5 ms while an SSE stream is open; Refresh through the proxy streams building then a new version; Live on plus a file change streams a rebuild; browser: Roadmap link opens `/atlas/`, page buttons Live (on, off) and Refresh ("Last refreshed just now") work, back button returns to Roadmap.
- Selftest outside the sandbox: see the card's Check.
