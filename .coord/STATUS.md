# STATUS

Updated: 2026-11-16 · Product: AntiNotepad (`product/AntiNotepad`) · installed `v0.7.1`
- Only active work lives here. Pending: `.coord/pending.md`. Finished: `.coord/status-archive.md`. Detail: item card in `.coord/tasks/`.

## Working rules right now
- Directors (top-level chats): Master 8 (app, design), Loop Hub 5 (Loop, T, L), Roadmap Hub 2 (roadmap), PStack Manager (pstack). Notes in `.coord/directors/`.
- Directors route work; they do not do it. Default: Sonnet-or-lower sub-chat per item.
- Updates between directors: need-to-know only; tell after finishing, or ask the user.
- Codex allowed; role by job (`docs/agents.md`); checks offline; no run caps.
- Computer Use off until the user says go; live checks are by hand in the dev copy.
- Never run `AntiNotepad.exe --quit` without `ANTINOTEPAD_DATA` (hits the installed copy).
- Move rules: Approve = pending -> STATUS. Merge = STATUS -> archive.

## Where things are
- `main` = releases only (tagged); `dev` = integration. Tags: `v0.7.1` (main = dev 3267e00, 2026-11-22), `v0.7.0` and `v0.7.0-rc1` to `rc4`, `v0.6.0-rc1` to `rc9`, `v0.5.0`, `v0.1.0`.
- History rewritten 2026-10-29 (623 commits to 156). Old hashes: tags `archive/full-history-2026-10-29`, `archive/main-2026-10-29`, bundle `AntiNotepad-history-backup-2026-10-29.bundle`.
- Installed copy: `v0.7.1` (upgrade only on request, `tools/install.ps1`).
- Locked choices: `docs/decisions.md`. Phases and states: `docs/loop.md`. Files: `docs/loop-sessions.md`.
- Loop v6.0.0 is live (`docs/loop.md`; Loop23: pstack engine + NeoStack frame, `docs/pstack.md`).
- Roadmap page: http://localhost:47811 (`/roadmap`); reads STATUS + pending + archive.

## Now
- In flight: none. T15-ffmpeg-frame-capture-trial paused (user, 2026-11-17).
- Last finished: A40-ui-library (dev 2026-12-03, with A39a and A39b), Loop27-one-ready-check, Loop25-doc-budgets, Loop24-loop-check-fixes, T23-ci-gate-warn, Loop23-dev-loop-neostack (c pstack update, e Codex use, d chat tree, h cap by activity), Loop21-umbrella-items, A38-version-0-7-1, A35-ux-pass (A35a data safety, A35b icon registry, A35g labels, A35d spacing tokens, A35e targets and keyboard, A35f contrast, A35c design contract), T20-install-selftest-root, A37-version-0-7-0, A36-version-rc4, A34-pill-bar-per-mode, A33-help-toggle-f1, A31-list-default-type, A29-shortcut-map, A32-selection-convert-menu, T18-roadmap-parent-rows, Loop20-codex-labs-and-scout, Loop19-review-task-chat-runnable, Loop17-chat-title-selfheal, Loop16-poteto-trigger, A26-tab-at-text-start, A27-recovered-folder-always-open, A21b-save-scheduler-extract, D3-release-checklist, Loop15-preflight-stale-head, A25-page-edge-stuck-after-hide, Loop13-drop-chat-titles, Loop14-codex-closing-files, T17-multi-dev-instances, A24-save-delay-cleanup, A23-paste-keep-structure, A22-wrap-hanging-indent, Loop12-chat-title-scheme-r2, Loop12-chat-title-scheme, A21-save-delay-setting, T16-roadmap-table-columns (dev 2026-11-17), T14-dirty-allowlist-codex-wake, Loop11-one-chat-flow, A19-settings-scroll-feel, A18-settings-segment-animation, A17-settings-toggle-animation.

## Plan
Active rows only (the roadmap script parses this table; same 5 columns as `.coord/pending.md`).

### Pending work
| Item | Scope | Tier | Effort | State |
|---|---|---|---|---|
| A39-modularity-audit | Umbrella: codebase foundation (map, feature register, extract decisions, split files, feature switches); children A39a.. merge into `refactor/A39-modularity-audit`, director merges to dev (user, 2026-11-24). A39a-chrome-button plan ready | Medium | Medium | plan ready |
| &nbsp;&nbsp;A39b-speed-baseline-arch-doc | Child of A39: hotkey-to-focus baseline script and numbers, `docs/architecture.md`, feature register; no product code. Card in `.coord/tasks/` (user via Master 8, 2026-11-24) | Low | Low | on dev (with A40-ui-library merge) |
| &nbsp;&nbsp;A39c-settings-split | Child of A39: one file per Settings page behind `ISettingsPage` plus registry; `ShortcutBindings`, `NotesFolderWorkflow` (High), `FocusRestore`; Settings-only parts in `UI/Settings/Parts`, base controls stay in `UI/Controls`. Re-planned on A40, approved (user, 2026-12-04); speed baseline re-taken after A40: 28.5 ms median, 39.7 ms p95 (`docs/speed-baseline.md` on the branch). Codex terra medium (user): b1-b6 landed (pages, registry, parts, shortcut rules and notes-folder workflow in Model; design review ACCEPT; window 598 lines, size exception gone; gate PASS); Codex review skipped (user); hand test passed (user, 2026-12-04); READY for /merge-task into A39-modularity-audit | Medium | Medium | in umbrella (merged into A39 2026-12-04) |
| &nbsp;&nbsp;A39d-padview-split | Child of A39: split `Editor/PadView.cs` into `Editor/Pane/` controllers; owned `DocumentCache` as stage 2. Build waits for A39b merged (user via Master 8, 2026-11-24) | High | High | building |
| A42-pin-inset | Pad app bars keep the equal gap to the pinned accent border: top and bottom bar controls animate inward and outward on pin; editing area unchanged (user via A40f chat, 2026-12-01). Plan first; user approves the plan before build. Builds on A40f's equal corner-gap rule (32 and 40 px) | Medium | Medium | waiting (A40f landed; card ready to start) |
| A43-theme-settings-revamp | Themes, palettes and accents rebuilt on the locked A40c colour spec (a40c-colors-LOCKED.md section 4 in the A40c notes folder), plus a new Experimental settings tab (first entry: chrome button size 32/40 px as a live toggle; running list experimental-tab-running-list.md). Uses the A40f Settings kit. Lab-first for visible changes; plan approved before build (user, 2026-11-30; row added 2026-12-03) | Medium | Medium | waiting (after A39-modularity-audit lands on dev) |
| idea: dev-start-with-windows | Noticed by A44-dev-copy-identity: dev "Start with Windows" writes the installed copy's Run entry (by design today); decide whether dev copies should skip it | Low | Small | proposed |
| idea: a40-followups | From the A40-ui-library merge: retake the A39b speed baseline (old numbers include the slow-animation bug); FieldTokens repeat timings to TimingTokens; UI.Motion layer rules in Layers.cs; shortcut-take dialog onto Dialog, DEV/slot chips onto Badge, menu polish | Low | Small | proposed |
## Open (needs the user)
- Live check: A30 restart/sign-out saves an edit typed just before.
- N3-release-and-update-plan: proposal tag `proposal/N3-release-plan`; separate chat.
- Hold: A44b-interop-guards leftover hand checks (Explorer restart, tray right-click menu).

## Next up (user, 2026-11-16: these outrank the rest; rows in `.coord/pending.md`)
- idea: tab-at-text-start: Word's Tab rule for list items.
- idea: list-default-type: Settings default for `list` plus checklist, bullet, numberlist keywords.
- idea: selection-convert-menu: right-click > Convert to list.

## Keep
- STATUS stays under ~7 KB (budget WARN at 8 KB). One line per row; short bullets, no full sentences.
