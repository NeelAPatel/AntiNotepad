// Slider with a fixed lab track, optional ticks and keyboard or pointer input.
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Inputs;

/// <summary>Draws a slider and handles captured dragging and keyboard changes.</summary>
internal sealed class SliderField : StackPanel
{
    private readonly Palette _p;
    private readonly SliderSpec _spec;
    private readonly Grid _rail;
    private readonly Border _fill, _thumb, _dot, _ring;
    private readonly TextBlock _label;
    private readonly List<Avalonia.Controls.Shapes.Line> _ticks = new();
    private readonly List<TextBlock> _labels = new();
    private double _value, _size = FieldTokens.DotRest, _disabled;
    private bool _dragging;
    private Anim.Handle? _dotAnim, _focusAnim, _disableAnim;
    public Control Rail => _rail;
    public Control Thumb => _thumb;
    public Control Fill => _fill;
    public IReadOnlyList<Avalonia.Controls.Shapes.Line> Ticks => _ticks;
    public double Value { get => _value; set => Set(value); }

    /// <summary>Builds the field from its bounded value specification.</summary>
    public SliderField(Palette p, SliderSpec spec)
    {
        if (!double.IsFinite(spec.Min) || !double.IsFinite(spec.Max) || spec.Max <= spec.Min || !double.IsFinite(spec.Step) || spec.Step <= 0) throw new ArgumentOutOfRangeException(nameof(spec));
        _p = p; _spec = spec; _value = Normalize(spec.Value); Spacing = FieldTokens.HintGap;
        var track = new Border { Height = FieldTokens.TrackHeight, CornerRadius = new CornerRadius(Shape.Hairline), Background = new SolidColorBrush(Contrast.EnsureOn(p.Faint, p.Surface, Contrast.Mark)), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(FieldTokens.TrackInset, 0) };
        _fill = new Border { Height = FieldTokens.TrackHeight, CornerRadius = new CornerRadius(Shape.Hairline), Background = new SolidColorBrush(Contrast.EnsureOn(p.Accent, p.Surface, Contrast.Mark)), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
        _dot = new Border { Background = new SolidColorBrush(Contrast.EnsureOn(p.Accent, p.Surface, Contrast.Mark)), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        _thumb = new Border { Width = FieldTokens.ThumbSize, Height = FieldTokens.ThumbSize, CornerRadius = new CornerRadius(Shape.Round(FieldTokens.ThumbSize)), Background = new SolidColorBrush(p.Surface), BorderBrush = new SolidColorBrush(Contrast.EnsureOn(p.Muted, p.Surface, Contrast.Mark)), BorderThickness = new Thickness(FieldTokens.ThumbBorder), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center, Child = _dot, IsHitTestVisible = false };
        _ring = new Border { Width = FieldTokens.RingSize, Height = FieldTokens.RingSize, CornerRadius = new CornerRadius(Shape.Round(FieldTokens.RingSize)), BorderThickness = new Thickness(FieldTokens.RingBorder), BorderBrush = new SolidColorBrush(p.Ink, Paint.FocusBorder), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center, Opacity = 0, IsHitTestVisible = false };
        _rail = new Grid { Width = FieldTokens.RailWidth, Height = FieldTokens.RailHeight, Background = Brushes.Transparent, Focusable = true, ClipToBounds = false, Children = { track, _fill, _thumb, _ring } };
        AutomationProperties.SetName(_rail, $"Value slider, {spec.Min} to {spec.Max}");
        _label = FieldChrome.Text("", p.Ink, Typography.Body); var reserve = FieldChrome.Text(Math.Max(Math.Abs(spec.Min), Math.Abs(spec.Max)).ToString(CultureInfo.CurrentCulture), p.Ink, Typography.Body); reserve.Opacity = 0;
        Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.S, Margin = new Thickness(0, 0, 0, spec.Ticks ? FieldTokens.TickTop + FieldTokens.TickHeight - FieldTokens.RailHeight : 0), Children = { _rail, new Grid { Children = { reserve, _label } } } });
        if (spec.Ticks)
        {
            var canvas = new Canvas { Height = FieldTokens.TickHeight, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, FieldTokens.TickTop, 0, 0), IsHitTestVisible = false };
            for (var i = 0; i < FieldTokens.TickCount; i++) { var line = new Avalonia.Controls.Shapes.Line { StartPoint = new Point(0, 0), EndPoint = new Point(0, FieldTokens.TickLength), Stroke = new SolidColorBrush(Contrast.EnsureOn(p.Muted, p.Surface, Contrast.Mark)), StrokeThickness = FieldTokens.FocusLine, StrokeLineCap = PenLineCap.Round }; _ticks.Add(line); canvas.Children.Add(line); var text = FieldChrome.Text((spec.Min + (spec.Max - spec.Min) * i / (FieldTokens.TickCount - 1)).ToString("0.##", CultureInfo.CurrentCulture), Contrast.EnsureOn(p.Muted, p.Surface, Contrast.Text), Typography.Small); _labels.Add(text); Canvas.SetTop(text, FieldTokens.TickLabelTop); canvas.Children.Add(text); }
            _rail.Children.Add(canvas);
        }
        _rail.SizeChanged += (_, _) => Draw(); _rail.PointerEntered += (_, _) => Dot(FieldTokens.DotHover); _rail.PointerExited += (_, _) => { if (!_dragging) Dot(FieldTokens.DotRest); };
        _rail.PointerPressed += (_, e) => { if (!e.GetCurrentPoint(_rail).Properties.IsLeftButtonPressed) return; _dragging = true; FocusRing(false); _rail.Focus(); e.Pointer.Capture(_rail); Dot(FieldTokens.DotPressed, true); Move(e); e.Handled = true; };
        _rail.PointerMoved += (_, e) => { if (_dragging) Move(e); }; _rail.PointerReleased += (_, e) => { if (!_dragging) return; _dragging = false; e.Pointer.Capture(null); Dot(_rail.IsPointerOver ? FieldTokens.DotHover : FieldTokens.DotRest); }; _rail.PointerCaptureLost += (_, _) => { _dragging = false; Dot(_rail.IsPointerOver ? FieldTokens.DotHover : FieldTokens.DotRest); };
        _rail.GotFocus += (_, e) => FocusRing(e.NavigationMethod == NavigationMethod.Tab); _rail.LostFocus += (_, _) => FocusRing(false);
        _rail.KeyDown += (_, e) => { var n = _value; switch (e.Key) { case Key.Left: n -= spec.Step; break; case Key.Right: n += spec.Step; break; case Key.PageUp: n += spec.Step * 10; break; case Key.PageDown: n -= spec.Step * 10; break; case Key.Home: n = spec.Min; break; case Key.End: n = spec.Max; break; default: return; } Set(n); e.Handled = true; };
        PropertyChanged += (_, e) => { if (e.Property == IsEffectivelyEnabledProperty) Disabled(!IsEffectivelyEnabled); }; Draw();
    }
    /// <summary>Clamps and snaps values to the configured range and step.</summary>
    private double Normalize(double n)
    {
        if (!double.IsFinite(n)) return _spec.Min;
        n = Math.Clamp(n, _spec.Min, _spec.Max);
        if (n == _spec.Max) return n;
        return Math.Clamp(_spec.Min + Math.Round((n - _spec.Min) / _spec.Step, MidpointRounding.AwayFromZero) * _spec.Step, _spec.Min, _spec.Max);
    }

    /// <summary>Updates the visual value and reports actual changes.</summary>
    private void Set(double n)
    {
        var next = Normalize(n);
        var changed = next != _value;
        _value = next;
        Draw();
        if (changed) _spec.Changed?.Invoke(next);
    }

    /// <summary>Maps a pointer position onto the configured value range.</summary>
    private void Move(PointerEventArgs e)
    {
        var width = _rail.Bounds.Width > 0 ? _rail.Bounds.Width : FieldTokens.RailWidth;
        Set(_spec.Min + (e.GetPosition(_rail).X - FieldTokens.TrackInset) / (width - 2 * FieldTokens.TrackInset) * (_spec.Max - _spec.Min));
    }

    /// <summary>Positions the ticks, fill and thumb in the same rail coordinate system.</summary>
    private void Draw()
    {
        var width = _rail.Bounds.Width > 0 ? _rail.Bounds.Width : FieldTokens.RailWidth;
        var length = width - 2 * FieldTokens.TrackInset;
        for (var i = 0; i < _ticks.Count; i++)
        {
            var xTick = FieldTokens.TrackInset + length * i / (_ticks.Count - 1);
            Canvas.SetLeft(_ticks[i], xTick);
            _labels[i].Measure(Size.Infinity);
            Canvas.SetLeft(_labels[i], xTick - _labels[i].DesiredSize.Width / 2);
        }
        var x = FieldTokens.TrackInset + length * (_value - _spec.Min) / (_spec.Max - _spec.Min);
        _fill.Margin = new Thickness(FieldTokens.TrackInset, 0, 0, 0);
        _fill.Width = Math.Max(0, x - FieldTokens.TrackInset);
        _thumb.Margin = new Thickness(x - Shape.Round(FieldTokens.ThumbSize), 0, 0, 0);
        _ring.Margin = new Thickness(x - Shape.Round(FieldTokens.RingSize), 0, 0, 0);
        _dot.Width = _dot.Height = _size;
        _dot.CornerRadius = new CornerRadius(Shape.Round(_size));
        _label.Text = _value.ToString("0.##", CultureInfo.CurrentCulture);
    }
    /// <summary>Resizes the thumb dot with immediate pressed feedback.</summary>
    private void Dot(double target, bool instant = false) { _dotAnim?.Cancel(); var from = _size; _dotAnim = Anim.Run(this, instant ? 0 : MotionTokens.Win11Faster, t => { _size = from + (target - from) * t; Draw(); }, easing: MotionTokens.Win11Enter); }
    /// <summary>Fades the keyboard-only thumb focus ring.</summary>
    private void FocusRing(bool focus) { _focusAnim?.Cancel(); var from = _ring.Opacity; _focusAnim = Anim.Run(this, MotionTokens.Win11Faster, t => _ring.Opacity = from + ((focus ? 1 : 0) - from) * t, decorative: false, easing: MotionTokens.Win11Exit); }
    /// <summary>Fades the whole field when its effective enabled state changes.</summary>
    private void Disabled(bool disabled) { _disableAnim?.Cancel(); var from = _disabled; _disableAnim = Anim.Run(this, MotionTokens.PillFade, t => { _disabled = from + ((disabled ? 1 : 0) - from) * t; Opacity = FieldPaint.DisabledOpacity(_disabled); }); }
    /// <summary>Applies an isolated gallery state before attachment.</summary>
    public void ForcePreview(string state) { IsEnabled = state != "Disabled"; Set(state == "At min" ? _spec.Min : state == "At max" ? _spec.Max : _spec.Value); FocusRing(state == "Focus"); Dot(state == "Hover" ? FieldTokens.DotHover : state == "Pressed/Dragging" ? FieldTokens.DotPressed : FieldTokens.DotRest, true); }
}

