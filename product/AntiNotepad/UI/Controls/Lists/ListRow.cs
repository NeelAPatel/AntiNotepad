// Builds a selectable text row with optional icon, secondary copy, and check mark.
using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls;
using Path = Avalonia.Controls.Shapes.Path;

namespace AntiNotepad.UI.Controls.Lists;

/// <summary>Supplies the content and visual state for a reusable list row.</summary>
internal sealed record ListRowSpec
{
    public string Label { get; init; } = "Option";
    public string? Secondary { get; init; }
    public Icon? Icon { get; init; }
    public bool Selected { get; init; }
    public bool Hovered { get; init; }
    public bool Pressed { get; init; }
    public bool Enabled { get; init; } = true;
    public bool KeyboardHighlighted { get; init; }
    public double Height { get; init; } = ListTokens.RowHeight;
    public double MinWidth { get; init; } = ListTokens.ChoiceMinWidth;
}

/// <summary>Renders one list row using the shared layered highlight recipe.</summary>
internal sealed class ListRow : Grid
{
    private readonly Palette _palette;
    private readonly TextBlock _label;
    private readonly Border _focus;
    private Anim.Handle? _disabledAnimation;
    private bool _selected;

    public RowHighlight Highlight { get; }
    public TextBlock Label => _label;
    public Path Check { get; }

    /// <summary>Builds the row content above its state layers and keyboard outline.</summary>
    public ListRow(Palette palette, ListRowSpec spec, Type? selectorItemType = null)
    {
        _palette = palette;
        Height = spec.Height;
        MinWidth = spec.MinWidth;
        IsEnabled = spec.Enabled;
        var hasIcon = spec.Icon is not null;
        var content = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions(hasIcon
                ? $"{ListTokens.RowIconColumn},*,{ListTokens.CheckColumn}"
                : $"*,{ListTokens.CheckColumn}"),
            Margin = new Thickness(ListTokens.RowGap, 0),
        };
        if (spec.Icon is { } icon)
        {
            var mark = new GlyphIcon(icon, Contrast.EnsureOn(palette.Ink, palette.Surface, Contrast.Mark), Typography.IconLarge)
            {
                Width = ListTokens.RowIconColumn,
                VerticalAlignment = VerticalAlignment.Center,
            };
            content.Children.Add(mark);
        }
        var labels = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        _label = new TextBlock
        {
            Text = spec.Label,
            FontSize = Typography.Body,
            Foreground = new SolidColorBrush(RowPaint.TextInk(palette, spec.Enabled, spec.Selected, spec.Hovered, spec.Pressed)),
            VerticalAlignment = VerticalAlignment.Center,
        };
        labels.Children.Add(_label);
        if (!string.IsNullOrEmpty(spec.Secondary))
            labels.Children.Add(new TextBlock
            {
                Text = spec.Secondary,
                FontSize = Typography.Small,
                Foreground = new SolidColorBrush(palette.Muted),
                VerticalAlignment = VerticalAlignment.Center,
            });
        var labelColumn = hasIcon ? 1 : 0;
        Grid.SetColumn(labels, labelColumn);
        content.Children.Add(labels);
        Check = new Path
        {
            Data = Geometry.Parse(Marks.TickData),
            Width = Marks.Size,
            Height = Marks.Size,
            Stroke = new SolidColorBrush(RowPaint.CheckInk(palette, spec.Hovered, spec.Pressed)),
            StrokeThickness = Marks.Stroke,
            StrokeLineCap = PenLineCap.Round,
            StrokeJoin = PenLineJoin.Round,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Opacity = spec.Selected ? 1 : 0,
            IsHitTestVisible = false,
            Transitions = new Transitions
            {
                new DoubleTransition { Property = Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.Win11Fast) },
            },
        };
        Grid.SetColumn(Check, labelColumn + 1);
        content.Children.Add(Check);
        Highlight = new RowHighlight(palette, content, selectorItemType);
        _focus = new Border
        {
            CornerRadius = new CornerRadius(Math.Max(Shape.Hairline, Shape.Popup - ListTokens.RowInset)),
            BorderBrush = RowPaint.Brush(palette.Ink, Paint.FocusBorder),
            BorderThickness = new Thickness(spec.KeyboardHighlighted ? Shape.Thick : 0),
            IsHitTestVisible = false,
        };
        Children.Add(Highlight);
        Children.Add(_focus);
        Highlight.StateChanged += ApplyState;
        Highlight.SetState(spec.Selected, spec.Hovered, spec.Pressed, spec.Enabled);
        if (spec.KeyboardHighlighted) _focus.BorderThickness = new Thickness(Shape.Thick);
        Opacity = IsEffectivelyEnabled ? 1 : Paint.DisabledIcon;
        PropertyChanged += (_, e) =>
        {
            if (e.Property != IsEffectivelyEnabledProperty) return;
            _disabledAnimation?.Cancel();
            var from = Opacity;
            var target = IsEffectivelyEnabled ? 1 : Paint.DisabledIcon;
            Highlight.SetState(_selected, false, false, IsEffectivelyEnabled);
            _disabledAnimation = Anim.Run(this, MotionTokens.PillFade, t => Opacity = from + (target - from) * t);
        };
        AutomationProperties.SetName(this, spec.Label);
    }

    /// <summary>Sets the row's preview selection, pointer wash, and check mark.</summary>
    public void SetSelected(bool selected, bool hovered = false, bool pressed = false)
    {
        Highlight.SetState(selected, hovered, pressed, IsEffectivelyEnabled);
    }

    /// <summary>Updates row content paint whenever the selector state changes.</summary>
    private void ApplyState(bool selected, bool hovered, bool pressed, bool enabled)
    {
        _selected = selected;
        _label.Foreground = new SolidColorBrush(RowPaint.TextInk(_palette, enabled, selected, hovered, pressed));
        Check.Stroke = new SolidColorBrush(RowPaint.CheckInk(_palette, enabled && hovered, enabled && pressed));
        Check.Opacity = selected ? 1 : 0;
    }

    /// <summary>Applies a named gallery state without changing the row specification.</summary>
    public void ForcePreview(string state)
    {
        var selected = state is "Selected" or "Selected hover" or "Selected pressed";
        IsEnabled = state != "Disabled";
        _focus.BorderThickness = state == "Keyboard highlighted" ? new Thickness(Shape.Thick) : default;
        SetSelected(selected, state is "Hover" or "Selected hover", state is "Pressed" or "Selected pressed");
    }
}
