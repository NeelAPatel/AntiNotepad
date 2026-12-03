// Creates palette-aware text for application controls.
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls;

/// <summary>Creates text with the shared alignment and typography defaults.</summary>
internal static class UiText
{
    /// <summary>Creates a text block with the supplied color and typography.</summary>
    public static TextBlock Create(string text, Color color, double size = Typography.Body, FontWeight weight = Typography.Regular) =>
        new() { Text = text, Foreground = new SolidColorBrush(color), FontSize = size, FontWeight = weight, VerticalAlignment = VerticalAlignment.Center };
}
