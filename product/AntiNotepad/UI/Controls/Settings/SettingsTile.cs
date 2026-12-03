// Builds selectable picture tiles for Settings controls.
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Buttons;

namespace AntiNotepad.UI.Controls.Settings;

/// <summary>Describes a picture tile and the choice it represents.</summary>
internal sealed record SettingsTileSpec(Control Picture, string Label, bool Selected, Action Click, double Width, string? Name = null);

/// <summary>Shows a clipped picture tile whose selection colors fade without changing its layout.</summary>
internal sealed class SettingsTile : ContentControl
{
    private readonly SettingsSelectionFade _selection;
    private readonly TextBlock _label;
    private readonly Button _button;

    public string AutomationName { get; }
    public bool Selected => _selection.Selected;

    internal Color SelectionRingColor => _selection.SelectionRingColor;
    internal Color RestRingColor => _selection.RestRingColor;
    internal Color? LabelColor => _selection.LabelColor;

    public SettingsTile(Palette palette, SettingsTileSpec spec)
    {
        AutomationName = spec.Name ?? spec.Label;
        var picture = new Border
        {
            Margin = new Thickness(Shape.Thick + Shape.Thick),
            CornerRadius = new CornerRadius(Shape.Popup - Shape.Thick),
            ClipToBounds = true,
            Child = spec.Picture,
        };
        var rings = new Grid { Width = spec.Width };
        rings.Children.Add(picture);
        var restRing = new Border
        {
            CornerRadius = new CornerRadius(Shape.Popup),
            BorderThickness = new Thickness(Shape.Thick),
            IsHitTestVisible = false,
        };
        rings.Children.Add(restRing);
        var selectedRing = new Border
        {
            CornerRadius = new CornerRadius(Shape.Popup),
            BorderThickness = new Thickness(Shape.Thick),
            IsHitTestVisible = false,
        };
        rings.Children.Add(selectedRing);

        var stack = new StackPanel { Spacing = Space.Xs, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center };
        stack.Children.Add(rings);
        _label = new TextBlock
        {
            Text = spec.Label,
            FontSize = Typography.Small,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            TextAlignment = Avalonia.Media.TextAlignment.Center,
        };
        stack.Children.Add(_label);
        _button = UiButton.Create(new ButtonSpec
        {
            Kind = ButtonKind.Content,
            Content = stack,
            Width = double.NaN,
            Height = double.NaN,
            Radius = Shape.Popup,
            Click = spec.Click,
        }, palette);
        if (_button.Content is Border face) face.Padding = new Thickness(Space.Xs);
        _selection = new SettingsSelectionFade(_button, "tile:" + AutomationName, spec.Selected,
            palette.Accent, SettingsPaint.Line(palette).Color, palette.Ink, palette.Muted,
            selected => _label.FontWeight = selected ? Typography.Strong : Typography.Regular);
        restRing.BorderBrush = _selection.RestRingBrush;
        selectedRing.BorderBrush = _selection.SelectedRingBrush;
        _label.Foreground = _selection.LabelBrush;
        SettingsSelectionFade.Attach(_button, _selection);
        AutomationProperties.SetName(_button, AutomationName);
        AutomationProperties.SetName(this, AutomationName);
        Content = _button;
    }

    /// <summary>Changes the tile's selected state and fades its ring and label colors.</summary>
    public void SetSelected(bool selected, bool animate) => _selection.SetSelected(selected, animate);

    /// <summary>Starts a rebuilt tile at its prior colors before fading to the selected state.</summary>
    internal void AnimateSelectionFrom(bool previous) => _selection.AnimateFrom(previous);

    /// <summary>Applies one deterministic sample of the selection-color tween.</summary>
    internal void ApplySelectionProgress(bool fromSelected, bool toSelected, double amount) => _selection.ApplyProgress(fromSelected, toSelected, amount);
}
