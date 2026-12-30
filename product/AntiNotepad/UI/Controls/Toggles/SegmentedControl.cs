// Builds a contiguous single-selection row with reserved label width and a moving tint.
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

/// <summary>Creates a contiguous selector with a shared selection indicator and arrow-key navigation.</summary>
internal sealed class SegmentedControl : Grid
{
    private readonly Palette _palette;
    private readonly SegmentedSpec _spec;
    private readonly List<Button> _hits = [];
    private readonly List<TextBlock> _labels = [];
    private readonly List<Border> _washes = [];
    private readonly List<double> _washLevels = [];
    private readonly List<Border> _focusRings = [];
    private readonly List<Anim.Handle?> _washFades = [];
    private readonly List<Anim.Handle?> _focusFades = [];
    private readonly Border _indicator;
    private readonly StackPanel _row;
    private int _selected;
    private double _x, _y, _width, _height = ToggleTokens.FaceHeight;
    private double _targetX = double.NaN, _targetY = double.NaN, _targetWidth = double.NaN, _targetHeight = double.NaN;
    private bool _measured, _focusByArrow;
    private bool _skipInitialPosition;
    private Anim.Handle? _slide, _disabledFade;
    private double _disabled;

    /// <summary>Exposes the selected option, indicator bounds and stable layout probes.</summary>
    public int SelectedIndex => _selected;
    public Border Face => _indicator;
    public IReadOnlyList<Button> Hits => _hits;
    public Rect IndicatorBounds => new(_x, _y, _width, _height);

    /// <summary>Builds every option using the stock button host and one behind-the-row indicator.</summary>
    public SegmentedControl(Palette p, SegmentedSpec spec)
    {
        if (spec.Options.Count == 0) throw new ArgumentException("A segmented control needs at least one option.", nameof(spec));
        _palette = p;
        _spec = spec;
        _selected = Math.Clamp(spec.Selected, 0, spec.Options.Count - 1);
        _indicator = new Border
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Height = ToggleTokens.FaceHeight,
            CornerRadius = new CornerRadius(Shape.Control),
            IsHitTestVisible = false,
        };
        _row = new StackPanel { Orientation = Orientation.Horizontal };
        Children.Add(_indicator);
        Children.Add(_row);
        if (spec.Name is { } name) AutomationProperties.SetName(this, name);

        for (var index = 0; index < spec.Options.Count; index++) AddOption(index, spec.Options[index]);
        LayoutUpdated += (_, _) => PlaceTarget(!_measured);
        PropertyChanged += (_, e) =>
        {
            if (e.Property == InputElement.IsEffectivelyEnabledProperty) SetDisabled(!IsEffectivelyEnabled);
        };
        UpdateLabels();
        DrawIndicator();
    }

    /// <summary>Selects one option, animates its indicator and optionally reports the change.</summary>
    public void Select(int index, bool notify = true)
    {
        if (_hits.Count == 0) return;
        var target = Math.Clamp(index, 0, _hits.Count - 1);
        if (_selected == target) return;
        _selected = target;
        UpdateLabels();
        PlaceTarget(false);
        if (notify) _spec.Changed?.Invoke(_selected);
    }

    /// <summary>Sets a deterministic visual state for the development preview.</summary>
    public void ForcePreview(string state)
    {
        IsEnabled = state is not "Disabled" and not "Disabled-on";
        _slide?.Cancel();
        _disabledFade?.Cancel();
        foreach (var fade in _washFades) fade?.Cancel();
        foreach (var fade in _focusFades) fade?.Cancel();
        _selected = _hits.Count > 1 && state is "On" or "Disabled-on" ? 1 : 0;
        foreach (var wash in _washes) wash.Background = Brushes.Transparent;
        for (var index = 0; index < _washLevels.Count; index++) _washLevels[index] = 0;
        foreach (var focus in _focusRings) focus.Opacity = 0;
        UpdateLabels();
        _skipInitialPosition = true;
        PlaceTarget(!_measured, false);
        if (_hits.Count > 0 && state is "Hover" or "Pressed" or "Focus")
        {
            var index = Math.Min(_selected, _hits.Count - 1);
            if (state == "Focus") _focusRings[index].Opacity = 1;
            else
            {
                var alpha = state == "Hover" ? ToggleTokens.Hover(_palette.Dark) : ToggleTokens.Pressed(_palette.Dark);
                _washLevels[index] = alpha;
                _washes[index].Background = new SolidColorBrush(_palette.Ink, alpha);
                UpdateLabelInk(index);
            }
        }
        _disabled = state.StartsWith("Disabled", StringComparison.Ordinal) ? 1 : 0;
        Opacity = TogglePaint.DisabledOpacity(_disabled);
    }

    private void AddOption(int index, string label)
    {
        var text = Text(label, TogglePaint.OptionInk(_palette, index == _selected), Typography.Regular);
        var reserve = Text(label, _palette.Ink, Typography.Strong);
        reserve.Opacity = 0;
        reserve.IsHitTestVisible = false;
        var body = new Grid
        {
            Margin = new Thickness(ToggleTokens.SegmentInset, 0),
            Children = { reserve, text },
        };
        var wash = new Border { CornerRadius = new CornerRadius(Shape.Control), IsHitTestVisible = false };
        var face = new Grid
        {
            Height = ToggleTokens.FaceHeight,
            MinWidth = ToggleTokens.SegmentMinWidth,
            VerticalAlignment = VerticalAlignment.Center,
            Background = Brushes.Transparent,
            Children = { wash, body },
        };
        var button = UiButton.CreateHost(face, minHeight: ToggleTokens.SegmentHitHeight, minWidth: ToggleTokens.SegmentMinWidth);
        button.HorizontalAlignment = HorizontalAlignment.Left;
        AutomationProperties.SetName(button, label);
        _hits.Add(button);
        _labels.Add(text);
        _washes.Add(wash);
        _washLevels.Add(0);
        _washFades.Add(null);
        var focus = new Border
        {
            Margin = new Thickness(ToggleTokens.FocusMargin),
            CornerRadius = new CornerRadius(Shape.Control + ToggleTokens.FocusOutset),
            BorderThickness = new Thickness(ToggleTokens.FocusThickness),
            BorderBrush = new SolidColorBrush(Contrast.EnsureOn(_palette.Ink, _palette.Surface, Contrast.Text), Paint.FocusBorder),
            IsHitTestVisible = false,
            Opacity = 0,
        };
        face.Children.Add(focus);
        _focusRings.Add(focus);
        _focusFades.Add(null);
        _row.Children.Add(button);
        button.PointerEntered += (_, _) => SetWash(index, ToggleTokens.Hover(_palette.Dark));
        button.PointerExited += (_, _) => SetWash(index, 0);
        button.PointerCaptureLost += (_, _) => SetWash(index, button.IsPointerOver ? ToggleTokens.Hover(_palette.Dark) : 0);
        button.AddHandler(InputElement.PointerPressedEvent, (_, _) => SetWash(index, ToggleTokens.Pressed(_palette.Dark)), RoutingStrategies.Tunnel, true);
        button.AddHandler(InputElement.PointerReleasedEvent, (_, _) => SetWash(index, button.IsPointerOver ? ToggleTokens.Hover(_palette.Dark) : 0), RoutingStrategies.Tunnel, true);
        button.Click += (_, _) => Select(index);
        button.GotFocus += (_, e) => SetFocus(index, _focusByArrow || e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional);
        button.LostFocus += (_, _) => SetFocus(index, false);
        button.KeyDown += (_, e) => MoveFocus(index, e);
    }

    private void MoveFocus(int index, KeyEventArgs e)
    {
        var next = e.Key switch
        {
            Key.Left => Math.Max(0, index - 1),
            Key.Right => Math.Min(_hits.Count - 1, index + 1),
            Key.Home => 0,
            Key.End => _hits.Count - 1,
            _ => -1,
        };
        if (next < 0) return;
        _focusByArrow = true;
        _hits[next].Focus();
        _focusByArrow = false;
        Select(next);
        e.Handled = true;
    }

    private void SetWash(int index, double target, bool immediate = false)
    {
        var fade = _washFades[index];
        fade?.Cancel();
        var wash = _washes[index];
        var from = wash.Background is SolidColorBrush brush ? brush.Color.A / 255.0 : 0;
        var color = new SolidColorBrush(_palette.Ink);
        _washFades[index] = Anim.Run(_hits[index], immediate ? 0 : MotionTokens.HoverWash, t =>
        {
            var alpha = from + (target - from) * t;
            _washLevels[index] = alpha;
            wash.Background = alpha <= 0 ? Brushes.Transparent : new SolidColorBrush(Color.FromArgb((byte)Math.Round(255 * alpha), color.Color.R, color.Color.G, color.Color.B));
            UpdateLabelInk(index);
        }, easing: target > from ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
    }

    private void SetFocus(int index, bool visible)
    {
        var focus = _focusRings[index];
        var from = focus.Opacity;
        var to = visible && IsEffectivelyEnabled ? 1.0 : 0.0;
        _focusFades[index]?.Cancel();
        _focusFades[index] = Anim.Run(_hits[index], MotionTokens.HoverWash, t => focus.Opacity = from + (to - from) * t);
    }

    private void UpdateLabels()
    {
        for (var index = 0; index < _labels.Count; index++)
        {
            var selected = index == _selected;
            UpdateLabelInk(index);
            _labels[index].FontWeight = selected ? Typography.Strong : Typography.Regular;
        }
    }

    private void UpdateLabelInk(int index) => _labels[index].Foreground = new SolidColorBrush(
        TogglePaint.OptionInk(_palette, index == _selected));

    private void PlaceTarget(bool firstLayout, bool animate = true)
    {
        if (_hits.Count == 0 || _hits[_selected].Bounds.Width <= 0) return;
        if (_hits[_selected].TranslatePoint(default, this) is not { } point) return;
        var button = _hits[_selected];
        var targetX = point.X;
        var targetY = point.Y + (button.Bounds.Height - ToggleTokens.FaceHeight) / 2;
        var targetWidth = button.Bounds.Width;
        var targetHeight = ToggleTokens.FaceHeight;
        var targetChanged = !double.IsFinite(_targetX) || Math.Abs(_targetX - targetX) >= .1 || Math.Abs(_targetY - targetY) >= .1
            || Math.Abs(_targetWidth - targetWidth) >= .1 || Math.Abs(_targetHeight - targetHeight) >= .1;
        if (!firstLayout && !targetChanged) return;
        _targetX = targetX;
        _targetY = targetY;
        _targetWidth = targetWidth;
        _targetHeight = targetHeight;
        if (firstLayout)
        {
            _measured = true;
            if (animate && !_skipInitialPosition && !Anim.Reduced && _spec.InitialPosition is { } initial && initial.Width > 0)
            {
                _x = initial.X;
                _y = initial.Y;
                _width = initial.Width;
                _height = initial.Height;
                DrawIndicator();
                AnimateIndicator(targetX, targetY, targetWidth, targetHeight);
                return;
            }
        }

        if (_width <= 0 || Anim.Reduced || !animate) SetIndicator(targetX, targetY, targetWidth, targetHeight);
        else AnimateIndicator(targetX, targetY, targetWidth, targetHeight);
    }

    private void AnimateIndicator(double x, double y, double width, double height)
    {
        _slide?.Cancel();
        var fromX = _x;
        var fromY = _y;
        var fromWidth = _width;
        var fromHeight = _height;
        _slide = Anim.Run(this, MotionTokens.Win11Fast, t => SetIndicator(
            fromX + (x - fromX) * t,
            fromY + (y - fromY) * t,
            fromWidth + (width - fromWidth) * t,
            fromHeight + (height - fromHeight) * t), easing: MotionTokens.Win11Enter);
    }

    private void SetIndicator(double x, double y, double width, double height)
    {
        _x = x;
        _y = y;
        _width = width;
        _height = height;
        DrawIndicator();
    }

    private void DrawIndicator()
    {
        _indicator.Margin = new Thickness(_x, _y, 0, 0);
        _indicator.Width = Math.Max(0, _width);
        _indicator.Height = _height;
        _indicator.Background = new SolidColorBrush(TogglePaint.SelectedTint(_palette, _spec));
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
