# T27-roadmap-work-atlas: make the Work Atlas an official part of Roadmap, linked from the roadmap page

Item card (`docs/loop.md`).

Tier: Medium · docs-tools (set at Findings; new server code and a data builder reading transcripts and git)
State: accepted
Branch: `chore/T27-roadmap-work-atlas` in `.claude/worktrees/chore/T27-roadmap-work-atlas` (created at Approve)
Overrides: none
Director: Roadmap Hub 2 · LPv6.0.0 · roadmap

## Children
None.

## Request
User, 2026-12-04 (relayed first by the "Item swim lanes: project hand-over" chat: merge the Work Atlas with Roadmap, "so launching Roadmap lets me access both the roadmap and the work atlas"), then in Roadmap Hub 2:
"Yes Work Atlas is going to be part of Roadmap now as an official thing so the files need to be copied over, tested, and ensure that both the workatlas and its live monitoring work as part of the Roadmap product.

Roadmap will simply have a link at the top somewhere to navigate to Work Atlas"

Director notes (not the user's words; from the hand-over chat):
- Source (scratch git repo, never pushed): `C:\Users\Neel\AppData\Local\Claude-Data\claude_pzs8sxrjxfjjc\side-session-notes\local_fdc34f74-a5e0-4f81-8dcc-558ec877a463\item-tree`. Resume notes: `spike-ui/HANDOVER-atlas.md`.
  - Page: `spike-ui/index.html` (self-contained; daisyUI 5, Tailwind 4, Lucide, motion.dev from CDNs) + `spike-ui/reuse-alloc.js`.
  - Data: `spike-ui/graph/map.json` (git-ignored, ~3 MB; generated, must stay ignored in AntiNotepad too).
  - Builder: `v3-opusastra/model.py` (`build()` reads AntiNotepad Claude transcripts and git), `v3-opusastra/rebuild.py` (writes map.json).
  - Server: `v3-opusastra/atlas_server.py`, stdlib only, 127.0.0.1:47866; POST /api/refresh, POST /api/live (file watcher), GET /api/events (SSE). Running now in a minimized window; tailnet http://neoryzen.duckbill-wyvern.ts.net:47866/index.html (tailscale serve --http, tailnet only).
- The user called the page "perfect": copy it, do not redesign it. Only change paths/config needed to run from the repo.
- Roadmap gets a link at the top to the Work Atlas. Live monitoring (Refresh button, Live toggle, SSE) must work from the repo copy.
- Rules: never use port 47811 for tests (spare 4782x); never touch the installed copy. No tailnet requirement for this item (user, 2026-12-04). Do not stop the user's running 47866 server without asking. Never commit transcripts or map.json; check the copied files for secrets or personal paths before committing.
- Codex approval rule (user, 2026-12-04): before ANY Codex or helper run, ask the user to approve the exact model and effort (main thread and sub-agents) with a cost estimate.

## Findings
Tier: Medium (new Python server and data builder in tools; touches roadmap-serve.ps1 start path; no product code).

Source (scratch repo HEAD `d950af7`, clean for the files below; only untracked FIX notes): `spike-ui/index.html` (676 lines, 295 KB), `spike-ui/reuse-alloc.js`, `v3-opusastra/model.py`, `v3-opusastra/rebuild.py`, `v3-opusastra/atlas_server.py`. Skip `v3-opusastra/server.py` (old server) and every chain/brief/log file.

1. Page: self-contained; loads CDN libs (Tailwind 4, daisyUI 5, d3 7.9, Lucide, `motion@latest` unpinned; left as is, copy not redesign). Fetches `graph/map.json` and `api/status|events|refresh|live` by relative URL, so it runs unchanged under any server root. No personal strings (grep for name/email: 0).
2. Server: Python stdlib, binds 127.0.0.1, port arg (default 47866). Serves the whole folder with `SimpleHTTPRequestHandler`: copied as is, it would also serve the `.py` files and `cache/transcripts.json` to anyone who can reach the port. Needs an allowlist (index.html, reuse-alloc.js, graph/map.json, api/*).
3. Personal and fixed paths: `model.py` `REPO = F:/LocalVSProj/...` and `DESK = ~/AppData/Local/Claude-Data/claude_pzs8sxrjxfjjc` (account id); `rebuild.py` hardcodes REPO again. Transcript glob `*AntiQuickPad*` is tied to the folder name.
4. Worktree trap: `watched_files()` reads `REPO/.git/HEAD` and walks `.git/refs`. In a worktree `.git` is a file, so Live would miss git changes. Fix: resolve the git common dir (`git rev-parse --git-common-dir`, as roadmap-serve.ps1 already does for prefs) and point REPO/COORD at the main checkout.
5. Generated files: `graph/map.json` (~3 MB), `cache/transcripts.json` (transcript-derived), `cache/live.json`, `__pycache__/`. All must be git-ignored. `.claude/atlas/` is already ignored but belongs to the Conversation Atlas skill; do not reuse it.
6. Roadmap server: PowerShell HttpListener, GET-only (plus POST /prefs), no streaming. Proxying SSE through it is not worth it; the atlas keeps its own server.
7. Ports: 47811 roadmap, 47812 playground, 47864 and 47866 the user's scratch servers (47866 stays running, untouched), 47890 umbrella mock. 47813 is free in docs, tools and netstat.
8. Tailnet: dropped from scope (user, 2026-12-04, "Remove the tailnet clause"). The server stays on 127.0.0.1; no tailscale change.
9. Python is already a tools dependency (`gate.ps1` runs `tools/survival.py`).

## Plan
Run model: the atlas keeps its own Python server on fixed port 47813; launching Roadmap starts it.

1. Copy (byte-identical page): `tools/atlas/index.html`, `tools/atlas/reuse-alloc.js`, `tools/atlas/model.py`, `tools/atlas/rebuild.py`, `tools/atlas/atlas_server.py`.
2. Paths: REPO = main checkout from `git rev-parse --git-common-dir` run at the script folder; DESK = glob `~/AppData/Local/Claude-Data/*/claude-code-sessions` (env `ATLAS_CLAUDE_DATA` overrides); transcript glob from the main checkout folder name; rebuild.py uses model.REPO. Watcher uses the git common dir.
3. Server: default port 47813; static allowlist (item 2 above); `/api/status` adds `app: "antinotepad-atlas"` and `port` for identity; output `tools/atlas/graph/map.json`, cache `tools/atlas/cache/`.
4. `.gitignore`: `tools/atlas/graph/`, `tools/atlas/cache/`, `__pycache__/`.
5. Roadmap link: one link in the page header next to the title, "Work Atlas", href built from `location.protocol + '//' + location.hostname + ':47813/'`, so the link follows whatever host Roadmap was opened on. No other roadmap UI change.
6. Start: `roadmap-serve.ps1` starts the atlas (hidden `python -I tools/atlas/atlas_server.py 47813`) when `/api/status` on 47813 does not answer with `app: antinotepad-atlas`; only for the default port 47811 (test ports never spawn it). `-Stop` stops the roadmap only; the atlas keeps running (it is cheap and Live is off by default). If python is missing, roadmap still starts and logs one line.
7. Docs: one line each in `.claude/skills/roadmap/SKILL.md` and `docs/wiki/Roadmap-Portal.md` (atlas port, link, how to stop).
8. Test (Codex, offline): `python -I tools/atlas/atlas_server.py --selftest` runs `rebuild()` into a temp folder and checks map.json has chats/items keys and the allowlist refuses `/model.py`; plus `tools/gate.ps1` docs-tools lane and a secrets/personal-path grep on `tools/atlas/`.
9. Test (Claude, live, from the worktree on spare port 47821; never 47811, never 47866): GET `/api/status`; hold `curl -N /api/events`; POST `/api/refresh` and see building then version+1; POST `/api/live {"on":true}`, touch then remove a scratch file in `.coord/tasks/`, see a rebuild within ~4 s; Live off; GET `/model.py` gives 404; browser load of index.html with no console errors (Chrome flags per house rule); roadmap started on test port 47822 with `-Root` and the link checked (href only, since test ports do not spawn the atlas). `git status` shows no map.json, cache or live.json.
10. Hand test (user): open Roadmap, click Work Atlas, Refresh and Live work.

Codex run proposal (needs the user's model and effort yes): one `terra` run (gpt-6.1-terra medium), about 15-25 min; fallback none. Review: `/review-task` by Claude; Codex `reviewer` only if the user asks.

## Files
- `tools/atlas/index.html`
- `tools/atlas/reuse-alloc.js`
- `tools/atlas/model.py`
- `tools/atlas/rebuild.py`
- `tools/atlas/atlas_server.py`
- `tools/roadmap/index.html`
- `tools/roadmap-serve.ps1`
- `.gitignore`
- `.claude/skills/roadmap/SKILL.md`
- `docs/wiki/Roadmap-Portal.md`
- `.coord/tasks/T27-roadmap-work-atlas.md`
- `.coord/reports/T27-roadmap-work-atlas.md`

## Contracts
None expected (tooling).

## Approve
User, 2026-12-04, in this item chat: "Approve terra medium" (plan as on this card, tailnet dropped; one Codex terra run, gpt-6.1-terra medium).

## For Codex
Role: terra (`docs/agents.md`), because it is a normal tooling change across a few files (Python server, builder, one PowerShell start hook, one page link). The branch is checked out: never switch, merge or commit. Read `AGENTS.md`, then the Files; re-read before editing.
- The five `tools/atlas/` files are already copied verbatim from the scratch repo (untracked, not committed, because the copies still hold personal paths). Change them only as the Plan says (items 2-4, 8). `tools/atlas/index.html` and `tools/atlas/reuse-alloc.js` stay byte-identical: no edits at all.
- Build exactly Plan items 2-8 for the Files above; no drive-by changes, no redesign. If the Findings are wrong, stop and report that.
- Product code is untouched, so no .NET build or `--selftest` is needed. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task T27-roadmap-work-atlas -Offline`.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or this card. Offline checks only: no ports, no servers, no browser. Do not start `atlas_server.py` or `roadmap-serve.ps1` in server mode (the `--selftest` path must not bind a port).
- No personal paths in `tools/atlas/`: no drive letters, no `claude_<id>` account folder, no user name. Write generated files only under the git-ignored `tools/atlas/graph/` and `tools/atlas/cache/` (and temp folders for the selftest).
- Done means: `python -I tools/atlas/atlas_server.py --selftest` prints a PASS line and exits 0 (rebuild into a temp folder, map has `chats` and `items`, allowlist refuses `/model.py` and `/cache/transcripts.json` and allows `/index.html`, `/reuse-alloc.js`, `/graph/map.json`); `/api/status` carries `app: "antinotepad-atlas"` and `port`; `roadmap-serve.ps1` starts the atlas only for port 47811 and only when no atlas answers; the roadmap page header has the "Work Atlas" link built from `location.hostname` and port 47813; `.gitignore` covers `tools/atlas/graph/`, `tools/atlas/cache/` and `__pycache__/`; `git status` shows no generated file; gate passes.

Report `.coord/reports/T27-roadmap-work-atlas.md`, short: 1 Summary; 2 Change list (`file:lines | what | Plan line`); 3 Behavior changes (public results, shared state, timing, defaults; "None" only if true); 4 Out-of-scope files; 5 Plan deviations; 6 Contracts; 7 Lens review; 8 Checks run; 9 Hand checks for the user.

## Check
- Gate (clean tree, dev is ancestor): PASS (build 0 warnings, selftest, seam, tokens, contract, scope 10 files allowed, loop-lint, size, cleanup).
- Atlas selftest: `PASS: atlas selftest` (run by Claude; Codex sandbox denied Python temp dirs).
- Codex review: not run, within plan (Plan: "Codex reviewer only if the user asks"; user approved the plan). codex-use-check: `WARN: no successful Codex review run found.` (informational).
- Live checks (Claude, ports 47821 and 47822): identity, allowlist, Refresh over SSE, Live rebuild in 7 s, page with no console errors, roadmap link to `:47813/`. Details in the report's follow-up.
- Bounds: all ten files on the Files list; page and reuse-alloc.js byte-identical to the scratch commit (within plan). Codex's report stopped early on two false alarms (CRLF-only difference; card Files format): justified, both resolved by the item chat.
- Noticed: `roadmap-serve.ps1 -Port 47822 -Stop` said "No roadmap server is running" while a foreground test server served pages on that port (pre-existing; stop path vs foreground run). Proposal only.
- Misses: found at Build, cause env/plan (card `## Files` written as one line, gate wants bullets; Codex sandbox blocks Python tempfile), caught by Codex gate run, should have caught at Approve (approve.ps1 checks Approve only), lesson: write `## Files` as backticked bullets at Plan.
- r2 (one site): gate PASS (scope 10 files allowed by the rework briefs); atlas selftest PASS; live and browser checks on 47822 with the atlas on 47823 all pass (details in the r2 report follow-up). Codex review not run (within plan).
- r2 Misses: found at Check, cause code (proxy dropped Content-Length on POST, so Live through the proxy failed), caught by the item chat's live probe, should have caught in the brief (name "forward Content-Length" explicitly), lesson: a proxy brief lists the headers to forward. Fixed by the item chat as a one-line manager fix.
- Tidy-up: eleven branch commits folded into three (atlas files; Roadmap /atlas/ proxy; card and reports), each with a message saying what changed; catch-up UP TO DATE, RETEST no; gate PASS at the tip.
- Codex review: skipped on the user's word, 2026-12-04: "Skip review". merge-preflight flags it (no review file); director override at merge.
- Verdict: accepted.

## Hand test
Round 1 (branch servers: Roadmap 47822, Atlas 47813), user, 2026-12-04: FAIL.
"Problem:
* I was hoping it would be one port, one site with Roadmap / Workatlas button at the top to switch back and forth, or Roadmap as home, with Work atlas having a bcak button.
* Did not want to use two ports
   * one port should be sufficient
* Live button unanswered. if i click it, what happens and what's supposed to happen?
* Refresh button unanswered, same question"
- Misses: found at Hand test, cause plan (second public port; the request said "a link at the top", the user meant one site), caught by the user, should have caught at Plan (ask "one site or two ports?" when two servers meet), lesson: when two tools join, ask whether the user expects one address.
- Route: plan; corrected plan in `.coord/tasks/T27-roadmap-work-atlas-r2.md`, waiting on the user's approval.

Round 2 (one site; branch servers: Roadmap 47822, internal Atlas 47823), user, 2026-12-04: PASS.
"Hand test passed"
