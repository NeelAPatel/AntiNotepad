// Resolves pointer interaction state for shared controls.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AntiNotepad.UI.Controls;

internal enum PointerVisualState { Rest, Hover, Pressed, Disabled }

/// <summary>Reports interaction state while each control owns its paint and behavior.</summary>
internal sealed class PointerState
{
    private readonly Control _control;
    private readonly Action<PointerVisualState> _changed;
    private bool _over;
    private bool _pressed;
    private bool _keyPressed;

    public PointerState(Control control, Action<PointerVisualState> changed, Action<PointerPressedEventArgs>? press = null, Action<PointerReleasedEventArgs>? release = null, Action? captureLost = null, bool keyboardPress = false)
    {
        _control = control;
        _changed = changed;
        _over = control.IsPointerOver;
        control.PointerEntered += (_, _) => { _over = true; Report(); };
        control.PointerExited += (_, _) => { _over = false; Report(); };
        control.AddHandler(InputElement.PointerPressedEvent, (_, e) => { if (e.GetCurrentPoint(control).Properties.IsLeftButtonPressed) { _pressed = true; _over = true; } Report(); press?.Invoke(e); }, RoutingStrategies.Tunnel, true);
        control.AddHandler(InputElement.PointerReleasedEvent, (_, e) => { _pressed = false; _over = control.IsPointerOver && _over; Report(); release?.Invoke(e); }, RoutingStrategies.Tunnel, true);
        control.PointerCaptureLost += (_, _) => { _pressed = false; _over = control.IsPointerOver; Report(); captureLost?.Invoke(); };
        control.DetachedFromVisualTree += (_, _) => { _pressed = false; _keyPressed = false; _over = false; Report(); };
        if (keyboardPress)
        {
            control.AddHandler(InputElement.KeyDownEvent, (_, e) => { if (control.IsEffectivelyEnabled && e.Key is Key.Space or Key.Enter) { _keyPressed = true; Report(); } }, RoutingStrategies.Tunnel, true);
            control.AddHandler(InputElement.KeyUpEvent, (_, e) => { if (e.Key is Key.Space or Key.Enter) { _keyPressed = false; Report(); } }, RoutingStrategies.Tunnel, true);
            control.LostFocus += (_, _) => { _keyPressed = false; Report(); };
        }
        control.PropertyChanged += (_, e) =>
        {
            if (e.Property == InputElement.IsPointerOverProperty) _over = control.IsPointerOver;
            if (e.Property == InputElement.IsEffectivelyEnabledProperty && !control.IsEffectivelyEnabled) { _pressed = false; _keyPressed = false; }
            if (e.Property == InputElement.IsPointerOverProperty || e.Property == InputElement.IsEffectivelyEnabledProperty || e.Property == Button.IsPressedProperty) Report();
        };
    }

    private void Report()
    {
        var pressed = _pressed || (_control is Button button && button.IsPressed);
        _changed(!_control.IsEffectivelyEnabled ? PointerVisualState.Disabled : (_keyPressed || _over && pressed) ? PointerVisualState.Pressed : _over ? PointerVisualState.Hover : PointerVisualState.Rest);
    }
}
