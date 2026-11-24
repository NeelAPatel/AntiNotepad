# A39a-chrome-button: one ChromeButton with states, variants and tokens

Tier: Medium (touches every chrome button; no show/hide path) · editor-feature
State: ready to merge
Branch: refactor/A39a-chrome-button (child of umbrella A39-modularity-audit; merges back into it)

## Request
User, 2026-11-24: one base button that handles all states (hover, press, focus, disabled, toggled) and variants, built from a small spec, all timings and sizes from design tokens, "Material 3 expressive" style: "Isolate all possibilities of a control and go from there. Oh, mouse hover animation and timings too. And design tokens instead of hardcoding." "i'm okay with this risk." Goal: the app's design language becomes a formal component layer. No visible change intended.

## Findings
Source: Codex terra audit, `.coord/reports/A39a-chrome-button.md` (read-only; nothing built or run).
- 29 button sites, not only chrome: chrome icons (top bar, PadBar, search tools), Settings controls (nav row, segment, toggle, dropdown, palette chips, accent dots), toast and save-prompt actions, `PadMenu` hand-built rows, search result cards.
- Shared wash (`Kit.Plain`): hover 167 ms in, 83 ms out, press immediate, tokens `Paint.Hover/Press`, `MotionTokens.Win11*`. Focus ring is a 1 px inset, 2 px adorner, no animation.
- Literals left: tooltip delay 450, `Plain` radius 4, Settings rail 36, flat radius 0, palette radius input 18, save actions 88/104, menu disabled opacity .42.
- Pin: `ReferenceEquals(icon, Icons.KeepOnTop)` in `Kit.cs:94`; Slots: child swap in `PadWindow.Bar.cs:62`.
- Risks: Settings relies on callers replacing the face background; callers cast `Content` to `Border`; menu feedback is immediate and must not get the fade; selftest design snapshot hash.
- Tier Medium confirmed (every chrome button; not the show/hide path).

## Plan
After: chrome buttons come from one `ChromeButton` built from a `ButtonSpec`, all values from `Theme/ButtonTokens`; looks and feels identical.
- **Scope (approved):** chrome only: Icon, Text, Count and Dot variants, with Toggled. Out, as later ideas: Settings specialized controls, `PadMenu` rows, search result cards.
- **Step 1, tokens:** `ButtonTokens` for the literals above (target 32, icon radius 8, plain radius 4, tooltip delay 450, save actions 88/104); registered in the design contract (`check-design-contract.ps1 -Write`).
- **Step 2, control:** `UI/Chrome/Buttons/ChromeButton.cs` and `ButtonSpec.cs`; `Kit.IconButton` and `Kit.Plain` become thin callers. Keeps `Content` a `Border`, the `plain` class, event order and caller background override. Pin becomes a Toggled state (hack removed).
- **Step 3, sites:** top bar and overflow menu from one `ChromeButtons` table; Slots, PagerBar, Delete and New on the spec.
- **Decided without you:** tooltip delays and accessible names stay exactly as today (audit question 3); a gap fix would be its own item.
- **Tests:** existing Bar, UI and Design selftests green, design snapshot hash unchanged; new checks: spec states (toggled, disabled, caller override), token values equal the old literals.
- **Gates:** gate, Codex review, hand test: hover and press feel, fast enter/exit, disable while hovered, keyboard focus ring, Pin, Slots, pager.
- **Branch:** `refactor/A39a-chrome-button` off the umbrella branch, merged back with `--no-ff`.

## Files
- `.coord/tasks/A39a-chrome-button.md`
- `.coord/reports/A39a-chrome-button.md`
- `product/AntiNotepad/UI/Chrome/Buttons/ChromeButton.cs`
- `product/AntiNotepad/UI/Chrome/Buttons/ButtonSpec.cs`
- `product/AntiNotepad/Theme/ButtonTokens.cs`
- `product/AntiNotepad/UI/Kit.cs`
- `product/AntiNotepad/UI/PadBar.cs`
- `product/AntiNotepad/UI/PadWindow.Layout.cs`
- `product/AntiNotepad/UI/PadWindow.Bar.cs`
- `product/AntiNotepad/SelfTest/Bar.cs`
- `docs/design-contract.md`

## Contracts
None yet.

## Approve
User, 2026-11-24: "Approve chrome-only"

## For Codex
Role: terra (`docs/agents.md`), because a normal multi-file refactor with reasoning across a few files. Branch `refactor/A39a-chrome-button` is checked out: never switch, merge or commit. Read `AGENTS.md`, `.claude/rules/coding.md`, then the Files and `.coord/reports/A39a-chrome-button.md` (the audit); re-read before editing.
- Build exactly the Plan steps 1 to 3 in order; behavior-preserving, no visible change, no drive-by changes. If the audit is wrong, stop and report that.
- Keep: `Kit.IconButton` and `Kit.Plain` signatures, `Content` a `Border`, the `plain` class, event order, caller background override, tooltip delay 450 and accessible names. Do not touch Settings controls, `PadMenu` rows or search cards (out of scope).
- Pin becomes a Toggled state and the `Icons.KeepOnTop` reference check goes away. Slots child swap moves onto the spec.
- New checks in `SelfTest/Bar.cs`: toggled, disabled, caller override, and token values equal the old literals. Register the new tokens with `check-design-contract.ps1 -Write` only if the design snapshot hash stays unchanged; if it must change, stop and report why.
- Build into `build/A39a-chrome-button-check` with `AVALONIA_TELEMETRY_OPTOUT=1`, run `--selftest`, delete the folder. Gate: `pwsh -NoProfile -File tools/gate.ps1 -Task A39a-chrome-button -Offline`.
- Never launch or kill AntiNotepad, never run `--quit`, never edit `.coord/STATUS.md` or this card. Offline checks only.
- Done means: top bar, overflow menu, Slots, PagerBar, Delete and New are built from `ChromeButton` and one table; build 0 warnings, `SELFTEST PASS`, gate passes, design snapshot hash unchanged.

Report `.coord/reports/A39a-chrome-button-build.md`, short: 1 Summary; 2 Change list (`file:lines | what | Plan step`); 3 Behavior changes ("None" only if true); 4 Out-of-scope files; 5 Plan deviations; 6 Checks run; 7 Hand checks for the user.

## Check
- Round 1 gate: Scope failed (card had a wildcard path); fixed by listing exact files. Round 1 review: rework (major: Text, Count, Dot variants missing; minor: `filled` underlay for non-pin icons).
- Round 2 (`A39a-chrome-button-r2`): gate PASS (build 0 warnings, selftest, seam, tokens, contract, format, scope, size); first gate run failed Format on `PadWindow.Layout.cs`, fixed with `dotnet format` plus one hand re-indent (layout only). Codex review VERDICT: accept, no findings. Design snapshot hash unchanged `ac08aea9...`.
- within plan: variants, 19 ButtonTokens equal old values, Pin toggled state, five top-row specs and overflow table, Slots, Delete, New, pager. justified: command table sits in `PadWindow.Bar.cs` (Layout.cs size limit). Out of scope untouched: Settings controls, PadMenu rows, search cards.
- Misses: format failure in round 2 (found at gate, cause code, caught by gate Format, should have been caught by Codex running dotnet format before reporting, lesson: brief Codex to run `dotnet format whitespace --include <file>` on multi-line object initializers).
- Noticed: none.

## Hand test
User, 2026-11-24: "Passed" (Blue slot dev copy, build A39a).
