// The Experimental Settings page: switches for look changes still being judged, applied live.
using Avalonia.Controls;
using AntiNotepad.Model;
using AntiNotepad.Theme;

namespace AntiNotepad.UI;

internal sealed partial class SettingsWindow
{
    /// <summary>Copies the experimental settings into the runtime switches that controls and chrome read when they are built.</summary>
    internal static void ApplyExperimental(Settings settings)
    {
        ControlContrast.Strict = settings.ControlColors == "strict";
        ButtonTokens.Box = settings.ChromeButtonSize == "40" ? ButtonTokens.LargeTarget : ButtonTokens.Target;
    }

    private void ExperimentalPage(StackPanel page)
    {
        page.Children.Add(Group("Look"));
        page.Children.Add(Card(
            Row(() => Fl(Icons.Accent), "Control colors", "Switches, segments, text fields and sliders: lab colors, or higher-contrast outlines and labels.",
                () => Choices([("lab", "Lab"), ("strict", "Stricter contrast")], S.ControlColors, v => Set(() => S.ControlColors = v, rows: true))),
            Row(() => Fl(Icons.UiTab), "Chrome button size", "Box around pad and chrome icon buttons; the icon stays 20 px.",
                () => Choices([("32", "32 px"), ("40", "40 px")], S.ChromeButtonSize, v => Set(() => S.ChromeButtonSize = v, rows: true)))));
    }
}
