// Stock text box resources and small text elements shared by input controls.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AntiNotepad.UI.Controls.Inputs;

/// <summary>Preserves stock text editing while removing its surrounding chrome.</summary>
internal static class FieldChrome
{
    public static TextBlock Text(string text, Color color, double size) => new() { Text = text, Foreground = new SolidColorBrush(color), FontSize = size };
    public static void StripChrome(TextBox box)
    {
        box.MinHeight = 0;
        foreach (var key in new[] { "TextControlBackground", "TextControlBackgroundPointerOver", "TextControlBackgroundFocused", "TextControlBackgroundDisabled", "TextControlBorderBrush", "TextControlBorderBrushPointerOver", "TextControlBorderBrushFocused", "TextControlBorderBrushDisabled" }) box.Resources[key] = Brushes.Transparent;
        box.Resources["TextControlBorderThemeThickness"] = new Thickness(0);
        box.Resources["TextControlBorderThemeThicknessFocused"] = new Thickness(0);
    }
}
