# A40c-button-tip-r2 lens review

Reviewed HEAD `466f627`, card, round brief, both builder reports, first review and r2 gate. Offline; product code read-only. Requested `HEAD~1...HEAD -- product` is empty (HEAD adds the review brief); reviewed actual fixes `a77b20c..HEAD -- product` and whole item `refactor/A40-ui-library...HEAD -- product`.

## Findings (proven)

1. [major] `product/AntiNotepad/UI/Controls/Buttons/UiButton.cs:97` - Per-state Filled text fallback introduces an unreadable transition when text changes between dark and white. `ButtonPaint.cs:21` now selects ink against each state's fill. For Snow, rest is `#111111` on `#2F7CF6`, hover is white on `#296DD8`. `UiButton.cs:91-97` interpolates both fill and text RGB through gray over 83 ms (`:104-106`). At interpolation amount .5, text is `#888888` on `#2C74E7`: **1.2448:1**, below 4.5:1. `Motion/Anim.cs:24-27` supplies intermediate amounts for attached controls; detached selftest controls snap to the endpoint (`:16-18`). Independent arithmetic reproduced this from current source formulas. A normal Filled text button without a Color override triggers this; current production callers still default to Plain, but the new shared Filled capability fails its contrast promise. Smallest fix: choose automatic Filled ink against the interpolated face each frame instead of interpolating opposite text colors; preserve explicit caller colors. Add a transition sweep. `SelfTest/Controls.Buttons.cs:53-58` checks only endpoints.

## Behavior changes check

Report's list vs diff: matches intended fixes; missing the transient contrast regression above. All five original code defects are corrected and have regression checks; Filled contrast remains incomplete during animation.

- Kit selectors remain limited to Button classes `plain` and `ui-button`, four states and the named template presenter (`Kit.cs:95-103`). Only PadMenu assigns `plain`; UiButton assigns `ui-button`. Both InputStyles callers (PadWindow and SettingsWindow) retain their scope. Menu recipe unchanged.
- `Contrast.OnAccent(Palette)` retains its result by forwarding Accent. Its only callers are `SelfTest/Contrast.cs:43` and `Controls.Buttons.cs:88`. The new overload's only product caller is ButtonPaint; UI propagation causes finding 1.
- Whole-item Palette diff contains only Paper/Ink Accent changes. Caret consumers in Editor/Motion, SettingsWindow, SettingsParts and SearchOverlay receive original defaults. Customize's explicit Accent/Caret/Selection override is unchanged. Accent consumers in renderers/gutter, pin ring, menu/bar, Settings, search and recorder retain the intended semantic role.
- ShortcutGap is consumed only by Tip's shortcut margin. Other token uses, skin/cache/null handling, eight call sites and keyboard hooks are unchanged by r2.

## Scope and plan check

In plan: five fixes, regression checks, design hash and generated token table. No unrelated r2 product hunks or unlisted scope changes. Accepted limitations from the first review are not reopened.

## Lab match

P/ and K/ mean Proposed/ and Kit/ under `C:/Users/Neel/AppData/Local/Claude-Data/claude_pzs8sxrjxfjjc/side-session-notes/local_fdc34f74-a5e0-4f81-8dcc-558ec877a463/control-lab/lab/`. R/ means `F:/LocalVSProj/Visual Studio Apps/AntiQuickPad/docs/research/control-library/`. Sources reread in this review.

1. Lab match - Menu chrome: restores pre-item suppression for `plain` alongside `ui-button` (`UI/Kit.cs:95-103`); source regression check at `SelfTest/Controls.Buttons.cs:122-125`. No lab numeric constant applies; existing menu recipe is the approved target.
2. Lab match - Caret/Accent: `Theme/Palette.cs:33-46` matches K/Palette.cs:33-46: Paper Caret `#C2571A`, Ink Caret `#F2B84B`; accents `#AF5B00` / `#FFA554`. Caret regression check at Controls.Buttons.cs:28-30; base diff confirms other values unchanged.
3. Lab match - Filled endpoints: ButtonPaint.cs:41-50 and ButtonTokens.cs:30 match P/ProposedPaint.cs:12,30-35: .12/.24 toward white in dark, black in light. Independent Snow calculation and explicit selftest give hover `#296DD8`, pressed `#245EBB`. All 72 palette/accent endpoint combinations pass; minimum Filled ratio 4.5543:1 (Ink + Indigo hover). Transition contrast fails finding 1.
4. Lab match - Glyph hover: UiButton.cs:142 uses HoverWash = Win11Faster = 83 (`Motion/MotionTokens.cs:14-15`) both ways, matching P/ActionButton.States.cs:33-34, K/MotionTokens.cs:14 and R/rules/LOCKED-DECISIONS.md:29 (decision 20). Source check at Controls.Buttons.cs:126-130 excludes Win11Fast from UiButton.
5. Lab match - Shortcut gap: TooltipTokens.cs:14 and Tip.cs:76 use 16 px, matching P/Tip.cs:23 and R/principles/TOOLTIP-PRINCIPLES.md:21. Controls.Tooltips.cs:38-43 inspects the constructed shortcut's actual Margin.Left.

## Unproven risks

- Live appearance, popup clipping, keyboard presentation and after-speed measurements remain the item's outstanding hand checks; offline checks do not establish those outcomes.

## Checks run

- Read round/whole-item hunks and shared callers against the skill checklist; no additional proven regression found.
- `dotnet build product/AntiNotepad --no-restore -c Debug -o build/A40c-button-tip-r2-review -p:NuGetAudit=false`: exit 0, 0 errors, two NU1900 vulnerability-data warnings from existing restore assets. Reviewer build does not reproduce the supplied gate's zero-warning result; no restore requested.
- Isolated `dotnet build/A40c-button-tip-r2-review/AntiNotepad.dll --selftest`: exit 0, SELFTEST PASS; 57 contracts, 55 pass, 1 manual, 1 deferred. Design hash matches builder report. All style/state palette/accent capability checks pass.
- Independent Python arithmetic reading current Palette.cs: all 72 combinations and four Filled endpoint states >=4.5:1; Snow fills match lab. Transition sweep reproduces finding 1; Snow midpoint 1.2448:1. Formula/source verification, not live rendering evidence.
- `git diff --check refactor/A40-ui-library...HEAD -- product`: pass. Supplied r2 gate reports PASS; full gate not rerun.
- No product source files, STATUS, external labs, branch or index edited. Report written; reviewer build/data remain under `build/A40c-button-tip-r2-review` because automatic approval review rejected recursive cleanup as blocked by policy.

VERDICT: rework
