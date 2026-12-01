// Creates a Settings card and its separators.
using Avalonia;
using Avalonia.Controls;
using AntiNotepad.Theme;
namespace AntiNotepad.UI.Controls.Settings;

/// <summary>Wraps Settings rows in the shared clipped card.</summary>
internal static class SettingsGroup
{
    public static Border Hairline(Palette p) => new() { Height = Shape.Thin, Background = SettingsPaint.Line(p), IsHitTestVisible = false };
    public static Border Make(Palette p, params Control[] items)
    {
        var stack = new StackPanel();
        foreach (var item in items)
        {
            if (stack.Children.Count > 0) stack.Children.Add(Hairline(p));
            stack.Children.Add(item);
        }
        return new Border { Background = SettingsPaint.Card(p), BorderBrush = SettingsPaint.Line(p), BorderThickness = new Thickness(Shape.Thin), CornerRadius = new CornerRadius(Shape.Card), ClipToBounds = true, Child = stack };
    }
}
