// Builds wrapping multi-select chips with reserved label widths and independent tint faces.
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Buttons;

namespace AntiNotepad.UI.Controls.Toggles;

/// <summary>Creates a wrapping, independently selected group of labeled chips.</summary>
internal sealed class ChipGroup : Grid
{
    private readonly Palette _palette;
    private readonly ChipSpec _spec;
    private readonly bool[] _selected;
    private readonly List<Button> _hits = [];
    private readonly List<Border> _tints = [];
    private readonly List<Border> _washes = [];
    private readonly List<double> _washLevels = [];
    private readonly List<Border> _focusRings = [];
    private readonly List<TextBlock> _labels = [];
    private readonly List<Anim.Handle?> _tintFades = [];
    private readonly List<Anim.Handle?> _washFades = [];
    private readonly List<Anim.Handle?> _focusFades = [];
    private double _disabled;
    private Anim.Handle? _disabledFade;

    /// <summary>Exposes selected values, chip faces and hit targets for callers and probes.</summary>
    public IReadOnlyList<bool> Selected => _selected;
    public IReadOnlyList<Button> Hits => _hits;
    public IReadOnlyList<Border> Faces => _tints;

    /// <summary>Builds a multi-select group whose chips wrap as space narrows.</summary>
    public ChipGroup(Palette p, ChipSpec spec)
    {
        _palette = p;
        _spec = spec;
        _selected = spec.Options.Select((_, index) => index < spec.Selected.Count && spec.Selected[index]).ToArray();
        var row = new WrapPanel { Orientation = Orientation.Horizontal };
        Children.Add(row);
        if (spec.Name is { } name) AutomationProperties.SetName(this, name);
        for (var index = 0; index < spec.Options.Count; index++) AddChip(row, index, spec.Options[index]);
        PropertyChanged += (_, e) =>
        {
            if (e.Property == InputElement.IsEffectivelyEnabledProperty) SetDisabled(!IsEffectivelyEnabled);
        };
    }

    /// <summary>Sets one chip value and optionally reports the new state.</summary>
    public void Select(int index, bool selected, bool notify = true)
    {
        if ((uint)index >= (uint)_selected.Length || _selected[index] == selected) return;
        _selected[index] = selected;
        UpdateLabel(index);
        SetTint(index, selected, false);
        if (notify) _spec.Changed?.Invoke(index, selected);
    }

    /// <summary>Sets a deterministic visual state for the development preview.</summary>
    public void ForcePreview(string state)
    {
        IsEnabled = state is not "Disabled" and not "Disabled-on";
        _disabledFade?.Cancel();
        foreach (var fade in _tintFades) fade?.Cancel();
        foreach (var fade in _washFades) fade?.Cancel();
        foreach (var fade in _focusFades) fade?.Cancel();
        Array.Clear(_selected);
        if (_selected.Length > 0 && state is "On" or "Disabled-on") _selected[0] = true;
        for (var index = 0; index < _selected.Length; index++)
        {
            _tints[index].Opacity = _selected[index] ? 1 : 0;
            _washes[index].Background = Brushes.Transparent;
            _washLevels[index] = 0;
            _focusRings[index].Opacity = 0;
            UpdateLabel(index);
        }
        if (_hits.Count > 0 && state is "Hover" or "Pressed" or "Focus")
        {
            if (state == "Focus") _focusRings[0].Opacity = 1;
            else
            {
                var alpha = state == "Hover" ? ToggleTokens.Hover(_palette.Dark) : ToggleTokens.Pressed(_palette.Dark);
                _washLevels[0] = alpha;
                _washes[0].Background = new SolidColorBrush(_palette.Ink, alpha);
                UpdateLabel(0);
            }
        }
        _disabled = state.StartsWith("Disabled", StringComparison.Ordinal) ? 1 : 0;
        Opacity = TogglePaint.DisabledOpacity(_disabled);
    }

    private void AddChip(WrapPanel row, int index, string label)
    {
        var text = Text(label, TogglePaint.OptionInk(_palette, _selected[index]), Typography.Regular);
        var reserve = Text(label, _palette.Ink, Typography.Strong);
        reserve.Opacity = 0;
        reserve.IsHitTestVisible = false;
        var body = new Grid { Margin = new Thickness(ToggleTokens.SegmentInset, 0), Children = { reserve, text } };
        var tint = new Border
        {
            CornerRadius = new CornerRadius(Shape.Control),
            Background = new SolidColorBrush(TogglePaint.SelectedTint(_palette, _spec)),
            Opacity = _selected[index] ? 1 : 0,
            IsHitTestVisible = false,
        };
        var wash = new Border { CornerRadius = new CornerRadius(Shape.Control), IsHitTestVisible = false };
        var focus = new Border
        {
            Margin = new Thickness(ToggleTokens.FocusMargin),
            CornerRadius = new CornerRadius(Shape.Control + ToggleTokens.FocusOutset),
            BorderThickness = new Thickness(ToggleTokens.FocusThickness),
            BorderBrush = new SolidColorBrush(Contrast.EnsureOn(_palette.Ink, _palette.Surface, Contrast.Text), Paint.FocusBorder),
            IsHitTestVisible = false,
            Opacity = 0,
        };
        var face = new Grid
        {
            Height = ToggleTokens.FaceHeight,
            MinWidth = ToggleTokens.SegmentMinWidth,
            Background = Brushes.Transparent,
            Children = { tint, wash, body, focus },
        };
        var button = UiButton.CreateHost(face, minHeight: ToggleTokens.HitHeight, minWidth: ToggleTokens.SegmentMinWidth);
        button.Margin = new Thickness(0, 0, Space.Xs, Space.Xs);
        AutomationProperties.SetName(button, label);
        row.Children.Add(button);
        _hits.Add(button);
        _tints.Add(tint);
        _washes.Add(wash);
        _washLevels.Add(0);
        _focusRings.Add(focus);
        _labels.Add(text);
        UpdateLabel(index);
        _tintFades.Add(null);
        _washFades.Add(null);
        _focusFades.Add(null);
        button.PointerEntered += (_, _) => SetWash(index, ToggleTokens.Hover(_palette.Dark));
        button.PointerExited += (_, _) => SetWash(index, 0);
        button.PointerCaptureLost += (_, _) => SetWash(index, button.IsPointerOver ? ToggleTokens.Hover(_palette.Dark) : 0);
        button.AddHandler(InputElement.PointerPressedEvent, (_, _) => SetWash(index, ToggleTokens.Pressed(_palette.Dark)), RoutingStrategies.Tunnel, true);
        button.AddHandler(InputElement.PointerReleasedEvent, (_, _) => SetWash(index, button.IsPointerOver ? ToggleTokens.Hover(_palette.Dark) : 0), RoutingStrategies.Tunnel, true);
        button.GotFocus += (_, e) => SetFocus(index, e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional);
        button.LostFocus += (_, _) => SetFocus(index, false);
        button.Click += (_, _) => Select(index, !_selected[index]);
    }

    private void SetTint(int index, bool selected, bool instant)
    {
        _tintFades[index]?.Cancel();
        var from = _tints[index].Opacity;
        var to = selected ? 1.0 : 0.0;
        var duration = selected ? MotionTokens.Win11Fast : MotionTokens.Win11Faster;
        _tintFades[index] = Anim.Run(_hits[index], instant ? 0 : duration, t =>
        {
            _tints[index].Opacity = from + (to - from) * t;
            UpdateLabel(index);
        });
    }

    private void SetWash(int index, double target, bool immediate = false)
    {
        _washFades[index]?.Cancel();
        var wash = _washes[index];
        var from = wash.Background is SolidColorBrush brush ? brush.Color.A / 255.0 : 0;
        _washFades[index] = Anim.Run(_hits[index], immediate ? 0 : MotionTokens.HoverWash, t =>
        {
            var alpha = from + (target - from) * t;
            _washLevels[index] = alpha;
            wash.Background = alpha <= 0 ? Brushes.Transparent : new SolidColorBrush(Color.FromArgb((byte)Math.Round(alpha * 255), _palette.Ink.R, _palette.Ink.G, _palette.Ink.B));
            UpdateLabel(index);
        }, easing: target > from ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
    }

    private void SetFocus(int index, bool visible)
    {
        var ring = _focusRings[index];
        var from = ring.Opacity;
        var to = visible && IsEffectivelyEnabled ? 1.0 : 0.0;
        _focusFades[index]?.Cancel();
        _focusFades[index] = Anim.Run(_hits[index], MotionTokens.HoverWash, t => ring.Opacity = from + (to - from) * t);
    }

    private void UpdateLabel(int index)
    {
        _labels[index].Foreground = new SolidColorBrush(TogglePaint.OptionInk(_palette, _selected[index], _tints[index].Opacity));
        _labels[index].FontWeight = _selected[index] ? Typography.Strong : Typography.Regular;
    }

    private void SetDisabled(bool disabled)
    {
        _disabledFade?.Cancel();
        var from = _disabled;
        var to = disabled ? 1.0 : 0.0;
        _disabledFade = Anim.Run(this, MotionTokens.PillFade, t =>
        {
            _disabled = from + (to - from) * t;
            Opacity = TogglePaint.DisabledOpacity(_disabled);
        });
    }

    private static TextBlock Text(string value, Color color, FontWeight weight) => new()
    {
        Text = value,
        Foreground = new SolidColorBrush(color),
        FontSize = Typography.Body,
        FontWeight = weight,
        VerticalAlignment = VerticalAlignment.Center,
        HorizontalAlignment = HorizontalAlignment.Center,
    };
}
