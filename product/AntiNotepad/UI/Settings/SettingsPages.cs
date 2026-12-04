// Registers Settings pages in sidebar order.
using Avalonia.Controls;
using AntiNotepad.UI.Settings.Pages;
namespace AntiNotepad.UI.Settings;
/// <summary>Creates one set of pages per window.</summary>
internal static class SettingsPages
{
    internal static IReadOnlyList<ISettingsPage> Create(bool devControls) =>
    [
        new Adapter("theme", "Theme", Icons.ThemeTab, (w,p,v) => w.ThemePage(p)),
        new Adapter("ui", "UI", Icons.UiTab, (w,p,v) => w.UiPage(p)),
        new Adapter("editor", "Editor", Icons.EditorTab, (w,p,v) => w.EditorPage(p,v)),
        new Adapter("feel", "Feel", Icons.FeelTab, (w,p,v) => w.FeelPage(p,v)),
        new Adapter("system", "System", Icons.System, (w,p,v) => w.SystemPage(p)),
        new Adapter("shortcuts", "Shortcuts", Icons.Keyboard, (w,p,v) => w.ShortcutsPage(p)),
        new Adapter("storage", "Storage", Icons.StorageTab, (w,p,v) => w.StoragePage(p)),
        new AboutPage(), new ExperimentalPage(),
    ];
    private sealed class Adapter(string id, string name, Icon icon, Action<SettingsWindow, StackPanel, bool> build) : ISettingsPage
    {
        public string Id => id;
        public string Name => name;
        public Icon Icon => icon;
        public void Build(StackPanel page, SettingsContext context, bool withPreview) => build(context.Window, page, withPreview);
    }
}
