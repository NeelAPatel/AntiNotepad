// Builds a native MenuFlyout from neutral menu specifications.
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls;
using AntiNotepad.UI.Controls.Lists;
using AntiNotepad.UI.Controls.Tooltips;

namespace AntiNotepad.UI.Controls.Menus;

/// <summary>Builds the stock flyout rows and the shared action-cell host.</summary>
internal static class MenuStyle
{
    public static readonly string[] HeroLabels = ["Cut", "Copy", "Paste", "Delete"];

    /// <summary>Creates a styled flyout and maps its neutral entries onto stock menu items.</summary>
    public static SkinFlyout CreateFlyout(Palette palette, IReadOnlyList<MenuSpec> entries, bool actionRow,
        bool coloredIcons, Action<Control>? configurePopup)
    {
        SkinFlyout? flyout = null;
        flyout = new SkinFlyout(palette, configurePopup);
        Populate(flyout.Items, entries, palette, coloredIcons, () => flyout.Hide(), actionRow);
        return flyout;
    }

    /// <summary>Builds the same presenter used by a flyout for deterministic design capture.</summary>
    public static Control CreatePreview(Palette palette, IReadOnlyList<MenuSpec> entries, bool actionRow, bool coloredIcons)
    {
        var flyout = CreateFlyout(palette, entries, actionRow, coloredIcons, null);
        return flyout.PreviewPresenter;
    }

    /// <summary>Adds the optional hero row and normalized entries to a stock item host.</summary>
    private static void Populate(ItemCollection host, IReadOnlyList<MenuSpec> entries, Palette palette,
        bool coloredIcons, Action close, bool actionRow)
    {
        if (actionRow)
        {
            host.Add(HeroHost(BuildHeroRow(entries, palette, coloredIcons, close)));
            host.Add(new Separator());
        }
        var lastSeparator = true;
        foreach (var entry in entries)
        {
            if (actionRow && entry.Header is not null && HeroLabels.Contains(entry.Header, StringComparer.Ordinal)) continue;
            if (entry.Header is null)
            {
                if (!lastSeparator) host.Add(new Separator());
                lastSeparator = true;
                continue;
            }
            host.Add(BuildItem(entry, palette, coloredIcons, close));
            lastSeparator = false;
        }
        if (host.Count > 0 && host[host.Count - 1] is Separator) host.RemoveAt(host.Count - 1);
    }

    /// <summary>Creates a stock MenuItem and recursively adds its submenu items.</summary>
    private static MenuItem BuildItem(MenuSpec spec, Palette palette, bool coloredIcons, Action close)
    {
        var item = new MenuItem
        {
            Header = spec.Header,
            Tag = string.IsNullOrEmpty(spec.Keys) ? null : Display(spec.Keys),
            IsEnabled = spec.Enabled,
        };
        if (spec.Icon is { } icon) item.Icon = MenuIcon(icon, palette, coloredIcons);
        AutomationProperties.SetName(item, spec.Header ?? "Menu item");
        if (spec.Children is { Count: > 0 })
        {
            Populate(item.Items, spec.Children, palette, coloredIcons, close, false);
        }
        else
        {
            item.Click += (_, _) => { spec.Click?.Invoke(); close(); };
        }
        return item;
    }

    /// <summary>Builds four equal action cells, with the product Delete cell after the lab actions.</summary>
    internal static Control BuildHeroRow(IReadOnlyList<MenuSpec> entries, Palette palette, bool coloredIcons, Action close)
    {
        var grid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions($"*,{MenuTokens.HeroDividerColumn},*,{MenuTokens.HeroDividerColumn},*,{MenuTokens.HeroDividerColumn},*"),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinWidth = MenuTokens.HeroColumnsMinWidth,
        };
        for (var index = 0; index < HeroLabels.Length; index++)
        {
            var label = HeroLabels[index];
            var spec = entries.FirstOrDefault(entry => entry.Header == label);
            Control cell = spec is null
                ? new Grid { MinWidth = MenuTokens.HeroWidth, Height = MenuTokens.HeroHeight }
                : HeroButton(spec, label, palette, coloredIcons, close);
            Grid.SetColumn(cell, index * 2);
            grid.Children.Add(cell);
            if (index < HeroLabels.Length - 1)
            {
                var divider = new Border
                {
                    Width = Shape.Thin,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, MenuTokens.HeroDividerInset, 0, MenuTokens.HeroDividerInset),
                    Background = RowPaint.Brush(palette.Faint, Paint.PopupBorder),
                    IsHitTestVisible = false,
                };
                Grid.SetColumn(divider, index * 2 + 1);
                grid.Children.Add(divider);
            }
        }
        return grid;
    }

    /// <summary>Builds a complete icon-and-label hit target with the whole-cell disabled fade.</summary>
    private static Button HeroButton(MenuSpec spec, string label, Palette palette, bool coloredIcons, Action close)
    {
        var icon = spec.Icon is { } value ? MenuIcon(value, palette, coloredIcons, MenuTokens.HeroIconSize)
            : new Border { Width = MenuTokens.HeroIconSize, Height = MenuTokens.HeroIconSize };
        var text = new TextBlock
        {
            Text = label,
            FontSize = Typography.Small,
            FontWeight = Typography.Regular,
            Foreground = new SolidColorBrush(palette.Ink),
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        var content = new StackPanel
        {
            Spacing = MenuTokens.HeroLabelGap,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Background = Brushes.Transparent,
            Children = { icon, text },
        };
        var button = new Button
        {
            MinWidth = MenuTokens.HeroWidth,
            Height = MenuTokens.HeroHeight,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Margin = new Thickness(0),
            Padding = new Thickness(0),
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            IsEnabled = spec.Enabled,
            Content = content,
            Background = Brushes.Transparent,
            FocusAdorner = null,
        };
        button.Classes.Add("hero");
        double disabled = spec.Enabled ? 0 : 1;
        button.Opacity = 1 - disabled * (1 - MenuTokens.HeroDisabledOpacity);
        button.PropertyChanged += (_, change) =>
        {
            if (change.Property != Button.IsEnabledProperty) return;
            var from = disabled;
            var target = button.IsEnabled ? 0 : 1;
            Anim.Run(button, MotionTokens.PillFade, t =>
            {
                disabled = from + (target - from) * t;
                button.Opacity = 1 - disabled * (1 - MenuTokens.HeroDisabledOpacity);
            });
        };
        Tip.Set(button, label + (string.IsNullOrEmpty(spec.Keys) ? "" : " (" + Display(spec.Keys) + ")"), palette: palette);
        if (spec.Enabled)
        {
            button.Click += (_, _) => { spec.Click?.Invoke(); close(); };
        }
        AutomationProperties.SetName(button, label);
        return button;
    }

    /// <summary>Wraps the action cells in a non-focusable stock menu row.</summary>
    private static MenuItem HeroHost(Control content)
    {
        var host = new MenuItem { Header = content, Focusable = false };
        host.Classes.Add("herohost");
        return host;
    }

    /// <summary>Creates a registered menu glyph with the requested palette role.</summary>
    private static Control MenuIcon(Icon icon, Palette palette, bool colored, double size = MenuTokens.IconGlyphSize)
    {
        var color = colored ? icon switch
        {
            { } value when ReferenceEquals(value, Icons.NewNote) || ReferenceEquals(value, Icons.KeepOnTop) => palette.Accent,
            { } value when ReferenceEquals(value, Icons.Delete) => palette.Error,
            _ => palette.Ink,
        } : palette.Ink;
        return new GlyphIcon(icon, Contrast.EnsureOn(color, palette.Surface, Contrast.Mark), size)
        {
            Width = MenuTokens.IconSize,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };
    }

    /// <summary>Uses the app's compact shortcut spelling in menu captions and tooltips.</summary>
    private static string Display(string keys) => keys.Replace("OemBackslash", "\\", StringComparison.Ordinal)
        .Replace("OemComma", ",", StringComparison.Ordinal)
        .Replace("Escape", "Esc", StringComparison.Ordinal)
        .Replace("Delete", "Del", StringComparison.Ordinal);
}
