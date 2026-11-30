// Shared controls for palette-aware application chrome.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using AntiNotepad;
using AntiNotepad.Theme;
using AntiNotepad.Motion;
using AntiNotepad.UI.Controls;
using AntiNotepad.UI.Controls.Buttons;

namespace AntiNotepad.UI;

/// <summary>Draws a registered icon with its declared font and palette color.</summary>
/// <summary>Small hand-built controls so the chrome follows the palette exactly (no Fluent theme chrome).</summary>
internal static class Kit
{
    public static Button IconButton(Icon icon, string name, Palette p, Action click, double size = ButtonTokens.Target, bool filled = false, Color? color = null, double radius = ButtonTokens.IconRadius, Color? hoverColor = null) =>
        UiButton.Create(new ButtonSpec { Icon = icon, Name = name, Click = click, Width = size, Height = size, Radius = radius, Toggled = filled && ReferenceEquals(icon, Icons.KeepOnTop), ToggledIcon = Icons.KeepOnTopFilled, Color = color, Highlight = hoverColor }, p);

    /// <summary>A borderless button with a soft rounded hover fill.</summary>
    public static Button Plain(Control content, Palette p, double width = double.NaN, double height = double.NaN, double radius = ButtonTokens.PlainRadius) =>
        UiButton.Create(new ButtonSpec { Kind = ButtonKind.Content, Content = content, Width = width, Height = height, Radius = radius }, p);

    public static TextBlock Text(string text, Color color, double size = Typography.Body, FontWeight weight = Typography.Regular) =>
        new() { Text = text, Foreground = new SolidColorBrush(color), FontSize = size, FontWeight = weight, VerticalAlignment = VerticalAlignment.Center };

    /// <summary>Independent on/off pills (several can be on).</summary>
    public static Control Toggles(Palette p, IReadOnlyList<(string Value, string Label)> options, Func<string, bool> isOn, Action<string> toggle)
    {
        var row = new WrapPanel { Orientation = Orientation.Horizontal };
        foreach (var (value, label) in options)
        {
            var on = isOn(value);
            var text = Text(label, on ? p.Ink : p.Faint, Typography.Body, on ? Typography.Strong : Typography.Regular);
            text.Margin = new Thickness(Space.S, Space.Xs);
            var button = Plain(text, p, height: ChromeTokens.ButtonSize, radius: Shape.Control);
            button.Margin = new Thickness(0, 0, Space.Xs, Space.Xs);
            if (on && button.Content is Border b)
            {
                b.Background = new SolidColorBrush(p.Accent, Paint.Selected(p.Dark));
                button.PointerExited += (_, _) => b.Background = new SolidColorBrush(p.Accent, Paint.Selected(p.Dark));
            }
            var chosen = value;
            button.Click += (_, _) => toggle(chosen);
            Avalonia.Automation.AutomationProperties.SetName(button, label + (on ? ", on" : ", off"));
            row.Children.Add(button);
        }
        return row;
    }

    /// <summary>Panel title with a close button at the right (Esc does the same).</summary>
    public static Control PanelHeader(string title, Palette p, Action close)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(Space.S, 0, 0, 0) };
        var text = Text(title, p.Ink, Typography.PanelTitle, Typography.Strong);
        grid.Children.Add(text);
        var x = IconButton(Icons.Close, "Close (Esc)", p, close);
        x.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(x, 1);
        grid.Children.Add(x);
        return grid;
    }

    public static Control Section(Palette p, string title) =>
        new TextBlock { Text = title.ToUpperInvariant(), Foreground = new SolidColorBrush(p.Faint), FontSize = Typography.Micro, FontWeight = Typography.Strong, LetterSpacing = Typography.CapsLetterSpacing, Margin = new Thickness(Space.S, Space.Xl, 0, Space.Nudge) };

    /// <summary>The window material as a transparency request, best first.</summary>
    public static WindowTransparencyLevel[] Material(string material) => material switch
    {
        "acrylic" => [WindowTransparencyLevel.AcrylicBlur, WindowTransparencyLevel.Mica, WindowTransparencyLevel.None],
        "mica" => [WindowTransparencyLevel.Mica, WindowTransparencyLevel.None],
        _ => [WindowTransparencyLevel.None]
    };

    /// <summary>Fluent's text boxes go black/teal on focus and its buttons paint square fills; keep both on-palette.</summary>
    public static void InputStyles(Avalonia.Styling.Styles styles, Palette p)
    {
        styles.Clear();
        foreach (var state in new[] { "", ":pointerover", ":focus" })
        {
            var style = new Avalonia.Styling.Style(x => (state.Length == 0 ? x.OfType<TextBox>() : x.OfType<TextBox>().Class(state)).Template().OfType<Border>().Name("PART_BorderElement"));
            style.Setters.Add(new Avalonia.Styling.Setter(Border.BackgroundProperty, new SolidColorBrush(p.Surface)));
            style.Setters.Add(new Avalonia.Styling.Setter(Border.BorderBrushProperty, new SolidColorBrush(state == ":focus" ? Contrast.FieldFocus(p) : p.Ink, state == ":focus" ? 1 : Paint.RestBorder)));
            style.Setters.Add(new Avalonia.Styling.Setter(Border.BorderThicknessProperty, new Thickness(state == ":focus" ? Shape.Thick : Shape.Thin)));
            styles.Add(style);
        }
        var fg = new Avalonia.Styling.Style(x => x.OfType<TextBox>().Class(":focus"));
        fg.Setters.Add(new Avalonia.Styling.Setter(TextBox.ForegroundProperty, new SolidColorBrush(p.Ink)));
        styles.Add(fg);
        // Plain buttons draw their own rounded hover; Fluent's square template fill must never show through.
        foreach (var buttonClass in new[] { "plain", "ui-button" })
            foreach (var state in new[] { ":pointerover", ":pressed", ":focus-visible", "" })
            {
                var plain = new Avalonia.Styling.Style(x => (state.Length == 0 ? x.OfType<Button>().Class(buttonClass) : x.OfType<Button>().Class(buttonClass).Class(state))
                    .Template().OfType<Avalonia.Controls.Presenters.ContentPresenter>().Name("PART_ContentPresenter"));
                plain.Setters.Add(new Avalonia.Styling.Setter(Avalonia.Controls.Presenters.ContentPresenter.BackgroundProperty, Brushes.Transparent));
                plain.Setters.Add(new Avalonia.Styling.Setter(Avalonia.Controls.Presenters.ContentPresenter.BorderBrushProperty, Brushes.Transparent));
                styles.Add(plain);
            }
        var bar = new Avalonia.Styling.Style(x => x.OfType<Avalonia.Controls.Primitives.ScrollBar>());
        bar.Setters.Add(new Avalonia.Styling.Setter(Visual.OpacityProperty, .5));
        styles.Add(bar);
    }

    public static string Ago(DateTime when)
    {
        var d = DateTime.Now - when;
        if (d.TotalMinutes < 1) return "just now";
        if (d.TotalMinutes < 60) return $"{(int)d.TotalMinutes}m ago";
        if (d.TotalHours < 24 && when.Date == DateTime.Today) return when.ToString("t");
        if (when.Date == DateTime.Today.AddDays(-1)) return "yesterday";
        if (d.TotalDays < 7) return when.ToString("ddd");
        return when.ToString("MMM d");
    }
}
