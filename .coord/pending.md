# Pending work

Rows not in work now: proposed, needs you, planned, paused and deferred (user order, as they were in STATUS). Same 5 columns as the STATUS Pending work table; `tools/roadmap-data.ps1` reads this file. Approve moves a row to STATUS; Merge moves it to `status-archive.md`. One line per item.

| Item | Scope | Tier | Effort | State |
|---|---|---|---|---|
| **Next up (user, 2026-11-16: higher priority than the rest; order is a proposal)** | | | | |
| Loop28-main-checkout-start | Every chat starts in the main checkout, never cwd = a worktree (pstack does not load there): one line in `.coord/templates/subchat.md` and the umbrella child-start text; refused-skill fallback says "check the chat folder first". Rule already in `docs/loop.md` line 9; A40d was started from its worktree (proposed by A40 manager, 2026-11-30) | Medium | Medium | request (`/pstack:correct`; user, 2026-11-30) |
| Loop31-codex-launch-preview | Standard launch preview built from the brief (goal, files, must-not-touch, done-when, model and effort, folder, time, risks, drift flags) pasted unchanged; `codex-run.sh` runs only a brief whose fingerprint has the user's recorded OK (retro 2026-12-05; user: "launch Loop 31, i approve of the changes") | Medium | Small | request (user, 2026-12-06) |
| Loop32-chat-start-rule | Chats start other chats only on the user's word (T26 started 3 demo chats); and sub-chats message the parent only at READY, at a major task done, or when asked, never per turn or phase: change `.coord/templates/subchat.md` line "Report to Parent in one line when done (tier, reason after Findings)" (user, 2026-12-05: "Fold into Loop32") | Low | Small | proposed (after Loop29-Loop31; user, 2026-12-05) |
| Loop33-review-one-command | One script runs the review bookkeeping in order and stops at the first failure: card sections, commit tidy-up, catch-up to dev, gate, preflight `-Ready`; chats cannot skip a step (retro 2026-12-05: T29, A39c, A44, T23 errors) | Medium | Medium | proposed (after Loop29; user, 2026-12-05: "we should do that") |
| T24-survival-exceptions | Gate survival step fails when an umbrella child deliberately rewrites lines an earlier child added, and on the `DesignHash` constant that every A40 child changes (A40d hit it; A40e-A40h will). Let the card's Check name accepted survival exceptions, or exempt `DesignHash` (proposed by A40 manager, 2026-11-30) | Low | Small | proposed |
| Loop26-pr-trial | Trial one review-only PR on a Medium item, local merge unchanged (Loop23g option B). Card in `.coord/tasks/` (user, 2026-11-28) | Low | Small | approved, parked until user names a Medium item at hand test |
| idea: atlas-incremental-build | Work Atlas rebuilds the whole graph (~45 s) on every change with Live on, so it lags while chats are busy; update only what changed (split from T29-atlas-retry-builds, 2026-12-04) | Medium | Medium | proposed |
| idea: roadmap-autostart-login | Start Roadmap (and the atlas) at Windows login so it is always up without `/roadmap`; changes a Windows setting, ask the user first (from T29-atlas-retry-builds quirk list, 2026-12-04) | Low | Small | proposed |
| idea: roadmap-serve-stop-foreground | `roadmap-serve.ps1 -Port <p> -Stop` says "No roadmap server is running" while a foreground server serves that port (noticed in T27-roadmap-work-atlas Check, 2026-12-04) | Low | Small | proposed |
| **Era 1 start (Master 2 priority, 2026-11-01: done rows first, then run order; numbers only on your yes)** | | | | |
| **Loop Level 4: config enforces the loop (user, 2026-11-08, via "Loop Levels 4+5 · native features"; approved; merge in this order; new prefix `L`, Loop1-Loop8 keep theirs)** | | | | |
| L16-lv41-agent-progress-panel | Level 4.1: a Claude Code mod (panel beside the director chat, see the `plugin-authoring` skill) with one row per linked sub-chat: item, phase, progress bar, and an icon while Codex runs for it. Why: the sidebar does not show which sub-chats are working; the `[Codexing..] ` title prefix (stopgap since 2026-11-08) depends on the chat remembering. Wanted for day-to-day use after Level 4; showcase piece. Inputs: linked sessions and state, STATUS states, card phase, Codex process or log activity. Unverified: what a mod can read, how to detect Codex reliably, where mod files live (repo or user config; decides the branch flow). Claude Code Desktop does not appear to draw status lines, so the Desktop view of loop info (worktree, item, in-flight items, phase) belongs here too, above the chat next to the per-chat progress bars and Codex icon; it can reuse the logic in `tools/status-line.ps1`. Pairs with L5-lv4-status-line and L8-lv5-loop-state-tool, blocked by neither. First step: findings on the three unknowns, then a plan for the user. Owner Loop Hub 2. User via "Agentic Levels 4+5 · native features", 2026-11-08. Deferred by the user 2026-11-12 (check lot-map first) | Low | Medium | deferred |
| idea: delete-note-button | Delete note button in the bottom pill bar, part of the bottom-bar overhaul. Today delete is key-only (Ctrl+Shift+Backspace) and search. Seen in A29-shortcut-map (user, 2026-11-19) | Medium | Small | proposed |
| idea: completion-tooltip-delay | Editor completion popup: the side tooltip ("Your default: bullets") shows at once at the far right. Show it only after a pause on the option, and rethink its position. From AvaloniaEdit CompletionWindow description; text from A31-list-default-type. Redesign, lab-first. Seen in A35d hand test (user, 2026-11-21) | Low | Small | proposed |
| idea: editor-parts-on-ui-controls | Rebuild the editor completion popup rows on `UI/Controls` ListRow and the load hint on UiText; files stay in Editor. Lab-first (may change looks). From A39d-padview-split (user and A39 umbrella, 2026-12-04) | Medium | Small | idea |
| bug: toast-action-hit-area | Undo toast: the hover and click region of the action (Undo) covers only the label, not its whole segment of the pill. Seen in the A39d-padview-split Stage 2 hand test (user, 2026-12-05); A39d does not touch the toast, which came from A40g-status-feedback (`UI/Controls/Dialogs/Toast.cs`) | Low | Small | proposed |
| idea: shortcut-recorder-redesign | Settings > Shortcuts: key caps, Change and Reset look alike. Flow: click, record, then save/cancel/reset; Esc while recording clears the shortcut. Also fix the recording row overflowing (Reset pushed off the card edge). Redesign, lab-first. Seen in A35d hand test (user, 2026-11-21) | Medium | Medium | proposed |
| idea: dim-dependent-controls | B-9 from A35-ux-pass: dim controls whose prerequisite setting is off. Deferred by the user (2026-11-21); lab-first | Low | Small | proposed |
| idea: split-big-product-files | Split the five product files over 600 lines (SelfTest/Store, SelfTest/UI, PadWindow.Layout, SettingsWindow and one more); named in `tools/size-exceptions.tsv` | Low | Medium | proposed |
| idea: toast-countdown | Undo toast drains right to left over its 7 s before it hides (user, A35a hand test, 2026-11-20). Motion, so after the motion pass; lab-first | Low | Small | proposed |
| idea: note-stats-popup | Clicking the pager count opens a popup with chars, words, lines, paragraphs (user, 2026-11-21, A35g). Lab-first | Low | Medium | proposed |
| idea: contrast-lab-page | A lab page showing every palette pair with its contrast ratio, from A35f/A35c. Open call: markdown marker text is under 3:1 on six palettes | Low | Small | proposed |
| idea: dev-live-control-panel | Dev-only live control panel for tweaking tokens in the running dev copy (T item); from A35 ideas | Low | Medium | proposed |
| idea: roadmap-l-prefix | Roadmap page colors `L` rows as old items (grey): `family()` in `tools/roadmap/index.html` knows A, Loop, T, D, C only; add `L` with the loop color. Added by Roadmap Hub 1 (2026-11-08) | Low | Small | proposed |
| **Loop Level 5: the loop runs as an automated pipeline (later; the user discusses it in "Loop Levels 4+5 · native features" first)** | | | | |
| L8-lv5-loop-state-tool | Loop state in card front matter, `loop.ps1` verbs, a can-merge hook | Medium | Large | proposed |
| L9-lv5-headless-review | Headless review runs that return JSON verdicts | Medium | Medium | proposed |
| L10-lv5-ci | CI on push to dev and on release tags | Medium | Medium | proposed |
| L11-lv5-scheduled-routines | Scheduled routines: nightly backlog scan, doc-drift check | Low | Medium | proposed |
| L12-lv5-loop-config | One `loop.config.json` plus a lint for it | Low | Medium | proposed |
| L13-lv5-metrics-page | Metrics page from usage and lessons | Low | Medium | proposed |
| L14-lv5-public-writeup | Public write-up of the results | Low | Small | proposed |
| L15-lv5-roadmap-loop-state | Roadmap page reads item phase from L8's card front matter instead of parsing STATUS table text. Added by Roadmap Hub 1 (2026-11-08) | Low | Medium | proposed |
| **Reorg leftovers** | | | | |
| C29-headless-render-probe | Off-screen Avalonia render helper for the selftest, so audits can reproduce visual bugs and `split-pane-clipping` checks pixels automatically instead of manually; run after A42d-list-commands (user order 2026-10-29: A42c, A42d, then C29; all touch the selftest) **Proposed (Master 2, 2026-10-30):** renumber as an `A` item (product selftest code), run after selftest-split; you choose A, T or idea. | Medium | Small | proposed |
| **Design system and ownership** | | | | |
| step: design-plugins-review | After design-questions (user, 2026-11-02): install the Design (Anthropic) and design-skills plugins, run them end to end on the project, compare with our findings; then decide whether a top-level Design Master chat reviews the design independently | Low | Small | plan ready |
| step: timer-names | Fuzziest: named behavior timers (save, debounces, toast hold, caret blink, bar sleep; about 40 values) at today's values, owned where they are used (user, 2026-11-01: timers included) Trimmed from design-tokens (user, 2026-11-02: "Shape, then trim"); revive with design-unify if those values need changing | High | Medium | deferred |
| idea: code-ownership | Every responsibility has one owner and no copies; behavior unchanged | - | - | plan ready |
| step: notes-path-dedupe | One same-or-nested path rule in `Platform/` replacing the copies in `NotesSession`, `NotesLocation`, `SettingsWindow` and `KeepOldCopy`; CONTRACTS row | High | Small | plan ready |
| step: ui-kit-merge | One control kit: Settings' private controls merge into `Kit`; `Material()` and `Ago()` move to their owners | Medium | Medium | plan ready |
| step: ownership-map | `docs/architecture.md` owner per responsibility; `NotesSession`, `RuntimeLog` into `App/`; LAYERS rows for `App/` and `Motion/` | Low | Small | plan ready |
| step: behavior-timer-names | Optional: name save, debounce, toast and taskbar timers beside their owners, values unchanged | High | Small | plan ready |
| **Cleanup** | | | | |
| **Performance** | | | | |
| idea: large-note-perf | Measure then reduce typing lag in a 6,000-line note; one change at a time (ideas in Backlog; era-0 A49 retired) (user, 2026-11-06: tidy) | Medium | Large | plan ready |
| **Features and polish (lab-first where visible)** | | | | |
| idea: notes-folder-move-flow | Choosing and moving the notes folder is clear and safe; first step follows code-ownership's notes-path-dedupe | - | - | plan ready |
| step: path-validator | One shared Platform check for a chosen folder: blocks invalid, same, nested, not writable, has notes; warns new, non-empty, network, low space, cloud-synced | High | Medium | plan ready |
| step: editable-path-field | Editable path box plus Browse in Settings with a validation line; Migrate enabled only when valid or warned; lab mock first | Medium | Medium | plan ready |
| step: move-preview | Before moving, show note count, size and what happens to the old folder | Medium | Small | plan ready |
| step: move-undo | "Move back" after a move, using the kept old copy | High | Medium | plan ready |
| step: picker-last-location | The folder picker opens at the last picked folder | Low | Small | plan ready |
| step: single-result-message | Settings shows the move's own result message instead of rebuilding it | Low | Small | plan ready |
| idea: answers-toggle-clarity | Rename the "Answers" toggle to say what it does, and apply it live; lab-first (era-0 A48 retired) (user, 2026-11-06: tidy) | Low | Small | plan ready |
| idea: native-timer-notification | Windows notification when a timer ends (was A55) | Medium | Medium | plan ready |
| idea: chime-picker | Choose the timer chime: native sound plus two more, stretch (was A56) | Low | Medium | plan ready |
| idea: floating-scrollbar | Modern floating scrollbar at the side, shown only while scrolling (user, 2026-10-29, A55 hand test: "a scroll bar shows, i didn't expect that"); open: hide vs fade, both split panes, existing bar styles | - | - | plan ready |
| idea: timer-enter-no-autostart | In a timer note, Enter after a timer line (e.g. `10s test`) starts that timer at once (`Editor/PadView.cs:698`, existing by design); user wants to write several timers first (user, 2026-10-29, A42c hand test: "that shouldnt be the case because i might be writing multiple timers"); open: what starts a timer then (Ctrl+Enter, chip click only?) | - | - | plan ready |
| **UI / UX / animation running list (user, 2026-11-12; unnumbered until scope is confirmed; lab-first where visible)** | | | | |
| idea: overlay-scroll-feel | Help and Search overlays still scroll the stock way; make them follow the Feel scroll style like Settings (A19-settings-scroll-feel) | - | - | plan ready |
| idea: win11-window-motion | Program window animations (including Settings) snap in/out or do not follow Windows 11 / WinUI 3 standard motion; align them. Overlaps an old someday note on motion timings in the Backlog section below (never a real item) | - | - | plan ready |
| idea: taskbar-summon-timing | Summoning from the taskbar animates but feels off and too fast | - | - | plan ready |
| idea: settings-tab-motion | Settings tab switching animates at the wrong speed and style; match Windows 11 / WinUI 3 | - | - | plan ready |
| idea: split-view-modes | After the items above: left pane stays Standard Notes; Split View click offers Permanent stack or Regular notes for the right pane. Pill bars: Standard right pane = bar 1 normal, bar 2 pagination only; Permanent right pane = bar 1 normal, bar 2 permanent selector. Related: two old someday notes in the Backlog section (split text overlap, divider height). A34 hand test (user, 2026-11-20): "swap button should change active pane. but only one instance of permanent can occur at a time: standard standard / standard permanent / permanent standard, 3 valid situations"; "two bars should be shown and delete/new note should follow the active container". Needs the A34 bar containers (left Delete, center pager bar, right New note) per pane, a right pane that can show the stack (new pane state, never the same note twice), lab first | Medium | Large | proposal |
| idea: status-pill-redesign | Restyle the pad's notice pill (today's toast: deleted note, empty note, paste): status dot (green found, grey fallback), position choices (bottom center, bottom right, top right, top bar after Saved), optional detail suffix such as "2 lists, 1 table", hold time, one place for wording. Lab with the mock: `tools/playground/a23-paste-pill-lab.html` on branch `feat/A23-paste-keep-structure`. A23 itself only reuses today's toast. From the A23 hand test, user 2026-11-17 | Low | Medium | proposal |
| idea: table-horizontal-scroll | Pasted markdown tables wrap when a row is wider than the window and the pipes break apart. Needs a no-wrap or horizontally scrollable region for table lines (and a call on column width). From A23 hand test, user 2026-11-17 | Medium | Medium | proposal |
| A28-emoji-render-gaps | Findings started 2026-11-18 (chat a28-emoji; card in `.coord/tasks/`). Some emoji draw wrong in the editor: green circle shows as a grey disc while 💡 🥺 🔥 draw in color. Paste keeps the right character, so this is text rendering or font fallback. From A23 hand test, user 2026-11-17 | Low | Small | deferred (user, 2026-11-18: parked; not reproduced; resume with the exact grey character pasted into a dev slot) |
| idea: bars-edge-reveal | Top and bottom bars flash on and off when the mouse rests inside the note and you type then pause (Fade while typing hides them, the pause shows them again). Wanted (user, 2026-11-18, A21b hand test): bottom bar shows briefly on note switch then hides; also shows when the mouse is within about 10-12 px of the bottom edge. Top bar shows within about 10-12 px of the top edge, and showing it shows the bottom bar too. A typing pause alone never reveals them. Must avoid edge jitter. Jitter ideas: (1) hysteresis: enter at 10-12 px, leave only past about 40 px; (2) dwell: pointer stays in the strip about 150 ms before reveal; (3) minimum on-screen time about 600 ms and a hide delay after leaving; (4) require real pointer movement, so a still pointer never triggers; (5) typing hides at once and holds the bars closed until the pointer leaves the strip and re-enters; (6) one state machine (hidden, revealing, shown, hiding) instead of separate timers; (7) hit-test the strip in window coordinates, not over bar controls that move. Open: lab-first (visible); Settings text for Fade while typing; how Overlay and Float below bar styles behave | Medium | Medium | proposal |

## Backlog (someday)
Moved from STATUS by Loop10c-status-shape. IDs A53 and later are dissolved (user, 2026-10-29); the table above holds those as unnumbered ideas.
- A44a hand test (user, 2026-10-28), proposed backlog IDs (parent may renumber):
  - A54-link-hover-click (done, merged f32b92a): Ctrl+click on a link does nothing and links show no hand cursor. Only shortened URLs (over 34 chars, caret off the line) become `LinkGenerator` elements with Hand and Pressed (`Editor/Elements.cs`); short URLs are plain colored text. Not changed by A44a (its diff is only the OpenUrl name); confirm on the dev baseline.
  - (old A55, now idea native-timer-notification): a native Windows popup notification when a timer ends.
  - (old A56, now idea chime-picker) (stretch): chime picker, native sound plus two more.
  - (old A57, now A55-split-view-clip) (after current tasks): in split view, scrolling text overlaps across the divider; the divider should crop the visual of each pane.
  - (old A58, now A53-split-divider-height) (after current tasks): the split divider does not reach the bottom edge.
- Settings window runs about 90 threads (memory is stable, freed 5 of 5 cycles).
- A45-dev-build-badge (done, merged 56a85cd; user wish 2026-10-26; widened 2026-10-29 to branch glyph + `dev/<branch>@<build time>`, now in the Plan): the dev badge shows which task/build is live (e.g. "dev · A39"), so the user
  knows exactly what is being checked. Lab-first.
- A47-hotkey-recorder (user wish, 2026-10-26): binding a hotkey in Settings should record the actual key press, not typed text.
  Lab-first.
- A48-answers-toggle-clarity (user wish, 2026-10-26): the Settings toggle "Answers" (`Settings.InlineMath`) should say what it does
  (basic `=` math on any note; off = results only in math-mode notes), e.g. "Basic math in all notes", and apply live
  (today it applies only on note bind/analysis). Lab-first.
- A46-motion-timings (after A44, if needed): user finds the Settings page change and the pill appearing too fast;
  investigate Windows 11 motion timings as the reference across the app. Lab-first.
- A51-recovered-folder-always-open (user, 2026-10-27, A43b-notes-session hand test): the "Recovered notes" row shows Open only when the recovered folder has files; the recovered folder should always exist (even empty) and Open should always work. Today the row says Empty with no Open (`SettingsWindow.cs`, `recoveredCount is > 0`).
- A52-move-old-folder-rename-warning (user, 2026-10-27): moving notes logs "Notes are now in the new folder, but the old folder could not be renamed and remains at <old>: The parameter is incorrect." (seen moving `test targetA` to `B`). Notes move fine; investigate and fix the old-folder rename in `NotesLocation.Move` (looks like a path-format problem), then update the user-facing message. Reproduce on a pre-A43b build first.
- A49-large-note-perf (user observation, 2026-10-26, A42b live check): a 6,000-line note with live rendering shows about a half-second
  lag when typing; accepted as within the intended limits. CPU and GPU both rise during active scrolling and drop at idle.
  Task Manager during fast scrolling in the dev copy (user screenshot): 4.2% CPU, 2.8% GPU, 113.7 MB, 2 processes.
  Ideas, measure first (timestamps in the analysis path, a profiler pass on the 6,000-line fixture) and change one at a time:
  1. Cap or window the incremental analysis to the visible lines plus a margin, finish the rest in idle slices.
  2. Raise the 140 ms debounce adaptively with line count (for example above 2,000 lines).
  3. Throttle colorizer, folding and inline-math redraws while scrolling; skip off-screen lines in line transformers.
  4. Cache per-line brush/typeface lookups and shaped text; avoid per-redraw allocations (ChipText / FoldSelection).
  5. Cheaper full-fallback after a big paste or delete (over 1,500 lines): chunk it across frames.
  6. Check GPU cost of translucency/blur and the scroll animation while scrolling (less repainting, a cheaper blur path).
  7. Add a `--perf` selftest or stress scenario with a latency budget (keystroke to repaint on the 5,000-line fixture) so
     regressions are caught. Lab-first for anything visible.
