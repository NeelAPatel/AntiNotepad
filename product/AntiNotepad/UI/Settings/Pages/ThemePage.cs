// Builds the Theme Settings page.
using Avalonia.Controls;
using Avalonia.Layout;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Toggles;
using AntiNotepad.UI.Settings.Parts;

namespace AntiNotepad.UI.Settings.Pages;

/// <summary>Builds the Theme page.</summary>
internal sealed class ThemePage : ISettingsPage
{
    public string Id => "theme";
    public string Name => "Theme";
    public Icon Icon => Icons.ThemeTab;
    public void Build(StackPanel page, SettingsContext context, bool withPreview)
    {
        page.Children.Add(context.Group("Colors"));
        page.Children.Add(context.Card([
            context.Row(() => SettingsIcons.ModeIcon(context.P), "Mode", "Follow Windows, or stay light or dark",
                () => context.Choices([("system", "System"), ("light", "Light"), ("dark", "Dark")], context.S.Theme, v => context.Set(() => context.S.Theme = v))),
            .. context.Expander("light-palette", () => context.Fl(Icons.LightMode), "Light mode palette", null, Palette.Get(context.S.LightPalette, false).Name,
                () => context.SubRow(null, () => ThemePickers.PaletteChips(context, false, context.S.LightPalette, v => context.Set(() => { context.S.LightPalette = v; if (context.S.Theme == "dark") context.S.Theme = "light"; }, rows: true)), wide: true, stableKey: "Light palette chips")),
            .. context.Expander("dark-palette", () => context.Fl(Icons.DarkMode), "Dark mode palette", null, Palette.Get(context.S.DarkPalette, true).Name,
                () => context.SubRow(null, () => ThemePickers.PaletteChips(context, true, context.S.DarkPalette, v => context.Set(() => { context.S.DarkPalette = v; if (context.S.Theme == "light") context.S.Theme = "dark"; }, rows: true)), wide: true, stableKey: "Dark palette chips")),
            context.Row(() => context.Fl(Icons.Accent), "Accent", "Caret, selection, headings and switches", () => ThemePickers.AccentDots(context)),
        ]));

        page.Children.Add(context.Group("Caret"));
        Control CaretStyles()
        {
            var cells = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.S };
            cells.Children.Add(context.Tile(SettingsPictures.CaretPicture(context.P, false), "Bar", context.S.CaretStyle != "block", () => context.Set(() => context.S.CaretStyle = "bar", rows: true), 56));
            cells.Children.Add(context.Tile(SettingsPictures.CaretPicture(context.P, true), "Block", context.S.CaretStyle == "block", () => context.Set(() => context.S.CaretStyle = "block", rows: true), 56));
            return cells;
        }
        page.Children.Add(context.Card(
            context.Row(() => SettingsIcons.CursorIcon(context.P, "Ab", clock: false), "Caret style", null, CaretStyles),
            context.Row(() => SettingsIcons.CursorIcon(context.P, "A", clock: true), "Blink", null, () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.CaretBlink, Changed = v => context.Set(() => context.S.CaretBlink = v), Name = "Blink" })),
            context.Row(() => context.Fl(Icons.CaretGlide), "Glide between positions", null, () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.CaretGlide, Changed = v => context.Set(() => context.S.CaretGlide = v), Name = "Glide between positions" }))));

        page.Children.Add(context.Group("Split view"));
        page.Children.Add(context.Card(
            context.Row(() => context.Fl(Icons.SidePane), "Side pane palette", "The slot beside your note can look different",
                () => context.Dropdown([("same", "Same as main"), .. Palette.For(context.P.Dark).Select(x => (x.Id, x.Name))], context.S.SplitPalette, v => context.Set(() => context.S.SplitPalette = v)))));
    }

}
