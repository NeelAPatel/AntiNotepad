# wrap-under-text

## Problem
Wrapped continuations should preserve the text alignment of a list or indented line.

## Example
A nested bullet wraps under its text; numbered items, checkboxes and indented plain lines follow their own text columns.

## Not this
A continuation starting at the marker or the left edge instead of the text column.

## Values
[WrapIndent](../../product/AntiNotepad/Editor/WrapIndent.cs) provides the text offset; [TextView](../../third_party/AvaloniaEdit/Rendering/TextView.cs) measures the corresponding width using the rendered text.

## Say
Like wrap-under-text.

## Source
[Wrap plan](../../.coord/tasks/A22-wrap-hanging-indent.md).
