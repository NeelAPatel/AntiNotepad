using AntiNotepad.UI.Settings;
// Checks the visible Settings section order and page headings.
using System.Reflection;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using AntiNotepad.Model;
using AntiNotepad.UI;
using AntiNotepad.UI.Controls.Settings;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks the sidebar labels and their corresponding page headings.</summary>
    private static bool SettingsPagesChecks(out string report)
    {
        using var fixture = new DataSafetyFixture();
        var notes = new NotesSession(fixture.Store, fixture.Folder, fixture.Folder, null, _ => { });
        var window = new SettingsWindow(fixture.Store.SettingsService, fixture.Pad, true, notes);
        var sidebar = window.GetLogicalDescendants().OfType<SettingsSidebar>().Single();
        string[] names = ["Theme", "UI", "Editor", "Feel", "System", "Shortcuts", "Storage", "About", "Experimental"];
        string[] ids = ["theme", "ui", "editor", "feel", "system", "shortcuts", "storage", "about", "experimental"];
        var failures = new List<string>();
        if (!sidebar.Labels.Select(label => label.Text).SequenceEqual(names)) failures.Add("sidebar order and labels");
        var build = typeof(SettingsWindow).GetMethod("BuildSection", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (var i = 0; i < ids.Length; i++)
        {
            var page = (StackPanel)build.Invoke(window, [ids[i], false, null])!;
            if (page.Children.FirstOrDefault() is not TextBlock heading || heading.Text != names[i]) failures.Add($"{ids[i]} heading");
        }
        report = failures.Count == 0 ? "nine sidebar sections and headings" : string.Join("; ", failures);
        return failures.Count == 0;
    }
}
