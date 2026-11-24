// Constructs chrome buttons with the shared face and interaction behavior.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Chrome.Buttons;

/// <summary>Creates the existing button tree from a chrome button specification.</summary>
internal static class ChromeButton
{
    public static Button Create(ButtonSpec spec, Palette palette)
    {
        if (spec.Kind == ButtonKind.Icon)
            return IconButton(spec.Icon!, spec.Name!, palette, spec.Click!, spec.Width, spec.Toggled ? spec.ToggledIcon : null, spec.Color, spec.Radius, spec.Highlight);

        Control content = spec.Kind switch
        {
            ButtonKind.Text => Text(spec),
            ButtonKind.Count => Count(spec, palette),
            ButtonKind.Dot => Dot(spec),
            _ => spec.Content!,
        };
        var width = spec.Kind == ButtonKind.Count ? ButtonTokens.CountBaseWidth + Math.Max(spec.Count.ToString().Length, 1) * ButtonTokens.CountDigitWidth
            : spec.Kind == ButtonKind.Dot ? ButtonTokens.DotTargetWidth : spec.Width;
        var height = spec.Kind == ButtonKind.Count ? ButtonTokens.CountHeight : spec.Kind == ButtonKind.Dot ? ButtonTokens.DotTargetHeight : spec.Height;
        var radius = spec.Kind == ButtonKind.Count ? ButtonTokens.CountRadius : spec.Kind == ButtonKind.Dot ? ButtonTokens.DotHoverRadius : spec.Radius;
        var button = Plain(content, palette, width, height, radius);
        if (spec.Click is { } click) button.Click += (_, _) => click();
        if (spec.Name is { } name) Avalonia.Automation.AutomationProperties.SetName(button, name);
        return button;
    }

    private static TextBlock Text(ButtonSpec spec)
    {
        var label = Kit.Text(spec.Label!, spec.Color!.Value, Typography.Body, spec.Weight);
        if (spec.Underline) label.TextDecorations = TextDecorations.Underline;
        label.Margin = spec.LabelMargin;
        return label;
    }

    private static TextBlock Count(ButtonSpec spec, Palette palette)
    {
        var count = Kit.Text(spec.Label!, palette.Muted, ButtonTokens.CountFontSize, Typography.Strong);
        count.TextAlignment = TextAlignment.Center;
        count.HorizontalAlignment = HorizontalAlignment.Center;
        count.VerticalAlignment = VerticalAlignment.Center;
        count.FontFeatures = new FontFeatureCollection { new FontFeature { Tag = "tnum", Value = 1 } };
        return count;
    }

    private static Border Dot(ButtonSpec spec) => new()
    {
        Width = spec.Selected ? ButtonTokens.DotSelectedWidth : ButtonTokens.DotWidth,
        Height = ButtonTokens.DotHeight,
        CornerRadius = new CornerRadius(ButtonTokens.DotRadius),
        Background = spec.Selected ? new SolidColorBrush(spec.Color!.Value) : spec.Filled ? new SolidColorBrush(spec.FilledColor!.Value) : Brushes.Transparent,
        BorderBrush = new SolidColorBrush(spec.Selected ? spec.Color!.Value : spec.EmptyColor!.Value),
        BorderThickness = new Thickness(spec.Filled || spec.Selected ? default : ButtonTokens.DotBorderThickness),
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
    };

    /// <summary>Updates a button's icon while retaining its face and interaction handlers.</summary>
    public static void SetIcon(Button button, ButtonSpec spec, Palette palette)
    {
        ((Border)button.Content!).Child = new GlyphIcon(spec.Icon!, palette.Ink, ChromeTokens.IconGlyphSize)
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };
    }

    private static Button IconButton(Icon icon, string name, Palette p, Action click, double size = ChromeTokens.ButtonSize, Icon? toggledIcon = null, Color? color = null, double radius = ChromeTokens.TopIconHoverRadius, Color? hoverColor = null)
    {
        var ink = color ?? p.Ink;
        var glyphIcon = new GlyphIcon(icon, ink, ChromeTokens.IconGlyphSize) { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Highlight = hoverColor };
        Control content = glyphIcon;
        // Filled: a soft fill under the outline glyph, so the shape still reads (a solid fill alone is a blob).
        if (toggledIcon is not null)
            content = new Panel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Children = { new GlyphIcon(toggledIcon, Color.FromArgb(Paint.PinnedGlyphAlpha, ink.R, ink.G, ink.B), ChromeTokens.IconGlyphSize), glyphIcon },
            };
        var button = Plain(content, p, size, size, radius: radius);
        if (hoverColor is not null)
        {
            Anim.Handle? highlightFade = null;
            void Refresh()
            {
                highlightFade?.Cancel();
                var on = button.IsEnabled && (button.IsPointerOver || button.IsKeyboardFocusWithin);
                var from = glyphIcon.HighlightOpacity;
                var to = on ? 1.0 : 0.0;
                highlightFade = Anim.Run(button, on ? MotionTokens.Win11Fast : MotionTokens.Win11Faster,
                    t => glyphIcon.HighlightOpacity = from + (to - from) * t, easing: on ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
            }
            button.PropertyChanged += (_, e) => { if (e.Property == InputElement.IsEnabledProperty) Refresh(); };
            button.PointerEntered += (_, _) => Refresh();
            button.PointerExited += (_, _) => Refresh();
            button.GotFocus += (_, _) => Refresh();
            button.LostFocus += (_, _) => Refresh();
        }
        Anim.Handle? enabledFade = null;
        if (button.Content is Border iconFace)
            button.PropertyChanged += (_, e) =>
            {
                if (e.Property != InputElement.IsEnabledProperty) return;
                enabledFade?.Cancel();
                var from = iconFace.Opacity;
                var to = button.IsEnabled ? 1 : Paint.DisabledIcon;
                if (!button.IsEffectivelyVisible) iconFace.Opacity = to;
                else enabledFade = Anim.Run(iconFace, MotionTokens.PillFade, t => iconFace.Opacity = from + (to - from) * t);
                if (!button.IsEnabled) iconFace.Background = Brushes.Transparent;
            };
        button.Click += (_, _) => click();
        Avalonia.Automation.AutomationProperties.SetName(button, name);
        ToolTip.SetTip(button, name);
        ToolTip.SetShowDelay(button, ButtonTokens.TooltipDelayMs);
        return button;
    }

    /// <summary>A borderless button with a soft rounded hover fill.</summary>
    private static Button Plain(Control content, Palette p, double width = double.NaN, double height = double.NaN, double radius = ButtonTokens.PlainRadius)
    {
        var border = new Border { CornerRadius = new CornerRadius(radius), Background = Brushes.Transparent, Child = content, Padding = new Thickness(0) };
        var button = new Button
        {
            Content = border,
            Padding = new Thickness(0),
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Width = width,
            Height = height,
            Cursor = new Cursor(StandardCursorType.Hand),
            Focusable = true,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch,
            FocusAdorner = new FuncTemplate<Control>(() => new Border
            {
                Margin = new Thickness(Shape.Thin),
                CornerRadius = new CornerRadius(radius),
                BorderThickness = new Thickness(Shape.Thick),
                BorderBrush = new SolidColorBrush(p.Ink, Paint.FocusBorder),
                IsHitTestVisible = false,
            }),
        };
        button.Classes.Add("plain");
        var wash = new SolidColorBrush(p.Ink, 0);
        Anim.Handle? fade = null;
        void SetWash(double target, bool immediate = false)
        {
            fade?.Cancel();
            var from = ReferenceEquals(border.Background, wash) ? wash.Opacity : 0;
            wash.Opacity = from;
            border.Background = wash;
            void Step(double t)
            {
                // A caller may replace the face background to supply its own feedback.
                if (ReferenceEquals(border.Background, wash)) wash.Opacity = from + (target - from) * t;
            }
            void Done() { if (target == 0 && ReferenceEquals(border.Background, wash)) border.Background = Brushes.Transparent; }
            if (immediate) { Step(1); Done(); }
            else fade = Anim.Run(button, target > from ? MotionTokens.Win11Fast : MotionTokens.Win11Faster,
                Step, Done, easing: target > from ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
        }
        button.PointerEntered += (_, _) => { if (button.IsEnabled) SetWash(Paint.Hover(p.Dark)); };
        button.PointerExited += (_, _) => SetWash(0);
        button.AddHandler(InputElement.PointerPressedEvent, (_, _) => { if (button.IsEnabled) SetWash(Paint.Press(p.Dark), true); }, Avalonia.Interactivity.RoutingStrategies.Tunnel, true);
        button.AddHandler(InputElement.PointerReleasedEvent, (_, _) => { if (button.IsEnabled) SetWash(button.IsPointerOver ? Paint.Hover(p.Dark) : 0); }, Avalonia.Interactivity.RoutingStrategies.Tunnel, true);
        button.PropertyChanged += (_, e) => { if (e.Property == InputElement.IsEnabledProperty && !button.IsEnabled) SetWash(0, true); };
        return button;
    }

}
