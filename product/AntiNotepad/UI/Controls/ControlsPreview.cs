// Dev-slot gallery for comparing the control library with the approved Control Lab.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Buttons;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Dialogs;
using AntiNotepad.UI.Controls.Lists;
using AntiNotepad.UI.Controls.Menus;
using AntiNotepad.UI.Controls.Toggles;
using AntiNotepad.UI.Controls.Status;
using AntiNotepad.UI.Controls.Settings;
using AntiNotepad.UI.Controls.Navigation;
using AntiNotepad.UI.Motion;

namespace AntiNotepad.UI.Controls;

/// <summary>Opens a dev-only gallery with representative control states for lab comparison.</summary>
internal static class ControlsPreview
{
    private static bool IsDevSlot => AppInfo.IsDevBuild && AppInfo.ActiveSlotName is not null;

    internal static bool AvailableForTesting { get; set; }

    /// <summary>Whether Settings may show the gallery in this isolated dev-slot process.</summary>
    public static bool IsAvailable => IsDevSlot || AvailableForTesting;

    /// <summary>Shows a scrollable control-state gallery owned by the current Settings window.</summary>
    public static void Show(Window owner, Palette p)
    {
        if (!IsDevSlot) return;

        var root = new Grid();
        var content = new StackPanel { Spacing = Space.L, Margin = new Thickness(Space.L) };
        content.Children.Add(Heading("Toggles and inputs", p, Typography.PanelTitle));
        content.Children.Add(Description("Each state is a separate live control. Disabled rows sit beside enabled examples for direct comparison.", p));
        AddGroup(content, p, "Toggle", ["Rest", "On", "Hover", "Pressed", "Focus", "Disabled", "Disabled-on"], state =>
            new UiToggle(p, new UiToggleSpec { Name = "Preview toggle", Value = state is "On" or "Disabled-on", Changed = _ => { } }).Also(state));
        AddGroup(content, p, "Segmented control", ["Rest", "On", "Hover", "Pressed", "Focus", "Disabled", "Disabled-on"], state =>
            new SegmentedControl(p, new SegmentedSpec { Options = ["One", "Two", "Three"], Selected = state == "On" || state == "Disabled-on" ? 0 : 1, Changed = _ => { } }).Also(state));
        AddGroup(content, p, "Chip group", ["Rest", "On", "Hover", "Pressed", "Focus", "Disabled", "Disabled-on"], state =>
            new ChipGroup(p, new ChipSpec { Options = ["Alpha", "Beta", "Gamma"], Selected = state == "On" || state == "Disabled-on" ? [true, false, true] : [false, true, false], Changed = (_, _) => { } }).Also(state));
        AddGroup(content, p, "Text field", ["Placeholder", "Hover", "Focus", "Typing", "Clear hover", "Clear pressed", "Error", "Disabled"], state =>
            new TextField(p, new TextFieldSpec(Text: "Example", Placeholder: "Type here", Search: true, ClearButton: true, Name: "Preview text field")) { HorizontalAlignment = HorizontalAlignment.Left }.Also(state));
        AddGroup(content, p, "Read-only path", ["Rest", "Hover", "Disabled"], state =>
            new TextField(p, new TextFieldSpec(Text: @"C:\Users\Example\Notes", ReadOnly: true, Name: "Preview read-only path")).Also(state));
        AddGroup(content, p, "Number field", ["Rest", "Hover", "Focus", "Invalid", "Pressed (stepper)", "At min", "At max", "Disabled"], state =>
            new NumberField(p, new NumberSpec(Min: 0, Max: 100, Step: 5, Value: 45)).Also(state));
        AddGroup(content, p, "Slider", ["Rest", "Hover", "Focus", "Pressed/Dragging", "At min", "At max", "Disabled"], state =>
            new SliderField(p, new SliderSpec(Min: 0, Max: 100, Step: 5, Value: 45, Ticks: true)).Also(state));
        AddGroup(content, p, "Slider without ticks", ["Rest", "Hover", "Focus", "Pressed/Dragging", "At min", "At max", "Disabled"], state =>
            new SliderField(p, new SliderSpec(Min: 0, Max: 100, Step: 5, Value: 45, Ticks: false)).Also(state));

        content.Children.Add(Heading("Lists and menus", p, Typography.PanelTitle));
        AddGroup(content, p, "Choice field", ["Rest", "Hover", "Focus", "Open", "Disabled"], state =>
            new ChoiceField(p, new ChoiceSpec
            {
                Options = [new("one", "Option one"), new("two", "Option two"), new("three", "Option three")],
                SelectedValue = "two",
                Name = "Preview choice",
            }).Also(state));
        AddGroup(content, p, "List row", ["Rest", "Selected", "Hover", "Selected hover", "Pressed", "Selected pressed", "Keyboard highlighted", "Disabled"], state =>
            new ListRow(p, new ListRowSpec { Label = "Option one", Icon = Icons.List }).Also(state));
        var menu = MenuStyle.CreateFlyout(p,
        [
            new("Delete", "Delete", Icons.Delete),
            new("Cut", "Ctrl+X", Icons.Cut),
            new("Copy", "Ctrl+C", Icons.Copy),
            new("Paste", "Ctrl+V", Icons.Paste),
            MenuSpec.Separator,
            new("Convert to list", Children: [new("Bullet list"), new("Checklist"), new("Numbered list")]),
            new("Disabled command", Enabled: false),
        ], actionRow: true, coloredIcons: true, configurePopup: null);
        var openMenu = UiButton.Create(new ButtonSpec
        {
            Kind = ButtonKind.Text,
            Label = "Open sample menu",
            Name = "Open sample menu",
            Width = MenuTokens.HeroColumnsMinWidth,
        }, p);
        openMenu.Click += (_, _) => menu.ShowAt(openMenu);
        var menuCard = new StackPanel { Spacing = Space.S, Margin = new Thickness(0, Space.S) };
        menuCard.Children.Add(Heading("Menu flyout", p, Typography.BodyEmphasis));
        menuCard.Children.Add(Description("Open the native flyout to compare rows, hero cells, a disabled item, and a submenu.", p));
        menuCard.Children.Add(openMenu);
        content.Children.Add(new Border
        {
            Padding = new Thickness(Space.M),
            CornerRadius = new CornerRadius(Shape.Card),
            Background = new SolidColorBrush(p.Surface),
            Child = menuCard,
        });

        content.Children.Add(Heading("Status", p, Typography.PanelTitle));
        foreach (var color in Enum.GetValues<BadgeColor>())
        {
            var badges = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.M };
            badges.Children.Add(new Badge(p, BadgeSpec.Dot(color)));
            badges.Children.Add(new Badge(p, BadgeSpec.CountBadge(color, 3)));
            badges.Children.Add(new Badge(p, BadgeSpec.LabelBadge(color, color.ToString())));
            content.Children.Add(badges);
        }
        var countBadge = new Badge(p, BadgeSpec.CountBadge(BadgeColor.Error, 1));
        var minus = UiButton.Create(new ButtonSpec { Kind = ButtonKind.Text, Label = "-", Name = "Decrease count" }, p);
        var plus = UiButton.Create(new ButtonSpec { Kind = ButtonKind.Text, Label = "+", Name = "Increase count" }, p);
        minus.Click += (_, _) => countBadge.SetCount(countBadge.Count - 1);
        plus.Click += (_, _) => countBadge.SetCount(countBadge.Count + 1);
        content.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.S, Children = { minus, countBadge, plus } });
        var bar = new UiProgressBar(p); bar.SetValue(.5);
        var moving = new UiProgressBar(p); moving.SetIndeterminate(true);
        var ring = new ProgressRing(p); ring.SetIndeterminate(true);
        var tone = UiButton.Create(new ButtonSpec { Kind = ButtonKind.Text, Label = "Change progress tone", Name = "Change progress tone" }, p);
        var toneIndex = 0;
        tone.Click += (_, _) => { toneIndex = (toneIndex + 1) % 4; bar.SetTone((ProgressTone)toneIndex); moving.SetTone((ProgressTone)toneIndex); ring.SetTone((ProgressTone)toneIndex); };
        content.Children.Add(bar); content.Children.Add(moving); content.Children.Add(ring); content.Children.Add(tone);

        content.Children.Add(Heading("Dialogs and Toasts", p, Typography.PanelTitle));
        var dialogButton = UiButton.Create(new ButtonSpec { Kind = ButtonKind.Text, Label = "Open dialog", Name = "Open dialog", Width = MenuTokens.HeroColumnsMinWidth }, p);
        dialogButton.Click += (_, _) => Dialog.Show(root, p, new DialogSpec("Example dialog", "This is a modal dialog.", "Continue", "Cancel"), null, dialogButton);
        content.Children.Add(dialogButton);
        foreach (var kind in Enum.GetValues<ToastKind>())
        {
            var button = UiButton.Create(new ButtonSpec { Kind = ButtonKind.Text, Label = kind.ToString(), Name = $"Show {kind} toast", Width = MenuTokens.HeroColumnsMinWidth }, p);
            button.Click += (_, _) => Toast.Show(root, p, new ToastSpec($"{kind} message", kind, Action: kind == ToastKind.Info ? "Undo" : null, Persistent: kind == ToastKind.Error));
            content.Children.Add(button);
        }

        content.Children.Add(Heading("Settings", p, Typography.PanelTitle));
        SettingsTile? blank = null;
        SettingsTile? dotted = null;
        void PickTile(bool chooseDotted)
        {
            blank!.SetSelected(!chooseDotted, animate: true);
            dotted!.SetSelected(chooseDotted, animate: true);
        }
        blank = new SettingsTile(p, new SettingsTileSpec(
            new Border { Height = ChromeTokens.Size.PatternPictureHeight, Background = new SolidColorBrush(p.Surface) },
            "Blank", true, () => PickTile(false), 72));
        dotted = new SettingsTile(p, new SettingsTileSpec(
            new Border { Height = ChromeTokens.Size.PatternPictureHeight, Background = new SolidColorBrush(p.Canvas) },
            "Dotted", false, () => PickTile(true), 72));
        var tileChoices = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.M, HorizontalAlignment = HorizontalAlignment.Left };
        tileChoices.Children.Add(blank);
        tileChoices.Children.Add(dotted);
        content.Children.Add(SettingsGroup.Make(p, tileChoices));
        var sidebar = new SettingsSidebar(p, ["General", "Appearance", "Advanced"], [Icons.List, Icons.List, Icons.List]);
        var compact = new CheckBox { Content = "Compact sidebar" };
        compact.IsCheckedChanged += (_, _) => sidebar.Compact = compact.IsChecked == true;
        content.Children.Add(compact); content.Children.Add(sidebar);
        var pageHost = new Border { Child = Description("First page", p) };
        var tabs = new TabBar(p, [new("First", Icons.List), new("Disabled", Icons.List, false), new("Second", Icons.List)]);
        tabs.Changed += index => PageTransition.Show(pageHost, Description(index == 0 ? "First page" : "Second page", p));
        content.Children.Add(tabs); content.Children.Add(pageHost);
        var columns = new SettingsColumns();
        columns.Children.Add(SettingsGroup.Make(p, new SettingsItem(p, new SettingsItemSpec { Title = "Column one" })));
        columns.Children.Add(SettingsGroup.Make(p, new SettingsItem(p, new SettingsItemSpec { Title = "Column two" })));
        content.Children.Add(columns);

        content.Children.Add(SettingsHeader.Make(p, "Panel title", () => { }));
        content.Children.Add(SettingsSection.Make(p, "Section"));
        content.Children.Add(SettingsGroup.Make(p,
            new SettingsItem(p, new SettingsItemSpec { Title = "Plain", Description = "A setting", Trailing = new TextBlock { Text = "Control" } }),
            new SettingsItem(p, new SettingsItemSpec { Title = "Navigate", Kind = SettingsItemKind.Navigate, Value = "Value" }),
            new SettingsItem(p, new SettingsItemSpec { Title = "Expand", Kind = SettingsItemKind.Expand }),
            new SettingsExpander(p, new SettingsItemSpec { Title = "Closed" }, false, new SettingsSubItem(p, "Nested", new TextBlock { Text = "Value" })),
            new SettingsExpander(p, new SettingsItemSpec { Title = "Open" }, true, new SettingsSubItem(p, "Nested", new TextBlock { Text = "Value" })),
            new SettingsItem(p, new SettingsItemSpec { Title = "Disabled", Kind = SettingsItemKind.Navigate, Disabled = true })));
        var window = new Window
        {
            Title = "Control Lab Preview",
            Width = ChromeTokens.Size.SettingsWindowWidth,
            Height = ChromeTokens.Size.SettingsWindowHeight,
            MinWidth = ChromeTokens.Size.SettingsWindowMinWidth,
            MinHeight = ChromeTokens.Size.SettingsWindowMinHeight,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = new SolidColorBrush(p.Canvas),
            RequestedThemeVariant = p.Dark ? Avalonia.Styling.ThemeVariant.Dark : Avalonia.Styling.ThemeVariant.Light,
            Content = root,
        };
        root.Children.Add(new ScrollViewer { Content = content, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled });
        window.Show(owner);
    }

    /// <summary>Adds labeled rows of equivalent control instances in the requested states.</summary>
    private static void AddGroup(StackPanel host, Palette p, string name, string[] states, Func<string, Control> build)
    {
        var card = new StackPanel { Spacing = Space.S, Margin = new Thickness(0, Space.S) };
        card.Children.Add(Heading(name, p, Typography.BodyEmphasis));
        foreach (var state in states)
        {
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions($"{FieldTokens.RailWidth},*"), MinHeight = FieldTokens.RailHeight, VerticalAlignment = VerticalAlignment.Center };
            var label = Description(state, p);
            label.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(label);
            var control = build(state);
            control.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(control, 1);
            row.Children.Add(control);
            card.Children.Add(row);
        }
        host.Children.Add(new Border
        {
            Padding = new Thickness(Space.M),
            CornerRadius = new CornerRadius(Shape.Card),
            Background = new SolidColorBrush(p.Surface),
            Child = card,
        });
    }

    /// <summary>Creates a palette-aware gallery heading.</summary>
    private static TextBlock Heading(string text, Palette p, double size) => new()
    {
        Text = text,
        FontSize = size,
        FontWeight = Typography.Strong,
        Foreground = new SolidColorBrush(p.Ink),
    };

    /// <summary>Creates secondary gallery copy.</summary>
    private static TextBlock Description(string text, Palette p) => new()
    {
        Text = text,
        FontSize = Typography.Small,
        Foreground = new SolidColorBrush(p.Muted),
    };
}

/// <summary>Sets a preview state before returning the constructed control.</summary>
internal static class ControlsPreviewState
{
    public static T Also<T>(this T control, string state) where T : Control
    {
        switch (control)
        {
            case UiToggle toggle: toggle.ForcePreview(state); break;
            case SegmentedControl segment: segment.ForcePreview(state); break;
            case ChipGroup chips: chips.ForcePreview(state); break;
            case TextField text: text.ForcePreview(state); break;
            case NumberField number: number.ForcePreview(state); break;
            case SliderField slider: slider.ForcePreview(state); break;
            case ChoiceField choice: choice.ForcePreview(state); break;
            case ListRow listRow: listRow.ForcePreview(state); break;
        }
        return control;
    }
}

