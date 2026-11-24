# A39-modularity-audit: umbrella for the codebase foundation (modularity, legibility, switchable features)

Tier: Medium (umbrella; each code child sets its own, save work is High) · docs-tools umbrella
State: approved
Branch: refactor/A39-modularity-audit (umbrella; children branch from it and merge back into it)

## Request
User, 2026-11-24: "Have codex Terra Medium audit our app's modularity. Ideally we would be following the MVVM format and keeping things modular and lean so features can be enabled and disabled easily."
Then: "the app is very complex now with many features. and overall its fragile. I want to fix up its foundation so ai models can start editing it easily and outside contributors can diagnose codebase to update as well."
Goal: a sturdier foundation (map, feature register, plain decision classes, smaller files, feature switches) with no show/hide speed regression. No full MVVM migration.

## Findings
Source: Codex terra read-only audit, `.coord/reports/A39-modularity-audit.md`.
- No view models or bindings anywhere; UI is ~11,800 lines of code-built views. Full MVVM is a rewrite: rejected. Plain presentation classes plus (optionally) a bound Settings window.
- Logic in views: `PadWindow` (save scheduling, navigation), `SettingsWindow` (shortcut conflicts, notes-folder move), `PadView` (cache, analysis, paste).
- Tangles: inline answers switch skips math notes; OCR shares clipboard code; window builds Search/Help directly.
- Layer rules (`SelfTest/Layers.cs`) forbid Model/Editor/Platform to UI; Codex did not run them. Check at step 1.
- Big files: `PadView.cs` 1075, `SettingsWindow.cs` 1016, `PadWindow.Layout.cs` 903, `PadWindow.cs` 683.

## Plan
Umbrella branch `refactor/A39-modularity-audit`. Each child is `A39<letter>-<slug>`, branches from the umbrella, merges back into it with `--no-ff`; the umbrella merges to dev by the director (`/merge-task`). Code children get their own Findings, Plan and Approve. At most 8 children; split the idea if more.
- A39a-architecture-map: docs only: folders, show/hide path, save path, how to add or remove a feature; also a speed baseline script (hotkey-to-focus log lines, `PadWindow.cs:177`) and a baseline capture on dev; recheck the layer rules.
- A39b-feature-register: docs only: each feature, files, setting, what "off" means.
- A39c.. extract decisions, safest first: shortcut conflicts (Settings), then navigation, then save last (High tier, design review, hand test).
- A39d.. split `SettingsWindow`, then `PadView` by job, after the extractions.
- A39e.. feature switches, inline answers first, then OCR; visible Settings changes are lab-first.
Rule override (loop.md "Rule overrides"): umbrella merge variant, children merge into the umbrella branch; named to the user 2026-11-24, logged in `.coord/lessons.md`.
Cap: approve cap stays 3; one child at a time; never `-Cap`.

## Files
- `.coord/tasks/A39-modularity-audit.md`
- `.coord/reports/A39-modularity-audit.md`

## Contracts
None at umbrella level; children add rows for fixed bugs.

## Approve
User, 2026-11-24: "okay make a worktree for this task ... Use advisor to ensure this is the right plan, we'll follow your steps 1-5. ... that worktree will be responsible for spawning branches and merging back into its worktree before merging all of it back to dev."
