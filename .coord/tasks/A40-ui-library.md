# A40-ui-library: configurable UI and motion library (umbrella)

Tier: Medium (umbrella; each code child sets its own) · editor-feature
State: accepted
Branch: `refactor/A40-ui-library` in `.claude/worktrees/refactor/A40-ui-library` (cut 2026-11-28 from the A39 umbrella tip c9d3f4c; children merge back `--no-ff`, never to dev before the user says so)
Overrides: umbrella merges children before dev, as A39 (user, 2026-11-24)
Director: Master 8 · LPv6.0.0 · app+design local_fdc34f74-a5e0-4f81-8dcc-558ec877a463

## Children
A40b-timing-tokens, A40c-button-tip, A40d-toggles-inputs, A40e-lists-menus, A40f-settings-kit, A40g-status-feedback, A40h-retire-kit, A40i-final-lab-check, A40j-hover-exit-fade, A40k-settings-rail-align, A40l-motion-teardown. Queue, order, landed: `.coord/tasks/A40-ui-library-board.md` (on the umbrella branch).

## Request
User, 2026-11-26/27: "I think we should follow a proper Design Library's style. We have a folder called UI which can have various controls which all have their respective features. And then UI/Motion dictates our standardized motion timings etc. So down the road any new page or setting we add is just MyButton(x,y,z)." Then: "Separate A40-ui-library. Start with a subchat to plan out our directory structure as we did in I think A39a."
Goal: a control is one short spec call from the approved Control Lab (12 control sets, 25 locked decisions in `docs/research/control-library/`), with tokens and timings in one place. A39c and A39d wait on its Settings and menu pieces.

## Findings
Full Findings (what exists today, layer rules, conflicts with the design contract and `coding.md`): `.coord/reports/A40-ui-library-structure.md` on the umbrella branch.

## Plan
Full plan in the same report. Summary:
- **Tree:** `Theme/` (colors, sizes, per-family tokens), `Motion/` (every duration; new `TimingTokens`; shared with Editor), `UI/Motion/` (UI-only helpers), `UI/Controls/<Family>/` (the library: Buttons, Toggles, Inputs, Lists, Menus, Tooltips, Dialogs, Settings, Status, Navigation, Styles). A39a's `Chrome/Buttons` moves into `Controls/Buttons` (`ChromeButton` becomes `UiButton`). A39c's `UI/Kit/` becomes `UI/Controls/`.
- **Themes:** palette swaps only; controls draw only `Palette` roles; no skin record. Pure `<Name>Paint` files let `--selftest` sweep contrast over all palettes.
- **Layers:** `Controls` and `UI/Motion` may not reference feature UI or `Model`; `Motion` and `Theme` may not reference `UI`; Editor gets a narrow exception for `UI.Controls` and `UI.Motion`.
- **Order:** A40b timing tokens (Low), A40c button and tip, A40d toggles and inputs, A40e lists and menus (unblocks A39d), A40f settings kit (unblocks A39c), A40g status and feedback (all Medium), A40h retire Kit (Low).
- **Speed:** no control construction added to show/hide; pad-chrome steps run `tools/speed-baseline.ps1` before and after.
- **Not changed:** the installed copy; no new lab (only the Button re-check in A40c).

## Files
- `.coord/tasks/A40-ui-library.md`

## Contracts
Umbrella has none of its own; children added 104 rows in total (102 pass, 1 manual, 1 deferred).

## Approve
Approved by the user, 2026-11-28: the A40a structure plan (tree, palette-only themes, `Motion/` + `UI/Motion`, `TimingTokens`, children A40b to A40h in order). Structure and order only; each child runs its own Findings, Plan and Approve. Master 8 (2026-11-28): children branch from the A39 umbrella tip after A39b is in (done); A39c paused until A40f lands.

## Check
- Gate: PASS at 9160bd47 (build, selftest, seam, tokens, contract, format); Scope WARN only (card was not on the branch then; now committed). 104 contract rows: 102 pass, 1 manual (window-style-bits), 1 deferred (icon-font-glyph-names, passes after assets load).
- Per-commit: every product commit builds and passes selftest alone (23 on 2026-12-03; A40l's 3 at its preflight).
- Codex test sweep (Sol): 4 P2 + 3 P3 found; fixed in A40l-motion-teardown and verified by the review below.
- Codex review: accept (`.coord/reports/A40-ui-library.review.md`). Structure, layers (all zero cross-refs), palette-only themes, show/hide untouched, A40l fixes in effect.
- Bounds check (codex-use-check): `WARN: no successful Codex build run found.` Expected: the umbrella's code was built by its children's Codex runs, each in its own task name.
- Difference: A40i-A40l added after the structure plan: **justified** (each approved by the user in its own chat).
- Difference: A39a and A39b in the diff: **justified** (cut point approved by Master 8, 2026-11-28).
- Difference: A40l stale-focus guard is closed-window only: **justified** (swatch morph needs the newest page; on the A40l card).
- Difference: number-field repeat delays (400/70 ms) live in `Theme/FieldTokens.cs`, not `Motion/TimingTokens.cs` (review minor): **justified** as a follow-up; values unchanged, one-line move.
- Noticed: move FieldTokens.RepeatDelay/RepeatInterval to TimingTokens; add explicit UI.Motion layer rules to Layers.cs; menu polish, shortcut-take dialog onto Dialog, DEV/slot chips onto Badge (board notes); retake A39b speed baseline after dev merge.
- Verdict: accepted.

## Hand test
- 2026-12-03, umbrella tip 0bf0e358, A40 dev copy side by side with Control Lab out101 (hover fade, Settings pages/expanders/close mid-animation, rail alignment, Control preview, Experimental chrome size and control colors). User: "Pass".
- Full family-by-family side-by-side was A40i-final-lab-check (2026-12-02); its fixes A40j and A40k each passed their own hand test.
- Commit review: child merges kept as landed (each child tidied before its merge); umbrella-only commits are card/board/report updates. No fold needed.

## Standing rules for every A40 child (user, 2026-11-29)
Build is cross-checked against the agreed schematics (lab principles, matrices, locked decisions, lab source constants) and the lab app for an optical match: Plan has a Lab match table, Check re-runs it, Hand test is a side-by-side with the lab build. Briefs for A40d to A40h carry this.
