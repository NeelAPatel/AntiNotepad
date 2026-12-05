// Builds reusable illustrations and controls for Settings.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Lists;
using AntiNotepad.UI.Controls.Toggles;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Settings;

namespace AntiNotepad.UI.Settings.Parts;

/// <summary>Builds shared Settings ThemePickers.</summary>
internal static class ThemePickers
{
    internal static Control PaletteChips(SettingsContext context, bool dark, string current, Action<string> pick)
    {
        var grid = new WrapPanel { ItemSpacing = Space.S, LineSpacing = Space.S, HorizontalAlignment = HorizontalAlignment.Center };
        foreach (var palette in Palette.For(dark))
        {
            var dots = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.Xs, HorizontalAlignment = HorizontalAlignment.Center };
            foreach (var c in new[] { palette.Keyword, palette.Identifier, palette.Result })
                dots.Children.Add(new Border { Width = ChromeTokens.Size.PaletteDotSize, Height = ChromeTokens.Size.PaletteDotSize, CornerRadius = new CornerRadius(Shape.Round(ChromeTokens.Size.PaletteDotSize)), Background = new SolidColorBrush(c) });
            var face = new StackPanel { Spacing = Space.S, Margin = new Thickness(Space.S, Space.S) };
            var label = new TextBlock { Text = palette.Name, FontSize = Typography.Small, HorizontalAlignment = HorizontalAlignment.Center };
            face.Children.Add(label);
            face.Children.Add(dots);
            var selected = palette.Id == current;
            var chipFace = new Border
            {
                Background = new SolidColorBrush(palette.Canvas),
                CornerRadius = new CornerRadius(Shape.Round(SettingsTokens.PaletteChipRadius)),
                Child = face,
                BackgroundSizing = BackgroundSizing.InnerBorderEdge,
            };
            var chip = new Grid { Children = { chipFace } };
            var restRing = new Border { CornerRadius = new CornerRadius(Shape.Round(SettingsTokens.PaletteChipRadius)), BorderThickness = new Thickness(Shape.Thick), IsHitTestVisible = false };
            var selectedRing = new Border { CornerRadius = new CornerRadius(Shape.Round(SettingsTokens.PaletteChipRadius)), BorderThickness = new Thickness(Shape.Thick), IsHitTestVisible = false };
            chip.Children.Add(restRing);
            chip.Children.Add(selectedRing);
            var id = palette.Id;
            var button = Controls.Buttons.UiButton.Plain(chip, context.P, width: ChromeTokens.Size.PaletteChipWidth, radius: Shape.Round(SettingsTokens.PaletteChipRadius));
            button.Cursor = new Cursor(StandardCursorType.Hand);
            var ringOff = RowPaint.Brush(context.P.Faint, Paint.CardBorderOff).Color;
            var fade = new SettingsSelectionFade(button, $"palette:{(dark ? "dark" : "light")}:{id}", selected,
                context.P.Accent, ringOff, palette.Ink, palette.Ink);
            restRing.BorderBrush = fade.RestRingBrush;
            selectedRing.BorderBrush = fade.SelectedRingBrush;
            label.Foreground = fade.LabelBrush;
            SettingsSelectionFade.Attach(button, fade);
            button.Click += (_, _) => pick(id);
            Avalonia.Automation.AutomationProperties.SetName(button, palette.Name + (selected ? ", selected" : ""));
            grid.Children.Add(button);
        }
        return grid;
    }

    internal static Control AccentDots(SettingsContext context)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        void Add(string? hex, Color color, string name)
        {
            var selected = context.S.Accent == hex;
            var dot = new Border
            {
                Width = ChromeTokens.Size.AccentDotSize,
                Height = ChromeTokens.Size.AccentDotSize,
                CornerRadius = new CornerRadius(Shape.Round(ChromeTokens.Size.AccentDotSize)),
                Background = new SolidColorBrush(color),
                Cursor = new Cursor(StandardCursorType.Hand),
            };
            dot.HorizontalAlignment = HorizontalAlignment.Center;
            dot.VerticalAlignment = VerticalAlignment.Center;
            var ring = new Grid { Width = ChromeTokens.Size.AccentDotSize, Height = ChromeTokens.Size.AccentDotSize, Children = { dot } };
            var restRing = new Border { CornerRadius = new CornerRadius(Shape.Round(ChromeTokens.Size.AccentDotSize)), BorderThickness = new Thickness(Shape.Thick), IsHitTestVisible = false };
            var selectedRing = new Border { CornerRadius = new CornerRadius(Shape.Round(ChromeTokens.Size.AccentDotSize)), BorderThickness = new Thickness(Shape.Thick), IsHitTestVisible = false };
            ring.Children.Add(restRing);
            ring.Children.Add(selectedRing);
            var button = Controls.Buttons.UiButton.Plain(ring, context.P, ChromeTokens.ButtonSize, ChromeTokens.ButtonSize, Shape.Round(ChromeTokens.ButtonSize));
            var ringOn = RowPaint.Brush(context.P.Ink, Paint.CardBorderOn).Color;
            var ringOff = RowPaint.Brush(context.P.Faint, Paint.CardBorderOff).Color;
            var fade = new SettingsSelectionFade(button, "accent:" + (hex ?? "default"), selected, ringOn, ringOff);
            restRing.BorderBrush = fade.RestRingBrush;
            selectedRing.BorderBrush = fade.SelectedRingBrush;
            SettingsSelectionFade.Attach(button, fade);
            button.Cursor = new Cursor(StandardCursorType.Hand);
            Controls.Tooltips.Tip.Set(button, name, palette: context.P);
            Avalonia.Automation.AutomationProperties.SetName(button, "Accent " + name + (selected ? ", selected" : ""));
            button.Click += (_, _) => context.Set(() => context.S.Accent = hex);
            row.Children.Add(button);
        }
        var basePalette = Palette.Get(context.P.Dark ? context.S.DarkPalette : context.S.LightPalette, context.P.Dark);
        Add(null, basePalette.Accent, "Palette default");
        foreach (var (hex, name) in Palette.Accents) Add(hex, Color.Parse(hex), name);
        return row;
    }

}
