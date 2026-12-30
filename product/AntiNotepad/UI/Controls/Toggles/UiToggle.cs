// Builds the palette-aware switch from one spec and the shared toggle geometry.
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

/// <summary>Creates a Windows-style switch with its own accessible hit target.</summary>
internal sealed class UiToggle : Grid
{
    private readonly Palette _palette;
    private readonly UiToggleSpec _spec;
    private readonly Border _track, _knob, _focus;
    private readonly TextBlock _word;
    private bool _value, _keyboardFocus;
    private double _washLevel, _knobWidth = ToggleTokens.KnobRest, _knobHeight = ToggleTokens.KnobRest;
    private double _position, _disabled, _focusAmount;
    private Anim.Handle? _slide, _pointer, _washFade, _disabledFade, _focusFade;

    /// <summary>Exposes the current switch state and its stable visual probes.</summary>
    public bool Value { get => _value; set => SetValue(value, false); }
    public Button Hit { get; }
    public Control Face => _track;

    /// <summary>Builds the switch track, thumb, label and transparent hit target.</summary>
    public UiToggle(Palette p, UiToggleSpec spec)
    {
        _palette = p;
        _spec = spec;
        _value = spec.Value;
        _position = _value ? 1 : 0;
        _track = new Border
        {
            Width = ToggleTokens.TrackWidth,
            Height = ToggleTokens.TrackHeight,
            CornerRadius = new CornerRadius(Shape.Round(ToggleTokens.TrackHeight)),
            BorderThickness = new Thickness(ToggleTokens.TrackBorder),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
        };
        _knob = new Border
        {
            Width = ToggleTokens.KnobRest,
            Height = ToggleTokens.KnobRest,
            CornerRadius = new CornerRadius(Shape.Round(ToggleTokens.KnobRest)),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            IsHitTestVisible = false,
        };
        _word = new TextBlock
        {
            Text = _value ? "On" : "Off",
            FontSize = Typography.Body,
            Foreground = new SolidColorBrush(Contrast.EnsureOn(p.Ink, p.Surface, Contrast.Text)),
            VerticalAlignment = VerticalAlignment.Center,
        };
        _focus = new Border
        {
            Margin = new Thickness(ToggleTokens.FocusMargin),
            CornerRadius = new CornerRadius(Shape.Round(ToggleTokens.TrackHeight) + ToggleTokens.FocusOutset),
            BorderThickness = new Thickness(ToggleTokens.FocusThickness),
            BorderBrush = new SolidColorBrush(Contrast.EnsureOn(p.Ink, p.Surface, Contrast.Text), Paint.FocusBorder),
            Opacity = 0,
            IsHitTestVisible = false,
        };
        var graphic = new Grid
        {
            Width = ToggleTokens.TrackWidth,
            Height = ToggleTokens.TrackHeight,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _track, _knob, _focus },
        };
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = Space.S,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { graphic, _word },
        };
        Hit = UiButton.CreateHost(row, minHeight: spec.HitHeight, minWidth: ToggleTokens.HitHeight);
        Hit.HorizontalContentAlignment = HorizontalAlignment.Center;
        Hit.VerticalContentAlignment = VerticalAlignment.Center;
        if (spec.Name is { } name) AutomationProperties.SetName(Hit, name);
        Children.Add(Hit);
        Hit.PointerEntered += (_, _) => SetLevel(1);
        Hit.PointerExited += (_, _) => SetLevel(0);
        Hit.PointerCaptureLost += (_, _) => SetLevel(Hit.IsPointerOver ? 1 : 0);
        Hit.AddHandler(InputElement.PointerPressedEvent, (_, _) => SetLevel(2), RoutingStrategies.Tunnel, true);
        Hit.AddHandler(InputElement.PointerReleasedEvent, (_, _) => SetLevel(Hit.IsPointerOver ? 1 : 0), RoutingStrategies.Tunnel, true);
        Hit.Click += (_, _) => SetValue(!_value, true);
        Hit.GotFocus += (_, e) => { _keyboardFocus = e.NavigationMethod == NavigationMethod.Tab; SetFocus(); };
        Hit.LostFocus += (_, _) => { _keyboardFocus = false; SetFocus(); };
        PropertyChanged += (_, e) =>
        {
            if (e.Property == InputElement.IsEffectivelyEnabledProperty) SetDisabled(!IsEffectivelyEnabled);
        };
        Draw();
    }

    /// <summary>Sets the value and notifies the caller only when the user changed it.</summary>
    public void SetValue(bool value, bool notify = true)
    {
        if (_value == value) return;
        _value = value;
        _word.Text = value ? "On" : "Off";
        var start = _position;
        var target = value ? 1.0 : 0.0;
        _slide?.Cancel();
        _slide = Anim.Run(this, MotionTokens.Win11Fast, t =>
        {
            _position = start + (target - start) * t;
            Draw();
        }, easing: MotionTokens.Win11Enter);
        if (notify) _spec.Changed?.Invoke(value);
    }

    /// <summary>Sets a deterministic visual state for the development preview.</summary>
    public void ForcePreview(string state)
    {
        _slide?.Cancel();
        _pointer?.Cancel();
        _washFade?.Cancel();
        _focusFade?.Cancel();
        IsEnabled = state is not "Disabled" and not "Disabled-on";
        _disabledFade?.Cancel();
        _value = state is "On" or "Disabled-on";
        _position = _value ? 1 : 0;
        _word.Text = _value ? "On" : "Off";
        _washLevel = state switch { "Hover" => 1, "Pressed" => 2, _ => 0 };
        _knobWidth = state == "Pressed" ? ToggleTokens.KnobPressedWidth : state == "Hover" ? ToggleTokens.KnobHover : ToggleTokens.KnobRest;
        _knobHeight = state is "Hover" or "Pressed" ? ToggleTokens.KnobHover : ToggleTokens.KnobRest;
        _keyboardFocus = state == "Focus";
        _focusAmount = _keyboardFocus ? 1 : 0;
        _focus.Opacity = _focusAmount;
        _disabled = state.StartsWith("Disabled", StringComparison.Ordinal) ? 1 : 0;
        Draw();
    }

    private void SetLevel(double target, bool instant = false)
    {
        if (!IsEffectivelyEnabled) return;
        var fromWash = _washLevel;
        _washFade?.Cancel();
        _washFade = Anim.Run(this, instant ? 0 : MotionTokens.HoverWash, t =>
        {
            _washLevel = fromWash + (target - fromWash) * t;
            Draw();
        }, easing: target > fromWash ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
        var width = _knobWidth;
        var height = _knobHeight;
        _pointer?.Cancel();
        _pointer = Anim.Run(this, instant ? 0 : MotionTokens.HoverWash, t =>
        {
            var targetSize = target == 0 ? ToggleTokens.KnobRest : ToggleTokens.KnobHover;
            var targetWidth = target == 2 ? ToggleTokens.KnobPressedWidth : targetSize;
            _knobHeight = height + (targetSize - height) * t;
            _knobWidth = width + (targetWidth - width) * t;
            Draw();
        }, easing: MotionTokens.Win11Enter);
    }

    private void SetFocus()
    {
        _focusFade?.Cancel();
        var from = _focusAmount;
        var to = _keyboardFocus && IsEffectivelyEnabled ? 1.0 : 0.0;
        _focusFade = Anim.Run(this, MotionTokens.HoverWash, t =>
        {
            _focusAmount = from + (to - from) * t;
            _focus.Opacity = _focusAmount;
        }, easing: MotionTokens.Win11Exit);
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

    private void Draw()
    {
        _track.BorderBrush = new SolidColorBrush(TogglePaint.SwitchBorder(_palette, _spec, _value));
        _track.Background = new SolidColorBrush(TogglePaint.SwitchFill(_palette, _value, _washLevel));
        _knob.Width = _knobWidth;
        _knob.Height = _knobHeight;
        _knob.CornerRadius = new CornerRadius(Shape.Round(_knobHeight));
        _knob.Margin = new Thickness(ToggleTokens.KnobInset + (ToggleTokens.KnobTravel - _knobWidth) * _position, 0, 0, 0);
        _knob.Background = new SolidColorBrush(TogglePaint.SwitchKnob(_palette, _value, _washLevel));
        Opacity = TogglePaint.DisabledOpacity(_disabled);
    }

}
