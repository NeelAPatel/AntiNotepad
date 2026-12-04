// Builds the grouped Settings pages and their live controls.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Avalonia.Automation;
using Avalonia.Platform.Storage;
using AntiNotepad;
using AntiNotepad.Model;
using AntiNotepad.Editor;
using AntiNotepad.Motion;
using AntiNotepad.Platform;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Toggles;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Buttons;
using AntiNotepad.UI.Controls.Settings;
using AntiNotepad.UI.Motion;

namespace AntiNotepad.UI.Settings;

/// <summary>
/// Settings in a window of their own (Ctrl+,), laid out like Windows Settings but in AntiNotepad's look: a rail of sections
/// with a search box, then each section's rows grouped in cards. Created when opened, released when closed.
/// A change applies to the pad at once. The open page is rebuilt only when a change adds or removes rows, and the
/// window restyles only when the palette itself changes, so clicking an option never makes anything flash.
/// </summary>
internal sealed partial class SettingsWindow : Window
{
    private readonly record struct LookState(Palette Palette, string Material, double Tint, double ChromeBox);

    private static readonly (string Id, string Name, Icon Icon)[] Sections =
    [
        ("theme", "Theme", Icons.ThemeTab), ("ui", "UI", Icons.UiTab), ("editor", "Editor", Icons.EditorTab),
        ("feel", "Feel", Icons.FeelTab), ("system", "System", Icons.System), ("shortcuts", "Shortcuts", Icons.Keyboard),
        ("storage", "Storage", Icons.StorageTab), ("about", "About", Icons.About),
        ("experimental", "Experimental", Icons.AppData),
    ];
    // Remembered while AntiNotepad runs: the last section, and which expanders are open (these start open).
    private static string _section = "theme";
    private static readonly HashSet<string> Expanded = ["light-palette", "backing", "toolbar", "scrolling", "switching", "open-at"];

    private readonly SettingsService _settings;
    private readonly ShortcutMap _shortcuts;
    private readonly ISettingsHost _host;
    private readonly bool _softwareRendering;
    private readonly bool _devControls;
    private readonly NotesSession _notes;
    private Palette _p;
    private readonly MotionPreview _preview;
    private readonly SmoothScroll _smoothScroll;
    private readonly ScrollViewer _scroll = new() { HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
    private SettingsSidebar _sidebar = null!;
    private readonly Border _pageHost = new();
    private TextBox _find = null!;
    private Border _tint = null!;
    private string? _appliedMaterial;
    private string? _pendingNotesFolder, _notesError, _notesSuccess, _notesNotice;
    private bool _notesFolderRestartPending;
    private Palette? _stylesPalette;
    private string? _searchQuery;
    private bool _recordSettingsCards, _closed;
    private FocusIdentity? _focusBeforeSet;
    private LayoutMorph? _layoutMorph;
    private LookState? _renderedLook;
    private LookFade? _lookFade;
    private string? _shortcutUndoTarget;
    private Dictionary<string, string>? _shortcutUndoOverrides;
    private Dictionary<string, string>? _shortcutResetOverrides;
    private readonly Dictionary<string, SegmentPosition> _segmentPositions = new();
    private Model.Settings S => _settings.Current;

    public SettingsWindow(SettingsService settings, ISettingsHost host, bool softwareRendering, NotesSession notes, bool devControls = false)
    {
        _settings = settings;
        _shortcuts = new ShortcutMap(settings.Current);
        _smoothScroll = new SmoothScroll(_scroll, Typography.PanelTitle, () => S);
        _host = host;
        _softwareRendering = softwareRendering;
        _devControls = devControls;
        _notes = notes;
        _p = host.CurrentPalette;
        Title = $"{AppInfo.DisplayName} Settings";
        Icon = host.Icon;
        Width = ChromeTokens.Size.SettingsWindowWidth; Height = ChromeTokens.Size.SettingsWindowHeight;
        MinWidth = ChromeTokens.Size.SettingsWindowMinWidth; MinHeight = ChromeTokens.Size.SettingsWindowMinHeight;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        WindowDecorations = WindowDecorations.BorderOnly;
        ExtendClientAreaToDecorationsHint = true;
        ExtendClientAreaTitleBarHeightHint = ChromeTokens.CornerRowHeight;
        Background = Brushes.Transparent;
        FontFamily = new FontFamily(Typography.UiFamily);
        TextOptions.SetTextRenderingMode(this, TextRenderingMode.Antialias);
        _preview = new MotionPreview(_p, S, _notes);
        _scroll.Content = _pageHost;
        ApplyLook();
        Build();
        Show(_section, animate: false);
        AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key != Key.Escape) return;
            if (HotkeyRecorder.IsRecordingSource(e.Source)) return;
            if (e.Source is TextBox box && !ReferenceEquals(box, _find)) return;
            e.Handled = true;
            if (_find.Text is { Length: > 0 }) _find.Text = "";
            else Close();
        }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        Deactivated += (_, _) => _host.SettingsLostFocus();
        Closed += (_, _) => { _closed = true; Content = null; _lookFade?.Dispose(); _lookFade = null; _preview.Release(); _host.SettingsLostFocus(); };
    }

    // ---------- look ----------

    private void ApplyLook()
    {
        RequestedThemeVariant = _p.Dark ? Avalonia.Styling.ThemeVariant.Dark : Avalonia.Styling.ThemeVariant.Light;
        if (_appliedMaterial != S.Material) { TransparencyLevelHint = WindowMaterial.Levels(S.Material); _appliedMaterial = S.Material; }
        TransparencyBackgroundFallback = new SolidColorBrush(_p.Canvas);
        if (!Equals(_stylesPalette, _p)) { Controls.LibraryStyles.Apply(Styles, _p, padFields: false); _stylesPalette = _p; }
        // A little denser than the pad: settings are read, not written over the desktop.
        if (_tint is not null) _tint.Background = new SolidColorBrush(_p.Canvas, S.Material == "solid" ? 1 : Math.Max(0.86, S.Tint));
    }

    /// <summary>The pad's palette changed (a setting here, or Windows switching light and dark): dress to match.</summary>
    public void SyncLook()
    {
        if (Equals(_p, _host.CurrentPalette)) return;
        _p = _host.CurrentPalette;
        var morph = _layoutMorph;
        RebuildWithFocus(() => Restyle(), afterLayout: () => morph?.Start(_pageHost.Child));
    }

    /// <summary>Dev tooling: open a given section without a click.</summary>
    internal void ShowSection(string id) => Show(id, animate: false);

    /// <summary>Dev tooling: click into the preview (starts its caret blink, the path that once leaked the window).</summary>
    internal void FocusPreview() => _preview.FocusEditor();

    /// <summary>Settings were replaced wholesale (restore defaults, undo): rebuild what's on screen.</summary>
    public void Refresh()
    {
        if (_shortcutResetOverrides is not null && (S.ShortcutOverrides.Count != _shortcutResetOverrides.Count
            || _shortcutResetOverrides.Any(pair => !S.ShortcutOverrides.TryGetValue(pair.Key, out var value) || value != pair.Value)))
            ClearShortcutUndo();
        _p = _host.CurrentPalette;
        _shortcuts.Refresh(S);
        Restyle();
    }

    private void Restyle(LookFade? capturedFade = null, bool captureIfChanged = true)
    {
        _lookFade?.Dispose();
        _lookFade = null;
        var lookFade = capturedFade ?? (captureIfChanged ? CaptureLookFadeIfChanged() : null);
        _shortcuts.Refresh(S);
        ApplyLook();
        _preview.ApplyLook(_p, S);
        var query = _find.Text;
        Build();
        if (string.IsNullOrWhiteSpace(query)) Show(_section, animate: false, keepScroll: true);
        else { _find.Text = query; ShowResults(query); }
        StartLookFade(lookFade, Content as Panel);
    }

    /// <summary>Applies a change to the pad. Only <paramref name="rows"/> changes (an option that shows or hides rows) rebuild the page.</summary>
    private void Set(System.Action change, bool rows = false)
    {
        _focusBeforeSet = CaptureFocus(PageControls());
        var priorMorph = _layoutMorph;
        var pageBeforeSet = _pageHost.Child;
        var morph = string.IsNullOrEmpty(_find.Text) ? LayoutMorph.Capture(pageBeforeSet, rows) : null;
        _layoutMorph = morph;
        try { _settings.Update(_ => change()); AfterSetCaptured(rows, morph, pageBeforeSet); }
        finally { _layoutMorph = priorMorph; _focusBeforeSet = null; }
    }

    private void SetLanguageEnabled(string id)
    {
        _settings.SetLanguageEnabled(id, !S.DisabledLanguages.Contains(id));
        AfterSet(rows: true);
    }

    /// <summary>Applies a setting change, rebuilding and morphing only for a same-page row change.</summary>
    private void AfterSet(bool rows) => AfterSetCaptured(rows, null, null);

    private void AfterSetCaptured(bool rows, LayoutMorph? capturedMorph, Control? pageBeforeSet)
    {
        // Rebuilt controls read these switches when built, so they must be current before any rebuild below.
        ApplyExperimental(S);
        var lookFade = CaptureLookFadeIfChanged();
        if (pageBeforeSet is not null && !ReferenceEquals(_pageHost.Child, pageBeforeSet)) { lookFade?.Dispose(); return; }
        // A new chrome button box needs the header's close button rebuilt, so the whole window restyles.
        if (!Equals(_p, _host.CurrentPalette) || _builtBox != ButtonTokens.Box)
        {
            _p = _host.CurrentPalette;
            RebuildWithMorph(() => Restyle(lookFade, captureIfChanged: false), capturedMorph ?? (string.IsNullOrEmpty(_find.Text) ? LayoutMorph.Capture(_pageHost.Child, rows) : null));
            return;
        }
        ApplyLook();
        _preview.ApplyLook(_p, S);
        if (!rows)
        {
            _renderedLook = CurrentLook;
            StartLookFade(lookFade, Content as Panel);
            return;
        }
        var morph = capturedMorph ?? (string.IsNullOrEmpty(_find.Text) ? LayoutMorph.Capture(_pageHost.Child) : null);
        RebuildWithMorph(() =>
        {
            if (_find.Text is { Length: > 0 } query) ShowResults(query);
            else Show(_section, animate: false, keepScroll: true);
        }, morph, lookFade);
        _renderedLook = CurrentLook;
    }

    private LookState CurrentLook => new(_host.CurrentPalette, S.Material, S.Tint, ButtonTokens.Box);

    /// <summary>Captures old Settings content only when a visible look input changed.</summary>
    private LookFade? CaptureLookFadeIfChanged()
    {
        if (Anim.Reduced)
        {
            _lookFade?.Dispose();
            _lookFade = null;
            return null;
        }
        if (_renderedLook is not { } rendered || rendered == CurrentLook) return null;
        _lookFade?.Dispose();
        _lookFade = null;
        return LookFade.Capture(Content as Control, RenderScaling);
    }

    /// <summary>Shows the prior Settings frame above its replacement until the fade completes.</summary>
    private void StartLookFade(LookFade? fade, Panel? root)
    {
        if (fade is null) return;
        if (Anim.Reduced) { fade.Dispose(); return; }
        if (root is null) { fade.Dispose(); return; }
        _lookFade?.Dispose();
        _lookFade = fade;
        fade.Start(root, () => { if (ReferenceEquals(_lookFade, fade)) _lookFade = null; });
    }

    /// <summary>Builds a replacement page with captured state and starts its motion after layout.</summary>
    private void RebuildWithMorph(Action rebuild, LayoutMorph? morph, LookFade? lookFade = null)
    {
        var priorMorph = _layoutMorph;
        _layoutMorph = morph;
        try { RebuildWithFocus(() => { rebuild(); StartLookFade(lookFade, Content as Panel); }, afterLayout: () => morph?.Start(_pageHost.Child)); }
        finally { _layoutMorph = priorMorph; }
    }

    internal readonly record struct FocusIdentity(bool HadFocus, string? Name, int Index, bool KeyboardVisible = false);

    private Control[] PageControls() => _scroll.Content is Control page
        ? page.GetVisualDescendants().OfType<Control>()
            .Concat(page.GetLogicalDescendants().OfType<Control>())
            .Distinct()
            .Where(control => control.Focusable && control.IsVisible && control.IsEffectivelyEnabled).ToArray()
        : [];

    /// <summary>Captures a control's accessible name or its position before a rebuild.</summary>
    internal static FocusIdentity IdentifyFocus(IReadOnlyList<Control> controls, Control? focused)
    {
        var index = -1;
        for (var i = 0; i < controls.Count; i++)
            if (ReferenceEquals(controls[i], focused)) { index = i; break; }
        return new FocusIdentity(focused is not null, focused is null ? null : AutomationProperties.GetName(focused), index, focused?.Classes.Contains(":focus-visible") == true);
    }

    private FocusIdentity CaptureFocus(IReadOnlyList<Control> controls) =>
        IdentifyFocus(controls, FocusManager?.GetFocusedElement() as Control);

    /// <summary>Rebuilds controls and restores their previous focus after attachment.</summary>
    private void RebuildWithFocus(Action rebuild, Func<Control[]>? controls = null, FocusIdentity? identity = null, Action? afterLayout = null)
    {
        if (_closed) return;
        controls ??= PageControls;
        var focus = identity ?? _focusBeforeSet ?? CaptureFocus(controls());
        rebuild();
        Dispatcher.UIThread.Post(() =>
        {
            if (_closed) return;
            afterLayout?.Invoke();
            var target = FocusTarget(controls(), focus);
            if (focus.KeyboardVisible) target?.Focus(NavigationMethod.Tab);
            else target?.Focus();
        }, DispatcherPriority.Loaded);
    }

    /// <summary>Finds the named or indexed control, choosing the first only when nothing had focus.</summary>
    internal static Control? FocusTarget(IReadOnlyList<Control> controls, FocusIdentity focus)
    {
        if (!focus.HadFocus) return controls.FirstOrDefault();
        if (!string.IsNullOrEmpty(focus.Name))
        {
            var name = StableFocusName(focus.Name);
            return controls.FirstOrDefault(control => StableFocusName(AutomationProperties.GetName(control)) == name);
        }
        return focus.Index >= 0 && focus.Index < controls.Count ? controls[focus.Index] : null;
    }

    /// <summary>Ignores the selected suffix when restoring focus after a picture choice changes.</summary>
    private static string? StableFocusName(string? name) => name?.EndsWith(", selected", StringComparison.Ordinal) == true ? name[..^10] : name;

    // ---------- frame ----------

    private double _builtBox;

    private void Build()
    {
        _builtBox = ButtonTokens.Box;
        ExtendClientAreaTitleBarHeightHint = ChromeTokens.CornerRowHeight;
        var root = new Grid { RowDefinitions = new RowDefinitions($"{ChromeTokens.CornerRowHeight},*") };
        _tint = new Border();
        Grid.SetRowSpan(_tint, 2);
        root.Children.Add(_tint);
        ApplyLook();

        var top = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        var drag = new Border { Background = Brushes.Transparent };
        WindowDecorationProperties.SetElementRole(drag, WindowDecorationsElementRole.TitleBar);
        Grid.SetColumnSpan(drag, 2);
        top.Children.Add(drag);
        var title = Controls.UiText.Create($"{AppInfo.Name} Settings", _p.Muted, Typography.Small);
        title.Margin = new Thickness(Space.L, 0, 0, 0);
        title.IsHitTestVisible = false;
        top.Children.Add(title);
        var close = UiButton.Icon(Icons.Close, "Close (Esc)", _p, Close);
        close.Margin = new Thickness(0, 0, ButtonTokens.CornerGap, 0);
        Grid.SetColumn(close, 1);
        top.Children.Add(close);
        root.Children.Add(top);

        var body = new Grid { ColumnDefinitions = new ColumnDefinitions("214,*") };
        Grid.SetRow(body, 1);
        var railHost = new Grid
        {
            Margin = new Thickness(ButtonTokens.CornerGap, ButtonTokens.CornerGap, ButtonTokens.CornerGap, Space.M),
            RowDefinitions = new RowDefinitions("Auto,*"),
        };
        var find = new TextField(_p, new TextFieldSpec
        {
            Placeholder = "Find a setting",
            Search = true,
            ClearButton = true,
            Name = "Find a setting"
        })
        { Margin = new Thickness(Space.M - ButtonTokens.CornerGap + SettingsTokens.SidebarInset, 0) };
        _find = find.Box;
        // Results build matching rows, so they wait for a pause in typing; clearing the box is instant.
        var findPause = new Avalonia.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
        findPause.Tick += (_, _) => { findPause.Stop(); if (!string.IsNullOrWhiteSpace(_find.Text)) ShowResults(_find.Text); };
        _find.TextChanged += (_, _) =>
        {
            findPause.Stop();
            if (string.IsNullOrWhiteSpace(_find.Text)) Show(_section, animate: false);
            else findPause.Start();
        };
        Closed += (_, _) => findPause.Stop();
        railHost.Children.Add(find);
        var railItems = new StackPanel
        {
            Margin = new Thickness(Space.M - ButtonTokens.CornerGap, Space.M, Space.M - ButtonTokens.CornerGap, 0),
            Spacing = Space.M,
        };
        Grid.SetRow(railItems, 1);
        _sidebar = new SettingsSidebar(_p, Sections.Select(s => s.Name).ToArray(), Sections.Select(s => s.Icon).ToArray());
        for (var i = 0; i < Sections.Length; i++)
            AutomationProperties.SetName(_sidebar.Buttons[i], Sections[i].Name + " settings");
        _sidebar.Compact = Width < SettingsTokens.CompactBelow;
        _sidebar.Changed += index =>
        {
            var target = Sections[index].Id;
            var hadSearch = _find.Text is { Length: > 0 };
            if (!hadSearch && _section == target && _pageHost.Child is not null) return;
            Control[] RailControls() => _sidebar.Buttons.Cast<Control>().ToArray();
            var focus = IdentifyFocus(RailControls(), _sidebar.Buttons[index]);
            RebuildWithFocus(() =>
            {
                if (hadSearch) _find.Text = "";
                if (_section != target || _pageHost.Child is null) Show(target);
            }, RailControls, focus);
        };
        railItems.Children.Add(_sidebar);
        if (_devControls && Controls.ControlsPreview.IsAvailable)
        {
            var preview = TextButton("Control preview", () => Controls.ControlsPreview.Show(this, _p));
            preview.HorizontalAlignment = HorizontalAlignment.Stretch;
            preview.Margin = new Thickness(SettingsTokens.SidebarInset, 0);
            railItems.Children.Add(preview);
        }
        railHost.Children.Add(railItems);
        body.Children.Add(railHost);
        Grid.SetColumn(_scroll, 1);
        if (_scroll.Parent is Panel old) old.Children.Remove(_scroll);
        body.Children.Add(_scroll);
        root.Children.Add(body);
        Content = root;
        _renderedLook = CurrentLook;
    }

    // ---------- pages ----------

    private StackPanel NewPage() => new() { Margin = new Thickness(Space.L, Space.Nudge, Space.Xxl, Space.Xxl), MaxWidth = ChromeTokens.Size.SettingsPageMaxWidth, HorizontalAlignment = HorizontalAlignment.Stretch };

    private void Show(string section, bool animate = true, bool keepScroll = false)
    {
        _section = section;
        _sidebar.Selected = Array.FindIndex(Sections, s => s.Id == section);
        var offset = _scroll.Offset;
        var page = BuildSection(section, withPreview: true);
        _smoothScroll.Stop();
        if (animate) PageTransition.Show(_pageHost, page);
        else _pageHost.Child = page;
        if (keepScroll) { _scroll.Offset = offset; Dispatcher.UIThread.Post(() => _scroll.Offset = offset, DispatcherPriority.Loaded); }
        else _scroll.Offset = default;

    }

    private StackPanel BuildSection(string section, bool withPreview, string? query = null)
    {
        _searchQuery = query;
        var page = NewPage();
        page.Children.Add(Heading(Sections.First(s => s.Id == section).Name));
        switch (section)
        {
            case "theme": ThemePage(page); break;
            case "ui": UiPage(page); break;
            case "editor": EditorPage(page, withPreview); break;
            case "feel": FeelPage(page, withPreview); break;
            case "system": SystemPage(page); break;
            case "shortcuts": ShortcutsPage(page); break;
            case "storage": StoragePage(page); break;
            case "experimental": ExperimentalPage(page); break;
            default: AboutPage(page); break;
        }
        return page;
    }

    /// <summary>Collects a row's search data and control content before building its shared library item.</summary>
    private SettingsEntry? Row(Func<Control?>? icon, string title, string? description, Func<Control?>? control,
        Func<string?>? describe = null, Func<string, bool>? descriptionMatches = null)
    {
        // resolve -> filter -> capture

        // resolve
        var shownDescription = description;
        var descriptionResolved = describe is null;
        string? ResolveDescription()
        {
            if (!descriptionResolved) { shownDescription = describe!() ?? shownDescription; descriptionResolved = true; }
            return shownDescription;
        }
        // filter
        if (_searchQuery is { } query && !SearchMatches(title + " " + description, query))
        {
            if (descriptionMatches is not null)
            {
                if (!descriptionMatches(query)) return null;
            }
            else
            {
                shownDescription = ResolveDescription();
                if (!SearchMatches(title + " " + shownDescription, query)) return null;
            }
        }
        if (describe is not null) shownDescription = ResolveDescription();

        // capture
        var iconControl = icon?.Invoke();
        _controlTitle = title;
        var trailing = control?.Invoke();
        var tag = title + " " + shownDescription;
        return new SettingsEntry(tag, SettingsEntryKind.Row,
            new SettingsItemSpec { IconControl = iconControl, Title = title, Description = shownDescription, Trailing = trailing }, Key: title);
    }

    /// <summary>Collects a nested row, preserving its search tag and wide-control layout.</summary>
    private SettingsEntry? SubRow(string? title, Func<Control> control, bool wide = false, string? searchTag = null, string? stableKey = null)
    {
        var tag = searchTag ?? "sub " + title;
        if (!SearchMatches(tag, _searchQuery)) return null;
        _controlTitle = title ?? "";
        return new SettingsEntry(tag, SettingsEntryKind.Sub, SubTitle: title, SubControl: control(), Wide: wide, Key: stableKey ?? title ?? searchTag ?? tag);
    }

    /// <summary>Collects an expander header and its nested rows for one library expander.</summary>
    private SettingsEntry?[] Expander(string key, Func<Control?>? icon, string title, string? description, string value, params Func<SettingsEntry?>?[] subs)
    {
        var query = _searchQuery;
        var titleMatches = query is not null && SearchMatches(title, query);
        if (titleMatches) _searchQuery = null;
        var children = subs.Where(sub => sub is not null).Select(sub => sub!()).Where(entry => entry is not null).Cast<SettingsEntry>().ToArray();
        _searchQuery = query;
        if (titleMatches) children = children.Select(child => child with { Tag = child.Tag + " " + title }).ToArray();

        var row = Row(icon, title, description, null);
        var tag = row?.Tag ?? title + " " + description;
        var spec = row?.Item is { } item ? item with { Kind = SettingsItemKind.Expand, Value = value } : null;
        return [new SettingsEntry(tag, SettingsEntryKind.Row, spec, ExpanderKey: key, Children: children, Key: key)];
    }

    /// <summary>Builds a library card or records its entries while search scans a section.</summary>
    private Border Card(params SettingsEntry?[] entries)
    {
        var recorded = entries.Where(entry => entry is not null).Cast<SettingsEntry>().ToArray();
        var tag = new SettingsEntry.CardTag(recorded);
        if (_recordSettingsCards) return new Border { Tag = tag };

        var controls = recorded.SelectMany(BuildSettingsEntry).ToArray();
        var card = SettingsGroup.Make(_p, controls);
        card.Tag = tag;
        _layoutMorph?.Prepare(card);
        return card;
    }

    /// <summary>Builds the library control represented by one entry.</summary>
    private IEnumerable<Control> BuildSettingsEntry(SettingsEntry entry)
    {
        if (entry.Kind == SettingsEntryKind.Sub)
        {
            var sub = new SettingsSubItem(_p, entry.SubTitle ?? "", entry.SubControl!, wide: entry.Wide) { Tag = entry.Tag, Key = entry.Key };
            yield return sub;
            yield break;
        }
        if (entry.Item is not { } spec) yield break;
        if (entry.ExpanderKey is { } key)
        {
            var children = (entry.Children ?? []).Select(child => new SettingsSubItem(_p, child.SubTitle ?? "", child.SubControl!, wide: child.Wide) { Tag = child.Tag, Key = child.Key }).Cast<Control>().ToArray();
            var expander = new SettingsExpander(_p, spec, open: _searchQuery is not null || Expanded.Contains(key), subs: children) { Tag = entry.Tag, Key = key };
            expander.Toggled += open => { if (open) Expanded.Add(key); else Expanded.Remove(key); };
            yield return expander;
            yield break;
        }
        yield return new SettingsItem(_p, spec with { Key = entry.Key }) { Tag = entry.Tag };
    }

    /// <summary>Selects matching entries and lifts nested matches out of their expanders.</summary>
    private static IEnumerable<SettingsEntry> SearchEntries(SettingsEntry entry, string query)
    {
        if (entry.Kind == SettingsEntryKind.Sub)
        {
            if (SearchMatches(entry.Tag, query)) yield return entry;
            yield break;
        }
        if (entry.ExpanderKey is not null)
        {
            if (entry.Item is not null && SearchMatches(entry.Tag, query))
            {
                var children = (entry.Children ?? []).Where(child => SearchMatches(child.Tag, query)).ToArray();
                yield return entry with { Children = children };
                yield break;
            }
            foreach (var child in entry.Children ?? [])
                foreach (var match in SearchEntries(child, query)) yield return match;
            yield break;
        }
        if (entry.Item is not null && SearchMatches(entry.Tag, query)) yield return entry;
    }

    /// <summary>Builds an outlined or filled text button from the shared button library.</summary>
    private Button TextButton(string text, Action click, bool primary = false) => UiButton.Create(new ButtonSpec
    {
        Kind = ButtonKind.Text,
        Style = primary ? ButtonStyle.Filled : ButtonStyle.Outlined,
        Label = text,
        Weight = primary ? Typography.Strong : Typography.Regular,
        LabelMargin = new Thickness(Space.M, Space.Xs),
        Width = double.NaN,
        Height = ButtonTokens.Box,
        Radius = Shape.Control,
        Click = click,
    }, _p);

    /// <summary>Search: every row whose title or description matches, gathered under its section's name, still live.</summary>
    private void ShowResults(string query)
    {
        _sidebar.Selected = -1;
        _smoothScroll.Stop();
        _pageHost.Child = BuildSearchResults(query);
        _scroll.Offset = default;
    }

    /// <summary>Builds search result cards from matching entries in each Settings section.</summary>
    private StackPanel BuildSearchResults(string query)
    {
        // normalize -> collect -> select -> build

        // normalize
        query = query.Trim();
        var page = NewPage();
        page.Children.Add(Heading("Results"));
        var scannedSections = new List<(string Name, SettingsEntry[] Entries)>();

        // collect
        foreach (var (id, name, _) in Sections)
        {
            StackPanel built;
            var wasRecording = _recordSettingsCards;
            _recordSettingsCards = true;
            try { built = BuildSection(id, withPreview: false, query); }
            finally { _recordSettingsCards = wasRecording; }
            var entries = built.Children.OfType<Border>().Select(card => card.Tag).OfType<SettingsEntry.CardTag>()
                .SelectMany(card => card.Entries).ToArray();
            scannedSections.Add((name, entries));
        }

        // select -> build
        var any = false;
        foreach (var (name, entries) in scannedSections)
        {
            var matches = entries.SelectMany(entry => SearchEntries(entry, query)).ToArray();
            if (matches.Length == 0) continue;
            any = true;
            page.Children.Add(Group(name));
            page.Children.Add(Card([.. matches]));
        }
        // empty state
        if (!any) page.Children.Add(Controls.UiText.Create($"No setting matches “{query}”.", _p.Muted, Typography.Body));
        return page;
    }

    private void ThemePage(StackPanel page)
    {
        page.Children.Add(Group("Colors"));
        page.Children.Add(Card([
            Row(() => ModeIcon(), "Mode", "Follow Windows, or stay light or dark",
                () => Choices([("system", "System"), ("light", "Light"), ("dark", "Dark")], S.Theme, v => Set(() => S.Theme = v))),
            .. Expander("light-palette", () => Fl(Icons.LightMode), "Light mode palette", null, Palette.Get(S.LightPalette, false).Name,
                () => SubRow(null, () => PaletteChips(false, S.LightPalette, v => Set(() => { S.LightPalette = v; if (S.Theme == "dark") S.Theme = "light"; }, rows: true)), wide: true, stableKey: "Light palette chips")),
            .. Expander("dark-palette", () => Fl(Icons.DarkMode), "Dark mode palette", null, Palette.Get(S.DarkPalette, true).Name,
                () => SubRow(null, () => PaletteChips(true, S.DarkPalette, v => Set(() => { S.DarkPalette = v; if (S.Theme == "light") S.Theme = "dark"; }, rows: true)), wide: true, stableKey: "Dark palette chips")),
            Row(() => Fl(Icons.Accent), "Accent", "Caret, selection, headings and switches", () => AccentDots()),
        ]));

        page.Children.Add(Group("Caret"));
        Control CaretStyles()
        {
            var cells = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.S };
            cells.Children.Add(Tile(CaretPicture(false), "Bar", S.CaretStyle != "block", () => Set(() => S.CaretStyle = "bar", rows: true), 56));
            cells.Children.Add(Tile(CaretPicture(true), "Block", S.CaretStyle == "block", () => Set(() => S.CaretStyle = "block", rows: true), 56));
            return cells;
        }
        page.Children.Add(Card(
            Row(() => CursorIcon("Ab", clock: false), "Caret style", null, CaretStyles),
            Row(() => CursorIcon("A", clock: true), "Blink", null, () => new UiToggle(_p, new UiToggleSpec { Value = S.CaretBlink, Changed = v => Set(() => S.CaretBlink = v), Name = "Blink" })),
            Row(() => Fl(Icons.CaretGlide), "Glide between positions", null, () => new UiToggle(_p, new UiToggleSpec { Value = S.CaretGlide, Changed = v => Set(() => S.CaretGlide = v), Name = "Glide between positions" }))));

        page.Children.Add(Group("Split view"));
        page.Children.Add(Card(
            Row(() => Fl(Icons.SidePane), "Side pane palette", "The slot beside your note can look different",
                () => Dropdown([("same", "Same as main"), .. Palette.For(_p.Dark).Select(x => (x.Id, x.Name))], S.SplitPalette, v => Set(() => S.SplitPalette = v)))));
    }

    private void UiPage(StackPanel page)
    {
        page.Children.Add(Group("Window"));
        Control Materials()
        {
            var materials = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.Xs };
            foreach (var (id, name) in new[] { ("acrylic", "Acrylic"), ("mica", "Mica"), ("solid", "Solid") })
                materials.Children.Add(Tile(MaterialPicture(id), name, S.Material == id, () => Set(() => S.Material = id, rows: true), 80));
            return materials;
        }
        page.Children.Add(Card(
            Row(() => Fl(Icons.Background), "Background", MaterialHint(), Materials),
            S.Material == "solid" ? null : Row(() => Fl(Icons.Tint), "Tint", "How much of the desktop shows through",
                () => Dropdown([("0.55", "Clear"), ("0.7", "Light"), ("0.82", "Medium"), ("0.92", "Dense")], Closest(S.Tint, 0.55, 0.7, 0.82, 0.92), v => Set(() => S.Tint = Num(v)))),
            Row(() => ScaleIcon(), "Scale", "Toolbar, panels and text together",
                () => Dropdown([("0.9", "90%"), ("1", "100%"), ("1.15", "115%"), ("1.3", "130%"), ("1.5", "150%")], Closest(S.UiScale, 0.9, 1, 1.15, 1.3, 1.5), v => Set(() => S.UiScale = Num(v))))));

        page.Children.Add(Group("Controls"));
        page.Children.Add(Card([
            .. Expander("toolbar", () => ToolbarIcon(), "Toolbar and pager", null, S.Chrome == "fade" ? "Fade while typing" : "Always visible",
                () => SubRow("Show", () => Choices([("fade", "Fade while typing"), ("always", "Always visible")], S.Chrome, v => Set(() => S.Chrome = v, rows: true))),
                S.Chrome != "fade" ? null : () => SubRow("Fade after",
                    () => Dropdown([("800", "0.8 seconds"), ("1600", "1.6 seconds"), ("3000", "3 seconds"), ("6000", "6 seconds")], Closest(S.FadeAfterMs, 800, 1600, 3000, 6000), v => Set(() => S.FadeAfterMs = int.Parse(v))))),
            Row(null, "Bar style", S.Bars switch
                {
                    "overlay" => "Both bars slide in over the note when the pointer reaches the top or bottom edge",
                    "float" => "The top bar slides in at the top; the pager floats just below the window from the bottom edge",
                    _ => "A top bar above the note and the pager below it",
                },
                () => Choices([("docked", "Docked"), ("overlay", "Overlay"), ("float", "Float below")], S.Bars, v => Set(() => S.Bars = v, rows: true))),
            Row(null, "Show Delete button", "Show the Delete button on the bottom bar", () => new UiToggle(_p, new UiToggleSpec { Value = S.ShowDeleteButton, Changed = v => Set(() => S.ShowDeleteButton = v), Name = "Show Delete button" })),
            Row(null, "Show New note button", "Show the New note button on the bottom bar", () => new UiToggle(_p, new UiToggleSpec { Value = S.ShowNewNoteButton, Changed = v => Set(() => S.ShowNewNoteButton = v), Name = "Show New note button" })),
            Row(null, "Slot dots", "Choose the appearance of the slot pager", () => Choices([("pill", "Pill"), ("quiet", "Quiet")], S.SlotDots, v => Set(() => S.SlotDots = v))),
            Row(null, "Edge fade", "Text fades into the top and bottom edges where there is more to scroll", () => new UiToggle(_p, new UiToggleSpec { Value = S.EdgeFade, Changed = v => Set(() => S.EdgeFade = v), Name = "Edge fade" })),
            Row(null, "Menu action row", "Cut, copy, paste and delete as buttons across the top", () => new UiToggle(_p, new UiToggleSpec { Value = S.MenuActionRow, Changed = v => Set(() => S.MenuActionRow = v), Name = "Menu action row" })),
            Row(null, "Colored menu icons", "Tint a few menu icons with your accent", () => new UiToggle(_p, new UiToggleSpec { Value = S.MenuColorIcons, Changed = v => Set(() => S.MenuColorIcons = v), Name = "Colored menu icons" })),
            Row(null, "Dim when pinned", "A pinned pad fades back while you work elsewhere", () => new UiToggle(_p, new UiToggleSpec { Value = S.DimWhenPinned, Changed = v => Set(() => S.DimWhenPinned = v), Name = "Dim when pinned" })),
        ]));
    }

    // Solid switches to software rendering (about 80 MB less memory), which needs a restart either way.
    private string MaterialHint()
    {
        var wantSoftware = S.Material == "solid";
        if (wantSoftware != _softwareRendering) return wantSoftware ? $"Restart {AppInfo.Name} to save about 80 MB" : $"Restart {AppInfo.Name} to get the glass back";
        return "Acrylic and Mica use the GPU (~125 MB)\nSolid uses about 80 MB less";
    }

    private void EditorPage(StackPanel page, bool withPreview)
    {
        if (withPreview) page.Children.Add(Preview(feel: false));
        page.Children.Add(Group("Text"));
        page.Children.Add(Card(
            Row(() => Fl(Icons.Font), "Font", null,
                () => Dropdown([("Cascadia Mono", "Cascadia Mono"), ("Cascadia Code", "Cascadia Code"), ("Consolas", "Consolas"), ("Segoe UI", "Segoe UI")], S.Font, v => Set(() => S.Font = v))),
            Row(() => Fl(Icons.FontSize), "Font size", null,
                () => Dropdown([("13", "13"), ("14", "14"), ("15", "15"), ("16", "16"), ("18", "18"), ("20", "20")], Closest(S.FontSize, 13, 14, 15, 16, 18, 20), v => Set(() => S.FontSize = Num(v)))),
            Row(null, "Text width", "Wide windows center the column",
                () => Dropdown([("0", "Full width"), ("60", "60 characters"), ("72", "72 characters"), ("88", "88 characters"), ("110", "110 characters")], Closest(S.TextWidth, 0, 60, 72, 88, 110), v => Set(() => S.TextWidth = int.Parse(v)))),
            Row(() => Fl(Icons.LineSpacing), "Line spacing", null,
                () => Choices([("1.15", "Tight"), ("1.32", "Normal"), ("1.5", "Relaxed"), ("1.7", "Airy")], Closest(S.LineSpacing, 1.15, 1.32, 1.5, 1.7), v => Set(() => S.LineSpacing = Num(v))))));

        page.Children.Add(Group("Page"));
        Control Backings()
        {
            var backings = new WrapPanel { Orientation = Orientation.Horizontal };
            foreach (var (id, name) in new[] { ("blank", "Blank"), ("lined", "Lined"), ("dotted", "Dotted"), ("grid", "Grid"), ("biggrid", "Large grid") })
                backings.Children.Add(Tile(new PatternSwatch(id, _p) { Height = ChromeTokens.Size.PatternPictureHeight }, name, S.Paper == id, () => Set(() => S.Paper = id, rows: true), 60));
            return backings;
        }
        page.Children.Add(Card([
            Row(() => Fl(Icons.PaperTone), "Paper tone", null,
                () => Dropdown(Palette.Tones.Select(t => (t.Id, t.Id == "default" ? "From palette" : t.Name)).ToList(), S.Tone, v => Set(() => S.Tone = v))),
            .. Expander("backing", () => Fl(Icons.Backing), "Backing", null, Label(S.Paper),
                () => SubRow(null, Backings, wide: true, stableKey: "Backing tiles"),
                S.Paper == "blank" ? null : () => SubRow("Pattern weight",
                    () => Choices([("0", "Subtle"), ("1", "Clear"), ("2", "Bold")], S.PaperStrength.ToString(), v => Set(() => S.PaperStrength = int.Parse(v))))),
        ]));

        page.Children.Add(Group("Writing aids"));
        var enabled = Editor.CodeColors.Languages.Count(l => !S.DisabledLanguages.Contains(l.Id));
        page.Children.Add(Card([
            Row(null, "New list lines", "What the list keyword makes",
                () => Choices([("bullet", "Bullets"), ("check", "Checkboxes"), ("number", "Numbers")], S.ListDefault, v => Set(() => S.ListDefault = v))),
            Row(() => Fl(Icons.Answers), "Answers", "Lines ending in = show their result", () => new UiToggle(_p, new UiToggleSpec { Value = S.InlineMath, Changed = v => Set(() => S.InlineMath = v), Name = "Answers" })),
            Row(null, "Answer position", null,
                () => Dropdown([("column", "One column"), ("edge", "Right edge")], S.Bubbles, v => Set(() => S.Bubbles = v))),
            Row(() => Fl(Icons.CleanMarkdown), "Clean markdown", "Hide ** and # except on the line you're editing", () => new UiToggle(_p, new UiToggleSpec { Value = S.CleanMarkdown, Changed = v => Set(() => S.CleanMarkdown = v), Name = "Clean markdown" })),
            Row(() => IndentIcon(), "Indent guides", null, () => new UiToggle(_p, new UiToggleSpec { Value = S.IndentGuides, Changed = v => Set(() => S.IndentGuides = v), Name = "Indent guides" })),
            Row(() => Fl(Icons.Folding), "Folding", null, () => new UiToggle(_p, new UiToggleSpec { Value = S.Folding, Changed = v => Set(() => S.Folding = v), Name = "Folding" })),
            Row(() => Fl(Icons.ShortLinks), "Short links", "The full address stays in the text", () => new UiToggle(_p, new UiToggleSpec { Value = S.ShortenLinks, Changed = v => Set(() => S.ShortenLinks = v), Name = "Short links" })),
            .. Expander("code", () => Fl(Icons.CodeLanguages), "Code languages", "Off: plain text, not offered after ```",
                enabled == Editor.CodeColors.Languages.Length ? $"All {enabled} on" : $"{enabled} of {Editor.CodeColors.Languages.Length} on",
                () => SubRow(null, () => new ChipGroup(_p, new ChipSpec
                {
                    Options = Editor.CodeColors.Languages.Select(l => l.Name).ToArray(),
                    Selected = Editor.CodeColors.Languages.Select(l => !S.DisabledLanguages.Contains(l.Id)).ToArray(),
                    Changed = (index, _) => SetLanguageEnabled(Editor.CodeColors.Languages[index].Id)
                }), wide: true, stableKey: "Code language choices")),
        ]));
    }

    private void FeelPage(StackPanel page, bool withPreview)
    {
        Func<SettingsEntry?>[] scrollRows = [
            () => SubRow("Style", () => Choices([("lines", "Lines"), ("free", "Free"), ("rate", "Rate-matched"), ("wheel", "Wheel-driven")], S.Scrolling, v => Set(() => S.Scrolling = v, rows: true))),
            .. TuningRows()];
        if (withPreview) page.Children.Add(Preview(feel: true));
        page.Children.Add(Group("Scrolling"));
        page.Children.Add(Card([
            .. Expander("scrolling", () => Fl(Icons.VerticalScroll), "Vertical scroll style", ScrollHint(S.Scrolling), ScrollName(S.Scrolling),
                scrollRows),
        ]));

        page.Children.Add(Group("Switching between notes"));
        page.Children.Add(Card([
            .. Expander("switching", () => Fl(Icons.HorizontalScroll), "Horizontal scroll style",
                "Swipe sideways to change notes. The page follows your swipe and springs back at the first and last note.",
                "Follow-through",
                () => SubRow("Style", () => Choices([("follow", "Follow-through")], S.HorizontalScrollStyle,
                    v => Set(() => S.Swipe = v, rows: true)))),
        ]));

        page.Children.Add(Group("Motion"));
        page.Children.Add(Card(
            Row(() => Fl(Icons.ReduceMotion), "Reduce motion", "No glides, coasts, slides or horizontal overscroll", () => new UiToggle(_p, new UiToggleSpec { Value = S.ReduceMotion, Changed = v => Set(() => S.ReduceMotion = v), Name = "Reduce motion" }))));
    }

    /// <summary>Presets for the chosen scroll style, shown under it.</summary>
    private Func<SettingsEntry?>[] TuningRows() => S.Scrolling switch
    {
        "lines" => [() => SubRow("Lines per notch", () => Choices([("2", "2"), ("3", "3"), ("4", "4"), ("6", "6")], Closest(S.LinesPerNotch, 2, 3, 4, 6), v => Set(() => S.LinesPerNotch = int.Parse(v))))],
        "free" =>
        [
            () => SubRow("Push per notch", () => Choices([("0.65", "Gentle"), ("1", "Normal"), ("1.5", "Strong")], Closest(S.ScrollDistance, 0.65, 1, 1.5), v => Set(() => S.ScrollDistance = Num(v)))),
            () => SubRow("Coast", () => Choices([("10", "Short"), ("6", "Normal"), ("3.5", "Long")], Closest(S.FreeFriction, 10, 6, 3.5), v => Set(() => S.FreeFriction = Num(v)))),
        ],
        _ =>
        [
            () => SubRow("Distance per click", () => Choices([("0.65", "Short"), ("1", "Normal"), ("1.5", "Long")], Closest(S.ScrollDistance, 0.65, 1, 1.5), v => Set(() => S.ScrollDistance = Num(v)))),
            () => SubRow("Speed boost", () => Choices([("0", "None"), ("0.5", "A little"), ("1", "Normal"), ("1.6", "A lot")], Closest(S.ScrollBoost, 0, 0.5, 1, 1.6), v => Set(() => S.ScrollBoost = Num(v)))),
        ],
    };

    private static string ScrollName(string mode) => mode switch { "free" => "Free", "rate" => "Rate-matched", "wheel" => "Wheel-driven", _ => "Lines" };

    private static string ScrollHint(string mode) => mode switch
    {
        "free" => "Each notch adds speed that coasts",
        "rate" => "Slow clicks glide a little; spin faster to go further",
        "wheel" => "Moves with the wheel, stops when it stops",
        _ => "Each notch glides a few lines",
    };

    /// <summary>Builds the page for viewing and changing in-window shortcuts.</summary>
    private void ShortcutsPage(StackPanel page)
    {
        page.Children.Add(Group("Shortcut map"));
        page.Children.Add(Card(Row(() => Fl(Icons.Keyboard), "Reset all shortcuts", "Restore every action to its default key.",
            () => ShortcutResetControl("Reset all", ResetAllShortcuts, "all"))));
        foreach (var section in new[] { "Notes", "Search", "Window", "Slots", "Writing" })
        {
            var definitions = ShortcutMap.Definitions.Where(definition => definition.Section == section).ToArray();
            page.Children.Add(Group(section));
            var rows = definitions.Select(definition => Row(() => Fl(Icons.Keyboard), definition.Name,
                definition.DefaultKey.Length == 0 ? $"No default shortcut. {definition.Help}" : definition.Help,
                () => ShortcutControl(definition))).ToArray();
            page.Children.Add(Card(rows));
        }
    }

    /// <summary>Builds the recorder and reset control for one shortcut action.</summary>
    private Control ShortcutControl(ShortcutDefinition definition)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.S };
        var recorder = new HotkeyRecorder(_p,
            () => _shortcuts.GetRecordedValue(definition.Id),
            text => ApplyShortcut(definition, text),
            allowEmpty: true,
            TextButton,
            ShortcutMap.RecorderGestureText,
            text => ShortcutMap.BlockedReason(text, S, definition));
        AutomationProperties.SetName(recorder.View, definition.Id);
        row.Children.Add(recorder.View);
        row.Children.Add(ShortcutResetControl("Reset", () => ResetShortcut(definition.Id), definition.Id));
        return row;
    }

    /// <summary>Places the pending Undo beside the reset that created it.</summary>
    private Control ShortcutResetControl(string label, Action reset, string target)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.S };
        row.Children.Add(TextButton(label, reset));
        if (_shortcutUndoTarget == target) row.Children.Add(TextButton("Undo", UndoShortcutReset));
        return row;
    }

    /// <summary>Validates a recorded key and resolves any same-scope ownership conflict.</summary>
    private bool ApplyShortcut(ShortcutDefinition definition, string text)
    {
        if (text.Length == 0)
        {
            SaveShortcut(definition.Id, "");
            return true;
        }
        if (ShortcutMap.BlockedReason(text, S, definition) is not null) return false;
        if (_shortcuts.FindConflict(definition.Id, text) is { } other)
        {
            ConfirmShortcutTake(definition, text, other);
            return true;
        }
        SaveShortcut(definition.Id, text);
        return true;
    }

    /// <summary>Saves one shortcut change and optionally clears the previous owner.</summary>
    private void SaveShortcut(string id, string text, string? clearId = null)
    {
        ClearShortcutUndo();
        _settings.Update(settings =>
        {
            if (clearId is not null)
            {
                var cleared = ShortcutMap.Definitions.First(item => item.Id == clearId);
                if (cleared.DefaultKey.Length == 0) settings.ShortcutOverrides.Remove(clearId);
                else settings.ShortcutOverrides[clearId] = "";
            }
            var definition = ShortcutMap.Definitions.First(item => item.Id == id);
            if (text == definition.DefaultKey) settings.ShortcutOverrides.Remove(id);
            else settings.ShortcutOverrides[id] = text;
        });
        _shortcuts.Refresh(S);
        AfterSet(rows: true);
        Dispatcher.UIThread.Post(() =>
        {
            if (_closed) return;
            if (_pageHost.Child is not Control page) return;
            var host = page.GetLogicalDescendants().OfType<ContentControl>()
                .FirstOrDefault(control => AutomationProperties.GetName(control) == id && control.Tag is HotkeyRecorder);
            (host?.Tag as HotkeyRecorder)?.FocusChange();
        }, DispatcherPriority.Loaded);
    }

    /// <summary>Removes a saved override so one action returns to its default.</summary>
    private void ResetShortcut(string id)
    {
        _shortcutUndoTarget = S.ShortcutOverrides.ContainsKey(id) ? id : null;
        _shortcutUndoOverrides = _shortcutUndoTarget is null ? null : new(S.ShortcutOverrides, StringComparer.Ordinal);
        _settings.Update(settings => settings.ShortcutOverrides.Remove(id));
        _shortcutResetOverrides = _shortcutUndoTarget is null ? null : new(S.ShortcutOverrides, StringComparer.Ordinal);
        _shortcuts.Refresh(S);
        AfterSet(rows: true);
    }

    /// <summary>Removes every saved override so all actions return to their defaults.</summary>
    private void ResetAllShortcuts()
    {
        var previous = new Dictionary<string, string>(S.ShortcutOverrides, StringComparer.Ordinal);
        _shortcutUndoTarget = previous.Count > 0 ? "all" : null;
        _shortcutUndoOverrides = previous.Count > 0 ? previous : null;
        _settings.Update(settings => settings.ShortcutOverrides.Clear());
        _shortcutResetOverrides = _shortcutUndoTarget is null ? null : new(S.ShortcutOverrides, StringComparer.Ordinal);
        _shortcuts.Refresh(S);
        AfterSet(rows: true);
    }

    /// <summary>Restores the overrides saved by the most recent reset.</summary>
    private void UndoShortcutReset()
    {
        var previous = _shortcutUndoOverrides;
        ClearShortcutUndo();
        if (previous is null) return;
        _settings.Update(settings =>
        {
            settings.ShortcutOverrides.Clear();
            foreach (var (key, value) in previous) settings.ShortcutOverrides[key] = value;
        });
        _shortcuts.Refresh(S);
        AfterSet(rows: true);
    }

    private void ClearShortcutUndo()
    {
        _shortcutUndoTarget = null;
        _shortcutUndoOverrides = null;
        _shortcutResetOverrides = null;
    }

    /// <summary>Asks before moving a key from its current action to another action.</summary>
    private async void ConfirmShortcutTake(ShortcutDefinition definition, string text, ShortcutDefinition owner)
    {
        var dialog = new Window
        {
            Title = "Shortcut already in use",
            Width = ChromeTokens.Size.ShortcutDialogWidth,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = new SolidColorBrush(_p.Canvas),
            Content = new StackPanel
            {
                Margin = new Thickness(Space.Xl),
                Spacing = Space.L,
                Children =
                {
                    new TextBlock
                    {
                        Text = $"{text} is assigned to {owner.Name}. Give it to {definition.Name}? The other action will have no shortcut.",
                        TextWrapping = TextWrapping.Wrap,
                        Foreground = new SolidColorBrush(_p.Ink),
                    },
                },
            },
        };
        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = Space.S };
        actions.Children.Add(TextButton("Cancel", () => dialog.Close(false)));
        actions.Children.Add(TextButton("Take shortcut", () => dialog.Close(true), primary: true));
        ((StackPanel)dialog.Content!).Children.Add(actions);
        if (await dialog.ShowDialog<bool>(this)) SaveShortcut(definition.Id, text, owner.Id);
    }

    private void SystemPage(StackPanel page)
    {
        page.Children.Add(Group("Shortcuts"));
        page.Children.Add(Card(
            Row(() => Fl(Icons.Keyboard), $"Show or hide {AppInfo.Name}", null, () => HotkeyControl(() => _host.HotkeyStatus, text => _host.RegisterHotkey(text) && Store(() => S.Hotkey = text), allowEmpty: false)),
            Row(() => Fl(Icons.NewNoteHotkey), "Open on a new note", null, () => HotkeyControl(() => _host.NewNoteHotkeyStatus, text =>
            {
                var value = string.IsNullOrWhiteSpace(text) ? null : text;
                return _host.RegisterNewNoteHotkey(value) && Store(() => S.NewNoteHotkey = value);
            }, allowEmpty: true))));

        page.Children.Add(Group("Opening"));
        Control OpenAtTiles()
        {
            var tiles = new WrapPanel { ItemSpacing = Space.S, LineSpacing = Space.S, HorizontalAlignment = HorizontalAlignment.Left };
            foreach (var (id, name) in new[] { ("remember", "Where I left it"), ("center", "Center"), ("mouse", "Mouse"), ("tray", "Above the tray"), ("dropdown", "Drop down") })
                tiles.Children.Add(Tile(new ScreenPicture(id, _p) { Height = ChromeTokens.Size.ScreenPictureHeight }, name, S.OpenAt == id, () => Set(() => S.OpenAt = id, rows: true), 104));
            return tiles;
        }
        page.Children.Add(Card([
            .. Expander("open-at", () => Fl(Icons.OpenAt), "Open at", null, OpenAtName(S.OpenAt), () => SubRow(null, OpenAtTiles, wide: true, stableKey: "Open at choices")),
            Row(() => Fl(Icons.TaskbarIcon), "Taskbar icon", "The tray icon stays available while the pad is hidden",
                () => Choices([("visible", "While visible"), ("always", "Always"), ("never", "Never")], S.Taskbar, v => Set(() => S.Taskbar = v))),
            Row(() => Fl(Icons.FreshNote), "Fresh note after", "Away this long, the hotkey opens a new page",
                () => Dropdown([("0", "Never"), ("5", "5 minutes"), ("15", "15 minutes"), ("30", "30 minutes"), ("120", "2 hours")], S.FreshNoteAfterMinutes.ToString(), v => Set(() => S.FreshNoteAfterMinutes = int.Parse(v)))),
        ]));

        page.Children.Add(Group("Window"));
        page.Children.Add(Card(
            Row(() => Fl(Icons.KeepOnTopSetting), "Keep on top", null, () => new UiToggle(_p, new UiToggleSpec { Value = S.Pinned, Changed = v => Set(() => S.Pinned = v), Name = "Keep on top" })),
            Row(() => Fl(Icons.HideWhenClickAway), "Hide when I click away", "Not while kept on top", () => new UiToggle(_p, new UiToggleSpec { Value = S.HideOnBlur, Changed = v => Set(() => S.HideOnBlur = v), Name = "Hide when I click away" })),
            Row(() => Fl(Icons.StartWithWindows), "Start with Windows", null, () =>
            {
                bool startup = false; try { startup = Startup.IsEnabled; } catch { }
                return new UiToggle(_p, new UiToggleSpec { Value = startup, Changed = v => { try { Startup.SetEnabled(v); } catch (Exception ex) { _host.Toast(ex.Message); } }, Name = "Start with Windows" });
            })));

        page.Children.Add(Group("Saving"));
        page.Children.Add(Card(Row(null, "Save after I stop typing",
            "Your note is also saved when you hide, switch notes, or quit.",
            () => Dropdown(
                Model.Settings.SaveDelayChoicesMs.Select(ms => (ms.ToString(), (ms / 1000.0).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + " s")).ToArray(),
                S.SaveDelayMs.ToString(), v => Set(() => S.SaveDelayMs = int.Parse(v))))));
    }

    private static string OpenAtName(string id) => id switch
    {
        "center" => "Center",
        "mouse" => "Mouse",
        "tray" => "Above the tray",
        "dropdown" => "Drop down from the top",
        _ => "Where I left it",
    };

    private bool Store(System.Action change) { _settings.Update(_ => change()); return true; }

    /// <summary>Builds a key-press recorder with the Settings button style.</summary>
    private Control HotkeyControl(Func<string> current, Func<string, bool> apply, bool allowEmpty) =>
        new HotkeyRecorder(_p, current, apply, allowEmpty, TextButton).View;

    private void AboutPage(StackPanel page)
    {
        page.Children.Add(Group(AppInfo.Name));
        page.Children.Add(Card(
            Row(() => Fl(Icons.About), AppInfo.Label.Length == 0 ? $"{AppInfo.Name} {AppInfo.Version}" : $"{AppInfo.Name} {AppInfo.Version} ({AppInfo.Label})", $"{AppInfo.Description}\n{AppInfo.Copyright}", null),
            Row(() => Fl(Icons.Keyboard), "Keyboard shortcuts", "Every shortcut on one page", () => TextButton("Show", () => { _host.ShowResident(); _host.OpenHelp(); })),
            Row(() => Fl(Icons.RestoreDefaults), "Restore default settings", "Undo it from the pad's notice", () => TextButton("Restore", () => _host.ResetSettings()))));
    }

    private void StoragePage(StackPanel page)
    {
        page.Children.Add(Group("Notes folder"));
        Control NotesFolderDetails()
        {
            var details = new StackPanel { Spacing = Space.S };
            details.Children.Add(ReadOnlyPath(_notes.DataFolder));

            if (_pendingNotesFolder is { } target)
            {
                var pending = Controls.UiText.Create($"New location: {target}", _p.Muted, Typography.Small);
                pending.TextWrapping = TextWrapping.Wrap;
                details.Children.Add(pending);
            }

            var error = _notesError ?? (_notesFolderRestartPending ? null : _notes.NotesLocationError);
            if (!string.IsNullOrWhiteSpace(error)) details.Children.Add(InlineNote(error, _p.Error));
            if (!string.IsNullOrWhiteSpace(_notesSuccess)) details.Children.Add(InlineNote(_notesSuccess, _p.Confirm));
            if (!string.IsNullOrWhiteSpace(_notesNotice)) details.Children.Add(InlineNote(_notesNotice, _p.Muted));

            var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.S };
            if (_pendingNotesFolder is { } destination)
            {
                // The pending folder action: Cancel, then the accent action button at the right edge.
                actions.HorizontalAlignment = HorizontalAlignment.Right;
                actions.Children.Add(TextButton("Cancel", () => { _pendingNotesFolder = null; _notesError = null; _notesNotice = null; _notesFolderRestartPending = false; Refresh(); }));
                var unavailable = _notes.NotesLocationError is not null;
                actions.Children.Add(TextButton(unavailable ? "Use this folder" : "Migrate notes",
                    () => { if (unavailable) UseFolder(destination); else MoveNotes(destination); }, primary: true));
            }
            else
            {
                if (_notes.NotesLocationError is null) actions.Children.Add(TextButton("Open", OpenNotesFolder));
                actions.Children.Add(TextButton(_notes.NotesLocationError is null ? "Change location…" : "Choose folder", ChooseNotesFolder));
            }
            details.Children.Add(actions);
            return details;
        }

        page.Children.Add(Card(Row(() => Fl(Icons.NotesFolder), "Notes folder", "Your notes are plain files here, saved as you type.", null),
            SubRow(null, NotesFolderDetails, wide: true, searchTag: "sub Notes folder location and move notes")));

        page.Children.Add(Group("Other locations"));
        NotesLocation.EnsureRecovered(_notes.DataFolder);
        var recovered = Path.Combine(_notes.DataFolder, "recovered");
        int? recoveredCount = null;
        string? recoveredDescription = null;
        string RecoveryDescription()
        {
            recoveredCount ??= RecoveredFileCount(recovered);
            return recoveredDescription ??= $"{recovered}\n{(recoveredCount is null ? "Unavailable" : recoveredCount == 0 ? "Empty" : $"{recoveredCount} {(recoveredCount == 1 ? "file" : "files")}")}\nNote files the app couldn't place. Open them in any text editor.";
        }
        bool RecoveryDescriptionMatches(string query)
        {
            const string suffix = "\nNote files the app couldn't place. Open them in any text editor.";
            if (recovered.Contains(query, StringComparison.OrdinalIgnoreCase) || suffix.Contains(query, StringComparison.OrdinalIgnoreCase)) return true;
            if (query.Contains('\n') || query.Any(char.IsDigit)
                || "Unavailable".Contains(query, StringComparison.OrdinalIgnoreCase)
                || "Empty".Contains(query, StringComparison.OrdinalIgnoreCase))
                return RecoveryDescription().Contains(query, StringComparison.OrdinalIgnoreCase);
            return false;
        }
        page.Children.Add(Card(
            Row(() => Fl(Icons.RecoveredNotes), "Recovered notes", null,
                () => TextButton("Open", () => OpenFolder(recovered)),
                RecoveryDescription, RecoveryDescriptionMatches),
            Row(() => Fl(Icons.AppData), "App data", $"{_notes.AppHome}\nLog file and the pointer to your notes folder.",
                () => TextButton("Open", () => OpenFolder(_notes.AppHome)))));
    }

    private Control InlineNote(string text, Color color)
    {
        var label = new TextBlock { Text = text, FontSize = Typography.Small, Foreground = new SolidColorBrush(color), TextWrapping = TextWrapping.Wrap };
        return label;
    }

    private async void ChooseNotesFolder()
    {
        try
        {
            var selected = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = "Choose notes folder", AllowMultiple = false });
            var folder = selected.FirstOrDefault()?.Path.LocalPath;
            if (string.IsNullOrWhiteSpace(folder)) return;
            folder = Path.GetFullPath(folder);
            if (SamePath(folder, _notes.DataFolder)) return;
            _pendingNotesFolder = folder;
            _notesError = null;
            _notesSuccess = null;
            _notesNotice = null;
            _notesFolderRestartPending = false;
            Refresh();
        }
        catch (Exception ex) { _notesError = "Couldn't choose a notes folder · " + ex.Message; Refresh(); }
    }

    private void MoveNotes(string target)
    {
        _host.Save();
        if (_notes.Store.LastError is { } saveError)
        {
            _notesError = "Couldn't save notes · " + saveError;
            Refresh();
            return;
        }

        if (!_notes.MoveNotes(target, out var message, out var result))
        {
            _notesError = message;
            _notesNotice = null;
            Refresh();
            return;
        }

        _pendingNotesFolder = null;
        _notesError = null;
        _notesSuccess = result!.OldCopy!.Message(result.FileCount);
        _notesNotice = _notes.NotesLocationError;
        Refresh();
    }

    private void UseFolder(string target)
    {
        if (_notes.UseFolderOnNextStart(target, out var message))
        {
            _notesError = null;
            _notesSuccess = message;
            _notesNotice = null;
            _notesFolderRestartPending = true;
        }
        else
        {
            _notesError = message;
            _notesSuccess = null;
            _notesNotice = null;
            _notesFolderRestartPending = false;
        }

        _pendingNotesFolder = null;
        Refresh();
    }

    private static int? RecoveredFileCount(string folder)
    {
        try { return Directory.Exists(folder) ? Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Count() : 0; }
        catch { return null; }
    }

    private static bool SamePath(string left, string right) => string.Equals(
        Path.GetFullPath(left).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
        Path.GetFullPath(right).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
        StringComparison.OrdinalIgnoreCase);

    private static bool IsSameOrNestedPath(string parent, string candidate)
    {
        try
        {
            parent = Path.GetFullPath(parent).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            candidate = Path.GetFullPath(candidate).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return string.Equals(parent, candidate, StringComparison.OrdinalIgnoreCase)
                || candidate.StartsWith(parent + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        }
        catch { return false; }
    }

    private void OpenNotesFolder() => OpenFolder(_notes.DataFolder);

    private void OpenFolder(string path)
    {
        try
        {
            if (!Directory.Exists(path)) { _host.Toast($"Folder is unavailable · {path}"); return; }
            DesktopPlatform.OpenFolder(path);
        }
        catch (Exception ex) { _host.Toast("Couldn't open folder · " + ex.Message); }
    }

    /// <summary>The one preview, moved to whichever page shows it, so its trace and scroll survive tab changes.</summary>
    private Control Preview(bool feel)
    {
        if (_preview.Parent is Panel old) old.Children.Remove(_preview);
        _preview.UseSamples(feel);
        return _preview;
    }

    private static string Label(string paper) => paper switch { "lined" => "Lined", "dotted" => "Dotted", "grid" => "Grid", "biggrid" => "Large grid", _ => "Blank" };

    private static double Num(string v) => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture);

    private static string Closest(double value, params double[] options) =>
        options.MinBy(o => Math.Abs(o - value)).ToString(System.Globalization.CultureInfo.InvariantCulture);

}
