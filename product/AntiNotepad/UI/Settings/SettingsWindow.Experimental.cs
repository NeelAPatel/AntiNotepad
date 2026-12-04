// The Experimental Settings page: switches for look changes still being judged, applied live.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using AntiNotepad.Model;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Toggles;

namespace AntiNotepad.UI.Settings;

internal sealed partial class SettingsWindow
{
    /// <summary>Copies the experimental settings into the runtime switches that controls and chrome read when they are built.</summary>
    internal static void ApplyExperimental(Model.Settings settings)
    {
        ControlContrast.Strict = settings.ControlColors == "strict";
        ButtonTokens.Box = settings.ChromeButtonSize == "40" ? ButtonTokens.LargeTarget : ButtonTokens.Target;
    }

    private void ExperimentalPage(StackPanel page)
    {
        page.Children.Add(Group("Look"));
        page.Children.Add(Card(
            Row(() => Fl(Icons.Accent), "Control colors", "Look at: field borders, the slider track, muted segment labels and placeholder text (Stricter makes them darker or lighter for contrast).",
                () => Choices([("lab", "Lab"), ("strict", "Stricter contrast")], S.ControlColors, v => Set(() => S.ControlColors = v, rows: true))),
            SubRow(null, SampleRow, wide: true, searchTag: "sub Control colors sample"),
            Row(() => Fl(Icons.UiTab), "Chrome button size", "Box around pad and chrome icon buttons; the icon stays 20 px. Takes effect on the pad's top row and Settings buttons.",
                () => Choices([("32", "32 px"), ("40", "40 px")], S.ChromeButtonSize, v => Set(() => S.ChromeButtonSize = v, rows: true)))));
    }

    /// <summary>A strip of real library controls, built with the current palette, so a Control colors change shows at once. Inert: it writes no setting.</summary>
    private Border SampleRow()
    {
        var strip = new WrapPanel { Orientation = Orientation.Horizontal };
        void Add(Control sample)
        {
            sample.Margin = new Thickness(0, Space.S, Space.Xl, Space.S);
            sample.VerticalAlignment = VerticalAlignment.Center;
            strip.Children.Add(sample);
        }
        var field = new TextField(_p, new TextFieldSpec { Placeholder = "Placeholder text", Name = "Sample text field" });
        field.Width = ChromeTokens.Size.SettingsSampleFieldWidth;
        Add(field);
        Add(new SegmentedControl(_p, new SegmentedSpec { Options = ["Selected", "Muted"], Selected = 0, Name = "Sample segments" }));
        Add(new UiToggle(_p, new UiToggleSpec { Value = false, Name = "Sample switch off" }));
        Add(new UiToggle(_p, new UiToggleSpec { Value = true, Name = "Sample switch on" }));
        var slider = new SliderField(_p, new SliderSpec(Min: 0, Max: 100, Step: 5, Value: 20));
        slider.Width = ChromeTokens.Size.SettingsSampleSliderWidth;
        Add(slider);
        return new Border { Padding = new Thickness(Space.L, Space.S), Child = strip, Tag = "Control colors sample" };
    }
}
