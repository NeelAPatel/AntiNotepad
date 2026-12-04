// Registers Settings pages in sidebar order.
using Avalonia.Controls;
using AntiNotepad.UI.Settings.Pages;
namespace AntiNotepad.UI.Settings;
/// <summary>Creates one set of pages per window.</summary>
internal static class SettingsPages
{
    internal static IReadOnlyList<ISettingsPage> Create(bool devControls) =>
    [
        new ThemePage(),
        new UiPage(),
        new EditorPage(),
        new FeelPage(),
        new SystemPage(),
        new ShortcutsPage(),
        new StoragePage(),
        new AboutPage(), new ExperimentalPage(),
    ];
}
