# T30-headless-visual-selftest: visual and motion checks run in `--selftest`, so you stop catching them by hand

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: Medium · new SelfTest layer, no product code or look change; scout was my own reading (Codex audit not run, see Plan)
State: accepted
Branch: created at Approve (`approve.ps1`)
Overrides: none
Director: Loop Hub 5 local_ab8dc5f2-7905-4613-990f-8f8cb1ff8abd

## Children
None.

## Request
User, 2026-12-05/06 (to Loop Hub 5): the retro (`.coord/research/chat-retro-2026-12-05.md`, pattern 1) shows checks pass and the user then finds the visual or motion bug (A40i hover snap and rail edges, A40c selected-row hover, A40d spacing, A40f sections vanish, A39d undo hover area, A44 tray icon color, T26 bar): 8-10 hand-test rounds in A40 alone. User: "I shouldn't need to waste a day on each edge case"; "a majority of the remaining work is polishing UI/UX"; then "yes write the T30 card and start it".
- **Problem:** `--selftest` checks values and flow, not what is drawn or how it moves. Hover in and out, equal edges and gaps, hit areas and fades are only found by hand.
- **Goal:** a first small headless visual layer in `--selftest`: render a control or page off screen (Avalonia.Headless, `RenderTargetBitmap`), drive scripted pointer and keyboard paths over time (hover in, hover out, press, fade steps), and check measured facts (pixel and bounds checks: equal edges and gaps, hit area, no snap, no vanish) against the lab's numbers. Pilot on one control family that cost the most hand rounds (Findings picks: for example the Settings rail or hover states).
- **Approach:** `/pstack:correct` levels: structure first (render and drive helper), then checks that name the fix on failure, then tests, docs last. Findings proves the layer would have failed on a real past bug (A40i hover snap or A40d spacing) with that bug's code or a faithful copy, and says what headless cannot see (real Mica or translucency, compositor, real input timing).
- **Overlap:** `.coord/pending.md` row `C29-headless-render-probe` (off-screen render helper, proposed 2026-10-30) is the same idea. Findings says whether T30 absorbs it; do not edit that row.
- **Must not change:** product behavior and look; the `--selftest` runner contract and exit codes; locked list (phase cards, status line, output style, ID rules, item card, STATUS and roadmap, Approve). Prefer first-party libraries; add a dependency only for a concrete need (docs and maintenance named).
- **Out of scope:** reference-image library for every control, visual diffs in CI, any redesign, Loop30/31/32/33/34, Codex visibility research.
- **Nearby:** A41-motion-gap-audit, A42-pin-inset and A43-theme-settings-revamp are planned UI items; their chats may later use this layer. Loop30 and Loop31 edit hook and Codex tooling only.
- **Constraints:** Codex builds (house rules); checks run offline; no screen capture of the installed copy; never type into or stop it; every Codex brief names its work folder; the user approves each Codex launch after seeing the exact work. Sub-chat reports to the parent only at READY or a major task done.

## Findings
(2026-12-06, own scout; Codex audit skipped, see Plan)
- **Now:** `--selftest` already opens real windows (`SetupWithoutStarting`), uses `RunJobs`, `RenderTargetBitmap`, `Anim.FrameDriverForTesting` and fake `PointerEntered/Exited`. It reads values (alpha, bounds), not pixels, hit tests or real-clock fades. `BrushTransition` fades ignore the fake driver. Visual checks came after each bug (`settings-rail-edges` after A40k).
- **Pilot: Settings rail** (sidebar rows, search face, Control preview button): A40k, A40j and A40f all hit it.
- **Past bugs:** A40k edges (41-211 vs 24-229 px) fail a layout check on old code: caught. A40d spacing: same class, replayed at build. **A40j hover snap: not caught.** Its fake-frame check passed on broken code; the cause was a startup-order dispatcher stall that `--selftest` never runs.
- **Cannot see:** Mica/acrylic, compositor/GPU, startup stalls, real input timing, per-monitor DPI, tray icon (A44), feel.
- **Dependency:** none; Avalonia.Headless only adds desktop-free runs (deferred).
- **C29-headless-render-probe:** T30 absorbs it (same helper). Director retires the row at Approve.

## Plan
Goal: rail facts fail `--selftest` with the fix named.
1. `SelfTest/Visual.Probe.cs`: off-screen window, frame pump, enter/exit/press, `InputHitTest`, render and pixel read (first proves readback without a package).
2. `SelfTest/Visual.Rail.cs`: edges and gaps (extend `settings-rail-edges`); hit area (1 px in hits, 1 px out misses); fade (face alpha every ~16 ms for 83 ms after exit: one value strictly between rest and hover, ends at rest); pixels at rest, hover, selected vs lab wash numbers (table from out101).
3. Proof: scratch replays red then green in the report: A40k edges reverted, tint made hit-testable, `Transitions` removed.
4. Contract rows (`Contracts.cs`); short "Visual checks" note in `docs/dev-loop.md`.
Gates: offline gate, selftest under 2 s added, Codex review; no hand test (no visible change).
Chosen defaults: slow frame gap printed, not failed; one pilot; no dependency; linear (one Codex run for 1-2, one for 3-4).
Files: the four above. Follow-up outside T30: startup frame-cadence probe for A40j-type stalls.

## Approve
Approved by the user, 2026-12-06 ("Approve"), plan as written.

## Files
- `product/AntiNotepad/SelfTest/Visual.Probe.cs`
- `product/AntiNotepad/SelfTest/Visual.Rail.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `docs/dev-loop.md`
- `.coord/tasks/T30-headless-visual-selftest.md`
- `.coord/tasks/T30-headless-visual-selftest-b1.md`
- `.coord/tasks/T30-headless-visual-selftest-b2.md`
- `.coord/tasks/T30-headless-visual-selftest-b3.md`
- `.coord/tasks/T30-headless-visual-selftest-b4.md`
- `.coord/reports/T30-headless-visual-selftest-b1.md`
- `.coord/reports/T30-headless-visual-selftest-b2.md`
- `.coord/reports/T30-headless-visual-selftest-b3.md`
- `.coord/reports/T30-headless-visual-selftest-b4.md`
- `.coord/tasks/T30-headless-visual-selftest-b5.md`
- `.coord/tasks/T30-headless-visual-selftest-review.md`
- `.coord/reports/T30-headless-visual-selftest-b5.md`
- `.coord/reports/T30-headless-visual-selftest.review.md`

## Build
b1-b4 Codex terra medium (b1 readback, b2 shown window, b3 rail, b4 unfinished: build blocked in its sandbox). I finished b4 (test code only): poll `InputHitTest` up to 1 s (compositor needs ~0.5 s), then built, ran and proved it.

## Check
- Selftest x3 `SELFTEST PASS`; rail rows 1.3 s (budget 2 s). Fade `[25:28,56:18,87:7,118:0]`; hit inside/outside OK; pixels rest/hover/selected within 8/255; edges 22-192.
- Proofs (scratch, red then green): A40k margin break red; face `Transitions` removed red; transparent hit-testable overlay on the sidebar red (hit area), restored.
- Not covered: enter fade, tint-only hit, A40j stalls, Mica/GPU. Tint hit-testable alone changes no hit result (face sits on top).
- Codex review (Sol, `.coord/reports/T30-headless-visual-selftest.review.md`): rework (stall could fail a good fade; setup lookups threw without a hint; cleanup order; hit poll). Fixed in b5 (`quick`, only `Visual.Rail.cs`); selftest x3 PASS, rail 1.3 s; proofs rerun red (no face transition; transparent overlay). Plan step 1 deviation: no reusable host/press helper, hosting lives in the rail check; `Visual.Probe.cs` is readback only.
- Hand test: none (no visible change).
- Verdict: accepted.
- Files: add `.coord/tasks/T30-headless-visual-selftest-review.md`, `-b5.md`, `.coord/reports/T30-headless-visual-selftest.review.md`, `-b5.md`.

## Hand test
Not needed: checks only, no visible or behavior change (item chat, 2026-12-06).
