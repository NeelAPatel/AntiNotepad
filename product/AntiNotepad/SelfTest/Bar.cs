// Capability checks for bottom-bar decisions and settings compatibility.
using System.Text.Json;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.Media;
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
        var iconButton = Kit.IconButton(Icons.Delete, "Delete", Palette.All[0], () => { }, hoverColor: Palette.All[0].Error);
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
        var ok = FloatBarLayoutChecks(actions) && ButtonWashChecks() && UiButtonChecks() && enabledOpacity == 1 && disabledOpacity == Paint.DisabledIcon && restoredOpacity == enabledOpacity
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
            && ChromeTokens.PagerCountButtonHeight == 32 && ChromeTokens.PagerDotButtonHeight == 32
            && ChromeTokens.BarCornerSize == ChromeTokens.PillHeight
            && ShortcutMap.Definitions.Any(d => d.Id == "swap-view" && d.DefaultKey == "");
        report = ok ? "bar decisions and settings" : "bar decisions or settings failed";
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
        var nonPin = Kit.IconButton(Icons.Delete, "Delete", palette, () => { }, filled: true);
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
    private static bool FloatBarLayoutChecks(BarActions actions)
    {
        var combinations = from slot in new[] { 0, 1 } from showDelete in new[] { false, true } from showNew in new[] { false, true } select (slot, showDelete, showNew);
        foreach (var (slot, showDelete, showNew) in combinations)
        {
            var context = BarContextForTest(slot, showDelete, showNew, true, 1, true) with { Style = BarStyle.Float };
            var bar = new PadBar(BarPane.Left, context, actions);
            var grid = (Grid)((Border)bar.Root).Child!;
            grid.Measure(new Avalonia.Size(double.PositiveInfinity, double.PositiveInfinity));
            grid.Arrange(new Avalonia.Rect(grid.DesiredSize));
            var children = grid.Children.Where(child => child.IsVisible && child.Bounds.Width > 0).ToArray();
            var expected = new List<Control>();
            if (showDelete) { expected.Add(bar.Containers[0]); expected.Add(grid.Children[1]); }
            expected.Add(bar.Containers[1]);
            if (showNew && slot == 0) { expected.Add(grid.Children[3]); expected.Add(bar.Containers[2]); }
            if (!children.SequenceEqual(expected)) return false;
            foreach (var separator in children.OfType<Border>().Where(child => ReferenceEquals(child, grid.Children[1]) || ReferenceEquals(child, grid.Children[3])))
                if (separator.Width != 1 || separator.Margin != new Avalonia.Thickness(8, 0)) return false;
            var pager = (StackPanel)bar.Pager.Child!;
            if (pager.Spacing != 4 || (slot == 0 ? pager.Children.Count != 3 : ((StackPanel)pager.Children[0]).Children.Count != 9)) return false;
            if (slot != 0 && ((StackPanel)pager.Children[0]).Children.Any(child => child.Width != 24)) return false;
        }
        return ChromeTokens.PillShadowReach == ChromeTokens.PillShadowBlur + ChromeTokens.PillShadowOffsetY
            && ChromeTokens.PillShadowReach == 14;
    }

    /// <summary>Checks settled wash states and a caller replacing the face background.</summary>
    private static bool ButtonWashChecks()
    {
        var previous = Anim.Reduced;
        try
        {
            Anim.Reduced = true;
            var palette = Palette.All[0];
            var button = Kit.Plain(new TextBlock(), palette);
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
        var swapButton = (Button)type.GetField("_swapButton", fields)!.GetValue(pad)!;
        var pointer = typeof(InputElement).GetProperty("IsPointerOver")!;
        var failures = new List<string>();
        void Expect(bool ok, string message) { if (!ok) failures.Add(message); }
        void Point(Control control, bool value) => pointer.SetValue(control, value);
        try
        {
            settings.Split = false;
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
            swap.Invoke(pad, [BarPane.Left]);
            Expect(pad.Data.ViewSlot == 9, "swap remembers cycled slot");
            settings.Split = true;
            settings.SplitSlot = 1;
            pad.Navigate(1);
            Expect(pad.Data.ViewSlot == 2, "skip split slot");
            settings.Split = false;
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
                    swapButton.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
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
