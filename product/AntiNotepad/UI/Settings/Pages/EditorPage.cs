// Builds the Editor Settings page.
using Avalonia.Controls;
using Avalonia.Layout;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Toggles;
using AntiNotepad.UI.Settings.Parts;

namespace AntiNotepad.UI.Settings.Pages;

/// <summary>Builds the Editor page.</summary>
internal sealed class EditorPage : ISettingsPage
{
    public string Id => "editor";
    public string Name => "Editor";
    public Icon Icon => Icons.EditorTab;
    public void Build(StackPanel page, SettingsContext context, bool withPreview)
    {
        if (withPreview) page.Children.Add(context.PreparePreview(feel: false));
        page.Children.Add(context.Group("Text"));
        page.Children.Add(context.Card(
            context.Row(() => SettingsIcons.Fl(context.P, Icons.Font), "Font", null,
                () => context.Dropdown([("Cascadia Mono", "Cascadia Mono"), ("Cascadia Code", "Cascadia Code"), ("Consolas", "Consolas"), ("Segoe UI", "Segoe UI")], context.S.Font, v => context.Set(() => context.S.Font = v))),
            context.Row(() => SettingsIcons.Fl(context.P, Icons.FontSize), "Font size", null,
                () => context.Dropdown([("13", "13"), ("14", "14"), ("15", "15"), ("16", "16"), ("18", "18"), ("20", "20")], Closest(context.S.FontSize, 13, 14, 15, 16, 18, 20), v => context.Set(() => context.S.FontSize = Num(v)))),
            context.Row(null, "Text width", "Wide windows center the column",
                () => context.Dropdown([("0", "Full width"), ("60", "60 characters"), ("72", "72 characters"), ("88", "88 characters"), ("110", "110 characters")], Closest(context.S.TextWidth, 0, 60, 72, 88, 110), v => context.Set(() => context.S.TextWidth = int.Parse(v)))),
            context.Row(() => SettingsIcons.Fl(context.P, Icons.LineSpacing), "Line spacing", null,
                () => context.Choices([("1.15", "Tight"), ("1.32", "Normal"), ("1.5", "Relaxed"), ("1.7", "Airy")], Closest(context.S.LineSpacing, 1.15, 1.32, 1.5, 1.7), v => context.Set(() => context.S.LineSpacing = Num(v))))));

        page.Children.Add(context.Group("Page"));
        Control Backings()
        {
            var backings = new WrapPanel { Orientation = Orientation.Horizontal };
            foreach (var (id, name) in new[] { ("blank", "Blank"), ("lined", "Lined"), ("dotted", "Dotted"), ("grid", "Grid"), ("biggrid", "Large grid") })
                backings.Children.Add(context.Tile(new SettingsPictures.PatternSwatch(id, context.P) { Height = ChromeTokens.Size.PatternPictureHeight }, name, context.S.Paper == id, () => context.Set(() => context.S.Paper = id, rows: true), 60));
            return backings;
        }
        page.Children.Add(context.Card([
            context.Row(() => SettingsIcons.Fl(context.P, Icons.PaperTone), "Paper tone", null,
                () => context.Dropdown(Palette.Tones.Select(t => (t.Id, t.Id == "default" ? "From palette" : t.Name)).ToList(), context.S.Tone, v => context.Set(() => context.S.Tone = v))),
            .. context.Expander("backing", () => SettingsIcons.Fl(context.P, Icons.Backing), "Backing", null, Label(context.S.Paper),
                () => context.SubRow(null, Backings, wide: true, stableKey: "Backing tiles"),
                context.S.Paper == "blank" ? null : () => context.SubRow("Pattern weight",
                    () => context.Choices([("0", "Subtle"), ("1", "Clear"), ("2", "Bold")], context.S.PaperStrength.ToString(), v => context.Set(() => context.S.PaperStrength = int.Parse(v))))),
        ]));

        page.Children.Add(context.Group("Writing aids"));
        var enabled = Editor.CodeColors.Languages.Count(l => !context.S.DisabledLanguages.Contains(l.Id));
        page.Children.Add(context.Card([
            context.Row(null, "New list lines", "What the list keyword makes",
                () => context.Choices([("bullet", "Bullets"), ("check", "Checkboxes"), ("number", "Numbers")], context.S.ListDefault, v => context.Set(() => context.S.ListDefault = v))),
            context.Row(() => SettingsIcons.Fl(context.P, Icons.Answers), "Answers", "Lines ending in = show their result", () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.InlineMath, Changed = v => context.Set(() => context.S.InlineMath = v), Name = "Answers" })),
            context.Row(null, "Answer position", null,
                () => context.Dropdown([("column", "One column"), ("edge", "Right edge")], context.S.Bubbles, v => context.Set(() => context.S.Bubbles = v))),
            context.Row(() => SettingsIcons.Fl(context.P, Icons.CleanMarkdown), "Clean markdown", "Hide ** and # except on the line you're editing", () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.CleanMarkdown, Changed = v => context.Set(() => context.S.CleanMarkdown = v), Name = "Clean markdown" })),
            context.Row(() => SettingsIcons.IndentIcon(context.P), "Indent guides", null, () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.IndentGuides, Changed = v => context.Set(() => context.S.IndentGuides = v), Name = "Indent guides" })),
            context.Row(() => SettingsIcons.Fl(context.P, Icons.Folding), "Folding", null, () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.Folding, Changed = v => context.Set(() => context.S.Folding = v), Name = "Folding" })),
            context.Row(() => SettingsIcons.Fl(context.P, Icons.ShortLinks), "Short links", "The full address stays in the text", () => new UiToggle(context.P, new UiToggleSpec { Value = context.S.ShortenLinks, Changed = v => context.Set(() => context.S.ShortenLinks = v), Name = "Short links" })),
            .. context.Expander("code", () => SettingsIcons.Fl(context.P, Icons.CodeLanguages), "Code languages", "Off: plain text, not offered after ```",
                enabled == Editor.CodeColors.Languages.Length ? $"All {enabled} on" : $"{enabled} of {Editor.CodeColors.Languages.Length} on",
                () => context.SubRow(null, () => new ChipGroup(context.P, new ChipSpec
                {
                    Options = Editor.CodeColors.Languages.Select(l => l.Name).ToArray(),
                    Selected = Editor.CodeColors.Languages.Select(l => !context.S.DisabledLanguages.Contains(l.Id)).ToArray(),
                    Changed = (index, _) => context.SetLanguageEnabled(Editor.CodeColors.Languages[index].Id)
                }), wide: true, stableKey: "Code language choices")),
        ]));
    }

    private static string Label(string paper) => paper switch { "lined" => "Lined", "dotted" => "Dotted", "grid" => "Grid", "biggrid" => "Large grid", _ => "Blank" };

    private static double Num(string v) => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture);

    private static string Closest(double value, params double[] options) =>
        options.MinBy(o => Math.Abs(o - value)).ToString(System.Globalization.CultureInfo.InvariantCulture);
}
