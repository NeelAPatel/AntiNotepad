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

/// <summary>Small hand-built controls so the chrome follows the palette exactly (no Fluent theme chrome).</summary>
internal static class Kit
{
    /// <summary>The window material as a transparency request, best first.</summary>
    public static WindowTransparencyLevel[] Material(string material) => material switch
    {
        "acrylic" => [WindowTransparencyLevel.AcrylicBlur, WindowTransparencyLevel.Mica, WindowTransparencyLevel.None],
        "mica" => [WindowTransparencyLevel.Mica, WindowTransparencyLevel.None],
        _ => [WindowTransparencyLevel.None]
    };

    /// <summary>Fluent's text boxes go black/teal on focus and its buttons paint square fills; keep both on-palette.</summary>
    public static void InputStyles(Avalonia.Styling.Styles styles, Palette p, bool legacyFields = true)
    {
        styles.Clear();
        if (legacyFields)
        {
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
        }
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
