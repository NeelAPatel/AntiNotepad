// Presents a stock ComboBox through the approved translucent choice face.
using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AntiNotepad.Motion;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Lists;

/// <summary>Restyles stock selection behavior with the shared choice-field face.</summary>
internal sealed class ChoiceField : Grid
{
    private readonly Palette _palette;
    private readonly ChoiceSpec _spec;
    private readonly Border _face, _wash, _line;
    private readonly TextBlock _label;
    private readonly RotateTransform _rotation = new();
    private readonly Avalonia.Controls.Shapes.Path _chevron;
    private Anim.Handle? _washAnimation, _turnAnimation, _lineAnimation, _popupAnimation, _disabledAnimation;
    private double _hover, _lineLevel, _disabled;
    private string _forced = "Rest";

    public ComboBox Combo { get; }
    public Border Face => _face;
    public Border FocusLine => _line;
    public Avalonia.Controls.Shapes.Path Chevron => _chevron;
    public Border? PopupBorder { get; private set; }
    public static double PopupWidth(double faceWidth, double comboWidth) => Math.Max(faceWidth, comboWidth);

    /// <summary>Builds a non-interactive face over the stock ComboBox hit target.</summary>
    public ChoiceField(Palette palette, ChoiceSpec spec)
    {
        _palette = palette;
        _spec = spec;
        var selectedIndex = spec.Options.ToList().FindIndex(option => option.Value == spec.SelectedValue);
        Combo = new ComboBox
        {
            ItemsSource = spec.Options,
            SelectedIndex = selectedIndex,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
            MinHeight = 0,
            MinWidth = 0,
            FocusAdorner = null,
            MaxDropDownHeight = ListTokens.PopupMaxHeight,
        };
        ListStyles.Apply(Combo, palette);
        Combo.ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<ChoiceOption>((option, _) =>
            ListStyles.Content(option?.Label ?? "", palette, typeof(ComboBoxItem)));
        ChoiceScroll.Attach(Combo);

        _label = new TextBlock
        {
            Text = spec.Placeholder,
            FontFamily = new FontFamily(Typography.UiFamily),
            FontSize = Typography.Body,
            FontWeight = Typography.Regular,
            Foreground = new SolidColorBrush(palette.Ink),
        };
        _label.VerticalAlignment = VerticalAlignment.Center;
        _label.Margin = new Thickness(ListTokens.ChoiceTextInset, 0, 0, 0);
        _chevron = new Avalonia.Controls.Shapes.Path
        {
            Data = Geometry.Parse(Marks.ChevronDownData),
            Width = ListTokens.ChoiceChevronSize,
            Height = ListTokens.ChoiceChevronSize,
            Stroke = new SolidColorBrush(Contrast.EnsureOn(palette.Ink, palette.Surface, Contrast.Mark)),
            StrokeThickness = Marks.Stroke,
            StrokeLineCap = PenLineCap.Round,
            StrokeJoin = PenLineJoin.Round,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            RenderTransform = _rotation,
            RenderTransformOrigin = RelativePoint.Center,
        };
        var columns = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions($"*,{ListTokens.ChoiceChevronColumn}"),
            Children = { _label, _chevron },
        };
        Grid.SetColumn(_chevron, 1);
        _wash = new Border { Background = RowPaint.Brush(palette.Ink, 0), CornerRadius = new CornerRadius(Shape.Control) };
        _line = new Border
        {
            Height = ListTokens.ChoiceFocusLine,
            VerticalAlignment = VerticalAlignment.Bottom,
            Background = new SolidColorBrush(Contrast.EnsureOn(palette.Accent, palette.Surface, Contrast.Mark)),
            Opacity = 0,
            IsHitTestVisible = false,
        };
        _face = new Border
        {
            Height = ButtonTokens.Box,
            MinWidth = spec.MinWidth,
            ClipToBounds = true,
            CornerRadius = new CornerRadius(Shape.Control),
            BorderThickness = new Thickness(Shape.Thin),
            BorderBrush = new SolidColorBrush(palette.Faint),
            Background = new SolidColorBrush(palette.Surface),
            IsHitTestVisible = false,
            Child = new Grid { Children = { _wash, columns, _line } },
        };
        Height = ButtonTokens.Box;
        MinWidth = spec.MinWidth;
        Background = Brushes.Transparent;
        Cursor = new Cursor(StandardCursorType.Arrow);
        Children.Add(Combo);
        Children.Add(_face);
        Combo.SelectionChanged += (_, _) => { Refresh(); SetChoice(); };
        Combo.GotFocus += (_, _) => Refresh();
        Combo.LostFocus += (_, _) => Refresh();
        Combo.Classes.CollectionChanged += (_, _) => Refresh();
        Combo.DropDownOpened += (_, _) => { Rotate(true); StylePopup(); FadePopup(); };
        Combo.DropDownClosed += (_, _) => Rotate(false);
        AddHandler(PointerPressedEvent, (_, e) =>
        {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                Press(true);
            }
        }, RoutingStrategies.Tunnel, true);
        AddHandler(PointerReleasedEvent, (_, _) => Press(false), RoutingStrategies.Tunnel, true);
        PointerCaptureLost += (_, _) => Press(false);
        PointerEntered += (_, _) => Hover(1);
        PointerExited += (_, _) => Hover(_forced == "Hover" ? 1 : 0);
        PropertyChanged += (_, e) =>
        {
            if (e.Property == IsEffectivelyEnabledProperty) Disabled(!IsEffectivelyEnabled);
        };
        AutomationProperties.SetName(Combo, spec.Name);
        Refresh();
    }

    /// <summary>Sets a named preview state while preserving the field's selection behavior.</summary>
    public void ForcePreview(string state)
    {
        _forced = state;
        IsEnabled = state != "Disabled";
        Hover(state == "Hover" ? 1 : 0);
        _rotation.Angle = state == "Open" ? 180 : 0;
        Refresh();
    }

    /// <summary>Updates the face label, accessible name, and Tab-only focus line.</summary>
    private void Refresh()
    {
        var option = Combo.SelectedItem as ChoiceOption;
        _label.Text = option?.Label ?? _spec.FallbackLabel ?? _spec.Placeholder;
        _label.Foreground = new SolidColorBrush(!IsEffectivelyEnabled ? _palette.Muted
            : option is null ? Contrast.EnsureOn(_palette.Faint, _palette.Surface, Contrast.Mark)
            : _palette.Ink);
        AutomationProperties.SetName(Combo, $"{_spec.Name}, {_label.Text}");
        FadeLine(Combo.Classes.Contains(":focus-visible") || _forced == "Focus" ? 1 : 0);
    }

    /// <summary>Updates the value callback and face when a stock selection changes.</summary>
    private void SetChoice()
    {
        if (Combo.SelectedItem is not ChoiceOption option) return;
        _label.Text = option.Label;
        AutomationProperties.SetName(Combo, $"{_spec.Name}, {option.Label}");
        _spec.Changed?.Invoke(option.Value);
    }

    /// <summary>Sets the stock popup's first-open width and card values after its template exists.</summary>
    private void StylePopup()
    {
        var popup = Combo.GetVisualDescendants().OfType<Popup>().FirstOrDefault();
        var border = popup?.Child as Border
            ?? popup?.Child?.GetVisualDescendants().OfType<Border>().FirstOrDefault(item => item.Name == "PopupBorder");
        if (popup is null || border is null) return;
        PopupBorder = border;
        var width = PopupWidth(Bounds.Width, Combo.Bounds.Width);
        var shadow = Shape.DropdownShadowBlur;
        border.Margin = new Thickness(shadow, ListTokens.PopupOffset, shadow, shadow + Shape.PopupShadowOffsetY);
        popup.HorizontalOffset = 0;
        border.MinWidth = border.MaxWidth = border.Width = width;
        border.HorizontalAlignment = HorizontalAlignment.Left;
        border.CornerRadius = new CornerRadius(Shape.Popup);
        border.Padding = new Thickness(ListTokens.PopupPadding);
        border.BorderThickness = new Thickness(Shape.Thin);
        border.BorderBrush = RowPaint.Brush(_palette.Faint, Paint.PopupBorder);
        border.Background = new SolidColorBrush(_palette.Surface);
        border.BoxShadow = ListStyles.Shadow(_palette);
    }

    /// <summary>Applies the short popup rise after the stock ComboBox opens.</summary>
    private void FadePopup()
    {
        if (Anim.Reduced) return;
        Dispatcher.UIThread.Post(() =>
        {
            var child = Combo.GetVisualDescendants().OfType<Popup>().FirstOrDefault()?.Child;
            if (child is null) return;
            var shift = new TranslateTransform(0, ListTokens.PopupRise);
            child.RenderTransform = shift;
            child.Opacity = 0;
            _popupAnimation?.Cancel();
            _popupAnimation = Anim.Run(child, MotionTokens.Win11Fast, t =>
            {
                child.Opacity = t;
                shift.Y = ListTokens.PopupRise * (1 - t);
            }, () => { child.Opacity = 1; shift.Y = 0; }, easing: MotionTokens.Win11Enter);
        }, DispatcherPriority.Loaded);
    }

    /// <summary>Turns the chevron over the stock popup's 167 ms opening interval.</summary>
    private void Rotate(bool open)
    {
        _turnAnimation?.Cancel();
        var from = _rotation.Angle;
        var to = open ? 180 : 0;
        _turnAnimation = Anim.Run(this, MotionTokens.Win11Fast, t => _rotation.Angle = from + (to - from) * t,
            easing: MotionTokens.Win11Enter);
    }

    /// <summary>Interpolates the wash from its current on-screen level.</summary>
    private void Hover(double target) => FadeWash(RowPaint.HoverAlpha(_palette) * target);

    private void FadeWash(double target)
    {
        _washAnimation?.Cancel();
        var from = _hover;
        _washAnimation = Anim.Run(this, MotionTokens.HoverWash, t =>
        {
            _hover = from + (target - from) * t;
            _wash.Background = RowPaint.Brush(_palette.Ink, _hover);
        }, easing: target > from ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
    }

    /// <summary>Fades to the pressed or current pointer state.</summary>
    private void Press(bool down) => FadeWash(down ? RowPaint.PressedAlpha(_palette)
        : IsPointerOver || _forced == "Hover" ? RowPaint.HoverAlpha(_palette) : 0);

    /// <summary>Fades the accent line when focus enters or leaves by keyboard navigation.</summary>
    private void FadeLine(double target)
    {
        if (Math.Abs(target - _lineLevel) < .001) return;
        _lineAnimation?.Cancel();
        var from = _lineLevel;
        _lineAnimation = Anim.Run(this, MotionTokens.HoverWash, t =>
        {
            _lineLevel = from + (target - from) * t;
            _line.Opacity = _lineLevel;
        }, easing: target > from ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
    }

    /// <summary>Fades the complete field to the shared disabled opacity.</summary>
    private void Disabled(bool disabled)
    {
        _disabledAnimation?.Cancel();
        var from = _disabled;
        var target = disabled ? 1 : 0;
        _disabledAnimation = Anim.Run(this, MotionTokens.PillFade, t =>
        {
            _disabled = from + (target - from) * t;
            Opacity = 1 - _disabled * (1 - Paint.DisabledIcon);
            _face.Background = new SolidColorBrush(Contrast.Over(_palette.Ink, ListTokens.DisabledFill * _disabled, _palette.Surface));
        });
        Refresh();
    }
}
