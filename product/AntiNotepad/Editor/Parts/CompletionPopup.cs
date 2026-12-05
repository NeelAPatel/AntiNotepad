// Creates the editor completion window and its rows.
using Avalonia.Controls;
using Avalonia.Media;
using AvaloniaEdit.CodeCompletion;
using AntiNotepad.Theme;

namespace AntiNotepad.Editor;

/// <summary>Builds completion presentation while completion commands remain in the editor.</summary>
internal static class CompletionPopup
{
    public static CompletionWindow Create(PadView pad, int start, IEnumerable<ICompletionData> items)
    {
        var p = pad.Palette;
        var window = new CompletionWindow(pad.Editor.TextArea)
        {
            StartOffset = start,
            CloseWhenCaretAtBeginning = true,
            CloseAutomatically = true,
            MinWidth = ChromeTokens.Size.CompletionWindowMinWidth,
            Width = ChromeTokens.Size.CompletionWindowWidth,
        };
        window.CompletionList.Foreground = new SolidColorBrush(p.Ink);
        window.CompletionList.Background = new SolidColorBrush(p.Surface);
        foreach (var item in items) window.CompletionList.CompletionData.Add(item);
        return window;
    }

    public static object Row(string text, string summary, Palette palette, double width) => new StackPanel
    {
        Orientation = Avalonia.Layout.Orientation.Horizontal,
        Spacing = Space.M,
        Children =
        {
            new TextBlock { Text = text, FontWeight = Typography.Strong, Foreground = new SolidColorBrush(palette.Keyword), MinWidth = width },
            new TextBlock { Text = summary, Foreground = new SolidColorBrush(palette.Muted), FontSize = Typography.Small, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center },
        }
    };
}
