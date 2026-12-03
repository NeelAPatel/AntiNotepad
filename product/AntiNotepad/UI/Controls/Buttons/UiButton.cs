// Builds palette-aware buttons from one face and interaction recipe.
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls;
using AntiNotepad.UI.Controls.Tooltips;

namespace AntiNotepad.UI.Controls.Buttons;

/// <summary>Creates buttons with a shared face, state wash and keyboard focus ring.</summary>
internal static class UiButton
{
    /// <summary>An icon button; without a size it takes the chrome box (<see cref="ButtonTokens.Box"/>) current at creation.</summary>
    public static Button Icon(Icon icon, string name, Palette p, Action click, double? size = null, bool filled = false, Color? color = null, double radius = ButtonTokens.IconRadius, Color? hoverColor = null) =>
        Create(new ButtonSpec { Icon = icon, Name = name, Click = click, Width = size ?? ButtonTokens.Box, Height = size ?? ButtonTokens.Box, Radius = radius, Toggled = filled && ReferenceEquals(icon, Icons.KeepOnTop), ToggledIcon = Icons.KeepOnTopFilled, Color = color, Highlight = hoverColor }, p);

    /// <summary>A borderless button with a soft rounded hover fill.</summary>
    public static Button Plain(Control content, Palette p, double width = double.NaN, double height = double.NaN, double radius = ButtonTokens.PlainRadius) =>
        Create(new ButtonSpec { Kind = ButtonKind.Content, Content = content, Width = width, Height = height, Radius = radius }, p);

    /// <summary>Hosts a compound control's own face and feedback in the stock button template.</summary>
    public static Button CreateHost(Control content, double width = double.NaN, double height = double.NaN,
        bool focusable = true, double minHeight = 0, double minWidth = 0)
    {
        var button = new Button
        {
            Content = content,
            Width = width,
            Height = height,
            MinHeight = minHeight,
            MinWidth = minWidth,
            Focusable = focusable,
            Padding = default,
            BorderThickness = default,
            Background = Brushes.Transparent,
            FocusAdorner = null,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch
        };
        foreach (var key in new[]
        {
            "ButtonBackground", "ButtonBackgroundPointerOver", "ButtonBackgroundPressed", "ButtonBackgroundDisabled",
            "ButtonBorderBrush", "ButtonBorderBrushPointerOver", "ButtonBorderBrushPressed", "ButtonBorderBrushDisabled"
        }) button.Resources[key] = Brushes.Transparent;
        // The compound owner fades its whole face, so the stock disabled presenter must not fade it a second time.
        button.Resources["ButtonDisabledOpacity"] = 1.0;
        return button;
    }

    /// <summary>Builds a button from its content, appearance and palette.</summary>
    public static Button Create(ButtonSpec spec, Palette palette)
    {
        var style = spec.Toggled && spec.Style == ButtonStyle.Plain ? ButtonStyle.Tonal : spec.Style;
        var content = Content(spec, palette, style, out var text, out var glyph);
        var width = spec.Kind == ButtonKind.Count ? ButtonTokens.CountBaseWidth + Math.Max(spec.Count.ToString().Length, 1) * ButtonTokens.CountDigitWidth
            : spec.Kind == ButtonKind.Dot ? ButtonTokens.DotTargetWidth : spec.Width;
        var height = spec.Kind switch
        {
            ButtonKind.Count => spec.Height == ButtonTokens.Target ? ButtonTokens.CountHeight : spec.Height,
            ButtonKind.Dot => spec.Height == ButtonTokens.Target ? ButtonTokens.DotTargetHeight : spec.Height,
            _ => spec.Height,
        };
        var radius = spec.Kind == ButtonKind.Count ? ButtonTokens.CountRadius : spec.Kind == ButtonKind.Dot ? ButtonTokens.DotHoverRadius : spec.Radius;
        var initial = ButtonPaint.Face(style, ButtonState.Rest, palette);
        var fill = new SolidColorBrush(initial.Fill);
        var stroke = new SolidColorBrush(initial.Stroke);
        var face = new Border
        {
            CornerRadius = new CornerRadius(radius),
            Background = fill,
            BorderBrush = stroke,
            BorderThickness = new Thickness(style == ButtonStyle.Outlined ? Shape.Thin : 0),
            Child = content,
            Padding = new Thickness(0),
            Width = width,
            Height = height,
        };
        var focusRing = new Border
        {
            Margin = new Thickness(Shape.Thin),
            CornerRadius = new CornerRadius(radius),
            BorderThickness = new Thickness(Shape.Thick),
            BorderBrush = new SolidColorBrush(palette.Ink, Paint.FocusBorder),
            IsHitTestVisible = false,
            Opacity = 0,
        };
        var button = new Button
        {
            Content = face,
            Padding = new Thickness(0),
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Width = width,
            Height = height,
            Cursor = HandCursor(),
            Focusable = true,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch,
            FocusAdorner = null,
            Template = new FuncControlTemplate<Button>((parent, _) =>
            {
                var layers = new Grid();
                layers.Children.Add(new ContentPresenter
                {
                    Content = parent.Content,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    VerticalAlignment = VerticalAlignment.Stretch,
                });
                layers.Children.Add(focusRing);
                return layers;
            }),
        };
        button.Classes.Add("ui-button");
        if (spec.Name is { } name) AutomationProperties.SetName(button, name);
        if (spec.Click is { } click) button.Click += (_, _) => click();
        if (spec.Name is { } tip) Tip.Set(button, tip, palette: palette);

        Anim.Handle? focusFade = null;
        void SetFocusRing(bool visible)
        {
            focusFade?.Cancel();
            var from = focusRing.Opacity;
            var to = visible && button.IsEnabled ? 1.0 : 0.0;
            focusFade = Anim.Run(button, MotionTokens.HoverWash,
                amount => focusRing.Opacity = from + (to - from) * amount,
                easing: to > from ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
        }

        button.GotFocus += (_, e) => SetFocusRing(e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional);
        button.LostFocus += (_, _) => SetFocusRing(false);

        Anim.Handle? wash = null;
        void SetState(ButtonState state)
        {
            wash?.Cancel();
            var target = ButtonPaint.Face(style, state, palette);
            var targetInk = spec.Kind == ButtonKind.Text && state != ButtonState.Disabled
                ? spec.Color ?? target.Ink
                : target.Ink;
            var fromFill = fill.Color;
            var fromStroke = stroke.Color;
            var fromOpacity = face.Opacity;
            var targetOpacity = state == ButtonState.Disabled ? Paint.DisabledIcon : 1;
            var fromInk = spec.Kind == ButtonKind.Text && text?.Foreground is SolidColorBrush textBrush ? textBrush.Color : initial.Ink;
            void Step(double amount)
            {
                fill.Color = Mix(fromFill, target.Fill, amount);
                stroke.Color = Mix(fromStroke, target.Stroke, amount);
                face.Opacity = fromOpacity + (targetOpacity - fromOpacity) * amount;
                if (spec.Kind == ButtonKind.Text && text?.Foreground is SolidColorBrush currentTextBrush)
                    currentTextBrush.Color = Mix(fromInk, targetInk, amount);
            }

            var entering = state is ButtonState.Hover or ButtonState.Pressed;
            var duration = fromOpacity == targetOpacity ? MotionTokens.HoverWash : MotionTokens.PillFade;
            wash = Anim.Run(button, duration,
                Step, easing: entering ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
        }

        button.PointerEntered += (_, _) => { if (button.IsEnabled) SetState(ButtonState.Hover); };
        button.PointerExited += (_, _) => SetState(button.IsEnabled ? ButtonState.Rest : ButtonState.Disabled);
        button.AddHandler(InputElement.PointerPressedEvent,
            (_, _) => { if (button.IsEnabled) SetState(ButtonState.Pressed); },
            Avalonia.Interactivity.RoutingStrategies.Tunnel, true);
        button.AddHandler(InputElement.PointerReleasedEvent,
            (_, _) => { if (button.IsEnabled) SetState(button.IsPointerOver ? ButtonState.Hover : ButtonState.Rest); },
            Avalonia.Interactivity.RoutingStrategies.Tunnel, true);
        button.AddHandler(InputElement.KeyDownEvent, (_, e) =>
        {
            if (button.IsEnabled && e.Key is Key.Space or Key.Enter) SetState(ButtonState.Pressed);
        }, Avalonia.Interactivity.RoutingStrategies.Tunnel, true);
        button.AddHandler(InputElement.KeyUpEvent, (_, e) =>
        {
            if ((e.Key is Key.Space or Key.Enter) && button.IsEnabled)
                SetState(button.IsPointerOver ? ButtonState.Hover : ButtonState.Rest);
        }, Avalonia.Interactivity.RoutingStrategies.Tunnel, true);
        button.PropertyChanged += (_, e) =>
        {
            if (e.Property != InputElement.IsEnabledProperty) return;
            button.Focusable = button.IsEnabled;
            if (!button.IsEnabled) SetFocusRing(false);
            SetState(button.IsEnabled ? ButtonState.Rest : ButtonState.Disabled);
        };

        if (spec.Highlight is { } highlight && glyph is not null)
        {
            Anim.Handle? highlightFade = null;
            void RefreshHighlight()
            {
                highlightFade?.Cancel();
                var active = button.IsEnabled && (button.IsPointerOver || button.IsKeyboardFocusWithin);
                var from = glyph.HighlightOpacity;
                var to = active ? 1.0 : 0.0;
                highlightFade = Anim.Run(button, MotionTokens.HoverWash,
                    t => glyph.HighlightOpacity = from + (to - from) * t,
                    easing: active ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
            }
            glyph.Highlight = highlight;
            button.PointerEntered += (_, _) => RefreshHighlight();
            button.PointerExited += (_, _) => RefreshHighlight();
            button.GotFocus += (_, _) => RefreshHighlight();
            button.LostFocus += (_, _) => RefreshHighlight();
            button.PropertyChanged += (_, e) => { if (e.Property == InputElement.IsEnabledProperty) RefreshHighlight(); };
        }

        return button;
    }

    /// <summary>Replaces an icon while preserving its button face and interaction behavior.</summary>
    public static void SetIcon(Button button, ButtonSpec spec, Palette palette)
    {
        if (button.Content is not Border face) return;
        face.Child = new GlyphIcon(spec.Icon!, spec.Color ?? palette.Ink, ButtonTokens.IconSize)
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };
    }

    /// <summary>Builds the caller's icon, label, count, dot or supplied control content.</summary>
    private static Control Content(ButtonSpec spec, Palette palette, ButtonStyle style, out TextBlock? text, out GlyphIcon? glyph)
    {
        text = null;
        glyph = null;
        switch (spec.Kind)
        {
            case ButtonKind.Icon:
                {
                    var glyphColor = spec.Color ?? (style == ButtonStyle.Filled ? ButtonPaint.Face(style, ButtonState.Rest, palette).Ink : palette.Ink);
                    glyph = new GlyphIcon(spec.Icon!, glyphColor, ButtonTokens.IconSize)
                    {
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                    };
                    if (!spec.Toggled || spec.ToggledIcon is null) return glyph;
                    var pin = new GlyphIcon(spec.ToggledIcon, Color.FromArgb(Paint.PinnedGlyphAlpha, glyphColor.R, glyphColor.G, glyphColor.B), ButtonTokens.IconSize)
                    {
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                    };
                    return new Panel
                    {
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Children = { pin, glyph },
                    };
                }
            case ButtonKind.Text:
                text = new TextBlock
                {
                    Text = spec.Label,
                    Foreground = new SolidColorBrush(spec.Color ?? ButtonPaint.Face(style, ButtonState.Rest, palette).Ink),
                    FontSize = Typography.Body,
                    FontWeight = spec.Weight,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = spec.LabelMargin,
                    TextDecorations = spec.Underline ? TextDecorations.Underline : null,
                };
                return text;
            case ButtonKind.Count:
                text = new TextBlock
                {
                    Text = spec.Label,
                    Foreground = new SolidColorBrush(palette.Muted),
                    FontSize = ButtonTokens.CountFontSize,
                    FontWeight = Typography.Strong,
                    TextAlignment = TextAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontFeatures = new FontFeatureCollection { new FontFeature { Tag = "tnum", Value = 1 } },
                };
                return text;
            case ButtonKind.Dot:
                return new Border
                {
                    Width = spec.Selected ? ButtonTokens.DotSelectedWidth : ButtonTokens.DotWidth,
                    Height = ButtonTokens.DotHeight,
                    CornerRadius = new CornerRadius(ButtonTokens.DotRadius),
                    Background = spec.Selected ? new SolidColorBrush(spec.Color!.Value) : spec.Filled ? new SolidColorBrush(spec.FilledColor!.Value) : Brushes.Transparent,
                    BorderBrush = new SolidColorBrush(spec.Selected ? spec.Color!.Value : spec.EmptyColor!.Value),
                    BorderThickness = new Thickness(spec.Filled || spec.Selected ? 0 : ButtonTokens.DotBorderThickness),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                };
            default:
                return spec.Content!;
        }
    }

    /// <summary>Interpolates the full color, including alpha, for a smooth wash transition.</summary>
    private static Color Mix(Color from, Color to, double amount) => Color.FromArgb(
        (byte)Math.Round(from.A + (to.A - from.A) * amount),
        (byte)Math.Round(from.R + (to.R - from.R) * amount),
        (byte)Math.Round(from.G + (to.G - from.G) * amount),
        (byte)Math.Round(from.B + (to.B - from.B) * amount));

    /// <summary>Uses the hand cursor when Avalonia's platform services are available.</summary>
    private static Cursor? HandCursor()
    {
        try { return new Cursor(StandardCursorType.Hand); }
        catch (InvalidOperationException) { return null; }
    }
}
