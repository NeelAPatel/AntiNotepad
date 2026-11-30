I couldn’t save `.coord/reports/A40c-button-tip-r4.review.md`: this session permits filesystem reads only. Report text follows.

# A40c-button-tip-r4 lens review

## Findings (proven)

None.

## Behavior changes check

Report’s list matches the diff. Filled ink stays `#111111` across states with automatic text coloring; explicit caller colors retain precedence. `Contrast.OnAccent` has one remaining caller, the contrast selftest; its palette-accent behavior is preserved.

## Scope and plan check

In plan. Kit retains both `plain` and `ui-button` selectors. Against the parent branch, Paper Accent `#AF5B00` and Ink Accent `#FFA554` are the only palette changes; caret values remain intact. Filled tuning is confined to Filled paint. Count/dot geometry and explicit radius overrides remain intact. No size maximum was raised or show/hide implementation changed.

## Lab match

Product paths below are relative to `product/AntiNotepad`; lab paths refer to the supplied `control-lab/lab` sources, independently reread.

- Lab match — Icon radius **4**: `Theme/ButtonTokens.cs:25` → `Shape.Control`; matches `Proposed/ActionButton.cs:62` and `Kit/Shape.cs:8`.
- Lab match — Icon size **20 px**: `UI/Controls/Buttons/UiButton.cs:201`; matches `Proposed/ActionButton.cs:54`.
- Lab match — Target **32 default / 40 opt-in**: `Theme/ButtonTokens.cs:22-23`, `UI/Kit.cs:21`; matches `Proposed/ActionButton.cs:28` and `Kit/ChromeTokens.cs:19`.
- Lab match — Focus ring **83 ms, Tab only**: `UiButton.cs:90,95`; matches `Proposed/ActionButton.cs:65` and `ActionButton.States.cs:46`.
- Lab match — Selected tint **.30 dark / .24 light**: `Theme/ButtonTokens.cs:33`, `ButtonPaint.cs:51,60`; matches `Proposed/ProposedPaint.cs:22-23`.
- Lab match — Tooltip **ShowOnDisabled and keyboard focus**: `Tip.cs:47,52`; matches `Proposed/Tip.cs:49,52`.
- Lab match — Shortcut **measured width plus 16 px gap**: `Tip.cs:75,134`; matches `Proposed/Tip.cs:23`.
- Lab match — Disabled face **50%, 160 ms**: `UiButton.cs:109,126`; matches lab `ProposedPaint.DisOpacity`, `ActionButton.AnimateDisabled`, and `Kit/MotionTokens.cs:22`.
- Lab match — Hover **83 ms**, press immediate: `UiButton.cs:126,134,141`; matches `Proposed/ActionButton.States.cs:35,42,44`.

## Unproven risks

- Live focus appearance, disabled tooltips, clipping, and the required after-speed baseline remain unchecked.
- A shortcut wider than the tooltip’s 300 px inner budget produces a negative label width. No production caller currently supplies a separate shortcut; runtime validation was not established.
- Disabled fading shares the wash cancellation handle; interruption timing still needs a live check.

## Checks run

- Independent Python recomputation of the C# formulas: **22/22 rows, all 66 fills match exactly**. Every state passes 4.5:1; minimum **4.509795:1**.
- Custom `#123456`: minimum **4.518267:1 light**, **4.535509:1 dark**.
- Verified **25% OKLCH pastel lift**, **6% dark Pink start**, reference conversion/rounding, and fixed automatic ink.
- Reviewed diffs, callers, earlier findings, lab sources, selectors, tooltip tokens, palette changes, and animation paths.
- `git diff --check -- product docs tools`: pass.
- Supplied gate reports build/selftest PASS; reviewer did not rerun them. Runtime reflection probe was blocked by PowerShell language restrictions.
- No files or Git state changed.

VERDICT: accept

