// Builds the Experimental Settings page.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Toggles;

namespace AntiNotepad.UI.Settings.Pages;

/// <summary>Builds the Experimental page.</summary>
internal sealed class ExperimentalPage : ISettingsPage
{
    public string Id => "experimental";
    public string Name => "Experimental";
    public Icon Icon => Icons.AppData;
    public void Build(StackPanel page, SettingsContext context, bool withPreview)
    {
        page.Children.Add(context.Group("Look"));
        page.Children.Add(context.Card(
            context.Row(() => context.Fl(Icons.Accent), "Control colors", "Look at: field borders, the slider track, muted segment labels and placeholder text (Stricter makes them darker or lighter for contrast).",
                () => context.Choices([("lab", "Lab"), ("strict", "Stricter contrast")], context.S.ControlColors, v => context.Set(() => context.S.ControlColors = v, rows: true))),
            context.SubRow(null, () => SampleRow(context), wide: true, searchTag: "sub Control colors sample"),
            context.Row(() => context.Fl(Icons.UiTab), "Chrome button size", "Box around pad and chrome icon buttons; the icon stays 20 px. Takes effect on the pad's top row and Settings buttons.",
                () => context.Choices([("32", "32 px"), ("40", "40 px")], context.S.ChromeButtonSize, v => context.Set(() => context.S.ChromeButtonSize = v, rows: true)))));
    }

    /// <summary>A strip of real library controls, built with the current palette, so a Control colors change shows at once. Inert: it writes no setting.</summary>
    private static Border SampleRow(SettingsContext context)
    {
        var strip = new WrapPanel { Orientation = Orientation.Horizontal };
        void Add(Control sample)
        {
            sample.Margin = new Thickness(0, Space.S, Space.Xl, Space.S);
            sample.VerticalAlignment = VerticalAlignment.Center;
            strip.Children.Add(sample);
        }
        var field = new TextField(context.P, new TextFieldSpec { Placeholder = "Placeholder text", Name = "Sample text field" });
        field.Width = ChromeTokens.Size.SettingsSampleFieldWidth;
        Add(field);
        Add(new SegmentedControl(context.P, new SegmentedSpec { Options = ["Selected", "Muted"], Selected = 0, Name = "Sample segments" }));
        Add(new UiToggle(context.P, new UiToggleSpec { Value = false, Name = "Sample switch off" }));
        Add(new UiToggle(context.P, new UiToggleSpec { Value = true, Name = "Sample switch on" }));
        var slider = new SliderField(context.P, new SliderSpec(Min: 0, Max: 100, Step: 5, Value: 20));
        slider.Width = ChromeTokens.Size.SettingsSampleSliderWidth;
        Add(slider);
        return new Border { Padding = new Thickness(Space.L, Space.S), Child = strip, Tag = "Control colors sample" };
    }
}
