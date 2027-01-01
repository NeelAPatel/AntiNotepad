# STATUS

Updated: 2027-01-01 · Product: AntiNotepad (`product/AntiNotepad`) · installed `v0.8.0` + A48
- Only active work lives here. Pending: `.coord/pending.md`. Finished: `.coord/status-archive.md`. Detail: item card in `.coord/tasks/`.

## Working rules right now
- Directors (top-level chats): roles, current chat numbers and item prefixes are in `.coord/directors.json`. Notes in `.coord/directors/`.
- Directors route work; they do not do it. Default: Sonnet-or-lower sub-chat per item.
- Updates between directors: need-to-know only; tell after finishing, or ask the user.
- Codex allowed; role by job (`docs/agents.md`); checks offline; no run caps.
- Computer Use off until the user says go; live checks are by hand in the dev copy.
- Never run `AntiNotepad.exe --quit` without `ANTINOTEPAD_DATA` (hits the installed copy).
- Move rules: Approve = pending -> STATUS. Merge = STATUS -> archive.

## Where things are
- `main` = releases only (tagged); `dev` = integration. Tags: `v0.8.0` (main = dev 63e2fd65, 2026-12-13), `v0.7.2`, `v0.7.1`, `v0.7.0` and `v0.7.0-rc1` to `rc4`, `v0.6.0-rc1` to `rc9`, `v0.5.0`, `v0.1.0`.
- History rewritten 2026-10-29 (623 commits to 156). Old hashes: tags `archive/full-history-2026-10-29`, `archive/main-2026-10-29`, bundle `AntiNotepad-history-backup-2026-10-29.bundle`.
- Installed copy: `v0.8.0` + A48 (upgraded by the user 2026-12-31 at the A48 hand test; only on request, `tools/install.ps1`).
- Locked choices: `docs/decisions.md`. Phases and states: `docs/loop.md`. Files: `docs/loop-sessions.md`.
- Loop v6.1.0 is live (Loop45-53, 2026-12-10; `docs/loop.md`; Loop23: pstack engine + NeoStack frame, `docs/pstack.md`).
- Roadmap page: http://localhost:47811 (`/roadmap`); reads STATUS + pending + archive.

## Now
- In flight: none. T15-ffmpeg-frame-capture-trial paused (user, 2026-11-17).
- Last finished: Loop58-gate-build-reliability (dev 2027-01-01), Loop57-post-mortem-fixes (dev 2027-01-01), A52-selftest-icon-fade-lock (dev 2026-12-31), A51-hover-helper (dev 2026-12-31), A46a-test-project-trial (dev 2026-12-31), A48-dev-exe-bare-launch (dev 2026-12-31), Loop56-codex-sandbox-sdk-pin (dev 2026-12-30), Loop55-findings-offload (dev 2026-12-30), T32-selftest-flake (dev 2026-12-30), A50-ui-guideline-fixes (dev 2026-12-30), Loop54-item-numbering (dev 2026-12-16), A45-release-e2e (dev 2026-12-13; released as v0.8.0), Loop53-reset-tidy (dev 2026-12-10), Loop52-intent-library (dev 2026-12-10), Loop51b-launch-check (dev 2026-12-10), Loop51a-plan-quality (dev 2026-12-10), Loop50-spiral-stop (dev 2026-12-10), Loop49-codex-first-routing (dev 2026-12-10), Loop47-lean-text (dev 2026-12-09), Loop46-reply-format-lock (dev 2026-12-09), Loop45-remove-phone-tailscale (dev 2026-12-09), Loop44b-2-limit-resume (dev 2026-12-08), Loop44b-1-run-report (dev 2026-12-08), Loop44a-directors-table (dev 2026-12-08), Loop42-checks-by-changed-files (dev 2026-12-07), Loop40-director-chat-limits (dev 2026-12-07), Loop39-chat-size-guard (dev 2026-12-07), Loop32-chat-start-rule (dev 2026-12-07), Loop31-codex-launch-preview (dev 2026-12-06), Loop29-ready-hook (dev 2026-12-06), A39-modularity-audit (dev 2026-12-05, with A39c and A39d), A44-dev-copy-identity, A40-ui-library (dev 2026-12-03, with A39a and A39b), Loop27-one-ready-check, Loop25-doc-budgets, Loop24-loop-check-fixes, T23-ci-gate-warn, Loop23-dev-loop-neostack (c pstack update, e Codex use, d chat tree, h cap by activity), Loop21-umbrella-items, A38-version-0-7-1, A35-ux-pass (A35a data safety, A35b icon registry, A35g labels, A35d spacing tokens, A35e targets and keyboard, A35f contrast, A35c design contract), T20-install-selftest-root, A37-version-0-7-0, A36-version-rc4, A34-pill-bar-per-mode, A33-help-toggle-f1, A31-list-default-type, A29-shortcut-map, A32-selection-convert-menu, T18-roadmap-parent-rows, Loop20-codex-labs-and-scout, Loop19-review-task-chat-runnable, Loop17-chat-title-selfheal, Loop16-poteto-trigger, A26-tab-at-text-start, A27-recovered-folder-always-open, A21b-save-scheduler-extract, D3-release-checklist, Loop15-preflight-stale-head, A25-page-edge-stuck-after-hide, Loop13-drop-chat-titles, Loop14-codex-closing-files, T17-multi-dev-instances, A24-save-delay-cleanup, A23-paste-keep-structure, A22-wrap-hanging-indent, Loop12-chat-title-scheme-r2, Loop12-chat-title-scheme, A21-save-delay-setting, T16-roadmap-table-columns (dev 2026-11-17), T14-dirty-allowlist-codex-wake, Loop11-one-chat-flow, A19-settings-scroll-feel, A18-settings-segment-animation, A17-settings-toggle-animation.

## Plan
Active rows only (the roadmap script parses this table; same 5 columns as `.coord/pending.md`).

### Pending work
| Item | Scope | Tier | Effort | State |
|---|---|---|---|---|
| A41-motion-gap-audit | Read-only motion gap report from the A40 Control Lab (renumbered from A61). Planned, not started (user, 2026-12-04) | Low | Small | planned (not started) |
| A42-pin-inset | Pad app bars keep the equal gap to the pinned accent border: top and bottom bar controls animate inward and outward on pin; editing area unchanged (user via A40f chat, 2026-12-01). Plan first; user approves the plan before build. Builds on A40f's equal corner-gap rule (32 and 40 px) | Medium | Medium | planned (not started) |
| A43-theme-settings-revamp | Themes, palettes and accents rebuilt on the locked A40c colour spec (a40c-colors-LOCKED.md section 4 in the A40c notes folder), plus a new Experimental settings tab (first entry: chrome button size 32/40 px as a live toggle; running list experimental-tab-running-list.md). Uses the A40f Settings kit. Lab-first for visible changes; plan approved before build (user, 2026-11-30; row added 2026-12-03) | Medium | Medium | planned (unblocked: A39-modularity-audit on dev 2026-12-05) |
| idea: dev-start-with-windows | Noticed by A44-dev-copy-identity: dev "Start with Windows" writes the installed copy's Run entry (by design today); decide whether dev copies should skip it | Low | Small | proposed |
| idea: padwindow-region-split | From the A39-modularity-audit map, not started: split PadWindow by screen region | Medium | Medium | proposed |
| idea: save-nav-extraction | From the A39-modularity-audit map, not started: move save and navigation code out of PadWindow (hot path) | High | Medium | proposed |
| idea: feature-switches | From the A39-modularity-audit map, not started: feature switches for inline answers and OCR; lab-first | Medium | Medium | proposed |
| idea: selftest-restructure | From the A39-modularity-audit map, not started: named checks, per-area files; Loop Hub 5 decides first | Low | Medium | proposed |
| idea: a40-followups | From the A40-ui-library merge: retake the A39b speed baseline (old numbers include the slow-animation bug); FieldTokens repeat timings to TimingTokens; UI.Motion layer rules in Layers.cs; shortcut-take dialog onto Dialog, DEV/slot chips onto Badge, menu polish | Low | Small | proposed |
## Open (needs the user)
- Live check: A30 restart/sign-out saves an edit typed just before. Re-check once on a dev copy of today's code (user, 2026-12-04).
- Hold: E0:A44b-interop-guards leftover hand checks (Explorer restart, tray right-click menu).

## Keep
- STATUS stays under ~7 KB (budget WARN at 8 KB). One line per row; short bullets, no full sentences.
