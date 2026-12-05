# T29-atlas-retry-builds: Roadmap and Work Atlas are always up to date and live on launch (absorbs T28-atlas-first-build)

Item card (`docs/loop.md`). Side task (T fast lane).

Tier: Medium · docs-tools (confirmed at Findings: two processes start, stop and restart each other; restart timing and port handover)
State: accepted
Branch: `chore/T29-atlas-retry-builds` in `.claude/worktrees/chore/T29-atlas-retry-builds` (created at Approve)
Overrides: none
Director: Roadmap Hub 2 · LPv6.0.0 · roadmap
Absorbs: T28-atlas-first-build (folded in at the user's word, 2026-12-04; its Findings and Plan stay on its card and are reused here)

## Children
None.

## Request
User, 2026-12-04, while checking T28-atlas-first-build: "why cant we have a button or automation in workatlas to trigger it" (the graph build). Claude answered: the toolbar Refresh and Live already rebuild; the gap is the error box. Its Retry button only reloads graph/map.json, so with the map missing and no build running it never builds. Director's follow-up: "make it a follow-up card".

User, 2026-12-04, in Roadmap Hub 2: "What other quirks are there in roadmap? Simply put, both Roadmap and Work atlas are intended to be used by me only, and i prefer it that when i launch it, both views are always up to date, and live." Then, on the director's quirk list: "merge in T28, start T29 after planning out how you'll fix all this".

Director notes (not the user's words): the director's quirk list and fix plan.
- Goal: one launch (`/roadmap`, `tools/roadmap-serve.ps1 -Background -Open`) gives a current, live Roadmap AND a current, live Work Atlas with no clicks. Roadmap itself is already live (polls /data every 3 s; fingerprint covers STATUS, pending, archive, cards, usage, git).
- In scope (quirk numbers from the director's list):
  1. First start builds: when `tools/atlas/graph/map.json` is missing the atlas server builds before or while serving (T28 plan step 1, `.coord/tasks/T28-atlas-first-build.md`).
  2. Page never stuck: on a missing map while building, show the existing-style "Building graph…" line, then load the graph when the build ends (T28 plan step 2: `loadGraph`, `applyLiveStatus`, `liveReload`); Retry in the error box requests a build (POST `api/refresh`) when the map is missing and no build runs; a failed build keeps the error with its reason.
  3. Live on by default: a fresh start (no `cache/live.json`) is Live on. The user's own toggle is still remembered.
  4. Atlas picks up its own code changes: after a merge the atlas server must not keep running old code (Roadmap already restarts itself when `roadmap-serve.ps1` changes). Item chat picks how (self-restart, or roadmap-serve restarts it on a code stamp mismatch).
  5. Roadmap `-Stop` also stops the atlas it started.
- Out of scope, logged as separate rows: slow full rebuilds (~45 s per change with Live on; needs incremental build), start at Windows login (a system setting; asked separately), `-Stop` on a foreground server (`roadmap-serve-stop-foreground`).
- Page design stays as is (user called the atlas "perfect"); no layout or colour changes.
- Rules: never test on 47811 or 47813, never stop the live servers without asking, never delete the live map.json, never commit map.json, cache or transcripts; Chrome launched from code gets `--disable-features=AutofillAiWalletPrivatePasses,AutofillAmbientAutofill`.
- Codex approval rule (user, 2026-12-04): before ANY Codex or helper run, ask the user to approve the exact model and effort with a cost estimate.

## Findings
Scout by the item chat (code read in full: `atlas_server.py`, `index.html` load and live paths, `roadmap-serve.ps1` start and stop). T28's Findings stand; this adds what T28 did not cover. No separate Codex audit, to keep Codex runs few (user's rule, 2026-12-04).

- Quirks 1-2 (first build, building line): already built, gated and checked on its branch. Commit 9dcbf198 on `chore/T28-atlas-first-build` (server builds when map.json is missing; page shows "Building graph..." and loads when the build ends; failed build shows its reason). Checked on spare port 47823. Not on dev.
- Quirk 2 gap (Retry): the error box's Retry is `onclick=loadGraph`. With T28, a 404 while not building and with no `lastError` still throws "HTTP 404", and Retry only fetches again. Nothing POSTs `api/refresh`, so a map deleted while the server runs (the watcher ignores `graph/`) stays an error forever.
- Quirk 3 (Live default): `Atlas.load_live()` returns False when `cache/live.json` is missing. The main checkout's `tools/atlas/cache/live.json` already says `{"on": true}`, so the live launch is unaffected; only fresh checkouts start off.
- Quirk 4 (code pickup): `atlas_server.py` imports `model` and `rebuild` once and never re-reads them. Roadmap restarts itself on its own script stamp (`roadmap-serve.ps1` loop), but it starts the atlas only from the launcher, and only when the atlas health check fails, so after a merge the old atlas keeps running old build code. `index.html` and `reuse-alloc.js` are read from disk per request, so they need no restart; an open tab keeps its old script until reloaded (out of scope).
- Quirk 5 (`-Stop`): the `-Stop` branch stops only Roadmap (GET `/stop`, wait on its pid) and exits early when no Roadmap runs. The atlas has no stop route. The wiki and the roadmap skill both say "Stop the Atlas Python process separately".
- Test blocker: the atlas start block runs only when `-Port` is 47811. A Roadmap started on a spare port never starts an atlas, and `-AtlasPort` defaults to 47813, so a test `-Stop` without `-AtlasPort` would hit the live atlas.
- Writes: `rebuild()` writes `map.tmp` then replaces, so a restart that waits for `building` to clear never leaves a half map.

## Plan
Tier: Medium (confirmed). Branch `chore/T29-atlas-retry-builds` from dev; first tidy commit is a cherry-pick of T28's code commit 9dcbf198 (not its report commit). The T28 branch and worktree stay as they are for the director (its worktree holds two inaccessible temp folders from the Codex sandbox).

1. Quirks 1-2 base: cherry-pick 9dcbf198 (Claude, before the Codex run).
2. Retry and "no clicks" (`tools/atlas/index.html`, `loadGraph` and the error box only):
   - On a 404 with the server not building and no `lastError`, POST `api/refresh` once and show the existing building line (the T28 path then loads the graph).
   - Retry: when the last failure was a missing map or a failed build and the server is not building, POST `api/refresh` before `loadGraph`. Same button text and look.
3. Live default (`tools/atlas/atlas_server.py`): a missing `cache/live.json` means Live on; a saved `{"on": false}` stays off; an unreadable file stays off.
4. Code pickup (`atlas_server.py`): at start, stamp `atlas_server.py`, `model.py`, `rebuild.py` (size + mtime). In `watch()`, check the stamp every poll before the `if not self.live` skip. On change, wait until not building, then shut down (shared with stop: set `stopping`, close the server), start a new hidden `python -I atlas_server.py <port>` and exit. `main()` retries the bind for up to ~10 s so the new process can take the port. Status gains `pid`.
5. Stop route (`atlas_server.py`): POST `/api/stop` answers `{"stopping": true}` and runs the same shutdown. Not reachable through the Roadmap proxy (its POST list stays refresh and live).
6. `-Stop` (`tools/roadmap-serve.ps1`):
   - Start rule: start the atlas when `-Port` is 47811 or `-AtlasPort` was passed (so tests on spare ports work and never touch 47813).
   - `-Stop` stops Roadmap as today, then, by the same rule, checks `http://127.0.0.1:<AtlasPort>/api/status` (app `antinotepad-atlas`, matching port), POSTs `/api/stop` and waits on its pid. It also stops the atlas when no Roadmap runs. Messages say which stopped.
7. Docs: drop "Stop the Atlas Python process separately" from `docs/wiki/Roadmap-Portal.md` and `.claude/skills/roadmap/SKILL.md`; say `-Stop` stops both.
8. Selftest: `--selftest` also checks that a missing live file means on and an `{"on": false}` file means off (temp files).

Build: one Codex run (steps 2-8). Brief's Report step names the sections Change list, Behavior changes, Plan deviations. Codex runs offline checks only (selftest, gate); no ports, servers or browsers.

Check (only gates I will run; never 47811/47813, which are checked healthy with the same pid before and after):
- Gate: `tools/gate.ps1` for round T29-atlas-retry-builds.
- Selftest: `python -I tools/atlas/atlas_server.py --selftest` with TEMP set to a scratch folder.
- Fresh start: the T29 worktree has no `graph/` and no `cache/live.json`. `roadmap-serve.ps1 -Port 47825 -AtlasPort 47826 -Background` from the worktree. `/api/status` on 47826 shows building, then version 1; `/atlas/index.html` through 47825 in headless Chrome (`--disable-features=AutofillAiWalletPrivatePasses,AutofillAmbientAutofill`) shows the building line, then the graph.
- Live default: same fresh status shows `live: true`. POST `api/live {"on": false}`, restart via the code-pickup step, status still `live: false`; set it back on.
- Retry: delete the worktree's own `tools/atlas/graph/map.json` (never the main checkout's) while 47826 runs, reload: the page requests a build by itself and loads the graph. Then a failed-build case is not forced; Retry's POST is checked in the page's network log.
- Code pickup: touch `tools/atlas/rebuild.py` in the worktree; within ~10 s status on 47826 shows a new pid, same port, Live state kept.
- `-Stop`: `roadmap-serve.ps1 -Stop -Port 47825 -AtlasPort 47826`; both ports stop answering; 47811 and 47813 still healthy with their old pids.
- Codex review (Medium): one read-only `reviewer` run on the diff.
- Hand test by the user: open Roadmap after merge; Work Atlas loads live with no clicks.

Out of scope (rows exist): incremental build, start at Windows login, `-Stop` on a foreground server, reloading an open atlas tab when its page code changes.

## Files
- `tools/atlas/atlas_server.py` (first-start build from T28; Live default; code-stamp restart; `/api/stop`; bind retry; status pid; selftest)
- `tools/atlas/index.html` (T28 load path; auto refresh on missing map; Retry builds)
- `tools/roadmap-serve.ps1` (atlas start rule; `-Stop` stops the atlas)
- `docs/wiki/Roadmap-Portal.md` (stop text)
- `.claude/skills/roadmap/SKILL.md` (stop text)
- `.coord/tasks/T29-atlas-retry-builds.md`, `.coord/reports/T29-atlas-retry-builds.md`

## Contracts
None (tooling).

## Approve
- User, 2026-12-04: "Approve terra medium" (Plan steps 1-8 and the Check list as written; build on terra, gpt-6.1-terra medium; one Codex `reviewer` run, gpt-6.1-sol medium, at Check).
- Worktree created at Approve: `.claude/worktrees/chore/T29-atlas-retry-builds` on `chore/T29-atlas-retry-builds` from dev 48a2371d. Plan step 1 done: T28 commit 9dcbf198 cherry-picked as 0a6dec4c.

## For Codex
Role: terra (`docs/agents.md`), because it is a normal fix across three files with some process timing, and terra did the T28 base in 2 minutes. The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- Build exactly Plan steps 2-8 for the Files above; step 1 is already committed. No drive-by changes; atlas page layout, colours and text of existing controls stay as they are. If the Findings are wrong, stop and report that.
- Python: keep the standard library only. The restart and `/api/stop` share one shutdown path; the restart waits while `building` is true; the new process is started hidden (Windows `CREATE_NO_WINDOW`) with the same interpreter, `-I`, script and port; `main()` retries the bind for about 10 s.
- PowerShell: never let any default path reach port 47811 or 47813 except the existing live start rule (`-Port` 47811). `-Stop` checks the atlas health reply (app `antinotepad-atlas`, matching port) before POSTing `/api/stop`.
- Offline checks only: no ports, servers or browser; never run `roadmap-serve.ps1` without `-Port`. Never touch `tools/atlas/graph/` or `tools/atlas/cache/`. Never edit `.coord/STATUS.md`, `.coord/pending.md` or this card.
- Selftest: set `TEMP` and `TMP` to a new folder under `build/T29-atlas-retry-builds-check` first (last run hit a PermissionError in the default temp dir), run `python -I tools/atlas/atlas_server.py --selftest`, then delete that folder. PowerShell parse check: `pwsh -NoProfile -Command "$null = [System.Management.Automation.Language.Parser]::ParseFile('tools/roadmap-serve.ps1', [ref]$null, [ref]$e); $e"` prints nothing. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task T29-atlas-retry-builds -Offline`.
- Done means: Plan steps 2-8 built; selftest prints `PASS: atlas selftest` with the new Live-default checks; parse check clean; gate passes.

Report `.coord/reports/T29-atlas-retry-builds.md`, short, with exactly these sections: 1 Summary; 2 Change list (`file:lines | what | Plan step`); 3 Behavior changes (start, stop, restart, defaults; "None" only if true); 4 Out-of-scope files; 5 Plan deviations ("None" if none); 6 Contracts (None, tooling); 7 Lens review; 8 Checks run (commands and results); 9 Hand checks for the user. Sections 2, 3 and 5 are required; the last report missed them.

## Check
Round 1 (build e7fba068, terra 172 s):
- Gate (offline): GATE: PASS. Selftest: PASS with TEMP in the session scratch folder (Codex's sandbox could not write its temp dir again).
- Spare ports 47825/47826 from the worktree, run by Claude: fresh start built (live true); deleted worktree map, reload: page requested a build itself and loaded; forced failed build (map.tmp folder): error with the PermissionError reason, Retry after clearing showed "Building graph..." then the graph; Live off then touched rebuild.py: new pid in ~2 s, same port, live still false, single listener, open page followed; `-Stop -Port 47825 -AtlasPort 47826` stopped both, and stopped the atlas alone when Roadmap was not running. Live 47811 (pid 65680) and 47813 (pid 36152) unchanged before and after.
- Codex review (Sol medium): VERDICT: rework, 3 findings (restart spawns before the old listener closes; Stop during a restart's build wait still spawns a replacement; spare-port Roadmap still proxies /atlas/ to 47813). All three accepted. Round brief `.coord/tasks/T29-atlas-retry-builds-r2.md`.

Round 2 (terra medium, user 2026-12-04 "Run terra medium"):
- Gate (offline, round r2): GATE: PASS (Scope: 5 files allowed). Selftest PASS (session scratch TEMP; Codex's sandbox temp dir was denied again).
- Spare ports: touching model.py restarted 47826 with one listener (new pid, old pid gone). Roadmap on 47827 without -AtlasPort: GET /atlas/api/status, /atlas/ and POST /atlas/api/refresh and /atlas/api/live all 503; live 47813 still Live on. `-Stop` on 47825/47826 and 47827 stopped only those. Live 47811 (pid 65680) and 47813 (pid 36152) unchanged.
- Stop during a restart's build wait: covered by Codex's thread-controlled offline probe (r2 report); builds take ~1.5 s here, so not raced live.
- Codex review of r2: skipped on the user's word, 2026-12-04: "Skip review". merge-preflight flags it (no r2 review file); director override at merge.
- Verdict: accepted.
- Bounds: within plan. Misses: restart order and proxy isolation found at Codex review; cause: brief named close-before-spawn only in the Plan, not in Done means; caught by review; lesson: put ordering promises in Done means.

## Hand test
- Fresh worktree copy on spare ports 47825/47826 (no graph, no live.json), opened at http://localhost:47825/atlas/. User, 2026-12-04: "Looks good".
- After merge: the live atlas on 47813 still runs pre-T29 code, so restart once (Roadmap `-Stop`, then `/roadmap`); later code changes restart it by themselves.
