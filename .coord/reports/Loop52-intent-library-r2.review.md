# Loop52-intent-library lens review

## Findings (proven)
1. [major] docs/intent/wrap-under-text.md:13 - The entry says actual glyph widths are measured in `WrapIndent.cs`, but that file returns a character offset (`product/AntiNotepad/Editor/WrapIndent.cs:17` and `:24`); `third_party/AvaloniaEdit/Rendering/TextView.cs:1128` receives that offset and measures it at `:1136`. A reader following Values reaches the wrong governing measurement. This breaks the card's After 3 requirement to link the governing measurement's source (`.coord/tasks/Loop52-intent-library.md:37`) and its fresh-reader check (`:56`). Link the measurement in TextView as well, and describe WrapIndent as the offset provider.

## Pending rows
- None.

## Behavior changes check
Reports' combined lists match the diff: lint and gate coverage, named entries and card guidance. The r2 report's sandboxed gate failure is superseded for this review by the item chat's separately reported passing offline gate; I did not independently rerun it.

## Scope and plan check
The implementation hunks serve the plan; no product, glossary, design contract, decisions or lab changes. The intent entries and linked tracked sources were inspected against the card's Never lines and failure rules. The incorrect measurement location is identified above. The r2 report records its incomplete sandboxed gate and deviations.

## Unproven risks
- None.

## Checks run
- Read `git diff dev...HEAD`, both build reports, card and round brief; inspected every entry, linked source and relevant product code.
- Checked tracked status of the local source links and the measurement path in the vendored editor.
- Loop lint: PASS (84 files), with existing budget warnings.
- Build and selftest not rerun as instructed; the item chat reports the offline gate passed outside the sandbox.

VERDICT: rework
