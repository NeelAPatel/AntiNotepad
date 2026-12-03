// Nested Settings rows under an expander.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using AntiNotepad.Theme;
namespace AntiNotepad.UI.Controls.Settings;

/// <summary>Builds an indented sub-row with an optional full-width control.</summary>
internal sealed class SettingsSubItem : Border
{
    internal string? Key { get; set; }

    public SettingsSubItem(Palette p, string title, Control control, bool iconSlot = true, bool wide = false)
    {
        MinHeight = ChromeTokens.Size.SettingsSecondaryRowMinHeight;
        Padding = new Thickness(iconSlot ? SettingsTokens.SubIndent : Space.L, Space.S, Space.L, Space.S);
        Background = SettingsPaint.Band(p);
        if (wide) { Child = control; return; }
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        grid.Children.Add(SettingsItem.Text(title, SettingsPaint.Title(p), Typography.Body));
        control.Margin = new Thickness(Space.L, 0, 0, 0); control.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(control, 1); grid.Children.Add(control); Child = grid;
    }
}
