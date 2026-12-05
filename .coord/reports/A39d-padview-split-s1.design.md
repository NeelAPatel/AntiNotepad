# A39d-padview-split Stage 1 design review (after r2)

Verdict: accept-with-followup (Claude design-reviewer, 2026-12-05). No blocker.

1. Folding still takes the whole PadView (Folding.cs:12,18); only ChevronGutter.Replace needs it. Later child A39-editor-seams-narrow, with the renderers, generators and colorizers that take PadView.
2. FoldAtCaretShortcut duplicates FoldAtCaret (PadView.cs:360); point PadWindow.Keys at FoldAtCaret. Rides with Stage 2.
3. Chip forwards InFence, MathLine, InlineResult (PadView.cs:345-347) beside public Chips; point Colorizers and Renderers at pad.Chips and delete the forwards. Rides with Stage 2.
4. PadView.cs usings for RegularExpressions, Imaging and Tooltips look unused. Rides with Stage 2.
