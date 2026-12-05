// The empty-note and load-error hint displayed over the editor.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Theme;

namespace AntiNotepad.Editor;

/// <summary>Owns the appearance and content of the editor hint.</summary>
internal sealed class LoadHint
{
    /// <summary>The text control shown over the editor; PadView adds it to the visual tree.</summary>
    public TextBlock View { get; } = new TextBlock();

    public LoadHint()
    {
        View.IsHitTestVisible = false;
        View.Margin = new Thickness(Space.EditorHintLeftInset, Space.EditorHintTopInset, Space.EditorTextInsetRight, 0);
        View.TextWrapping = TextWrapping.Wrap;
        View.VerticalAlignment = VerticalAlignment.Top;
        View.HorizontalAlignment = HorizontalAlignment.Left;
    }

    public void ApplyLook(FontFamily font, double size, Palette palette, bool error)
    {
        View.FontFamily = font; View.FontSize = size;
        View.Foreground = error ? new SolidColorBrush(palette.Error, Paint.ErrorHint) : new SolidColorBrush(palette.Faint);
    }

    public void ApplyMargin(double left, double right) =>
        View.Margin = new Thickness(left + Space.EditorHintOffset, Space.EditorHintTopInset, right, 0);

    /// <summary>Returns the visible hint, or null when the document hides it.</summary>
    internal static string? HintText(string? loadHint, bool error, bool empty, int slot) =>
        loadHint is not null ? loadHint : !empty ? null : slot > 0
            ? $"Slot {slot} is empty.\n\nType here, or press Ctrl+Shift+{slot}\non any note to keep it in this slot."
            : "Start typing.\n\nLine 1 can switch modes:\nmath · list · timer · code py · clipboard";

    public void Update(string? loadHint, bool error, bool empty, int slot)
    {
        var text = HintText(loadHint, error, empty, slot);
        View.IsVisible = text is not null;
        // Preserve the old hidden text as well as the visible text.
        View.Text = text ?? HintText(null, error, true, slot);
    }
}
