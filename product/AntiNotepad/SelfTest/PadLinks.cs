// Characterizes plain URL hit boundaries in a windowless text view.
using AntiNotepad.Editor;
using AntiNotepad.Model;
using Avalonia;
using AvaloniaEdit;
using AvaloniaEdit.Rendering;

namespace AntiNotepad;

internal static partial class SelfTest
{
    private static bool PadLinksChecks(out string report)
    {
        var editor = new TextEditor();
        const string url = "https://example.com";
        editor.Text = url + " suffix";
        var view = editor.TextArea.TextView;
        view.Measure(new Size(800, 200));
        view.Arrange(new Rect(0, 0, 800, 200));
        view.EnsureVisualLines();
        var line = view.VisualLines[0];
        var textLine = line.TextLines[0];
        var left = line.GetTextLineVisualXPosition(textLine, 0);
        var right = line.GetTextLineVisualXPosition(textLine, textLine.Length);
        var top = line.GetTextLineVisualYPosition(textLine, VisualYPosition.LineTop);
        var bottom = line.GetTextLineVisualYPosition(textLine, VisualYPosition.LineBottom);
        var middle = (top + bottom) / 2;
        var start = LinkHitTesting.PlainUrlAt(view, new Point(left + 1, middle)) == url;
        var lastX = line.GetTextLineVisualXPosition(textLine, url.Length - 1);
        var endX = line.GetTextLineVisualXPosition(textLine, url.Length);
        var end = LinkHitTesting.PlainUrlAt(view, new Point((lastX + endX) / 2, middle)) == url
            && LinkHitTesting.PlainUrlAt(view, new Point(endX + 1, middle)) is null;
        var edges = LinkHitTesting.PlainUrlAt(view, new Point(right, middle)) is null
            && LinkHitTesting.PlainUrlAt(view, new Point(left + 1, bottom)) is null
            && LinkHitTesting.PlainUrlAt(view, new Point(left + 1, bottom - 1)) == url;
        report = $"start={start}; URL end={end}; edges={edges}";
        return start && end && edges;
    }
}
