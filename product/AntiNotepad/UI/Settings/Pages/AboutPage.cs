// Builds the About Settings page.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Toggles;

namespace AntiNotepad.UI.Settings.Pages;

/// <summary>Builds the About page.</summary>
internal sealed class AboutPage : ISettingsPage
{
    public string Id => "about";
    public string Name => "About";
    public Icon Icon => Icons.About;
    public void Build(StackPanel page, SettingsContext context, bool withPreview)
    {
        page.Children.Add(context.Group(AppInfo.Name));
        page.Children.Add(context.Card(
            context.Row(() => context.Fl(Icons.About), AppInfo.Label.Length == 0 ? $"{AppInfo.Name} {AppInfo.Version}" : $"{AppInfo.Name} {AppInfo.Version} ({AppInfo.Label})", $"{AppInfo.Description}\n{AppInfo.Copyright}", null),
            context.Row(() => context.Fl(Icons.Keyboard), "Keyboard shortcuts", "Every shortcut on one page", () => context.TextButton("Show", () => { context.Host.ShowResident(); context.Host.OpenHelp(); })),
            context.Row(() => context.Fl(Icons.RestoreDefaults), "Restore default settings", "Undo it from the pad's notice", () => context.TextButton("Restore", () => context.Host.ResetSettings()))));
    }

}
