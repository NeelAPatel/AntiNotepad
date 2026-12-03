// Settings panel title and close action.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Buttons;
namespace AntiNotepad.UI.Controls.Settings;

/// <summary>Builds the shared panel title and close button.</summary>
internal static class SettingsHeader
{
    public static Control Make(Palette p, string title, Action close)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(Space.S, 0, 0, 0) };
        grid.Children.Add(SettingsItem.Text(title, p.Ink, Typography.PanelTitle, Typography.Strong));
        var button = UiButton.Create(new ButtonSpec { Icon = Icons.Close, Name = "Close (Esc)", Click = close, Width = ButtonTokens.Box, Height = ButtonTokens.Box }, p);
        button.VerticalAlignment = VerticalAlignment.Center; Grid.SetColumn(button, 1); grid.Children.Add(button); return grid;
    }
}
