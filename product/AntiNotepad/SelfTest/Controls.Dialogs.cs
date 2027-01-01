// Checks modal and transient message geometry, lifetime, and contrast.
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Automation;
using Avalonia.Media;
using Avalonia.Threading;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Dialogs;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks dialog and toast construction and palette contrast.</summary>
    private static bool ControlsDialogsChecks(out string report)
    {
        if (Application.Current is null) AppBuilder.Configure<Application>().UsePlatformDetect().SetupWithoutStarting();
        App.ConfigureFluentStyles(Application.Current!);
        var failures = new List<string>();
        void Expect(bool ok, string name) { if (!ok) failures.Add(name); }
        var p = Palette.Get("paper", false);
        var card = Dialog.Card(p, new DialogSpec("Title", "Body", "OK", "Cancel"), out _, out _);
        Expect(card.MinWidth == DialogTokens.MinWidth && card.MaxWidth == DialogTokens.MaxWidth && card.CornerRadius == new CornerRadius(Shape.Dialog), "dialog geometry");
        var host = new Grid();
        DialogResult? result = null;
        var firstDialog = Dialog.Show(host, p, new DialogSpec("Title", "Body", "OK"), value => result = value, null);
        var duplicateDialog = Dialog.Show(host, p, new DialogSpec("Other", "Body", "OK"), null, null);
        Expect(host.Children.Count == 1 && firstDialog.IsOpen && ReferenceEquals(firstDialog, duplicateDialog), "one dialog per host");
        var overlay = (Grid)host.Children[0];
        overlay.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Escape });
        Expect(result == DialogResult.Dismissed && host.Children.Count == 0, "dialog Escape dismisses");
        Dialog.Show(host, p, new DialogSpec("Title", "Body", "OK"), value => result = value, null);
        overlay = (Grid)host.Children[0];
        overlay.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter });
        Expect(result == DialogResult.Primary, "dialog Enter chooses primary");
        var closeNotified = false;
        var silent = Dialog.Show(host, p, new DialogSpec("Title", "Body", "OK"), _ => closeNotified = true, null);
        silent.Close();
        Expect(!silent.IsOpen && host.Children.Count == 0 && !closeNotified, "dialog handle closes silently");
        using var pointer = new Pointer(2, PointerType.Mouse, true);
        PointerPressedEventArgs Press() => new(null, pointer, null!, default, 0,
            new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed), KeyModifiers.None);
        var scrimDismissed = false;
        var noScrimDismiss = Dialog.Show(host, p, new DialogSpec("Title", "Body", "OK", ScrimDismiss: false), value => scrimDismissed = value == DialogResult.Dismissed, null);
        overlay = (Grid)host.Children[0];
        ((Border)overlay.Children[0]).RaiseEvent(Press());
        Expect(host.Children.Count == 1 && !scrimDismissed, "scrim press stays open when dismissal is disabled");
        noScrimDismiss.Close(true);
        var dismissedByScrim = false;
        Dialog.Show(host, p, new DialogSpec("Title", "Body", "OK", ScrimDismiss: true), value => dismissedByScrim = value == DialogResult.Dismissed, null);
        overlay = (Grid)host.Children[0];
        ((Border)overlay.Children[0]).RaiseEvent(Press());
        Expect(dismissedByScrim && host.Children.Count == 0, "scrim press dismisses when enabled");
        var oldReduced = Anim.Reduced;
        var oldDriver = Anim.FrameDriverForTesting;
        try
        {
            foreach (var reducedMotion in new[] { false, true })
            {
                Anim.Reduced = reducedMotion;
                Action<double>? frame = null;
                Anim.FrameDriverForTesting = callback => frame = callback;
                var animated = Dialog.Show(host, p, new DialogSpec("Title", "Body", "OK"), null, null);
                Dispatcher.UIThread.RunJobs();
                overlay = (Grid)host.Children[0];
                var scale = (ScaleTransform)((Border)overlay.Children[1]).RenderTransform!;
                var hasExpectedScale = Math.Abs(scale.ScaleX - (reducedMotion ? 1 : DialogTokens.OpenScale)) < .001;
                frame?.Invoke(1);
                Expect(frame is not null && hasExpectedScale, reducedMotion ? "reduced dialog skips open scale" : "dialog opens at reduced scale");
                animated.Close(true);
            }
        }
        finally { Anim.Reduced = oldReduced; Anim.FrameDriverForTesting = oldDriver; }
        Expect(Toast.KindColor(p, ToastKind.Warning) == BadgePaint.Mark(p, BadgeColor.Alert), "warning uses alert");
        var escapeDismissed = false;
        var toastEscape = new KeyEventArgs { Key = Key.Escape };
        Toast.HandleEscape(new ToastSpec("message", EscDismisses: false), toastEscape, true, () => escapeDismissed = true);
        Expect(!toastEscape.Handled && !escapeDismissed, "non-esc-dismissible toast ignores Escape");
        Border Make(ToastSpec spec) => Toast.Pill(p, spec, null, out _);
        int Cells(Border pill) => ((StackPanel)((Grid)pill.Child!).Children[^1]).Children.OfType<Button>().Count();
        Expect(Cells(Make(new ToastSpec("message", Closable: false))) == 0, "nonclosable hides close");
        Expect(Cells(Make(new ToastSpec("message", Persistent: true, Closable: false))) == 1, "persistent shows close");
        int Layers(Border pill) => ((Grid)pill.Child!).Children.Count;
        var reduced = Anim.Reduced;
        try
        {
            Anim.Reduced = false;
            Expect(Layers(Make(new ToastSpec("message", Action: "Undo"))) == 2, "action shows bar");
            Expect(Layers(Make(new ToastSpec("message", Action: "Undo", Persistent: true))) == 1, "persistent hides bar");
            Expect(Layers(Make(new ToastSpec("message"))) == 1, "no action hides bar");
            Anim.Reduced = true;
            Expect(Layers(Make(new ToastSpec("message", Action: "Undo"))) == 1, "reduced motion hides bar");
        }
        finally { Anim.Reduced = reduced; }
        var first = Toast.Show(host, p, new ToastSpec("first", Persistent: true));
        var second = Toast.Show(host, p, new ToastSpec("second", Persistent: true));
        Expect(!first.IsOpen && second.IsOpen && host.Children.Count == 1, "toast replacement");
        first.Dismiss();
        Expect(second.IsOpen, "old handle cannot dismiss replacement");
        second.Dismiss();
        Expect(!second.IsOpen && host.Children.Count == 0, "toast handle dismisses");
        var timedToast = Toast.Show(host, p, new ToastSpec("message", Action: "Undo", DurationMs: 5000));
        var timedPill = host.Children.OfType<Border>().Single();
        Expect(!timedToast.IsPaused, "toast timer starts");
        void RaisePointer(Avalonia.Interactivity.RoutedEvent routedEvent)
        {
            var args = (PointerEventArgs)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(PointerEventArgs));
            args.RoutedEvent = routedEvent;
            timedPill.RaiseEvent(args);
        }
        void RaiseFocus(Avalonia.Interactivity.RoutedEvent routedEvent)
        {
            var args = (FocusChangedEventArgs)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(FocusChangedEventArgs));
            args.RoutedEvent = routedEvent;
            timedPill.RaiseEvent(args);
        }
        RaisePointer(InputElement.PointerEnteredEvent);
        Expect(timedToast.IsPaused, "toast pointer enter pauses timer");
        RaisePointer(InputElement.PointerExitedEvent);
        Expect(!timedToast.IsPaused, "toast pointer exit resumes timer");
        RaiseFocus(InputElement.GotFocusEvent);
        Expect(timedToast.IsPaused, "toast focus pauses timer");
        RaiseFocus(InputElement.LostFocusEvent);
        Expect(!timedToast.IsPaused, "toast lost focus resumes timer");
        timedToast.DismissImmediately();
        foreach (var basePalette in Palette.All)
            foreach (var accent in Palette.Accents.Select(a => (string?)a.Hex).Prepend(null))
            {
                var palette = basePalette.Customize(accent, "default");
                foreach (var kind in Enum.GetValues<ToastKind>())
                {
                    var background = Toast.PillColor(palette);
                    if (kind != ToastKind.Neutral) background = Contrast.Over(Toast.KindColor(palette, kind), ToastTokens.Tint, background);
                    var ink = Contrast.EnsureOn(palette.Canvas, background, Contrast.Text);
                    Expect(Contrast.Ratio(ink, background) >= Contrast.Text, $"toast text {palette.Name} {accent} {kind}");
                    if (kind != ToastKind.Neutral)
                    {
                        var mark = Contrast.EnsureOn(Toast.KindColor(palette, kind), background, Contrast.Mark);
                        Expect(Contrast.Ratio(mark, background) >= Contrast.Mark, $"toast icon {palette.Name} {accent} {kind}");
                    }
                }
            }
        var sourceRoot = FindControlSourceRoot();
        if (sourceRoot is not null)
        {
            var directory = Path.Combine(sourceRoot, "product", "AntiNotepad", "UI", "Controls", "Dialogs");
            Expect(!Directory.EnumerateFiles(directory, "*.cs").Any(path => Regex.IsMatch(File.ReadAllText(path), @"(?:Anim\.Run\([^,]+,|FromMilliseconds\()\s*[1-9]\d*")), "dialog duration tokens");
        }
        report = failures.Count == 0 ? "dialog and toast geometry, choices, lifetime and contrast pass" : string.Join("; ", failures);
        return failures.Count == 0;
    }
    /// <summary>Checks the toast action's held and drag-off paint in both palettes.</summary>
    private static bool ToastPressClearsChecks(out string report)
    {
        var failures = new List<string>();
        foreach (var dark in new[] { false, true })
        {
            var pill = Toast.Pill(Palette.Get("paper", dark), new ToastSpec("message", Action: "Undo"), null, out _);
            var button = pill.GetLogicalDescendants().OfType<Button>().Single(item => AutomationProperties.GetName(item) == "Undo");
            var face = (Border)button.Content!;
            face.Transitions = null;
            var window = new Window { Width = 400, Height = 200, Content = pill, ShowInTaskbar = false, ShowActivated = false };
            try
            {
                window.Show();
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                using var pointer = new Pointer(42, PointerType.Mouse, true);
                var at = button.TranslatePoint(new Point(2, 2), window)!.Value;
                button.RaiseEvent(new PointerPressedEventArgs(button, pointer, window, at, 0,
                    new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed), KeyModifiers.None)
                { RoutedEvent = InputElement.PointerPressedEvent });
                var held = ((ISolidColorBrush)face.Background!).Opacity;
                var exit = (PointerEventArgs)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(PointerEventArgs));
                exit.RoutedEvent = InputElement.PointerExitedEvent;
                button.RaiseEvent(exit);
                button.RaiseEvent(new PointerReleasedEventArgs(button, pointer, window, new Point(0, 0), 0,
                    new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased), KeyModifiers.None, MouseButton.Left)
                { RoutedEvent = InputElement.PointerReleasedEvent });
                var released = ((ISolidColorBrush)face.Background!).Opacity;
                var expected = dark ? ButtonTokens.InkPressedLight : ButtonTokens.InkPressedDark;
                if (held != expected || released != 0) failures.Add($"dark={dark}: held={held}, released={released}");
            }
            finally
            {
                window.Close();
            }
        }
        report = failures.Count == 0 ? "held and released paint pass in light and dark" : string.Join("; ", failures);
        return failures.Count == 0;
    }

}
