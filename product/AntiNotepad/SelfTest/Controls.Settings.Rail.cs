// Checks that the Settings rail faces share one left and right edge.
using AntiNotepad.Model;
using AntiNotepad.Theme;
using AntiNotepad.UI;
using AntiNotepad.UI.Controls;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Settings;
using AntiNotepad.UI.Settings;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;

namespace AntiNotepad;

/// <summary>Contains the offline Settings rail edge check.</summary>
internal static partial class SelfTest
{
    /// <summary>Checks the visible rail faces share both edges at each chrome size.</summary>
    private static bool SettingsRailEdgesChecks(out string report)
    {
        using var fixture = new DataSafetyFixture();
        using var log = new RuntimeLog();
        var savedBox = ButtonTokens.Box;
        var savedPreview = ControlsPreview.AvailableForTesting;
        var details = new List<string>(); var ok = true;
        try
        {
            ControlsPreview.AvailableForTesting = true;
            foreach (var box in new[] { ButtonTokens.Target, ButtonTokens.LargeTarget })
            {
                ButtonTokens.Box = box;
                var notes = new NotesSession(fixture.Store, fixture.Folder, fixture.Folder, null, log.Write);
                var window = new SettingsWindow(fixture.Store.SettingsService, fixture.Pad, true, notes, devControls: true);
                var root = (Control)window.Content!;
                root.Measure(new Size(window.Width, window.Height));
                root.Arrange(new Rect(0, 0, window.Width, window.Height));
                var search = root.GetLogicalDescendants().OfType<TextField>().SingleOrDefault(field => AutomationProperties.GetName(field.Box) == "Find a setting") ?? throw new InvalidOperationException("search missing");
                var sidebar = root.GetLogicalDescendants().OfType<SettingsSidebar>().Single();
                var face = sidebar.Buttons[0].GetLogicalDescendants().OfType<Border>().FirstOrDefault(border => border.Height == SettingsTokens.SidebarRow) ?? throw new InvalidOperationException("item face missing");
                var button = ((StackPanel)sidebar.Parent!).Children.OfType<Button>().Single();
                (double Left, double Right) Edges(Control control)
                {
                    var point = control.TranslatePoint(default, root) ?? throw new InvalidOperationException("Rail control is not in the window visual tree.");
                    return (point.X, point.X + control.Bounds.Width);
                }
                var a = Edges(search.Face);
                var b = Edges(face);
                var c = Edges(button);
                ok &= Math.Abs(a.Left - b.Left) <= .5 && Math.Abs(a.Right - b.Right) <= .5
                    && Math.Abs(c.Left - b.Left) <= .5 && Math.Abs(c.Right - b.Right) <= .5;
                details.Add($"{box:0} px: search {a.Left:0.##}-{a.Right:0.##}, item {b.Left:0.##}-{b.Right:0.##}, button {c.Left:0.##}-{c.Right:0.##}");
            }
        }
        finally
        {
            ButtonTokens.Box = savedBox;
            ControlsPreview.AvailableForTesting = savedPreview;
        }
        report = string.Join("; ", details);
        Console.WriteLine("SETTINGS RAIL EDGES " + report);
        return ok;
    }
}
