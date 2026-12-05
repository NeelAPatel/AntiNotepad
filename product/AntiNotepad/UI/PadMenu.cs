// Maps editor menu entries to the shared stock flyout library.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using AntiNotepad.Editor;
using AntiNotepad.Model;
using AntiNotepad.Platform;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Menus;

namespace AntiNotepad.UI;

/// <summary>Maps the pad's editor commands to the shared menu flyout.</summary>
internal static class PadMenu
{
    internal static readonly string[] ActionLabels = ["Delete", "Cut", "Copy", "Paste"];

    /// <summary>Shows the mapped editor commands from the pointer location.</summary>
    public static void Show(Control anchor, IReadOnlyList<MenuEntry> entries, Palette palette, Model.Settings settings)
    {
        var flyout = MenuStyle.CreateFlyout(palette, Map(entries), settings.MenuActionRow, settings.MenuColorIcons, ConfigurePopup);
        TextOptions.SetTextRenderingMode(anchor, TextRenderingMode.Antialias);
        flyout.ShowAt(anchor, showAtPointer: true);
    }

    /// <summary>Builds the shared presenter for deterministic menu design capture.</summary>
    private static Control BuildMenu(IReadOnlyList<MenuEntry> entries, Palette palette, Model.Settings settings, Action close) =>
        MenuStyle.CreatePreview(palette, Map(entries), settings.MenuActionRow, settings.MenuColorIcons);

    /// <summary>Copies editor entries into records that do not expose the Editor namespace to Controls.</summary>
    private static IReadOnlyList<MenuSpec> Map(IReadOnlyList<MenuEntry> entries) => entries.Select(entry => new MenuSpec(
        entry.Header,
        entry.Keys,
        entry.Icon,
        entry.Click,
        entry.Enabled,
        entry.Children is null ? null : Map(entry.Children))).ToArray();

    /// <summary>Configures the native flyout and submenu windows with the app's transparent popup surface.</summary>
    private static void ConfigurePopup(Control content)
    {
        if (TopLevel.GetTopLevel(content) is not { } host) return;
        host.TransparencyLevelHint = [WindowTransparencyLevel.Transparent];
        host.Background = Brushes.Transparent;
        DesktopPlatform.ConfigurePopupWindow(host);
    }
}
