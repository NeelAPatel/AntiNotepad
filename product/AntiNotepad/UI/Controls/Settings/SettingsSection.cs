// Settings section label.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using AntiNotepad.Theme;
namespace AntiNotepad.UI.Controls.Settings;

/// <summary>Builds the uppercase section label used in panels.</summary>
internal static class SettingsSection
{
    public static Control Make(Palette p, string title) => new TextBlock { Text = title.ToUpperInvariant(), Foreground = new SolidColorBrush(p.Faint), FontSize = Typography.Micro, FontWeight = Typography.Strong, LetterSpacing = Typography.CapsLetterSpacing, Margin = new Thickness(Space.S, Space.Xl, 0, Space.Nudge) };
}
