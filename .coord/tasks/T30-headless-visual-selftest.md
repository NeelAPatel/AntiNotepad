# T30-headless-visual-selftest: visual and motion checks run in `--selftest`, so you stop catching them by hand

Item card (`docs/loop.md`). Claude fills Request to Approve before any build; Codex reads the whole card, follows "For Codex", never edits it. Budget: 4 KB (logs go in reports).

Tier: (set after Findings; expected Medium · test tooling, small product SelfTest code)
State: request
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

## Plan

## Approve
