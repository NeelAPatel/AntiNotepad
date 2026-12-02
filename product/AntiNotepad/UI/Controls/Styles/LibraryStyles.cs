// Palette styles for stock control templates.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls;

/// <summary>Keeps stock control template chrome on the application palette.</summary>
internal static class LibraryStyles
{
    /// <summary>Applies palette styles, including pad text fields when requested.</summary>
    public static void Apply(Styles styles, Palette p, bool padFields)
    {
        styles.Clear();
        if (padFields)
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

}
