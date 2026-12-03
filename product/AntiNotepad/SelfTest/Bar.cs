// Capability checks for bottom-bar decisions and settings compatibility.
using System.Text.Json;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Avalonia.Media;
using Avalonia.VisualTree;
using AntiNotepad.Motion;
using AntiNotepad.Model;
using AntiNotepad.Theme;
using AntiNotepad.UI;
using AntiNotepad.UI.Controls;
using AntiNotepad.UI.Controls.Buttons;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks bar decisions, registered item order, actions, and basic settings compatibility.</summary>
    private static bool BarChecks(out string report)
    {
        var stack = PadBar.DecideBar(BarContextForTest(0, true, true, false, 2, false));
        var slot = PadBar.DecideBar(BarContextForTest(3, true, true, true, 2, false));
        var blank = PadBar.DecideBar(BarContextForTest(0, true, true, true, 1, true));
        var hidden = PadBar.DecideBar(BarContextForTest(0, false, false, false, 2, false));
        var settings = JsonSerializer.Deserialize<Settings>("{}")!;
        settings.ShowDeleteButton = false;
        settings.SlotDots = "quiet";
        var round = JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(settings))!;
        var iconButton = UiButton.Icon(Icons.Delete, "Delete", Palette.All[0], () => { }, hoverColor: Palette.All[0].Error);
        var face = (Avalonia.Controls.Border)iconButton.Content!;
        var enabledOpacity = face.Opacity * ((GlyphIcon)face.Child!).Opacity;
        iconButton.IsEnabled = false;
        var disabledOpacity = face.Opacity * ((GlyphIcon)face.Child!).Opacity;
        iconButton.IsEnabled = true;
        var restoredOpacity = face.Opacity * ((GlyphIcon)face.Child!).Opacity;
        var clicks = 0;
        var actions = new BarActions(() => clicks++, () => { }, () => { }, () => { }, () => { }, _ => { });
        var titleCalls = 0;
        var slots = Enumerable.Range(1, 9).Select(i => new BarSlotContext(i == 9, () => { titleCalls++; return $"Title {i}"; })).ToArray();
        var stackContext = BarContextForTest(0, true, true, false, 2, false) with { Slots = slots };
        var lazyBar = new PadBar(BarPane.Left, stackContext, actions);
        lazyBar.Rebuild(stackContext, actions);
        var stackTitlesLazy = titleCalls == 0;
        lazyBar.Update(stackContext with { ViewKind = BarViewKind.Slot, ViewSlot = 1 }, actions);
        var dots = ((StackPanel)((StackPanel)lazyBar.Pager.Child!).Children[0]).Children;
        var slotTitles = titleCalls == 8 && Enumerable.Range(1, 9).All(i =>
            TipMainText(dots[i - 1]) == $"Slot {i} · {(i == 9 ? "empty" : $"Title {i}")}");
        var first = new PadBar(BarPane.Left, BarContextForTest(0, true, true, false, 2, false), actions);
        var firstHost = new Grid();
        firstHost.Children.Add(first.Root);
        var second = new PadBar(BarPane.Right, BarContextForTest(0, true, true, false, 2, false), actions);
        var secondHost = new Grid();
        secondHost.Children.Add(second.Root);
        var before = new Border();
        var slotOnly = new Border();
        first.RegisterItem(new("test-before", BarItemContainer.Left, -1, before));
        first.RegisterItem(new("test-slot-only", BarItemContainer.Left, 2, slotOnly,
            static context => context.ViewKind == BarViewKind.Slot,
            static context => !context.IsBlank));
        var leftRow = (StackPanel)first.Containers[0].Child!;
        var orderedIds = first.Items.Where(item => item.Container == BarItemContainer.Left).Select(item => item.Id)
            .SequenceEqual(["test-before", "delete", "test-slot-only"]);
        var orderedControls = ReferenceEquals(leftRow.Children[0], before)
            && ReferenceEquals(leftRow.Children[1], first.Items.Single(item => item.Id == "delete").Control)
            && ReferenceEquals(leftRow.Children[2], slotOnly);
        var deleteButton = (Button)first.Items.Single(item => item.Id == "delete").Control;
        deleteButton.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        var initiallyHidden = !slotOnly.IsVisible;
        first.Update(BarContextForTest(2, true, true, false, 2, false), actions);
        var shownForSlot = slotOnly.IsVisible;
        var twoBarsParented = ReferenceEquals(first.Root.Parent, firstHost)
            && ReferenceEquals(second.Root.Parent, secondHost)
            && first.Pane == BarPane.Left && second.Pane == BarPane.Right;
        var floatLayout = FloatBarLayoutChecks(actions, out var floatReport);
        var nonFloatLayout = NonFloatBarLayoutChecks(actions);
        var pagerMorph = PagerMorphChecks(actions, out var morphReport);
        var buttonWash = ButtonWashChecks();
        var uiButtons = UiButtonChecks();
        var ok = floatLayout && nonFloatLayout && pagerMorph && buttonWash && uiButtons && enabledOpacity == 1 && disabledOpacity == Paint.DisabledIcon && restoredOpacity == enabledOpacity
            && !stack.Slots && stack.ShowNew && stack.NewEnabled && stack.DeleteEnabled
            && slot.Slots && !slot.ShowNew && !slot.DeleteEnabled && slot.DeleteName == "Clear slot 3"
            && !blank.DeleteEnabled && !blank.NewEnabled && !hidden.ShowDelete && !hidden.ShowNew
            && orderedIds && orderedControls && initiallyHidden && shownForSlot && twoBarsParented && clicks == 1 && stackTitlesLazy && slotTitles
            && !round.ShowDeleteButton && round.ShowNewNoteButton && round.SlotDots == "quiet"
            && JsonSerializer.Deserialize<Settings>("{}")!.ShowDeleteButton
            && PadWindow.CanDeleteAt(1000, 1500) && !PadWindow.CanDeleteAt(1000, 1499)
            && PadWindow.SwapTarget(3, [false, true]) == 3 && PadWindow.SwapTarget(0, [false, true]) == 2
            && PadWindow.SwapTarget(0, [false, false]) == 1
            && PadWindow.SwapTarget(1, [true, true], 1) == 2
            && ChromeTokens.PagerCountButtonHeight == ButtonTokens.Target && ChromeTokens.PagerDotButtonHeight == ButtonTokens.Target
            && ChromeTokens.BarCornerSize == ChromeTokens.PillHeight
            && ShortcutMap.Definitions.Any(d => d.Id == "swap-view" && d.DefaultKey == "");
        report = ok ? "bar decisions and settings" : $"float={floatLayout} ({floatReport}), non-float={nonFloatLayout}, morph={pagerMorph} ({morphReport}), wash={buttonWash}, buttons={uiButtons}, enabled={enabledOpacity}, disabled={disabledOpacity}, restored={restoredOpacity}";
        return ok;
    }

    /// <summary>Checks the button specification's toggle, disabled state and token values.</summary>
    private static bool UiButtonChecks()
    {
        var palette = Palette.All[0];
        var button = UiButton.Create(new ButtonSpec { Icon = Icons.KeepOnTop, Name = "Pin", Click = () => { }, Toggled = true, ToggledIcon = Icons.KeepOnTopFilled }, palette);
        var face = (Border)button.Content!;
        var toggled = face.Child is Panel panel && panel.Children.Count == 2;
        button.IsEnabled = false;
        var disabled = face.Opacity == Paint.DisabledIcon && !button.Focusable && face.Child is Panel disabledPanel
            && disabledPanel.Children.OfType<GlyphIcon>().All(icon => icon.Opacity == 1);
        var custom = new SolidColorBrush(palette.Accent);
        face.Background = custom;
        var calls = 0;
        var text = UiButton.Create(new ButtonSpec { Kind = ButtonKind.Text, Label = "Retry", Color = palette.Accent, Name = "Retry", Click = () => calls++ }, palette);
        var count = UiButton.Create(new ButtonSpec { Kind = ButtonKind.Count, Label = "2 / 12", Count = 12, Name = "Note 2 of 12", Click = () => calls++ }, palette);
        var dot = UiButton.Create(new ButtonSpec { Kind = ButtonKind.Dot, Selected = true, Color = palette.Accent, FilledColor = palette.Muted, EmptyColor = palette.Faint, Name = "Slot 1", Click = () => calls++ }, palette);
        var emptyDot = UiButton.Create(new ButtonSpec { Kind = ButtonKind.Dot, Color = palette.Accent, FilledColor = palette.Muted, EmptyColor = palette.Faint }, palette);
        var filledDot = UiButton.Create(new ButtonSpec { Kind = ButtonKind.Dot, Filled = true, Color = palette.Accent, FilledColor = palette.Muted, EmptyColor = palette.Faint }, palette);
        foreach (var variant in new[] { text, count, dot }) variant.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        var countLabel = (TextBlock)((Border)count.Content!).Child!;
        var dotMark = (Border)((Border)dot.Content!).Child!;
        var emptyMark = (Border)((Border)emptyDot.Content!).Child!;
        var filledMark = (Border)((Border)filledDot.Content!).Child!;
        var nonPin = UiButton.Icon(Icons.Delete, "Delete", palette, () => { }, filled: true);
        var variants = ((Border)text.Content!).Child is TextBlock textLabel && textLabel.Text == "Retry"
            && Avalonia.Automation.AutomationProperties.GetName(text) == "Retry"
            && countLabel.Text == "2 / 12" && countLabel.FontSize == 12 && countLabel.FontFeatures?.Count == 1
            && count.Width == 60 && count.Height == 32 && Avalonia.Automation.AutomationProperties.GetName(count) == "Note 2 of 12"
            && dot.Width == 24 && dot.Height == 32 && dotMark.Width == 16 && dotMark.Height == 8
            && dotMark.CornerRadius.TopLeft == 4 && dotMark.BorderThickness.Left == 0
            && emptyMark.Width == 8 && emptyMark.BorderThickness.Left == 1 && ReferenceEquals(emptyMark.Background, Brushes.Transparent)
            && filledMark.BorderThickness.Left == 0 && filledMark.Background is SolidColorBrush fill && fill.Color == palette.Muted
            && Avalonia.Automation.AutomationProperties.GetName(dot) == "Slot 1" && calls == 3
            && ((Border)nonPin.Content!).Child is GlyphIcon;
        return variants && toggled && disabled && ReferenceEquals(face.Background, custom) && ButtonTokens.Target == 32
            && ButtonTokens.IconRadius == 4 && ButtonTokens.IconSize == 20 && ButtonTokens.PlainRadius == 4 && TimingTokens.TooltipDelayMs == 450
            && TimingTokens.ToastBriefMs == 1300 && TimingTokens.ToastDefaultMs == 2400 && TimingTokens.ToastActionMs == 7000
            && typeof(ButtonTokens).GetField("TooltipDelayMs") is null && MotionTokens.HoverWash == 83
            && ButtonTokens.SaveRetryWidth == 88 && ButtonTokens.SaveQuitWidth == 104;
    }

    /// <summary>Checks floating group order and measured gaps for each side-item combination.</summary>
    private static bool FloatBarLayoutChecks(BarActions actions, out string report)
    {
        report = "layout checks passed";
        var savedBox = ButtonTokens.Box;
        var savedReduced = Anim.Reduced;
        try
        {
            Anim.Reduced = true;
            foreach (var size in new[] { ButtonTokens.Target, ButtonTokens.LargeTarget })
            {
                ButtonTokens.Box = size;
                var combinations = from slot in new[] { 0, 1 } from showDelete in new[] { false, true } from showNew in new[] { false, true } select (slot, showDelete, showNew);
                foreach (var (slot, showDelete, showNew) in combinations)
                {
                    var context = BarContextForTest(slot, showDelete, showNew, true, 1, true) with { Style = BarStyle.Float };
                    var bar = new PadBar(BarPane.Left, context, actions);
                    var root = (Border)bar.Root;
                    root.Measure(new Avalonia.Size(double.PositiveInfinity, double.PositiveInfinity));
                    root.Arrange(new Avalonia.Rect(root.DesiredSize));
                    var grid = (Grid)root.Child!;
                    var children = grid.Children.Where(child => child.IsVisible && child.Bounds.Width > 0).ToArray();
                    var expected = new List<Control>();
                    if (showDelete) { expected.Add(bar.Containers[0]); expected.Add(grid.Children[1]); }
                    expected.Add(bar.Containers[1]);
                    if (showNew && slot == 0) { expected.Add(grid.Children[3]); expected.Add(bar.Containers[2]); }
                    if (!children.SequenceEqual(expected)) { report = $"group order slot={slot} delete={showDelete} new={showNew}"; return false; }
                    foreach (var separator in children.OfType<Border>().Where(child => ReferenceEquals(child, grid.Children[1]) || ReferenceEquals(child, grid.Children[3])))
                        if (separator.Width != ChromeTokens.PagerSeparatorWidth || separator.Margin != new Avalonia.Thickness(ChromeTokens.FloatBarGap, 0)) { report = "separator size or gap"; return false; }
                    var pager = (StackPanel)bar.Pager.Child!;
                    if (pager.Spacing != ChromeTokens.FloatBarGap || (slot == 0 ? pager.Children.Count != 3 : ((StackPanel)pager.Children[0]).Children.Count != 9)) { report = $"pager shape slot={slot} spacing={pager.Spacing}"; return false; }
                    if (bar.Root.HorizontalAlignment != Avalonia.Layout.HorizontalAlignment.Center || root.Padding != new Avalonia.Thickness(ChromeTokens.FloatBarGap)) { report = "pill alignment or padding"; return false; }
                    if (bar.Pager.Child is not null && slot == 0)
                    {
                        var stackButtons = pager.Children.OfType<Button>().ToArray();
                        if (stackButtons.Length != 3 || stackButtons.Any(button => !button.Classes.Contains("ui-button"))) { report = "stack pager is not three UiButtons"; return false; }
                        var iconButtons = stackButtons.Where(button => button.GetLogicalDescendants().OfType<GlyphIcon>().Any()).ToArray();
                        var glyph = iconButtons.SelectMany(button => button.GetLogicalDescendants().OfType<GlyphIcon>()).FirstOrDefault();
                        glyph?.Measure(new Avalonia.Size(double.PositiveInfinity, double.PositiveInfinity));
                        if (iconButtons.Any(button => button.Width != size || button.Height != size)
                            || glyph is null || glyph.DesiredSize != new Avalonia.Size(ButtonTokens.IconSize + ChromeTokens.GlyphIconBoxExtra, ButtonTokens.IconSize + ChromeTokens.GlyphIconBoxExtra))
                        { report = $"stack pager hit box or glyph size at {size}: button={iconButtons.FirstOrDefault()?.Width}x{iconButtons.FirstOrDefault()?.Height}, glyph={glyph?.DesiredSize}"; return false; }
                        if (stackButtons.Single(button => button.GetLogicalDescendants().OfType<TextBlock>().Any()).Height != size) { report = $"count hit box at {size}"; return false; }
                    }
                    var delete = (Button)bar.Items.Single(item => item.Id == "delete").Control;
                    var create = (Button)bar.Items.Single(item => item.Id == "new-note").Control;
                    if (delete.Width != size || delete.Height != size || !delete.Classes.Contains("ui-button")
                        || create.Width != size || create.Height != size || !create.Classes.Contains("ui-button")) { report = $"side action hit box at {size}"; return false; }
                    if (slot != 0 && ((StackPanel)pager.Children[0]).Children.OfType<Button>().Any(child => child.Width != ButtonTokens.DotTargetWidth || child.Height != size || !child.Classes.Contains("ui-button"))) { report = $"dot hit box at {size}"; return false; }
                    if (showDelete && !CheckFloatGaps(bar, grid, root, slot, showNew)) { report = $"item gaps slot={slot} new={showNew}"; return false; }
                }
            }
        }
        finally
        {
            ButtonTokens.Box = savedBox;
            Anim.Reduced = savedReduced;
        }
        var shadow = ChromeTokens.PillShadowReach == ChromeTokens.PillShadowBlur + ChromeTokens.PillShadowOffsetY
            && ChromeTokens.PillShadowReach == 14;
        if (!shadow) report = "pill shadow reach";
        return shadow;
    }

    /// <summary>Checks that Docked and Overlay retain their existing spacing and pill decoration.</summary>
    private static bool NonFloatBarLayoutChecks(BarActions actions)
    {
        var savedBox = ButtonTokens.Box;
        var savedReduced = Anim.Reduced;
        try
        {
            Anim.Reduced = true;
            foreach (var size in new[] { ButtonTokens.Target, ButtonTokens.LargeTarget })
                foreach (var style in new[] { BarStyle.Docked, BarStyle.Overlay })
                {
                    ButtonTokens.Box = size;
                    var context = BarContextForTest(0, true, true, false, 2, false) with { Style = style };
                    var bar = new PadBar(BarPane.Left, context, actions);
                    var root = (Border)bar.Root;
                    var grid = (Grid)root.Child!;
                    var row = (StackPanel)bar.Pager.Child!;
                    var delete = (Button)bar.Items.Single(item => item.Id == "delete").Control;
                    var create = (Button)bar.Items.Single(item => item.Id == "new-note").Control;
                    if (root.HorizontalAlignment != Avalonia.Layout.HorizontalAlignment.Stretch
                        || root.Margin != new Avalonia.Thickness(ChromeTokens.BarEdgeInset, 0, ChromeTokens.BarEdgeInset, ChromeTokens.PillBottomInset)
                        || root.Padding != default || root.Background is not null || root.BorderThickness != default
                        || bar.Pager.Padding != new Avalonia.Thickness(ChromeTokens.PillInset)
                        || row.Spacing != ChromeTokens.PagerRowSpacing
                        || bar.Containers[0].Width != ChromeTokens.BarCornerSize || bar.Containers[2].Width != ChromeTokens.BarCornerSize
                        || grid.Children[1].IsVisible || grid.Children[3].IsVisible
                        || delete.Width != ChromeTokens.BarCornerSize || delete.Height != ChromeTokens.BarCornerSize
                        || create.Width != ChromeTokens.BarCornerSize || create.Height != ChromeTokens.BarCornerSize) return false;
                    var arrows = row.Children.OfType<Button>().Where(button => button.GetLogicalDescendants().OfType<GlyphIcon>().Any()).ToArray();
                    var count = row.Children.OfType<Button>().Single(button => button.GetLogicalDescendants().OfType<TextBlock>().Any());
                    if (arrows.Any(button => button.Width != ButtonTokens.Target || button.Height != ButtonTokens.Target)
                        || count.Height != ButtonTokens.Target) return false;
                    var slotContext = BarContextForTest(1, true, true, false, 2, false) with { Style = style };
                    var slotBar = new PadBar(BarPane.Left, slotContext, actions);
                    var dots = (StackPanel)((StackPanel)slotBar.Pager.Child!).Children[0];
                    if (dots.Children.OfType<Button>().Any(button => button.Width != ButtonTokens.DotTargetWidth || button.Height != ButtonTokens.Target)) return false;
                }
            return true;
        }
        finally
        {
            ButtonTokens.Box = savedBox;
            Anim.Reduced = savedReduced;
        }
    }

    /// <summary>Checks that adjacent Float controls and the pill's inner padding use one shared gap.</summary>
    private static bool CheckFloatGaps(PadBar bar, Grid grid, Border root, int slot, bool showNew)
    {
        var sequence = new List<Control>
        {
            (Button)bar.Items.Single(item => item.Id == "delete").Control,
            (Border)grid.Children[1],
        };
        var pagerRow = (StackPanel)bar.Pager.Child!;
        if (slot == 0) sequence.AddRange(pagerRow.Children.OfType<Control>());
        else sequence.Add(bar.Pager);
        if (showNew && slot == 0)
        {
            sequence.Add((Border)grid.Children[3]);
            sequence.Add((Button)bar.Items.Single(item => item.Id == "new-note").Control);
        }
        if (sequence.Any(control => !control.IsVisible || control.Bounds.Width <= 0)) return false;
        for (var i = 1; i < sequence.Count; i++)
        {
            var left = sequence[i - 1];
            var right = sequence[i];
            if (((Visual)left).TranslatePoint(default, root) is not { } leftPoint || ((Visual)right).TranslatePoint(default, root) is not { } rightPoint
                || Math.Abs(rightPoint.X - leftPoint.X - left.Bounds.Width - ChromeTokens.FloatBarGap) > .01) return false;
        }
        var deletePosition = ((Visual)sequence[0]).TranslatePoint(default, root);
        return root.Padding == new Avalonia.Thickness(ChromeTokens.FloatBarGap)
            && deletePosition is { } point && Math.Abs(point.X - root.BorderThickness.Left - root.Padding.Left) < .01
            && Math.Abs(root.Bounds.Width - root.BorderThickness.Right - root.Padding.Right - ((Visual)sequence[^1]).TranslatePoint(default, root)!.Value.X - sequence[^1].Bounds.Width) < .01;
    }

    /// <summary>Checks centered width and cross-fade motion for both pager and Float pill forms.</summary>
    private static bool PagerMorphChecks(BarActions actions, out string report)
    {
        report = "morph checks passed";
        var savedBox = ButtonTokens.Box;
        var savedReduced = Anim.Reduced;
        var savedDriver = Anim.FrameDriverForTesting;
        try
        {
            ButtonTokens.Box = ButtonTokens.Target;
            Anim.Reduced = false;
            foreach (var style in new[] { BarStyle.Docked, BarStyle.Float })
            {
                var stack = BarContextForTest(0, true, true, false, 2, false) with { Style = style };
                var bar = new PadBar(BarPane.Left, stack, actions);
                var root = (Border)bar.Root;
                void Layout()
                {
                    var availableWidth = style == BarStyle.Float ? double.PositiveInfinity : 2 * ChromeTokens.Size.PadWindowMinWidth;
                    root.Measure(new Avalonia.Size(availableWidth, double.PositiveInfinity));
                    var arrangedWidth = double.IsPositiveInfinity(availableWidth) ? root.DesiredSize.Width : availableWidth;
                    root.Arrange(new Avalonia.Rect(0, 0, arrangedWidth, root.DesiredSize.Height));
                }
                Layout();
                var outgoing = bar.Pager.Child!;
                var outgoingSlots = typeof(PadBar).GetField("_pagerSlots", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(bar);
                var widthControl = style == BarStyle.Float ? (Control)root : bar.Pager;
                var heightBefore = style == BarStyle.Float ? root.Bounds.Height : bar.Pager.Bounds.Height;
                var frames = new List<Action<double>>();
                Anim.FrameDriverForTesting = frames.Add;
                bar.Update(stack with { ViewKind = BarViewKind.Slot, ViewSlot = 1 }, actions);
                var target = bar.PagerMorphTargetWidth;
                var transition = bar.Pager.Child as Grid;
                if (frames.Count == 0 || target is null || transition?.Children.OfType<Border>().Count() != 2
                    || style == BarStyle.Float && bar.Root.HorizontalAlignment != Avalonia.Layout.HorizontalAlignment.Center
                    || style != BarStyle.Float && bar.Pager.HorizontalAlignment != Avalonia.Layout.HorizontalAlignment.Center)
                {
                    var measure = typeof(PadBar).GetMethod("MeasurePillWidth", BindingFlags.Instance | BindingFlags.NonPublic)!;
                    var oldWidth = (double)measure.Invoke(bar, [outgoing, style == BarStyle.Float])!;
                    var newWidth = (double)measure.Invoke(bar, [bar.Pager.Child, style == BarStyle.Float])!;
                    var slots = typeof(PadBar).GetField("_pagerSlots", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(bar);
                    report = $"transition setup for {style}: frames={frames.Count}, target={target}, transition={transition is not null}, slots={outgoingSlots}->{slots}, content={outgoing.GetType().Name}->{bar.Pager.Child?.GetType().Name}, widths={oldWidth}->{newWidth}";
                    return false;
                }
                var start = widthControl.Width;
                var children = transition.Children.OfType<Border>().ToArray();
                frames[^1](.5);
                Layout();
                var middle = widthControl.Width;
                if (!(middle > Math.Min(start, target.Value) && middle < Math.Max(start, target.Value))
                    || children.Any(child => child.Opacity <= 0 || child.Opacity >= 1)
                    || children.Any(child => child.IsHitTestVisible)
                    || (style == BarStyle.Float ? root.Bounds.Height : bar.Pager.Bounds.Height) != heightBefore) { report = $"midpoint {style}: start={start}, middle={middle}, target={target}, height={heightBefore}->{(style == BarStyle.Float ? root.Bounds.Height : bar.Pager.Bounds.Height)}"; return false; }
                frames[^1](1);
                Layout();
                var settled = style == BarStyle.Float ? root.Bounds.Width : bar.Pager.Bounds.Width;
                var pagerParent = bar.Pager.Parent as Control;
                var groups = (Grid)root.Child!;
                if (Math.Abs(settled - target.Value) > .01 || bar.Pager.Child is not StackPanel) { report = $"settled {style}: width={settled}, control={widthControl.Width}, desired={widthControl.DesiredSize.Width}, target={target}, parent={pagerParent?.GetType().Name}/{pagerParent?.Bounds.Width}/{pagerParent?.DesiredSize.Width}, padding={bar.Pager.Padding}, border={bar.Pager.BorderThickness}, content={bar.Pager.Child?.DesiredSize.Width}, root={root.Bounds.Width}/{root.DesiredSize.Width}, groups={groups.Bounds.Width}/{groups.DesiredSize.Width}, child={bar.Pager.Child?.GetType().Name}"; return false; }

                Anim.Reduced = true;
                var reducedBar = new PadBar(BarPane.Left, stack, actions);
                reducedBar.Update(stack with { ViewKind = BarViewKind.Slot, ViewSlot = 1 }, actions);
                if (reducedBar.Pager.Child is not StackPanel || reducedBar.PagerMorphTargetWidth is not null) { report = $"reduced motion {style}"; return false; }
                Anim.Reduced = false;
            }
            return true;
        }
        catch (Exception ex)
        {
            report = $"transition threw {ex.GetType().Name}: {ex.Message}";
            return false;
        }
        finally
        {
            Anim.FrameDriverForTesting = savedDriver;
            Anim.Reduced = savedReduced;
            ButtonTokens.Box = savedBox;
        }
    }

    /// <summary>Checks settled wash states and a caller replacing the face background.</summary>
    private static bool ButtonWashChecks()
    {
        var previous = Anim.Reduced;
        try
        {
            Anim.Reduced = true;
            var palette = Palette.All[0];
            var button = UiButton.Plain(new TextBlock(), palette);
            var face = (Border)button.Content!;
            void Pointer(Avalonia.Interactivity.RoutedEvent routedEvent)
            {
                var args = (PointerEventArgs)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(PointerEventArgs));
                args.RoutedEvent = routedEvent;
                button.RaiseEvent(args);
            }
            Pointer(InputElement.PointerEnteredEvent);
            var entered = face.Background is SolidColorBrush wash
                && Math.Abs(wash.Color.A / 255.0 - ButtonTokens.InkHoverLight) <= 1.0 / 255;
            Pointer(InputElement.PointerExitedEvent);
            var exited = face.Background is SolidColorBrush rest && rest.Color.A == 0;
            button.IsEnabled = false;
            Pointer(InputElement.PointerEnteredEvent);
            var disabled = face.Background is SolidColorBrush off && off.Color != Colors.Transparent;
            button.IsEnabled = true;
            button.PointerEntered += (_, _) => face.Background = Brushes.Transparent;
            Pointer(InputElement.PointerEnteredEvent);
            return entered && exited && disabled && ReferenceEquals(face.Background, Brushes.Transparent);
        }
        finally { Anim.Reduced = previous; }
    }

    /// <summary>Builds a small bar snapshot for pure content checks.</summary>
    private static BarContext BarContextForTest(int slot, bool showDelete, bool showNew, bool empty, int stackCount, bool trailingBlank) => new(
        BarPane.Left,
        slot > 0 ? BarViewKind.Slot : BarViewKind.Stack,
        slot,
        0,
        stackCount,
        0,
        empty,
        trailingBlank,
        Enumerable.Repeat(new BarSlotContext(true, static () => ""), 9).ToArray(),
        showDelete,
        showNew,
        "pill",
        BarStyle.Docked,
        Palette.All[0],
        static _ => "");

    /// <summary>Checks slot navigation and pointer-held docked chrome on a real window without showing it.</summary>
    private static bool BarInteractionChecks(PadWindow pad, Settings settings, out string report)
    {
        const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
        var type = typeof(PadWindow);
        var bar = ((List<PadBar>)type.GetField("_bars", fields)!.GetValue(pad)!)[0];
        var root = bar.Root;
        var top = (Control)type.GetField("_top", fields)!.GetValue(pad)!;
        var icons = (Control)type.GetField("_icons", fields)!.GetValue(pad)!;
        var awake = type.GetField("_chromeAwake", fields)!;
        var timer = (DispatcherTimer)type.GetField("_chromeSleep", fields)!.GetValue(pad)!;
        var sleep = type.GetMethod("SleepChrome", fields)!;
        var swap = type.GetMethod("SwapView", fields)!;
        var updateChrome = type.GetMethod("UpdateChrome", fields, null, Type.EmptyTypes, null)!;
        Button SwapButton() => (Button)type.GetField("_swapButton", fields)!.GetValue(pad)!;
        static (string? Main, string? Shortcut) Tooltip(Control control)
        {
            if (ToolTip.GetTip(control) is not Border { Child: Grid grid }) return (null, null);
            var text = grid.Children.OfType<TextBlock>().Select(block => block.Text).ToArray();
            return (text.ElementAtOrDefault(0), text.ElementAtOrDefault(1));
        }
        static string TooltipLabel(string action, string shortcut) => shortcut.Length == 0 ? action : $"{action} ({shortcut})";
        var shortcutLabel = pad.Shortcuts.GetLabel("swap-view");
        var pointer = typeof(InputElement).GetProperty("IsPointerOver")!;
        var failures = new List<string>();
        void Expect(bool ok, string message) { if (!ok) failures.Add(message); }
        void Point(Control control, bool value) => pointer.SetValue(control, value);
        try
        {
            settings.Split = false;
            pad.ShowStack();
            updateChrome.Invoke(pad, null);
            var stackButton = SwapButton();
            Expect(Avalonia.Automation.AutomationProperties.GetName(stackButton) == "Show slotted notes",
                "stack mode offers slotted notes");
            var stackTip = Tooltip(stackButton);
            Expect(stackTip.Main == TooltipLabel("Show slotted notes", shortcutLabel) && stackTip.Shortcut is null,
                "stack tooltip keeps its shortcut label");
            pad.OpenSlot(1);
            if (pad.Data.ViewSlot != 1) pad.OpenSlot(1);
            pad.Navigate(1);
            Expect(pad.Data.ViewSlot == 2, "slot 1 to 2");
            pad.OpenSlot(9);
            pad.Navigate(1);
            Expect(pad.Data.ViewSlot == 1, "slot 9 to 1");
            pad.Navigate(-1);
            Expect(pad.Data.ViewSlot == 9, "slot 1 to 9");
            pad.ShowStack();
            Expect(pad.Data.ViewSlot == 0, "stack reachable");
            updateChrome.Invoke(pad, null);
            var stackGlyph = SwapButton().GetLogicalDescendants().OfType<GlyphIcon>().Single();
            var glyphField = typeof(GlyphIcon).GetField("_glyph", BindingFlags.Instance | BindingFlags.NonPublic)!;
            Expect((string)glyphField.GetValue(stackGlyph)! == Icons.Slots.Character,
                "swap button keeps the Slots glyph in stack mode");
            swap.Invoke(pad, [BarPane.Left]);
            Expect(pad.Data.ViewSlot == 9, "swap remembers cycled slot");
            updateChrome.Invoke(pad, null);
            var slotsButton = SwapButton();
            var slotsFace = (Border)slotsButton.Content!;
            var slotsTip = Tooltip(slotsButton);
            Expect(Avalonia.Automation.AutomationProperties.GetName(slotsButton) == "Back to stack"
                && slotsTip.Main == TooltipLabel("Back to stack", shortcutLabel) && slotsTip.Shortcut is null
                && slotsFace.Background is ISolidColorBrush { Color.A: > 0 }
                && (string)glyphField.GetValue(slotsButton.GetLogicalDescendants().OfType<GlyphIcon>().Single())! == Icons.Slots.Character,
                "slotted mode is a toggled accent button with the same glyph");
            settings.Split = true;
            settings.SplitSlot = 1;
            pad.Navigate(1);
            Expect(pad.Data.ViewSlot == 2, "skip split slot");
            updateChrome.Invoke(pad, null);
            var splitButton = SwapButton();
            var splitTip = Tooltip(splitButton);
            Expect(Avalonia.Automation.AutomationProperties.GetName(splitButton) == "Back to stack in the left pane"
                && splitTip.Main == TooltipLabel("Back to stack in the left pane", shortcutLabel) && splitTip.Shortcut is null,
                "split tooltip keeps the left-pane suffix and shortcut label");
            settings.Split = false;
            updateChrome.Invoke(pad, null);
            settings.Chrome = "fade";
            settings.Bars = "docked";
            foreach (var control in new[] { root, top })
            {
                Point(control, true);
                sleep.Invoke(pad, [false, false]);
                Expect((bool)awake.GetValue(pad)! && icons.IsHitTestVisible && root.IsHitTestVisible && timer.IsEnabled,
                    "pointer keeps chrome awake");
                if (ReferenceEquals(control, top))
                {
                    SwapButton().RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                    Expect((bool)awake.GetValue(pad)! && icons.IsHitTestVisible && root.IsHitTestVisible, "swap keeps chrome awake");
                }
                Point(control, false);
            }
        }
        finally
        {
            Point(root, false);
            Point(top, false);
            timer.Stop();
        }
        report = failures.Count == 0 ? "slot navigation and chrome hover" : string.Join("; ", failures);
        return failures.Count == 0;
    }
}
