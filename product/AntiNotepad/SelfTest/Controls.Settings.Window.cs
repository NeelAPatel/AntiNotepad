using AntiNotepad.UI.Settings;
// Checks Settings-window composition and search without opening a window.
using System.Reflection;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AntiNotepad.Model;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI;
using AntiNotepad.UI.Controls.Buttons;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Lists;
using AntiNotepad.UI.Controls.Settings;
using AntiNotepad.UI.Motion;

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
        var window = new UI.Settings.SettingsWindow(settings, fixture.Pad, true, notes);
        object? Invoke(string name, params object?[] args) => typeof(UI.Settings.SettingsWindow).GetMethod(name, flags)!.Invoke(window, args);
        void SetPalette(Palette palette) => typeof(UI.Settings.SettingsWindow).GetField("_p", flags)!.SetValue(window, palette);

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
            var sectionsField = typeof(UI.Settings.SettingsWindow).GetField("Sections", BindingFlags.Static | BindingFlags.NonPublic)!;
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
                    Invoke("Build");
                    var root = (Grid)window.Content!;
                    root.Measure(new Size(window.Width, window.Height));
                    root.Arrange(new Rect(0, 0, window.Width, window.Height));
                    var close = window.GetLogicalDescendants().OfType<Button>()
                        .Single(button => AutomationProperties.GetName(button) == "Close (Esc)");
                    var closePoint = close.TranslatePoint(default, root);
                    var searchBox = (TextBox)typeof(UI.Settings.SettingsWindow).GetField("_find", flags)!.GetValue(window)!;
                    var search = searchBox.GetLogicalAncestors().OfType<TextField>().Single();
                    var searchPoint = search.TranslatePoint(default, root);
                    var cornerGap = ButtonTokens.CornerGap;
                    Check(root.RowDefinitions[0].Height.Value == ChromeTokens.CornerRowHeight
                        && closePoint is { } closeAt && closeAt.Y == cornerGap
                        && root.Bounds.Width - closeAt.X - close.Bounds.Width == cornerGap
                        && close.Margin.Right == cornerGap
                        && searchPoint is { } searchAt && searchAt.Y - ChromeTokens.CornerRowHeight == cornerGap,
                        $"Settings close and search vertical corner gaps are equidistant at {box}");
                }
            var sidebar = (SettingsSidebar)typeof(UI.Settings.SettingsWindow).GetField("_sidebar", flags)!.GetValue(window)!;
            var scroll = (ScrollViewer)typeof(UI.Settings.SettingsWindow).GetField("_scroll", flags)!.GetValue(window)!;
            var host = (Border)typeof(UI.Settings.SettingsWindow).GetField("_pageHost", flags)!.GetValue(window)!;
            var morphField = typeof(UI.Settings.SettingsWindow).GetField("_layoutMorph", flags)!;
            Check(window.GetLogicalDescendants().OfType<SettingsSidebar>().Count() == 1, "one sidebar in window");
            Invoke("Show", ids[0], false, false);
            var firstPage = host.Child;
            Check(sidebar.Selected == 0 && ReferenceEquals(scroll.Content, host) && morphField.GetValue(window) is null,
                "first show skips row morph and keeps the persistent scroll host");
            Invoke("Show", ids[1], true, false);
            Check(sidebar.Selected == 1 && !ReferenceEquals(firstPage, host.Child) && host.Child?.Opacity == 1
                && ReferenceEquals(scroll.Content, host) && morphField.GetValue(window) is null,
                "page switch replaces settled page without a row morph");
            Invoke("ShowResults", "scroll");
            Check(sidebar.Selected == -1 && ReferenceEquals(scroll.Content, host) && morphField.GetValue(window) is null,
                "search clears sidebar selection without a row morph");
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
                var forbidden = new[] { "Build" + "Rail", "Ki" + "t.Section", "Ki" + "t.PanelHeader" };
                Check(!Directory.EnumerateFiles(product, "*.cs", SearchOption.AllDirectories)
                    .Any(file => forbidden.Any(term => File.ReadAllText(file).Contains(term, StringComparison.Ordinal))),
                    "obsolete settings builders removed from product");
                var parts = File.ReadAllText(Path.Combine(sourceRoot, "product", "AntiNotepad", "UI", "Settings", "SettingsWindow.Parts.cs"));
                var source = File.ReadAllText(Path.Combine(sourceRoot, "product", "AntiNotepad", "UI", "Settings", "SettingsWindow.cs"));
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

    /// <summary>Checks picture-choice selection and card morphs through SettingsWindow's real click path.</summary>
    private static bool SettingsPictureMorphChecks(out string report)
    {
        using var fixture = new DataSafetyFixture(reducedMotion: false);
        var settings = fixture.Store.SettingsService;
        var notes = new NotesSession(fixture.Store, fixture.Folder, fixture.Folder, null, _ => { });
        var window = new SettingsWindow(settings, fixture.Pad, true, notes);
        settings.Changed += fixture.Pad.HandleSettingsChanged;
        var savedChromeBox = ButtonTokens.Box;
        var frames = new List<Action<double>>();
        var savedFrameDriver = Anim.FrameDriverForTesting;
        var savedExpanded = (HashSet<string>)typeof(SettingsWindow).GetField("Expanded", BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null)!;
        var lookFadeField = typeof(SettingsWindow).GetField("_lookFade", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var darkWasExpanded = savedExpanded.Contains("dark-palette");
        var failures = new List<string>();
        var details = new List<string>();
        void Check(bool ok, string site, string detail)
        {
            details.Add($"{site}: {(ok ? "pass" : "fail")} ({detail})");
            if (!ok) failures.Add(site);
        }
        void Layout(Control page)
        {
            page.Measure(new Size(1000, 1200));
            page.Arrange(new Rect(0, 0, 1000, 1200));
        }
        void LayoutWindowContent()
        {
            if (window.Content is not Control root) return;
            root.Measure(new Size(window.Width, window.Height));
            root.Arrange(new Rect(0, 0, window.Width, window.Height));
        }
        LookFade? ActiveLookFade() => lookFadeField.GetValue(window) as LookFade;
        Control Page() => ((Border)typeof(SettingsWindow).GetField("_pageHost", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!).Child!;
        void Prepare(string section, Action<Settings> change)
        {
            settings.Update(change);
            window.Refresh();
            Dispatcher.UIThread.RunJobs();
            foreach (var frame in frames.ToArray()) frame(1);
            window.ShowSection(section);
            Layout(Page());
            LayoutWindowContent();
            frames.Clear();
        }
        static SettingsTile Tile(Control page, string name)
        {
            var tiles = page.GetLogicalDescendants().OfType<SettingsTile>().ToArray();
            return tiles.SingleOrDefault(tile => tile.AutomationName == name)
                ?? throw new InvalidOperationException($"Tile {name} missing; found [{string.Join(", ", tiles.Select(tile => tile.AutomationName))}]");
        }
        static Button TileButton(SettingsTile tile) => tile.GetLogicalDescendants().OfType<Button>().Single();
        static Button NamedButton(Control page, string name) => page.GetLogicalDescendants().OfType<Button>()
            .Single(button => AutomationProperties.GetName(button) == name);
        static Button NamedButtonStarting(Control page, string name) => page.GetLogicalDescendants().OfType<Button>()
            .Single(button => AutomationProperties.GetName(button)?.StartsWith(name, StringComparison.Ordinal) == true);
        static Color[] PictureDots(Button button, double size) => button.GetLogicalDescendants().OfType<Border>()
            .Where(border => border.Width == size && border.Height == size)
            .Select(border => border.Background).OfType<SolidColorBrush>().Select(brush => brush.Color).ToArray();
        static Control[] PageFocusables(Control page) => page.GetVisualDescendants().OfType<Control>()
            .Concat(page.GetLogicalDescendants().OfType<Control>()).Distinct()
            .Where(control => control.Focusable && control.IsVisible && control.IsEffectivelyEnabled).ToArray();
        static (bool StartedAtOld, bool InProgress) SampleTileFade(SettingsTile tile, bool oldSelected, Palette palette, IReadOnlyList<Action<double>> queued, Action? sampleMidpoint = null)
        {
            var fromSelectedRing = oldSelected ? palette.Accent : SettingsPaint.Clear(palette.Accent);
            var toSelectedRing = tile.Selected ? palette.Accent : SettingsPaint.Clear(palette.Accent);
            var fromRestRing = oldSelected ? SettingsPaint.Clear(SettingsPaint.Line(palette).Color) : SettingsPaint.Line(palette).Color;
            var toRestRing = tile.Selected ? SettingsPaint.Clear(SettingsPaint.Line(palette).Color) : SettingsPaint.Line(palette).Color;
            var fromLabel = oldSelected ? palette.Ink : palette.Muted;
            var toLabel = tile.Selected ? palette.Ink : palette.Muted;
            var startsAtOld = tile.SelectionRingColor == fromSelectedRing && tile.RestRingColor == fromRestRing && tile.LabelColor == fromLabel;
            foreach (var frame in queued) frame(.5);
            sampleMidpoint?.Invoke();
            var inProgress = tile.SelectionRingColor == SettingsPaint.Mix(fromSelectedRing, toSelectedRing, MotionTokens.Win11Enter(.5))
                && tile.RestRingColor == SettingsPaint.Mix(fromRestRing, toRestRing, MotionTokens.Win11Enter(.5))
                && tile.LabelColor == SettingsPaint.Mix(fromLabel, toLabel, MotionTokens.Win11Enter(.5));
            foreach (var frame in queued) frame(1);
            return (startsAtOld, inProgress);
        }

        Anim.FrameDriverForTesting = frame => frames.Add(frame);
        try
        {
            Check(ActiveLookFade() is null, "first show has no look snapshot", ActiveLookFade()?.ToString() ?? "no active overlay");
            Prepare("theme", s => { s.Theme = "light"; s.CaretStyle = "bar"; s.Material = "acrylic"; s.OpenAt = "remember"; s.Accent = null; });
            var caretPalette = fixture.Pad.CurrentPalette;
            var caretOld = Tile(Page(), "Bar");
            var caretFocus = SettingsWindow.IdentifyFocus(PageFocusables(Page()), TileButton(caretOld));
            TileButton(Tile(Page(), "Block")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            var caretNewPage = Page();
            var caret = Tile(caretNewPage, "Block");
            var caretFrames = frames.ToArray();
            var caretFade = SampleTileFade(caret, oldSelected: false, caretPalette, caretFrames);
            var caretRestore = SettingsWindow.FocusTarget(PageFocusables(caretNewPage), caretFocus);
            Check(caretFade.StartedAtOld && caretFade.InProgress && caret.Selected && caretRestore is not null,
                "Caret", $"starts old={caretFade.StartedAtOld}, in-progress={caretFade.InProgress}, focus={caretRestore is not null}");
            Check(ActiveLookFade() is null, "Unchanged look skips the overlay", ActiveLookFade()?.ToString() ?? "no active overlay");

            Prepare("ui", s => { s.Material = "acrylic"; });
            var backgroundPage = Page();
            var acrylic = Tile(backgroundPage, "Acrylic");
            var backgroundCard = backgroundPage.GetLogicalDescendants().OfType<SettingsGroup>()
                .Single(group => group.GetLogicalDescendants().OfType<SettingsTile>().Any(tile => tile.AutomationName == "Solid"));
            var backgroundRow = backgroundPage.GetLogicalDescendants().OfType<SettingsItem>().Single(item => item.StableKey == "Background");
            var tintRowBefore = backgroundPage.GetLogicalDescendants().OfType<SettingsItem>().Single(item => item.StableKey == "Tint");
            var tintHeightBefore = tintRowBefore.Bounds.Height;
            var oldDescription = backgroundRow.DescriptionText?.Text;
            var oldBackgroundRowTag = backgroundRow.Tag as string;
            var oldBackgroundHeight = backgroundCard.Bounds.Height;
            var oldBackgroundY = backgroundCard.Bounds.Y + backgroundRow.Bounds.Y;
            var oldContentRoot = window.Content;
            LayoutWindowContent();
            TileButton(Tile(backgroundPage, "Solid")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            var solidPage = Page();
            var solid = Tile(solidPage, "Solid");
            Layout(solidPage);
            var solidBackgroundRow = solidPage.GetLogicalDescendants().OfType<SettingsItem>().Single(item => item.StableKey == "Background");
            var tintExitShell = tintRowBefore.Parent as Border;
            var solidCard = solidPage.GetLogicalDescendants().OfType<SettingsGroup>()
                .Single(group => group.GetLogicalDescendants().OfType<SettingsTile>().Any(tile => tile.AutomationName == "Solid"));
            var backgroundFrames = frames.ToArray();
            var materialFade = ActiveLookFade();
            var materialOverlay = materialFade?.Overlay;
            var materialOverlayRoot = materialOverlay?.Parent as Panel;
            var materialOverlayAttached = materialOverlay is not null && ReferenceEquals(materialOverlayRoot, window.Content);
            var shrank = false;
            var backgroundTextMid = false;
            var materialOverlayMid = false;
            var tintExitMid = false;
            var solidCardMidHeight = 0.0;
            var backgroundFade = SampleTileFade(solid, oldSelected: false, fixture.Pad.CurrentPalette, backgroundFrames,
                () =>
                {
                    solidCardMidHeight = solidCard.Height;
                    backgroundTextMid = solidBackgroundRow.DescriptionHost?.Children.OfType<TextBlock>().Any(block => block.Text == solidBackgroundRow.DescriptionText?.Text
                        && block.Opacity > 0 && block.Opacity < 1) == true;
                    materialOverlayMid = materialOverlay is not null && materialOverlay.Opacity > 0 && materialOverlay.Opacity < 1;
                    tintExitMid = tintExitShell is { Tag: "layout-morph-row" } && tintExitShell.Height > 0 && tintExitShell.Height < tintHeightBefore
                        && tintExitShell.Opacity > 0 && tintExitShell.Opacity < 1;
                });
            Layout(solidPage);
            var naturalSolidHeight = solidCard.MeasureNaturalHeight(out _);
            shrank = naturalSolidHeight < oldBackgroundHeight && solidCardMidHeight > naturalSolidHeight && solidCardMidHeight < oldBackgroundHeight
                && double.IsNaN(solidCard.Height);
            var solidTop = solidCard.Bounds.Y + solidBackgroundRow.Bounds.Y;
            var backgroundStayed = backgroundRow.Opacity == 1 && solidBackgroundRow.Opacity == 1
                && oldBackgroundY == solidTop && oldBackgroundRowTag != (solidBackgroundRow.Tag as string)
                && ReferenceEquals(oldContentRoot, window.Content);
            var solidTextSettled = solidBackgroundRow.DescriptionHost?.Children.OfType<TextBlock>().Count() == 1
                && solidBackgroundRow.DescriptionText?.Opacity == 1;
            var materialOverlayRemoved = materialOverlay is null || materialOverlayRoot?.Children.Contains(materialOverlay) == false
                && materialOverlay.Source is null && ActiveLookFade() is null;
            var tintExitRemoved = tintExitShell is not null && tintExitShell.Parent is null;
            Prepare("ui", s => { s.Material = "solid"; });
            var solidGrowPage = Page();
            var solidGrowCard = solidGrowPage.GetLogicalDescendants().OfType<SettingsGroup>()
                .Single(group => group.GetLogicalDescendants().OfType<SettingsTile>().Any(tile => tile.AutomationName == "Acrylic")).Bounds.Height;
            var solidBackgroundBeforeGrow = solidGrowPage.GetLogicalDescendants().OfType<SettingsItem>().Single(item => item.StableKey == "Background");
            var solidBackgroundYBeforeGrow = solidGrowPage.GetLogicalDescendants().OfType<SettingsGroup>()
                .Single(group => group.GetLogicalDescendants().OfType<SettingsItem>().Any(item => item.StableKey == "Background")).Bounds.Y
                + solidBackgroundBeforeGrow.Bounds.Y;
            var solidBackgroundTagBeforeGrow = solidBackgroundBeforeGrow.Tag as string;
            TileButton(Tile(solidGrowPage, "Acrylic")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            var acrylicPage = Page();
            Layout(acrylicPage);
            var acrylicNew = Tile(acrylicPage, "Acrylic");
            var acrylicCard = acrylicPage.GetLogicalDescendants().OfType<SettingsGroup>()
                .Single(group => group.GetLogicalDescendants().OfType<SettingsTile>().Any(tile => tile.AutomationName == "Acrylic"));
            var tintRowAfter = acrylicPage.GetLogicalDescendants().OfType<SettingsItem>().Single(item => item.StableKey == "Tint");
            var tintGrowShell = tintRowAfter.Parent as Border;
            var growFrames = frames.ToArray();
            var grew = false;
            var tintGrowMid = false;
            var acrylicCardMidHeight = 0.0;
            var tintGrowMidHeight = 0.0;
            var tintGrowTargetHeight = 0.0;
            var tintGrowMidOpacity = 0.0;
            var tintGrowShellTag = tintGrowShell?.Tag as string;
            var backgroundGrow = SampleTileFade(acrylicNew, oldSelected: false, fixture.Pad.CurrentPalette, growFrames,
                () =>
                {
                    acrylicCardMidHeight = acrylicCard.Height;
                    tintGrowTargetHeight = Math.Max(tintRowAfter.DesiredSize.Height, tintRowAfter.MinHeight);
                    tintGrowMidHeight = tintGrowShell?.Height ?? 0;
                    tintGrowMidOpacity = tintGrowShell?.Opacity ?? 0;
                    tintGrowMid = tintGrowShell is { Tag: "layout-morph-row" } && tintGrowShell.Height > 0 && tintGrowShell.Height < tintGrowTargetHeight
                        && tintGrowShell.Opacity > 0 && tintGrowShell.Opacity < 1;
                });
            Layout(acrylicPage);
            var naturalAcrylicHeight = acrylicCard.MeasureNaturalHeight(out _);
            grew = naturalAcrylicHeight > solidGrowCard && acrylicCardMidHeight > solidGrowCard && acrylicCardMidHeight < naturalAcrylicHeight
                && double.IsNaN(acrylicCard.Height);
            var acrylicBackgroundRow = acrylicPage.GetLogicalDescendants().OfType<SettingsItem>().Single(item => item.StableKey == "Background");
            var acrylicBackgroundY = acrylicPage.GetLogicalDescendants().OfType<SettingsGroup>()
                .Single(group => group.GetLogicalDescendants().OfType<SettingsItem>().Any(item => item.StableKey == "Background")).Bounds.Y
                + acrylicBackgroundRow.Bounds.Y;
            var backgroundStayedBack = solidBackgroundBeforeGrow.Opacity == 1 && acrylicBackgroundRow.Opacity == 1
                && solidBackgroundYBeforeGrow == acrylicBackgroundY && solidBackgroundTagBeforeGrow != (acrylicBackgroundRow.Tag as string);
            Check(backgroundFade.StartedAtOld && backgroundFade.InProgress && shrank && backgroundGrow.StartedAtOld && backgroundGrow.InProgress && grew
                && tintExitMid && tintExitRemoved && tintGrowMid && tintRowAfter.Parent is StackPanel
                && backgroundStayed && backgroundStayedBack && backgroundTextMid && solidTextSettled && materialOverlayAttached && materialOverlayMid && materialOverlayRemoved,
                "Background", $"selection={backgroundFade.StartedAtOld}/{backgroundFade.InProgress}, shrink={shrank} ({solidCardMidHeight}/{oldBackgroundHeight}/{naturalSolidHeight}/height auto={double.IsNaN(solidCard.Height)}), growth={grew} ({acrylicCardMidHeight}/{solidGrowCard}/{naturalAcrylicHeight}/height auto={double.IsNaN(acrylicCard.Height)}), Tint={tintExitMid}/{tintExitRemoved}/{tintGrowMid} ({tintGrowMidHeight}/{tintGrowTargetHeight}/{tintGrowMidOpacity}/{tintGrowShellTag}), persistent={backgroundStayed}/{backgroundStayedBack}, text={backgroundTextMid}/{solidTextSettled}, material overlay={materialOverlayAttached}/{materialOverlayMid}/{materialOverlayRemoved}");

            Prepare("editor", s => { s.Paper = "blank"; s.PaperStrength = 0; });
            var backingPage = Page();
            var backingOldExpander = backingPage.GetLogicalDescendants().OfType<SettingsExpander>().Single(item => item.Key == "backing");
            var backingOldHeader = backingOldExpander.GetLogicalDescendants().OfType<SettingsItem>().Single();
            var backingCardBefore = backingPage.GetLogicalDescendants().OfType<SettingsGroup>().Single(group => group.GetLogicalDescendants().OfType<SettingsExpander>().Any(item => item.Key == "backing"));
            var backingHeightBefore = backingCardBefore.Bounds.Height;
            var backingYBefore = backingCardBefore.Bounds.Y + backingOldExpander.Bounds.Y;
            var backingOldValue = backingOldHeader.ValueText?.Text;
            TileButton(Tile(backingPage, "Dotted")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            var backingNewPage = Page();
            Layout(backingNewPage);
            var backingNewExpander = backingNewPage.GetLogicalDescendants().OfType<SettingsExpander>().Single(item => item.Key == "backing");
            var backingNewHeader = backingNewExpander.GetLogicalDescendants().OfType<SettingsItem>().Single();
            var backingCardAfter = backingNewPage.GetLogicalDescendants().OfType<SettingsGroup>().Single(group => group.GetLogicalDescendants().OfType<SettingsExpander>().Any(item => item.Key == "backing"));
            var naturalBackingHeight = backingCardAfter.MeasureNaturalHeight(out _);
            var backingValueMid = false;
            var backingFrames = frames.ToArray();
            SampleTileFade(Tile(backingNewPage, "Dotted"), oldSelected: false, fixture.Pad.CurrentPalette, backingFrames,
                () => backingValueMid = backingNewHeader.ValueText is { } value && value.Opacity > 0 && value.Opacity < 1);
            var backingValueSettled = backingNewHeader.ValueText?.Text == "Dotted" && backingNewHeader.ValueText.Opacity == 1;
            var backingStayed = backingOldExpander.Opacity == 1 && backingNewExpander.Opacity == 1
                && backingYBefore == backingCardAfter.Bounds.Y + backingNewExpander.Bounds.Y
                && backingOldValue == "Blank" && backingNewHeader.ValueText?.Text == "Dotted"
                && naturalBackingHeight > backingHeightBefore;
            Check(backingStayed && backingValueMid && backingValueSettled,
                "Backing", $"persistent={backingStayed}, value cross-fade={backingValueMid}/{backingValueSettled}, row height {backingHeightBefore}->{naturalBackingHeight}");

            Prepare("system", s => { s.OpenAt = "remember"; });
            var openAtPage = Page();
            var openAtOld = Tile(openAtPage, "Where I left it");
            var openAtFocus = SettingsWindow.IdentifyFocus(PageFocusables(openAtPage), TileButton(openAtOld));
            TileButton(Tile(openAtPage, "Center")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            var center = Tile(Page(), "Center");
            var openAtFrames = frames.ToArray();
            var openAtFade = SampleTileFade(center, oldSelected: false, fixture.Pad.CurrentPalette, openAtFrames);
            var openAtRestore = SettingsWindow.FocusTarget(PageFocusables(Page()), openAtFocus);
            Check(openAtFade.StartedAtOld && openAtFade.InProgress && center.Selected && openAtRestore is not null,
                "Open at", $"starts old={openAtFade.StartedAtOld}, in-progress={openAtFade.InProgress}, focus={openAtRestore is not null}");

            var paletteOk = true;
            var paletteDetails = new List<string>();
            foreach (var dark in new[] { false, true })
            {
                Prepare("theme", s =>
                {
                    s.Theme = dark ? "dark" : "light";
                    s.LightPalette = Palette.For(false).First().Id;
                    s.DarkPalette = Palette.For(true).First().Id;
                });
                var expanderKey = dark ? "dark-palette" : "light-palette";
                var expander = Page().GetLogicalDescendants().OfType<SettingsExpander>().Single(item => item.Key == expanderKey);
                if (dark) expander.Open = true;
                Layout(Page());
                var current = dark ? settings.Current.DarkPalette : settings.Current.LightPalette;
                var targetPalette = Palette.For(dark).First(palette => palette.Id != current);
                var targetBefore = NamedButton(Page(), targetPalette.Name);
                var targetDotsBefore = PictureDots(targetBefore, ChromeTokens.Size.PaletteDotSize);
                var oldWindowPalette = fixture.Pad.CurrentPalette;
                var targetWasSelected = SettingsSelectionFade.For(targetBefore)?.Selected == true;
                var modeBefore = Page().GetLogicalDescendants().OfType<SettingsItem>().Single(item => item.StableKey == "Mode");
                var modeBeforeTag = modeBefore.Tag as string;
                var modeBeforeY = Page().GetLogicalDescendants().OfType<SettingsGroup>()
                    .Single(group => group.GetLogicalDescendants().OfType<SettingsItem>().Any(item => item.StableKey == "Mode")).Bounds.Y + modeBefore.Bounds.Y;
                var focusIdentity = SettingsWindow.IdentifyFocus(PageFocusables(Page()), targetBefore);
                targetBefore.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var attachedPage = Page();
                var attachedTarget = NamedButtonStarting(attachedPage, targetPalette.Name);
                var attachedFade = SettingsSelectionFade.For(attachedTarget);
                var seededOld = attachedFade?.Selected == true
                    && attachedFade.SelectionRingColor == SettingsPaint.Clear(fixture.Pad.CurrentPalette.Accent)
                    && attachedFade.LabelColor == targetPalette.Ink;
                Dispatcher.UIThread.RunJobs();
                var newPage = Page();
                var target = NamedButtonStarting(newPage, targetPalette.Name);
                Layout(newPage);
                var modeAfter = newPage.GetLogicalDescendants().OfType<SettingsItem>().Single(item => item.StableKey == "Mode");
                var modeAfterY = newPage.GetLogicalDescendants().OfType<SettingsGroup>()
                    .Single(group => group.GetLogicalDescendants().OfType<SettingsItem>().Any(item => item.StableKey == "Mode")).Bounds.Y + modeAfter.Bounds.Y;
                var modePersistent = modeBefore.Opacity == 1 && modeAfter.Opacity == 1 && modeBeforeY == modeAfterY && modeBeforeTag == (modeAfter.Tag as string);
                var newPalette = fixture.Pad.CurrentPalette;
                var paletteLookFade = ActiveLookFade();
                var paletteOverlay = paletteLookFade?.Overlay;
                var paletteOverlayRoot = paletteOverlay?.Parent as Panel;
                var paletteOverlayAttached = paletteOverlay is not null && ReferenceEquals(paletteOverlayRoot, window.Content);
                var expectedRing = SettingsPaint.Mix(SettingsPaint.Clear(newPalette.Accent), newPalette.Accent, MotionTokens.Win11Enter(.5));
                foreach (var frame in frames.ToArray()) frame(.5);
                var paletteOverlayMid = paletteOverlay is not null && paletteOverlay.Opacity > 0 && paletteOverlay.Opacity < 1;
                var paletteFade = SettingsSelectionFade.For(target);
                var ringProgress = paletteFade?.SelectionRingColor == expectedRing;
                var label = target.GetLogicalDescendants().OfType<TextBlock>().Single(block => block.Text == targetPalette.Name);
                var expectedLabel = targetPalette.Ink;
                var labelProgress = paletteFade?.LabelColor == expectedLabel && label.Foreground is SolidColorBrush labelBrush && labelBrush.Color == expectedLabel;
                var dotsStable = PictureDots(target, ChromeTokens.Size.PaletteDotSize).SequenceEqual(targetDotsBefore);
                var focusRestored = SettingsWindow.FocusTarget(PageFocusables(newPage), focusIdentity) is not null;
                var restyled = !Equals(oldWindowPalette, newPalette);
                paletteOk &= !targetWasSelected && seededOld && restyled && frames.Count > 0 && ringProgress && labelProgress && dotsStable && focusRestored;
                paletteOk &= paletteOverlayAttached && paletteOverlayMid && modePersistent;
                paletteDetails.Add($"{(dark ? "dark" : "light")} oldTarget={targetWasSelected}, seeded={seededOld}, restyle={restyled}, reduced={Anim.Reduced}, frames={frames.Count}, ring={ringProgress}/{paletteFade?.SelectionRingColor}, label={labelProgress}/{paletteFade?.LabelColor}, picture={dotsStable}, focus={focusRestored}, stable row={modePersistent}");
                foreach (var frame in frames.ToArray()) frame(1);
                paletteOk &= paletteOverlay is null || paletteOverlayRoot?.Children.Contains(paletteOverlay) == false
                    && paletteOverlay.Source is null && ActiveLookFade() is null;
            }
            Check(paletteOk, "Palette chips", string.Join("; ", paletteDetails));

            Prepare("theme", s => { s.Theme = "light"; s.Accent = null; });
            var accentPage = Page();
            var accentCardBefore = accentPage.GetLogicalDescendants().OfType<SettingsGroup>()
                .Single(group => group.GetLogicalDescendants().OfType<Button>().Any(button => AutomationProperties.GetName(button)?.StartsWith("Accent Palette default", StringComparison.Ordinal) == true));
            var accentButton = NamedButtonStarting(accentPage, "Accent Blue");
            var accentTargetDots = PictureDots(accentButton, ChromeTokens.Size.AccentDotSize);
            var oldAccentPalette = fixture.Pad.CurrentPalette;
            var accentWasSelected = SettingsSelectionFade.For(accentButton)?.Selected == true;
            var accentFocus = SettingsWindow.IdentifyFocus(PageFocusables(accentPage), accentButton);
            accentButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var accentAttachedPage = Page();
            var accentAttached = NamedButtonStarting(accentAttachedPage, "Accent Blue");
            var accentAttachedFade = SettingsSelectionFade.For(accentAttached);
            var accentSeededOld = accentAttachedFade?.Selected == true
                && accentAttachedFade.SelectionRingColor == SettingsPaint.Clear(RowPaint.Brush(fixture.Pad.CurrentPalette.Ink, Paint.CardBorderOn).Color);
            Dispatcher.UIThread.RunJobs();
            var accentNewPage = Page();
            var accentNew = NamedButtonStarting(accentNewPage, "Accent Blue");
            var accentLookFade = ActiveLookFade();
            var accentOverlay = accentLookFade?.Overlay;
            var accentOverlayRoot = accentOverlay?.Parent as Panel;
            var accentOverlayAttached = accentOverlay is not null && ReferenceEquals(accentOverlayRoot, window.Content);
            var accentPalette = fixture.Pad.CurrentPalette;
            var accentEnd = Color.FromArgb((byte)Math.Round(Paint.CardBorderOn * 255), accentPalette.Ink.R, accentPalette.Ink.G, accentPalette.Ink.B);
            var accentMid = SettingsPaint.Mix(SettingsPaint.Clear(accentEnd), accentEnd, MotionTokens.Win11Enter(.5));
            foreach (var frame in frames.ToArray()) frame(.5);
            var accentFade = SettingsSelectionFade.For(accentNew);
            var accentRingProgress = accentFade?.SelectionRingColor == accentMid;
            var accentOverlayMid = accentOverlay is not null && accentOverlay.Opacity > 0 && accentOverlay.Opacity < 1;
            var accentPictureStable = PictureDots(accentNew, ChromeTokens.Size.AccentDotSize).SequenceEqual(accentTargetDots);
            var accentFocusRestored = SettingsWindow.FocusTarget(PageFocusables(accentNewPage), accentFocus) is not null;
            var accentRestyled = !Equals(oldAccentPalette, accentPalette);
            foreach (var frame in frames.ToArray()) frame(1);
            var accentOverlayRemoved = accentOverlay is null || accentOverlayRoot?.Children.Contains(accentOverlay) == false
                && accentOverlay.Source is null && ActiveLookFade() is null;
            Check(!accentWasSelected && accentSeededOld && accentRestyled && frames.Count > 0 && accentRingProgress && accentPictureStable && accentFocusRestored
                && accentOverlayAttached && accentOverlayMid && accentOverlayRemoved,
                "Accent dots", $"oldTarget={accentWasSelected}, seeded={accentSeededOld}, restyle={accentRestyled}, reduced={Anim.Reduced}, ring={accentRingProgress}/{accentFade?.SelectionRingColor}, picture={accentPictureStable}, focus={accentFocusRestored}, overlay={accentOverlayAttached}/{accentOverlayMid}/{accentOverlayRemoved}, frames={frames.Count}");

            Prepare("experimental", s => { s.ChromeButtonSize = "32"; s.ControlColors = "lab"; });
            var chromeSizeTarget = NamedButton(Page(), "40 px");
            chromeSizeTarget.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            var chromeFade = ActiveLookFade();
            var chromeOverlay = chromeFade?.Overlay;
            var chromeOverlayRoot = chromeOverlay?.Parent as Panel;
            foreach (var frame in frames.ToArray()) frame(.5);
            var chromeOverlayMid = chromeOverlay is not null && chromeOverlay.Opacity > 0 && chromeOverlay.Opacity < 1;
            var closeButton = window.GetLogicalDescendants().OfType<Button>()
                .Single(button => AutomationProperties.GetName(button) == "Close (Esc)");
            foreach (var frame in frames.ToArray()) frame(1);
            Check(ButtonTokens.Box == ButtonTokens.LargeTarget && chromeOverlay is not null
                && chromeOverlayRoot is not null && ReferenceEquals(chromeOverlayRoot, window.Content) && chromeOverlayMid
                && !chromeOverlayRoot.Children.Contains(chromeOverlay) && chromeOverlay.Source is null && ActiveLookFade() is null
                && closeButton.Width == ButtonTokens.LargeTarget && closeButton.Height == ButtonTokens.LargeTarget,
                "Chrome size", $"box={ButtonTokens.Box}, attached={ReferenceEquals(chromeOverlayRoot, window.Content)}, midpoint={chromeOverlayMid}, removed={chromeOverlay is not null && chromeOverlayRoot?.Children.Contains(chromeOverlay) == false}, close={closeButton.Width}x{closeButton.Height}");

            var reducedBefore = Anim.Reduced;
            var reduceSettingBefore = settings.Current.ReduceMotion;
            try
            {
                settings.Update(s => s.ReduceMotion = true);
                Prepare("theme", s => { s.Theme = "light"; s.LightPalette = Palette.For(false).First().Id; });
                var reducedChoice = Palette.For(false).Last(palette => palette.Id != settings.Current.LightPalette);
                NamedButton(Page(), reducedChoice.Name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Check(ActiveLookFade() is null, "Reduce motion skips the look overlay", ActiveLookFade()?.ToString() ?? "no active overlay");
            }
            finally
            {
                settings.Update(s => s.ReduceMotion = reduceSettingBefore);
                Anim.Reduced = reducedBefore;
            }
        }
        catch (Exception exception)
        {
            details.Add(exception.ToString());
            failures.Add("exception");
        }
        finally
        {
            settings.Changed -= fixture.Pad.HandleSettingsChanged;
            Anim.FrameDriverForTesting = savedFrameDriver;
            ButtonTokens.Box = savedChromeBox;
            if (!darkWasExpanded) savedExpanded.Remove("dark-palette");
        }

        report = string.Join("; ", details);
        return failures.Count == 0;
    }
}
