// Builds the reusable rows, controls, and illustrations used by the settings window.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Lists;
using AntiNotepad.UI.Controls.Toggles;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Settings;

namespace AntiNotepad.UI.Settings;

/// <summary>
/// The Settings window's building blocks, in AntiNotepad's look on Windows Settings' bones: cards of rows
/// (icon, title, one line of description, control on the right), expanders that open nested rows, and small pictures
/// where a word would be vaguer than an image. Controls update their own look when clicked, so a change never needs
/// the page rebuilt just to show itself.
/// </summary>
internal sealed partial class SettingsWindow
{
    private string _controlTitle = "";
    // ---------- page structure ----------

    internal Control Heading(string text) => new TextBlock
    {
        Text = text,
        FontSize = Typography.Display,
        FontWeight = Typography.Strong,
        Foreground = new SolidColorBrush(_p.Heading),
        Margin = new Thickness(Space.Nudge, 0, 0, Space.M)
    };

    internal Control Group(string text) => new TextBlock
    {
        Text = text,
        FontSize = Typography.Body,
        FontWeight = Typography.Strong,
        Foreground = new SolidColorBrush(_p.Ink),
        Margin = new Thickness(Space.Nudge, Space.Xl, 0, Space.S)
    };

    internal static bool SearchMatches(string? tag, string? query) => query is null
        || tag is not null && tag.Replace("sub ", "").Contains(query, StringComparison.OrdinalIgnoreCase);

    // ---------- controls ----------

    /// <summary>Returns the measured face bounds in the selector's coordinate space.</summary>
    internal static Rect SegmentTarget(Point origin, Size size) => new(origin, size);

    internal sealed record SegmentPosition(string Value, Rect Bounds, long Time, object Owner);

    /// <summary>Chooses a recent previous highlight as the starting point for a rebuilt selector.</summary>
    internal static Rect SegmentStart(SegmentPosition? previous, string current, Rect target, long now, bool reduced) =>
        !reduced && previous is not null && previous.Value != current && now >= previous.Time && now - previous.Time <= 1000
            ? previous.Bounds : target;

    /// <summary>Maps stored values to the shared segmented face without changing setting callbacks.</summary>
    internal Control Choices(IReadOnlyList<(string Value, string Label)> options, string current, Action<string> pick)
    {
        var signature = _controlTitle + "|" + string.Join("|", options.Select(option => option.Value));
        _segmentPositions.TryGetValue(signature, out var previous);
        var start = SegmentStart(previous, current, default, Environment.TickCount64, Anim.Reduced);
        var chosen = current;
        SegmentedControl? control = null;
        control = new SegmentedControl(_p, new SegmentedSpec
        {
            Options = options.Select(option => option.Label).ToArray(),
            Selected = Math.Max(0, options.ToList().FindIndex(option => option.Value == current)),
            Name = _controlTitle,
            InitialPosition = start.Width > 0 ? start : null,
            Changed = index =>
            {
                _segmentPositions[signature] = new SegmentPosition(chosen, control!.IndicatorBounds, Environment.TickCount64, control);
                chosen = options[index].Value;
                pick(chosen);
            }
        });
        return control;
    }

    /// <summary>Builds the shared stock choice field for a Settings value.</summary>
    internal Control Dropdown(IReadOnlyList<(string Value, string Label)> options, string current, Action<string> pick, double minWidth = ListTokens.ChoiceMinWidth) =>
        new ChoiceField(_p, new ChoiceSpec
        {
            Options = options.Select(option => new ChoiceOption(option.Value, option.Label)).ToArray(),
            SelectedValue = current,
            FallbackLabel = current,
            Name = _controlTitle,
            MinWidth = minWidth,
            Changed = pick,
        });

    /// <summary>A palette-styled, selectable path field that cannot be edited.</summary>
    internal Control ReadOnlyPath(string path) => new TextField(_p, new TextFieldSpec
    {
        Text = path,
        ReadOnly = true,
        Name = "Read-only path"
    });

    // ---------- pictures ----------

    /// <summary>Builds a selectable picture tile with a stable picture inset.</summary>
    internal Control Tile(Control picture, string label, bool selected, System.Action click, double width) =>
        new SettingsTile(_p, new SettingsTileSpec(picture, label, selected, click, width));

}
