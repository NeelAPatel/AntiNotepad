// Presents keyboard shortcuts and modes in the pad so users can find commands without leaving it.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Settings;

namespace AntiNotepad.UI;

/// <summary>F1 cheat sheet. Everything here works without the mouse.</summary>
internal sealed class HelpOverlay : ScrollViewer
{
    private static readonly (string Section, (string Keys, string What)[] Rows)[] Modes =
    [
        ("Line 1 modes", [("math", "Live answers, variables, units, %, sum"), ("list", ""), ("timer", "25m focus · Enter starts"), ("code py", "Syntax colors"), ("clipboard", "Collects what you copy")]),
    ];

    internal static string ListDescription(string value) => value switch
    {
        "check" => "Every line gets a checkbox",
        "number" => "Every line is numbered",
        _ => "Every line gets a bullet",
    };

    public HelpOverlay(PadWindow window, Palette p)
    {
        Margin = new Thickness(Space.M, Space.L, Space.M, ChromeTokens.HelpOverlayBottomMargin);
        HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled;
        var panel = new StackPanel { Margin = new Thickness(Space.S, 0, Space.L, Space.M) };
        panel.Children.Add(SettingsHeader.Make(p, "Shortcuts", window.CloseOverlay));
        foreach (var group in ShortcutMap.HelpRows(window.Shortcuts).GroupBy(row => row.Section))
        {
            panel.Children.Add(SettingsSection.Make(p, group.Key));
            foreach (var row in group)
            {
                var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Margin = new Thickness(ChromeTokens.MetaSpacing, ChromeTokens.BadgeTopPadding + ChromeTokens.BadgeBottomPadding) };
                var key = new Border
                {
                    Background = new SolidColorBrush(p.Ink, Paint.HelpWash(p.Dark)),
                    CornerRadius = new CornerRadius(Shape.Key),
                    Padding = new Thickness(ChromeTokens.BadgeHorizontalPadding, ChromeTokens.BadgeBottomPadding),
                    MinWidth = Space.HelpKeyColumnWidth,
                    Child = new TextBlock
                    {
                        Text = row.Keys,
                        FontFamily = new FontFamily(Typography.MonoFamily),
                        FontSize = Typography.Caption,
                        Foreground = new SolidColorBrush(p.Ink)
                    }
                };
                var text = new TextBlock { Text = row.Help, Foreground = new SolidColorBrush(p.Muted), FontSize = Typography.Label, Margin = new Thickness(ChromeTokens.FirstItemInset, 0, 0, 0), TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
                grid.Children.Add(key);
                Grid.SetColumn(text, 1); grid.Children.Add(text);
                panel.Children.Add(grid);
            }
        }
        foreach (var (section, rows) in Modes)
        {
            panel.Children.Add(SettingsSection.Make(p, section));
            foreach (var (keys, what) in rows)
            {
                var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Margin = new Thickness(ChromeTokens.MetaSpacing, ChromeTokens.BadgeTopPadding + ChromeTokens.BadgeBottomPadding) };
                var key = new Border
                {
                    Background = new SolidColorBrush(p.Ink, Paint.HelpWash(p.Dark)),
                    CornerRadius = new CornerRadius(Shape.Key),
                    Padding = new Thickness(ChromeTokens.BadgeHorizontalPadding, ChromeTokens.BadgeBottomPadding),
                    MinWidth = Space.HelpKeyColumnWidth,
                    Child = new TextBlock
                    {
                        Text = keys,
                        FontFamily = new FontFamily(Typography.MonoFamily),
                        FontSize = Typography.Caption,
                        Foreground = new SolidColorBrush(p.Ink)
                    }
                };
                var text = new TextBlock { Text = keys == "list" ? ListDescription(window.Settings.ListDefault) : what, Foreground = new SolidColorBrush(p.Muted), FontSize = Typography.Label, Margin = new Thickness(ChromeTokens.FirstItemInset, 0, 0, 0), TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
                grid.Children.Add(key);
                Grid.SetColumn(text, 1); grid.Children.Add(text);
                panel.Children.Add(grid);
            }
        }
        Content = panel;
        Focusable = true;
        Avalonia.Threading.Dispatcher.UIThread.Post(() => Focus());
    }
}
