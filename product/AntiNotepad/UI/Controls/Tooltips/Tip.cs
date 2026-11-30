// Applies the shared card, delay and keyboard behavior to stock Avalonia tooltips.
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using AntiNotepad.Motion;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Tooltips;

/// <summary>Builds the shared tooltip card while leaving popup timing and placement to Avalonia.</summary>
internal static class Tip
{
    /// <summary>Remembers the last card content so unchanged pointer updates do not rebuild it.</summary>
    private sealed record State(string? Text, string? Shortcut, string? DisabledReason, Palette Palette, bool Configured);
    private static readonly ConditionalWeakTable<Control, State> States = new();

    /// <summary>Sets, updates or clears one palette-aware tooltip without rebuilding unchanged content.</summary>
    public static void Set(Control anchor, string? text, string? shortcut = null, string? disabledReason = null, Palette? palette = null)
    {
        if (text is null)
        {
            if (States.TryGetValue(anchor, out var cleared) && cleared.Text is null) return;
            if (cleared?.Text is not null) ToolTip.SetTip(anchor, null);
            States.Remove(anchor);
            States.Add(anchor, new State(null, null, null, palette ?? cleared?.Palette ?? Palette.All[0], cleared?.Configured ?? false));
            return;
        }

        States.TryGetValue(anchor, out var previous);
        var currentPalette = palette ?? previous?.Palette ?? Palette.All[0];
        if (previous is not null
            && previous.Text == text && previous.Shortcut == shortcut && previous.DisabledReason == disabledReason
            && previous.Palette == currentPalette)
            return;

        var configure = previous?.Configured != true;
        if (configure) Skin(anchor);
        ToolTip.SetTip(anchor, Body(text, shortcut, disabledReason, currentPalette));
        ToolTip.SetShowDelay(anchor, TimingTokens.TooltipDelayMs);
        ToolTip.SetPlacement(anchor, PlacementMode.Bottom);
        ToolTip.SetVerticalOffset(anchor, TooltipTokens.AnchorGap);
        ToolTip.SetShowOnDisabled(anchor, true);
        if (configure)
        {
            anchor.GotFocus += (_, e) =>
            {
                if (e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional)
                    ToolTip.SetIsOpen(anchor, true);
            };
            anchor.LostFocus += (_, _) => ToolTip.SetIsOpen(anchor, false);
            anchor.KeyDown += (_, e) =>
            {
                if (e.Key == Key.Escape) ToolTip.SetIsOpen(anchor, false);
            };
        }

        States.Remove(anchor);
        States.Add(anchor, new State(text, shortcut, disabledReason, currentPalette, true));
    }

    /// <summary>Builds the text, optional metadata and shadowed surface for a tooltip.</summary>
    private static Control Body(string text, string? shortcut, string? disabledReason, Palette palette)
    {
        var main = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto") };
        double shortcutWidth = 0;
        TextBlock? key = null;
        if (shortcut is not null)
        {
            key = Text(shortcut, palette.Muted, palette);
            key.Margin = new Thickness(TooltipTokens.ShortcutGap, 0, 0, 0);
            shortcutWidth = MeasureShortcut(key);
        }

        var label = Text(text, palette.Ink, palette,
            TooltipTokens.MaxWidth - TooltipTokens.Padding.Left - TooltipTokens.Padding.Right - shortcutWidth);
        main.Children.Add(label);
        if (key is not null)
        {
            Grid.SetColumn(key, 1);
            main.Children.Add(key);
        }

        Control lines = main;
        if (disabledReason is not null)
        {
            var reason = Text(disabledReason, palette.Muted, palette, TooltipTokens.MaxWidth - TooltipTokens.Padding.Left - TooltipTokens.Padding.Right);
            lines = new StackPanel { Spacing = Space.Nudge, Children = { main, reason } };
        }

        return new Border
        {
            Margin = new Thickness(TooltipTokens.ShadowRoom, TooltipTokens.PopupTopRoom,
                TooltipTokens.ShadowRoom, TooltipTokens.ShadowRoom + Shape.PopupShadowOffsetY),
            Padding = TooltipTokens.Padding,
            CornerRadius = new CornerRadius(Shape.Control),
            BorderThickness = new Thickness(Shape.Thin),
            Background = new SolidColorBrush(palette.Surface),
            BorderBrush = new SolidColorBrush(palette.Faint, Paint.PopupBorder),
            BoxShadow = new BoxShadows(new BoxShadow
            {
                Blur = TooltipTokens.ShadowBlur,
                OffsetY = Shape.PopupShadowOffsetY,
                Color = Color.FromArgb(palette.Dark ? Shape.PopupShadowDarkAlpha : Shape.PopupShadowLightAlpha,
                    TooltipTokens.ShadowRgb, TooltipTokens.ShadowRgb, TooltipTokens.ShadowRgb),
            }),
            Child = lines,
        };
    }

    /// <summary>Creates one wrapping line with contrast against the card surface.</summary>
    private static TextBlock Text(string value, Color color, Palette palette, double? maxWidth = null)
    {
        var text = new TextBlock
        {
            Text = value,
            FontSize = Typography.Small,
            Foreground = new SolidColorBrush(Contrast.EnsureOn(color, palette.Surface, Contrast.Text)),
            TextWrapping = TextWrapping.Wrap,
        };
        if (maxWidth is { } width) text.MaxWidth = width;
        return text;
    }

    /// <summary>Measures the shortcut column when a platform font service is available.</summary>
    private static double MeasureShortcut(TextBlock key)
    {
        try
        {
            key.Measure(Size.Infinity);
            return key.DesiredSize.Width;
        }
        catch (Exception exception) when (exception.Message.Contains("Avalonia.Platform.IFontManagerImpl", StringComparison.Ordinal))
        {
            return 0;
        }
    }

    /// <summary>Removes stock tooltip chrome so the content card owns the visible shape.</summary>
    private static void Skin(Control host)
    {
        host.Resources["ToolTipBorderThemeThickness"] = new Thickness(0);
        var style = new Style(selector => selector.OfType<ToolTip>());
        style.Setters.Add(new Setter(TemplatedControl.BackgroundProperty, Brushes.Transparent));
        style.Setters.Add(new Setter(TemplatedControl.BorderBrushProperty, Brushes.Transparent));
        style.Setters.Add(new Setter(TemplatedControl.BorderThicknessProperty, new Thickness(0)));
        style.Setters.Add(new Setter(TemplatedControl.PaddingProperty, new Thickness(0)));
        style.Setters.Add(new Setter(TemplatedControl.CornerRadiusProperty, new CornerRadius(TooltipTokens.PopupChromeRadius)));
        style.Setters.Add(new Setter(Layoutable.MaxWidthProperty, TooltipTokens.MaxWidth + 2 * TooltipTokens.ShadowRoom));
        host.Styles.Add(style);
    }
}
