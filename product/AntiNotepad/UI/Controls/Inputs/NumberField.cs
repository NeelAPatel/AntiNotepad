// Numeric entry with step buttons and commit or rollback semantics.
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Buttons;

namespace AntiNotepad.UI.Controls.Inputs;

/// <summary>Combines numeric editing, validation and repeated stepping.</summary>
internal sealed class NumberField : StackPanel
{
    private readonly Palette _p;
    private readonly NumberSpec _spec;
    private readonly Border _face, _line, _error, _upWash, _downWash;
    private readonly TextBlock _hint;
    private readonly DispatcherTimer _timer;
    private double _value, _disabled;
    private int _direction;
    private Anim.Handle? _disableAnim, _focusAnim, _errorAnim, _upAnim, _downAnim;
    private double _upLevel, _downLevel;
    public TextBox Box { get; }
    public Button Up { get; }
    public Button Down { get; }
    public Control Face => _face;
    public Control Underline => _line;
    public double Value { get => _value; set => Set(value); }

    /// <summary>Builds the field from its bounded value specification.</summary>
    public NumberField(Palette p, NumberSpec spec)
    {
        if (!double.IsFinite(spec.Min) || !double.IsFinite(spec.Max) || spec.Max < spec.Min || !double.IsFinite(spec.Step) || spec.Step <= 0) throw new ArgumentOutOfRangeException(nameof(spec));
        _p = p; _spec = spec; _value = Normalize(spec.Value); Spacing = FieldTokens.HintGap;
        Box = new TextBox { Text = Format(_value), Margin = new Thickness(Space.M, 0, 0, 0), MinWidth = FieldTokens.NumberMinWidth, Height = FieldTokens.BoxHeight, Padding = default, VerticalContentAlignment = VerticalAlignment.Center, Background = Brushes.Transparent, BorderThickness = default, Foreground = new SolidColorBrush(p.Ink), SelectionBrush = new SolidColorBrush(p.Accent, FieldTokens.Selection), CaretBrush = new SolidColorBrush(p.Caret), FocusAdorner = null };
        FieldChrome.StripChrome(Box); AutomationProperties.SetName(Box, "Number");
        _upWash = new Border { IsHitTestVisible = false }; _downWash = new Border { IsHitTestVisible = false };
        Up = StepButton(true, _upWash); Down = StepButton(false, _downWash);
        var row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Children = { Box, Up, Down } };
        _error = new Border { Background = new SolidColorBrush(p.Error, FieldTokens.ErrorWash), CornerRadius = new CornerRadius(Shape.Control), Opacity = 0, IsHitTestVisible = false };
        _line = new Border { Height = FieldTokens.FocusLine, VerticalAlignment = VerticalAlignment.Bottom, Background = new SolidColorBrush(Contrast.EnsureOn(p.Accent, p.Surface, Contrast.Mark)), Opacity = 0, IsHitTestVisible = false };
        _face = new Border { Height = FieldTokens.FaceHeight, ClipToBounds = true, CornerRadius = new CornerRadius(Shape.Control), BorderThickness = new Thickness(FieldTokens.Border), BorderBrush = new SolidColorBrush(Contrast.EnsureOn(p.Faint, p.Surface, Contrast.Mark)), Background = new SolidColorBrush(p.Surface), Child = new Grid { Children = { _error, row, _line } } };
        Children.Add(_face); _hint = FieldChrome.Text("", Contrast.EnsureOn(p.Error, p.Surface, Contrast.Text), Typography.Small); Children.Add(_hint);
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(FieldTokens.RepeatDelay) };
        _timer.Tick += (_, _) =>
        {
            if (!IsEffectivelyEnabled || TopLevel.GetTopLevel(this) is null) { _timer.Stop(); return; }
            Step(_direction);
            _timer.Interval = TimeSpan.FromMilliseconds(FieldTokens.RepeatInterval);
        };
        Setup(Up, _upWash, true); Setup(Down, _downWash, false);
        Box.TextChanged += (_, _) => Validate(); Box.GotFocus += (_, _) => FocusLine(true); Box.LostFocus += (_, _) => { Commit(); FocusLine(false); };
        Box.KeyDown += (_, e) => { switch (e.Key) { case Key.Up: Step(1); break; case Key.Down: Step(-1); break; case Key.PageUp: Step(10); break; case Key.PageDown: Step(-10); break; case Key.Enter: Commit(); break; case Key.Escape: Box.Text = Format(_value); break; default: return; } e.Handled = true; };
        PropertyChanged += (_, e) => { if (e.Property == IsEffectivelyEnabledProperty) { if (!IsEffectivelyEnabled) _timer.Stop(); Disabled(!IsEffectivelyEnabled); } };
        DetachedFromVisualTree += (_, _) => _timer.Stop();
    }
    private string Format(double n) => n.ToString(_spec.Format, CultureInfo.CurrentCulture);
    private double Normalize(double n) => double.IsFinite(n) ? Math.Clamp(n, _spec.Min, _spec.Max) : _spec.Min;
    /// <summary>Clamps a value, updates the editor and reports changes.</summary>
    private void Set(double n)
    {
        var next = Normalize(n);
        var changed = next != _value;
        _value = next;
        Box.Text = Format(next);
        if (changed) _spec.Changed?.Invoke(next);
    }

    /// <summary>Steps from the editable value, or the last committed value if invalid.</summary>
    private void Step(int count)
    {
        var n = double.TryParse(Box.Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out var parsed) && double.IsFinite(parsed) ? parsed : _value;
        Set(n + count * _spec.Step);
    }

    /// <summary>Accepts and clamps valid input, or restores the committed value.</summary>
    private void Commit()
    {
        if (double.TryParse(Box.Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out var n) && double.IsFinite(n)) Set(n);
        else Box.Text = Format(_value);
        Validate();
    }

    /// <summary>Shows an error while the current edit is outside the accepted range.</summary>
    private void Validate()
    {
        var invalid = !double.TryParse(Box.Text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out var n) || !double.IsFinite(n) || n < _spec.Min || n > _spec.Max;
        _hint.Text = invalid ? $"Enter a number from {Format(_spec.Min)} to {Format(_spec.Max)}" : "";
        _errorAnim?.Cancel();
        var from = _error.Opacity;
        _errorAnim = Anim.Run(this, MotionTokens.Win11Fast, t =>
        {
            _error.Opacity = from + ((invalid ? 1 : 0) - from) * t;
            _line.Background = new SolidColorBrush(FieldPaint.MarkInk(_p, _p.Accent, 0, _error.Opacity));
            _face.BorderBrush = new SolidColorBrush(FieldPaint.MarkInk(_p,
                Contrast.Over(_p.Error, _error.Opacity, _p.Faint), 0, _error.Opacity));
        }, easing: MotionTokens.Win11Enter);
    }
    /// <summary>Fades the bottom accent line for pointer or keyboard focus.</summary>
    private void FocusLine(bool focus) { _focusAnim?.Cancel(); var from = _line.Opacity; _focusAnim = Anim.Run(this, MotionTokens.Win11Faster, t => _line.Opacity = from + ((focus ? 1 : 0) - from) * t, decorative: false, easing: MotionTokens.Win11Exit); }
    /// <summary>Creates a stock button with a centered step mark and state wash.</summary>
    private Button StepButton(bool up, Border wash)
    {
        var mark = Marks.Make(up ? Marks.ChevronUpData : Marks.ChevronDownData,
            new SolidColorBrush(Contrast.EnsureOn(_p.Ink, _p.Surface, Contrast.Mark)));
        var button = UiButton.CreateHost(new Grid { Children = { wash, mark } },
            FieldTokens.StepperSize, FieldTokens.StepperSize, focusable: false);
        AutomationProperties.SetName(button, up ? "Increase" : "Decrease");
        return button;
    }
    /// <summary>Connects a stepper wash and captured hold-repeat lifetime.</summary>
    private void Setup(Button b, Border wash, bool up)
    {
        void Level(double target, bool instant = false) { if (up) _upAnim?.Cancel(); else _downAnim?.Cancel(); var from = up ? _upLevel : _downLevel; var anim = Anim.Run(this, instant ? 0 : MotionTokens.Win11Faster, t => { var level = from + (target - from) * t; if (up) _upLevel = level; else _downLevel = level; wash.Background = new SolidColorBrush(_p.Ink, FieldPaint.Wash(_p, level)); }, decorative: false, easing: target > from ? MotionTokens.Win11Enter : MotionTokens.Win11Exit); if (up) _upAnim = anim; else _downAnim = anim; }
        b.PointerEntered += (_, _) => Level(1); b.PointerExited += (_, _) => Level(0);
        b.AddHandler(PointerPressedEvent, (_, e) =>
        {
            if (!e.GetCurrentPoint(b).Properties.IsLeftButtonPressed) return;
            _direction = up ? 1 : -1;
            e.Pointer.Capture(b);
            Step(_direction);
            // A setting callback may rebuild or disable the owner during the first step.
            if (!IsEffectivelyEnabled || TopLevel.GetTopLevel(b) is null) { e.Pointer.Capture(null); return; }
            _timer.Interval = TimeSpan.FromMilliseconds(FieldTokens.RepeatDelay);
            _timer.Start();
            Level(2, true);
        }, RoutingStrategies.Tunnel, true);
        b.AddHandler(PointerReleasedEvent, (_, e) => { _timer.Stop(); e.Pointer.Capture(null); Level(b.IsPointerOver ? 1 : 0); }, RoutingStrategies.Tunnel, true);
        b.PointerCaptureLost += (_, _) => _timer.Stop(); b.DetachedFromVisualTree += (_, _) => _timer.Stop();
    }
    /// <summary>Fades the whole field when its effective enabled state changes.</summary>
    private void Disabled(bool disabled) { _disableAnim?.Cancel(); var from = _disabled; _disableAnim = Anim.Run(this, MotionTokens.PillFade, t => { _disabled = from + ((disabled ? 1 : 0) - from) * t; Opacity = FieldPaint.DisabledOpacity(_disabled); }); }
    /// <summary>Applies an isolated gallery state before attachment.</summary>
    public void ForcePreview(string state) { IsEnabled = state != "Disabled"; Set(state == "At min" ? _spec.Min : state == "At max" ? _spec.Max : _spec.Value); if (state == "Invalid") Box.Text = Format(_spec.Max + _spec.Step); FocusLine(state == "Focus"); _upWash.Background = new SolidColorBrush(_p.Ink, FieldPaint.Wash(_p, state == "Hover" ? 1 : state == "Pressed (stepper)" ? 2 : 0)); }
}


