// Checks Settings-window composition and search without opening a window.
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI;
using AntiNotepad.UI.Controls.Buttons;
using AntiNotepad.UI.Controls.Settings;

namespace AntiNotepad;

/// <summary>Contains offline checks for Settings window composition and search.</summary>
internal static partial class SelfTest
{
    /// <summary>Checks every Settings page against the library card, row, expander, search and text-button contracts.</summary>
    private static bool ControlsSettingsWindowChecks(out string report)
    {
        using var fixture = new DataSafetyFixture();
        using var log = new RuntimeLog();
        var settings = fixture.Store.SettingsService;
        settings.Current.Scrolling = "lines";
        var notes = new NotesSession(fixture.Store, fixture.Folder, fixture.Folder, null, log.Write);
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var window = new UI.SettingsWindow(settings, fixture.Pad, true, notes);
        object? Invoke(string name, params object?[] args) => typeof(UI.SettingsWindow).GetMethod(name, flags)!.Invoke(window, args);
        void SetPalette(Palette palette) => typeof(UI.SettingsWindow).GetField("_p", flags)!.SetValue(window, palette);

        static bool StartsWithLibraryControl(Border card) => card.Child is StackPanel stack && stack.Children.Count > 0
            && stack.Children[0] is SettingsItem or SettingsExpander or SettingsSubItem;

        var failures = new List<string>();
        void Check(bool ok, string name) { if (!ok) failures.Add(name); }
        var savedBox = ButtonTokens.Box;
        var savedStrict = ControlContrast.Strict;
        var reduced = Anim.Reduced;
        try
        {
            Anim.Reduced = true;
            var sectionsField = typeof(UI.SettingsWindow).GetField("Sections", BindingFlags.Static | BindingFlags.NonPublic)!;
            var ids = ((Array)sectionsField.GetValue(null)!).Cast<object>()
                .Select(section => (string)section.GetType().GetField("Item1")!.GetValue(section)!).ToArray();
            var palettes = new[] { Palette.All.First(palette => !palette.Dark), Palette.All.First(palette => palette.Dark) };
            foreach (var palette in palettes)
                foreach (var box in new[] { ButtonTokens.Target, ButtonTokens.LargeTarget })
                {
                    settings.Current.Theme = palette.Dark ? "dark" : "light";
                    settings.Current.ChromeButtonSize = box.ToString("0", System.Globalization.CultureInfo.InvariantCulture);
                    ButtonTokens.Box = box;
                    SetPalette(palette);
                    foreach (var id in ids)
                    {
                        var page = (StackPanel)Invoke("BuildSection", id, false, null)!;
                        var cards = page.GetLogicalDescendants().OfType<Border>().Where(card => card.Tag is SettingsEntry.CardTag).ToArray();
                        Check(cards.Length > 0 && cards.All(StartsWithLibraryControl), $"{palette.Name} {box} {id}: library cards");
                        var buttonRows = page.GetLogicalDescendants().OfType<SettingsItem>().Where(item => item.Button is not null).ToArray();
                        Check(buttonRows.All(item => item.Parent is SettingsExpander), $"{palette.Name} {box} {id}: expander rows wrapped");
                    }
                }

            var sidebar = (SettingsSidebar)typeof(UI.SettingsWindow).GetField("_sidebar", flags)!.GetValue(window)!;
            var scroll = (ScrollViewer)typeof(UI.SettingsWindow).GetField("_scroll", flags)!.GetValue(window)!;
            var host = (Border)typeof(UI.SettingsWindow).GetField("_pageHost", flags)!.GetValue(window)!;
            Check(window.GetLogicalDescendants().OfType<SettingsSidebar>().Count() == 1, "one sidebar in window");
            Invoke("Show", ids[0], false, false);
            var firstPage = host.Child;
            Check(sidebar.Selected == 0 && ReferenceEquals(scroll.Content, host), "first section selected and persistent scroll host");
            Invoke("Show", ids[1], true, false);
            Check(sidebar.Selected == 1 && !ReferenceEquals(firstPage, host.Child) && host.Child?.Opacity == 1
                && ReferenceEquals(scroll.Content, host), "section switch replaces settled page in persistent host");
            Invoke("ShowResults", "scroll");
            Check(sidebar.Selected == -1 && ReferenceEquals(scroll.Content, host), "search clears sidebar selection");
            Invoke("Show", ids[0], false, false);
            Check(sidebar.Selected == 0, "section selection returns after search");

            var firstPalette = palettes[0];
            SetPalette(firstPalette);
            ButtonTokens.Box = ButtonTokens.Target;
            var nestedResults = (StackPanel)Invoke("BuildSearchResults", "Lines per notch")!;
            var nested = nestedResults.GetLogicalDescendants().OfType<SettingsSubItem>()
                .Where(item => item.Tag is string tag && tag.StartsWith("sub Lines per notch", StringComparison.Ordinal)).ToArray();
            Check(nested.Length == 1, "nested title search returns one sub item");

            var expanderResults = (StackPanel)Invoke("BuildSearchResults", "Vertical scroll style")!;
            var matchedExpander = expanderResults.GetLogicalDescendants().OfType<SettingsExpander>()
                .SingleOrDefault(item => item.Tag is string tag && tag.StartsWith("Vertical scroll style", StringComparison.Ordinal));
            var expanderChildren = matchedExpander?.GetLogicalDescendants().OfType<SettingsSubItem>().ToArray() ?? [];
            Check(matchedExpander is { Open: true, Body.IsVisible: true } && expanderChildren.Length > 1,
                "expander title search keeps its children open");

            var sampleResults = (StackPanel)Invoke("BuildSearchResults", "Control colors sample")!;
            Check(sampleResults.GetLogicalDescendants().OfType<SettingsSubItem>().Any(item => item.Tag is string tag && tag.Contains("Control colors sample", StringComparison.Ordinal)),
                "Control colors sample stays searchable");

            var normal = (Button)Invoke("TextButton", "Change", (Action)(() => { }), false)!;
            var primary = (Button)Invoke("TextButton", "Apply", (Action)(() => { }), true)!;
            Check(normal.Classes.Contains("ui-button") && primary.Classes.Contains("ui-button")
                && normal.Height == ButtonTokens.Box && primary.Height == ButtonTokens.Box,
                "text buttons use shared button size and class");
            var sourceRoot = FindControlSourceRoot();
            if (sourceRoot is null) Check(false, "source root for text button implementation");
            else
            {
                var product = Path.Combine(sourceRoot, "product", "AntiNotepad");
                var forbidden = new[] { "Build" + "Rail", "Kit." + "Section", "Kit." + "PanelHeader" };
                Check(!Directory.EnumerateFiles(product, "*.cs", SearchOption.AllDirectories)
                    .Any(file => forbidden.Any(term => File.ReadAllText(file).Contains(term, StringComparison.Ordinal))),
                    "obsolete settings builders removed from product");
                var parts = File.ReadAllText(Path.Combine(sourceRoot, "product", "AntiNotepad", "UI", "SettingsParts.cs"));
                var source = File.ReadAllText(Path.Combine(sourceRoot, "product", "AntiNotepad", "UI", "SettingsWindow.cs"));
                var start = source.IndexOf("private Button TextButton(", StringComparison.Ordinal);
                var end = source.IndexOf("\n    private ", start + 1, StringComparison.Ordinal);
                var body = start >= 0 && end > start ? source[start..end] : "";
                Check(!parts.Contains("TextButton(", StringComparison.Ordinal) && body.Contains("UiButton.Create", StringComparison.Ordinal)
                    && body.Contains("ButtonKind.Text", StringComparison.Ordinal) && body.Contains("ButtonStyle.Filled : ButtonStyle.Outlined", StringComparison.Ordinal)
                    && !body.Contains("new Border", StringComparison.Ordinal) && !body.Contains("PointerEntered", StringComparison.Ordinal)
                    && !body.Contains("PointerExited", StringComparison.Ordinal), "no hand-built text button face remains");
            }

            var malformed = new Border { Child = new StackPanel { Children = { SettingsGroup.Hairline(firstPalette), new SettingsItem(firstPalette, new SettingsItemSpec()) } } };
            Check(!StartsWithLibraryControl(malformed), "library-card check rejects a separator-first card");
        }
        finally
        {
            ButtonTokens.Box = savedBox;
            ControlContrast.Strict = savedStrict;
            Anim.Reduced = reduced;
        }

        report = failures.Count == 0 ? "all Settings pages build from library controls in both themes and chrome sizes; search and text button contracts pass" : string.Join("; ", failures);
        return failures.Count == 0;
    }
}
