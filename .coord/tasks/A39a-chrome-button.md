# A39a-chrome-button: one ChromeButton with states, variants and tokens

Tier: Medium (touches every chrome button; no show/hide path) · editor-feature
State: plan ready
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
- **Scope (needs your yes):** chrome only: Icon, Text, Count and Dot variants, with Toggled. Out, as later ideas: Settings specialized controls, `PadMenu` rows, search result cards.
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
- `product/AntiNotepad/UI/Chrome/Buttons/*` (new), `UI/Kit.cs`, `Theme/ButtonTokens.cs`, `UI/PadBar.cs`, `UI/PadWindow.Layout.cs`, `UI/PadWindow.Bar.cs`, `SelfTest/Bar.cs`, `docs/design-contract.md`

## Contracts
None yet.

## Approve

## For Codex
Role: terra. Read-only audit, final message is the report.
