// Text entry with the shared field face and optional search and clear affordances.
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Buttons;

namespace AntiNotepad.UI.Controls.Inputs;

/// <summary>Hosts stock text editing inside the field face.</summary>
internal sealed class TextField : Grid
{
    private readonly Palette _p;
    private readonly TextFieldSpec _spec;
    private readonly Border _face, _underline, _wash, _clearWash, _error;
    private readonly TextBlock _placeholder;
    private readonly Button _clear;
    private string _committed, _preview = "Rest";
    private double _hover, _clearLevel, _disabled;
    private Anim.Handle? _hoverAnim, _clearAnim, _focusAnim, _disabledAnim;
    public TextBox Box { get; }
    public string Value { get => Box.Text ?? ""; set => Box.Text = value; }
    public Control Face => _face;
    public Control Underline => _underline;
    public Control Clear => _clear;

    /// <summary>Builds the lab face around stock text editing and optional field actions.</summary>
    public TextField(Palette p, TextFieldSpec spec)
    {
        _p = p; _spec = spec; _committed = spec.Text;
        Box = new TextBox { Text = spec.Text, Height = FieldTokens.BoxHeight, MinWidth = FieldTokens.TextMinWidth, Padding = default, VerticalContentAlignment = VerticalAlignment.Center, Background = Brushes.Transparent, BorderThickness = default, Foreground = new SolidColorBrush(spec.ReadOnly ? Contrast.EnsureOn(p.Muted, p.Surface, Contrast.Text) : p.Ink), CaretBrush = new SolidColorBrush(p.Caret), SelectionBrush = new SolidColorBrush(p.Accent, FieldTokens.Selection), SelectionForegroundBrush = new SolidColorBrush(p.Ink), FocusAdorner = null, IsReadOnly = spec.ReadOnly };
        FieldChrome.StripChrome(Box);
        AutomationProperties.SetName(Box, spec.Name ?? (spec.Search ? "Search" : "Text field"));
        _placeholder = new TextBlock { Text = spec.Placeholder, Foreground = new SolidColorBrush(Contrast.EnsureOn(p.Faint, p.Surface, Contrast.Text)), VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false };
        var edit = new Grid { Margin = new Thickness(spec.Search ? 0 : FieldTokens.TextInset, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center, Children = { Box, _placeholder } };
        var columns = new Grid { ColumnDefinitions = new ColumnDefinitions((spec.Search ? $"{FieldTokens.IconCell},*," : "*,") + (spec.ClearButton && !spec.ReadOnly ? FieldTokens.IconCell : 0)), Background = Brushes.Transparent };
        if (spec.Search) columns.Children.Add(Icon(Icons.FieldSearch));
        Grid.SetColumn(edit, spec.Search ? 1 : 0); columns.Children.Add(edit);
        _clearWash = new Border { Background = Brushes.Transparent, IsHitTestVisible = false };
        _clear = UiButton.CreateHost(new Grid { Children = { _clearWash, Icon(Icons.FieldDismiss) } },
            FieldTokens.IconCell, FieldTokens.IconCell, focusable: false);
        AutomationProperties.SetName(_clear, "Clear text"); Grid.SetColumn(_clear, spec.Search ? 2 : 1); columns.Children.Add(_clear);
        _wash = new Border { CornerRadius = new CornerRadius(Shape.Control), IsHitTestVisible = false };
        _error = new Border { CornerRadius = new CornerRadius(Shape.Control), Background = new SolidColorBrush(p.Error, FieldTokens.ErrorWash), Opacity = 0, IsHitTestVisible = false };
        _underline = new Border { Height = FieldTokens.FocusLine, VerticalAlignment = VerticalAlignment.Bottom, Background = new SolidColorBrush(Contrast.EnsureOn(p.Accent, p.Surface, Contrast.Mark)), Opacity = 0, IsHitTestVisible = false };
        _face = new Border { Height = FieldTokens.FaceHeight, ClipToBounds = true, CornerRadius = new CornerRadius(Shape.Control), BorderThickness = new Thickness(FieldTokens.Border), BorderBrush = new SolidColorBrush(Contrast.EnsureOn(p.Faint, p.Surface, Contrast.Mark)), Background = new SolidColorBrush(p.Surface), Child = new Grid { Children = { _wash, _error, columns, _underline } } };
        Children.Add(_face);
        Box.TextChanged += (_, _) => { Refresh(); spec.Changed?.Invoke(Value); };
        Box.GotFocus += (_, _) => { SetHover(0); Refresh(); }; Box.LostFocus += (_, _) => { SetHover(IsPointerOver && !spec.ReadOnly ? 1 : 0); Refresh(); };
        Box.KeyDown += (_, e) => { if (e.Key == Key.Enter) { _committed = Value; spec.Commit?.Invoke(Value); e.Handled = true; } else if (e.Key == Key.Escape) { Value = spec.Search ? "" : _committed; e.Handled = true; } };
        AddHandler(PointerPressedEvent, (_, e) => { if (e.Source is Visual v && (v == _clear || _clear.IsVisualAncestorOf(v))) return; if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) Box.Focus(); }, RoutingStrategies.Tunnel, true);
        PointerEntered += (_, _) => SetHover(spec.ReadOnly || Box.IsFocused ? 0 : 1); PointerExited += (_, _) => SetHover(0);
        _clear.PointerEntered += (_, _) => SetClear(1); _clear.PointerExited += (_, _) => SetClear(0);
        _clear.AddHandler(PointerPressedEvent, (_, e) => { if (e.GetCurrentPoint(_clear).Properties.IsLeftButtonPressed) SetClear(2, true); }, RoutingStrategies.Tunnel, true);
        _clear.AddHandler(PointerReleasedEvent, (_, _) => SetClear(_clear.IsPointerOver ? 1 : 0), RoutingStrategies.Tunnel, true);
        _clear.Click += (_, _) => { Value = ""; Box.Focus(); };
        PropertyChanged += (_, e) => { if (e.Property == IsEffectivelyEnabledProperty) Disabled(!IsEffectivelyEnabled); };
        Refresh();
    }
    /// <summary>Draws the font-size-specific Fluent field glyph.</summary>
    private Control Icon(Icon icon) => new GlyphIcon(icon, Contrast.EnsureOn(_p.Ink, _p.Surface, Contrast.Mark), FieldTokens.IconSize)
    {
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
        IsHitTestVisible = false
    };

    /// <summary>Fades the face wash from its current amount.</summary>
    private void SetHover(double target)
    {
        _hoverAnim?.Cancel();
        var from = _hover;
        _hoverAnim = Anim.Run(this, MotionTokens.HoverWash, t =>
        {
            _hover = from + (target - from) * t;
            _wash.Background = new SolidColorBrush(_p.Ink, FieldPaint.Wash(_p, _hover));
            RefreshInk();
        }, decorative: false, easing: target > from ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
    }

    /// <summary>Fades the clear cell independently and applies presses immediately.</summary>
    private void SetClear(double target, bool instant = false)
    {
        _clearAnim?.Cancel();
        var from = _clearLevel;
        _clearAnim = Anim.Run(this, instant ? 0 : MotionTokens.HoverWash, t =>
        {
            _clearLevel = from + (target - from) * t;
            _clearWash.Background = new SolidColorBrush(_p.Ink, FieldPaint.Wash(_p, _clearLevel));
        }, decorative: false, easing: target > from ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
    }

    /// <summary>Keeps the placeholder, clear action and bottom focus line in sync.</summary>
    private void Refresh()
    {
        var focus = Box.IsFocused || _preview.StartsWith("Focus", StringComparison.Ordinal) || _preview is "Typing" or "Clear hover" or "Clear pressed";
        _placeholder.IsVisible = Value.Length == 0;
        _clear.IsVisible = _spec.ClearButton && !_spec.ReadOnly && focus && Value.Length > 0;
        _focusAnim?.Cancel();
        var from = _underline.Opacity;
        _focusAnim = Anim.Run(this, MotionTokens.HoverWash,
            t => _underline.Opacity = from + ((focus ? 1 : 0) - from) * t,
            decorative: false, easing: MotionTokens.Win11Exit);
    }

    /// <summary>Checks text against the composed face, including hover and error washes.</summary>
    private void RefreshInk()
    {
        _underline.Background = new SolidColorBrush(FieldPaint.MarkInk(_p, _p.Accent, _hover, _error.Opacity));
        _placeholder.Foreground = new SolidColorBrush(FieldPaint.TextInk(_p, _p.Faint, _hover, _error.Opacity));
        var enabled = FieldPaint.TextInk(_p, _spec.ReadOnly ? _p.Muted : _p.Ink, _hover, _error.Opacity);
        Box.Foreground = new SolidColorBrush(FieldPaint.Mix(enabled, _p.Muted, _disabled));
    }

    /// <summary>Fades the complete control and retains the disabled text-field colors.</summary>
    private void Disabled(bool disabled)
    {
        _disabledAnim?.Cancel();
        var from = _disabled;
        _disabledAnim = Anim.Run(this, MotionTokens.PillFade, t =>
        {
            _disabled = from + ((disabled ? 1 : 0) - from) * t;
            Opacity = FieldPaint.DisabledOpacity(_disabled);
            _face.Background = new SolidColorBrush(FieldPaint.Mix(_p.Surface, FieldPaint.DisabledFill(_p), _disabled));
            RefreshInk();
        });
    }

    /// <summary>Applies the requested gallery state before the dev preview attaches the control.</summary>
    public void ForcePreview(string state)
    {
        _preview = state;
        IsEnabled = state != "Disabled";
        Value = state == "Placeholder" ? "" : state is "Typing" or "Clear hover" or "Clear pressed" ? "Example" : _spec.Text;
        _error.Opacity = state == "Error" ? 1 : 0;
        RefreshInk();
        _face.BorderBrush = new SolidColorBrush(state == "Error" ? _p.Error : Contrast.EnsureOn(_p.Faint, _p.Surface, Contrast.Mark));
        SetHover(state == "Hover" && !_spec.ReadOnly ? 1 : 0);
        SetClear(state == "Clear hover" ? 1 : state == "Clear pressed" ? 2 : 0, true);
        Refresh();
    }
}
