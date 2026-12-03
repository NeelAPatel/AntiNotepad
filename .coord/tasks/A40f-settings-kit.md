# A40f-settings-kit: Settings building blocks on the control library

Tier: Medium · library move, Settings sections, icon remap
State: accepted
Branch: `refactor/A40f-settings-kit` in `.claude/worktrees/refactor/A40f-settings-kit` (off `refactor/A40-ui-library` 222ffdcd; merges back `--no-ff`)
Overrides: none
Director: A40-ui-library manager local_0e06edbe-a976-4d6f-bbef-dce84b52efb1 (umbrella A40-ui-library)

## Children
None.

## Request
A40 manager, 2026-12-01: move the seven Settings pieces (`SettingsParts.Card/Row/SubRow/Expander/TextButton`, `Kit.Section/PanelHeader`) into `UI/Controls/Settings` using `UiButton`, plus TabBar, PageTransition, the sidebar selection bar and the icon remap to Fluent Regular 20 px with the Filled pin, matching lab out101. User (A40c hand test): expandable sections are not in lab format. Unblocks A39c-settings-split.

## Findings
- **Kind and why:** feature (library move) plus a polish bug (expanders). Decisions 16, 19, 20, 22, 31, 32 and L12 are approved; product still hand-builds all of it.
- **Now:** Card/Row/SubRow/Expander are `SettingsWindow` instance methods tied to search; expander flips sub-row visibility instantly; sidebar is 9 `Kit.Plain` rows rebuilt per page; page change is an inline 10 px rise, skipped under Reduce motion; 20 pad icons are Segoe, no Filled font.
- **Where / Risk:** `SettingsParts`, `SettingsWindow`, `Kit`, `HelpOverlay`, `Icons`. Riskiest: search results (they lift rows out of cards today) and the icon remap (pad chrome glyphs change). No show/hide construction added.
- **Source:** own scout; detail and the Lab match table (24 rows): `.coord/reports/A40f-settings-kit-findings.md`.

## Plan
- **After:** `UI/Controls/Settings/`: `SettingsGroup`, `SettingsItem`+spec (Plain/Navigate/Expand), `SettingsSubItem`, `SettingsExpander` (animated body, hairlines, ring, turning chevron), `SettingsColumns` (built, unwired), `SettingsSidebar` (sliding 3 px bar, tint, Up/Down, icon-only when narrow), `SettingsHeader`, `SettingsSection`, `SettingsPaint`; `Controls/Navigation/TabBar`+`TabSpec`; `UI/Motion/PageTransition`; `Theme/SettingsTokens`; text buttons are `UiButton`. `SettingsWindow` builds neutral entries so search rebuilds from them. Icons: 20 Segoe icons to Fluent Regular, Filled pin font bundled, Segoe family removed. `Kit.Section/PanelHeader`, `SettingsParts` Card/Row/SubRow/Expander/TextButton deleted.
- **Must not change:** show/hide path, settings values, page content and order, search behavior, Theme and Settings revamp (not started here), dropdown/toggle/field pieces from A40d/e.
- **Lab match:** table in the findings report; Check re-runs it. Disabled = decision 32; chrome size follows `ButtonTokens.Box`; sub-row indent 48 becomes 52.
- **Test plan:** `SelfTest/Controls.Settings.cs` (<= 400 lines): every spec builds; hairlines between items; expander body opens and closes and is instant under Reduce motion; sidebar bar target per row, Up/Down; tab bar skips disabled; page transition ends at opacity 1; no duration literal in `Controls/`; row heights; Settings pieces follow chrome size; Icons: no Segoe left, Filled pin resolves; 4.5:1 and 3:1 sweeps; contract rows plus `-Write`; preview page gains the family. Speed: `tools/speed-baseline.ps1` once at the branch cut and after Build, plus the dev-log line `settings-open ms=` (already logged in dev) before and after. Before (2026-12-01, ad8b20a5, Red slot, 1 session): median 29.8 ms, p95 35.1 ms, sync 10.9, 19 runs, 0 unfocused.
- **Hand test:** Settings: open each page, expanders (open/close, keys, ring), sidebar (click, Up/Down, bar slide), page transition, search results incl. nested rows, Reduce motion on, chrome size 40 in Experimental; pad top bar icons.
- **Gates:** build 0 warnings; `--selftest`; `tools/gate.ps1 -Task A40f-settings-kit -Base refactor/A40-ui-library -LooseScope -Umbrella refactor/A40-ui-library -Offline` (Survival reasons under Check); Codex review; contract `-Write`.
- **Codex split (small runs, one writer):** 1 tokens+group/item/sub/expander; 2 sidebar+tab bar+page transition; 3 migrate `SettingsWindow`/`HelpOverlay`, delete old; 4 icons; 5 selftests, contract, preview, report section 10.
- **Needs from you:** Approve (this also OKs downloading `FluentSystemIcons-Filled.ttf`, MIT, from the official fluentui-system-icons repo; I do it, Codex stays offline).

## Files
- `.coord/tasks/A40f-settings-kit.md`
- `.coord/reports/A40f-settings-kit-findings.md`
- `.coord/reports/A40f-settings-kit.md`
- `docs/design-contract.md`
- `docs/dependencies.md`
- `product/AntiNotepad/Assets/Fonts/FluentSystemIcons-Filled.ttf`
- `product/AntiNotepad/AntiNotepad.csproj`
- `product/AntiNotepad/Motion/Anim.cs`
- `product/AntiNotepad/Icons.cs`
- `product/AntiNotepad/Theme/SettingsTokens.cs`
- `product/AntiNotepad/Theme/ChromeTokens.cs`
- `product/AntiNotepad/UI/Controls/Settings/*.cs`
- `product/AntiNotepad/UI/Controls/Navigation/*.cs`
- `product/AntiNotepad/UI/Motion/PageTransition.cs`
- `product/AntiNotepad/UI/Controls/ControlsPreview.cs`
- `product/AntiNotepad/UI/SettingsParts.cs`
- `product/AntiNotepad/UI/SettingsWindow.cs`
- `product/AntiNotepad/UI/Kit.cs`
- `product/AntiNotepad/UI/HelpOverlay.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.cs`
- `product/AntiNotepad/SelfTest/{Contracts,Contrast,Layers,UI,Design,Icons}.cs`
- `tools/size-exceptions.tsv`
- `product/AntiNotepad/SelfTest/Bar.cs`
- `product/AntiNotepad/SelfTest/Contracts.cs`
- `product/AntiNotepad/SelfTest/Controls.Buttons.cs`
- `product/AntiNotepad/SelfTest/Controls.ChromeBox.cs`
- `product/AntiNotepad/SelfTest/Controls.Settings.Window.cs`
- `product/AntiNotepad/SelfTest/Controls.Tooltips.cs`
- `product/AntiNotepad/SelfTest/Design.cs`
- `product/AntiNotepad/SelfTest/Icons.cs`
- `product/AntiNotepad/SelfTest/Layers.cs`
- `product/AntiNotepad/SelfTest/UI.cs`
- `product/AntiNotepad/UI/Controls/Buttons/RowButton.cs`
- `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs`
- `product/AntiNotepad/UI/Controls/Navigation/TabBar.cs`
- `product/AntiNotepad/UI/Controls/Navigation/TabSpec.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsColumns.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsExpander.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsGroup.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsHeader.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsItem.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsItemSpec.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsPaint.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsSection.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsSelectionFade.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsSidebar.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsSubItem.cs`
- `product/AntiNotepad/UI/Controls/Settings/SettingsTile.cs`
- `product/AntiNotepad/UI/Motion/LayoutMorph.cs`
- `product/AntiNotepad/UI/Motion/LookFade.cs`
- `product/AntiNotepad/Motion/MotionTokens.cs`
- `product/AntiNotepad/SelfTest/*.cs`
- `product/AntiNotepad/Theme/ButtonTokens.cs`
- `product/AntiNotepad/Theme/MenuTokens.cs`
- `product/AntiNotepad/UI/Controls/Buttons/*.cs`
- `product/AntiNotepad/UI/Controls/GlyphIcon.cs`
- `product/AntiNotepad/UI/Motion/*.cs`
- `product/AntiNotepad/UI/PadBar.cs`
- `product/AntiNotepad/UI/PadWindow.Bar.cs`
- `product/AntiNotepad/UI/PadWindow.Layout.cs`
- `product/AntiNotepad/UI/SettingsEntry.cs`
- `product/AntiNotepad/UI/SettingsWindow.Experimental.cs`
- `tools/check-design-contract.ps1`
- `tools/design-exceptions.tsv`
- `tools/playground/a40f-icons-lab.html`

## Contracts
New rows: expander body animates and is instant under Reduce motion; sidebar bar follows the selected row; page change rises 6 px in 167 ms; no Segoe icon remains; Settings pieces follow chrome size.

## Approve
User, 2026-12-01: "Approve" (includes downloading the Filled font; done: `FluentSystemIcons-Filled.ttf` from microsoft/fluentui-system-icons main, 2.58 MB). Branch and worktree already exist, so `tools/approve.ps1` was not run.

## For Codex
(Filled per run after Approve; roles terra for 1-2, worker for 3, quick for 4, terra for 5.)

## Check
Verdict: accepted
- Build: Codex terra runs b1, b2, b4, b5, b6 and worker b3 (26 min), all exit 0; selftest hang in b1 (check called from `Run.cs`) fixed in b2. Haiku made four few-line fixes (3 lab mismatches, color-scan exclusion, tokens plus one `design-exceptions.tsv` row, sample search tag). `codex-use-check`: no Codex run under the exact task id (runs logged as `-bN`) and the Haiku edits; informational.
- Gate (tip): build 0 warnings, selftest, seam, tokens, contract, format, loop-lint PASS; Scope WARN (new library files beyond the card list, loose scope); Size WARN (`SettingsWindow.cs` 1033 to 1167, A39c splits it); LoopLint WARN (card 5.9 KB). Survival FAIL, reasons: lines earlier children wrote that this item replaces on purpose: A40c `SettingsParts` chevron/glyph, `SettingsWindow` glyph, `Kit.IconButton`, `PadMenu`/`PadWindow` button lines now Fluent, `GlyphIcon` default size 20, builders list in `Controls.Buttons` (adds `RowButton`), `Controls.Tooltips` counts; A40d and A40e `SettingsParts` Popup/Child/Tag lines (builders deleted), `MenuTokens` glyph 16 to 20; `DesignHash` (every child). T24-survival-exceptions. Ready gate run without `-Umbrella`.
- Review (Codex Sol, `.coord/reports/A40f-settings-kit.review.md`): rework on one major: Control colors sample lost its search tag. Fixed with a check (`Control colors sample stays searchable`). Justified: search expanders open when a result matches (children would be hidden). Unproven (hand test): RowButton pressed wash, focus restore.
- Bounds: within plan. Differences: shared `RowButton`; Codex edited STATUS in b1 (reverted); Settings open-time and after-baseline taken at hand test.
- Misses: b1 check called from `Run.cs` (found at selftest hang; cause code; caught by hang; lesson: register controls checks through `Contracts.cs`).
- Rework rounds r2 to r5 (user hand test): tile fade and height morph, rows stay put and look cross-fade, slotted-notes toggle (note_pin), corner gaps, pinned border, Float below bar, pill morph; each round selftest PASS. Codex runs r3, r4 and r5 hit the 45 min limit and finished in a continuation run (misses: too many items per brief, full build and selftest per cycle; lesson: split briefs, Claude runs gate and design hash; trial noted).
- Tidy-up (commit review): 27 commits folded into 8 by piece of work, rebased on the umbrella tip; tag `a40f-pretidy` kept; gate at the tip: build 0 warnings, selftest, seam, tokens, contract, format, loop-lint PASS (one whitespace fail in two selftest files fixed and amended); Scope and Size WARN as before (loose scope, `SettingsWindow.cs` 1033 to 1237, A39c splits it).
- Speed (2026-12-01, bfecad08, Red slot, 19 runs, 0 unfocused): median 28.3 ms, p95 31.8 ms, sync median 12.1 ms. Before (ad8b20a5): 29.8, 35.1, 10.9. Show to focus not slower (median down 1.5 ms); sync part up 1.2 ms, within run noise.
- Final Codex review of reworks r2 to r5 (`.coord/reports/A40f-settings-kit-r5.review.md`, Sol): rework, 1 major (palette chip labels used the window ink on the chip canvas, could be unreadable) and 1 minor (leaving Tint row jumped to the end of its card). Both fixed by Haiku (4 lines in `SettingsParts.cs` and `LayoutMorph.cs`), test expectation and DesignHash updated, gate PASS at the new tip. Unproven, not fixed (no repro): short tweens not cancelled when their window closes mid-run; one focus callback without a generation guard; `LookFade.Capture` bitmap not disposed if Render throws.
- Re-review of the two fixes (`.coord/reports/A40f-settings-kit-r6.review.md`, Sol): accept, no findings; both fixes confirmed, no regression. Tidy-up redone for the per-commit selftest rule: 3 commits (card and font; Settings kit, icons and contracts; hand-test rework and check), tag `a40f-pretidy2` keeps the older history; card Files now lists the csproj.

## Hand test
User, 2026-12-01 (red dev copy, after r4): "hand test passed". Rounds r2 to r4 fixed the findings the user raised during the test (tile and height animation, rows staying put, look cross-fade, slotted-notes toggle with note_pin). The user's extra pad-chrome asks (bar morph on view switch, pinned border, equidistant corner gaps at 32 and 40 px, Float below bar, pin inset) are new scope, not A40f. Speed baseline still to take (user: last, after everything else).
User, 2026-12-01 (red dev copy, after r5): "its good enough, hand test passed." (r5: equal corner gaps 32/40, pinned border, Float below bar, pill morph). Pin inset went to A42-pin-inset.

## Rework r2
User hand test 2026-12-01: tile selection (Blank to Dotted) and row-count height changes (Pattern weight) had no animation. Fixed in `A40f-settings-kit-r2` (SettingsTile, LayoutMorph); selftest PASS, gate passes except umbrella Survival (same reasons as above). Hand test pending again.
