// Frame, render-failure, and Settings callback teardown contracts.
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.LogicalTree;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AntiNotepad.Model;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Settings;
using AntiNotepad.UI.Motion;

namespace AntiNotepad;

internal static partial class SelfTest
{
    private sealed class ThrowingRenderControl : Control
    {
        public override void Render(DrawingContext context) => throw new InvalidOperationException("A40 render probe");
    }

    private static Window FrameTestWindow(Control content) => new()
    {
        Width = 160,
        Height = 100,
        CanResize = false,
        ShowActivated = false,
        ShowInTaskbar = false,
        WindowStartupLocation = WindowStartupLocation.Manual,
        Content = content,
    };

    private static void PumpFrames()
    {
        Thread.Sleep(40);
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Runs real frame callbacks against a detached control and a still-attached window owner.</summary>
    private static bool AnimEndsOnDetachChecks(out string report)
    {
        using var fixture = new DataSafetyFixture();
        var previousReduced = Anim.Reduced;
        var previousDriver = Anim.FrameDriverForTesting;
        Anim.Reduced = false;
        Anim.FrameDriverForTesting = null;
        var root = new StackPanel();
        var owner = new Border { Width = 20, Height = 20 };
        root.Children.Add(owner);
        var window = FrameTestWindow(root);
        window.Closed += (_, _) => window.Content = null;
        var detachedSteps = new List<double>();
        var detachedDone = 0;
        var windowSteps = new List<double>();
        var windowDone = 0;
        Anim.Handle? windowHandle = null;
        try
        {
            window.Show();
            var attachedAtRun = ReferenceEquals(TopLevel.GetTopLevel(owner), window) && owner.IsAttachedToVisualTree();
            Anim.Run(owner, 10_000, detachedSteps.Add, () => detachedDone++, decorative: false, easing: amount => amount);
            root.Children.Remove(owner);
            windowHandle = Anim.Run(window, 10_000, amount =>
            {
                windowSteps.Add(amount);
                if (amount > 0) windowHandle?.Cancel();
            }, () => windowDone++, decorative: false, easing: amount => amount);

            window.Close();
            PumpFrames();
            var detachedCount = detachedSteps.Count;
            PumpFrames();
            var windowContinued = windowSteps.Count >= 2 && windowSteps[^1] is > 0 and < 1 && windowDone == 0;
            var noMoreDetachedSteps = detachedSteps.Count == detachedCount;
            windowHandle.Cancel();

            var passed = attachedAtRun && detachedSteps.Count == 2 && detachedSteps[0] == 0 && detachedSteps[^1] == 1
                && detachedDone == 1 && noMoreDetachedSteps && windowContinued;
            report = $"owner attached at Run={attachedAtRun}; detached steps=[{string.Join(",", detachedSteps)}], done={detachedDone}, stable={noMoreDetachedSteps}; window steps={windowSteps.Count}, done={windowDone}";
            return passed;
        }
        catch (Exception ex)
        {
            report = ex.Message;
            return false;
        }
        finally
        {
            if (window.IsVisible) window.Close();
            Anim.Reduced = previousReduced;
            Anim.FrameDriverForTesting = previousDriver;
        }
    }

    /// <summary>Proves that Settings close detaches its page and the next queued frame ends its tween.</summary>
    private static bool SettingsCloseTweensChecks(out string report)
    {
        using var fixture = new DataSafetyFixture(reducedMotion: true);
        var notes = new NotesSession(fixture.Store, fixture.Folder, fixture.Folder, null, _ => { });
        var window = new UI.Settings.SettingsWindow(fixture.Store.SettingsService, fixture.Pad, true, notes) { ShowActivated = false, ShowInTaskbar = false };
        var pageHost = (Border)DataSafetyFixture.Get(window, "_pageHost")!;
        var page = pageHost.Child!;
        var previousReduced = Anim.Reduced;
        var previousDriver = Anim.FrameDriverForTesting;
        var steps = new List<double>();
        var done = 0;
        try
        {
            window.Show();
            var top = TopLevel.GetTopLevel(page);
            Anim.Reduced = false;
            Anim.FrameDriverForTesting = null;
            Anim.Run(page, 10_000, steps.Add, () => done++, decorative: false, easing: amount => amount);
            window.Close();
            var detached = TopLevel.GetTopLevel(page) != top && !page.IsAttachedToVisualTree();
            PumpFrames();
            var countAfterFrame = steps.Count;
            Dispatcher.UIThread.RunJobs();
            var noFurtherSteps = steps.Count == countAfterFrame && done == 1;
            report = $"page detached on close={detached}; steps=[{string.Join(",", steps)}], done={done}, stable={noFurtherSteps}";
            return detached && steps.Count == 2 && steps[0] == 0 && steps[^1] == 1 && noFurtherSteps;
        }
        catch (Exception ex)
        {
            report = ex.Message;
            return false;
        }
        finally
        {
            if (window.IsVisible) window.Close();
            Anim.Reduced = previousReduced;
            Anim.FrameDriverForTesting = previousDriver;
        }
    }

    /// <summary>Checks bitmap disposal when snapshot rendering throws, using the real renderer first.</summary>
    private static bool LookFadeRenderThrowChecks(out string report)
    {
        var previousReduced = Anim.Reduced;
        var previousRender = LookFade.RenderForTesting;
        Anim.Reduced = false;
        var content = new ThrowingRenderControl { Width = 24, Height = 24 };
        content.Measure(new Size(24, 24));
        content.Arrange(new Rect(0, 0, 24, 24));
        RenderTargetBitmap? captured = null;
        LookFade? fade = null;
        Exception? renderException = null;
        var usedInjectedThrow = false;
        try
        {
            LookFade.RenderForTesting = (bitmap, visual) =>
            {
                captured = bitmap;
                bitmap.Render(visual);
            };
            try { fade = LookFade.Capture(content, 1); }
            catch (Exception ex) { renderException = ex; }

            if (renderException is null)
            {
                fade?.Dispose();
                captured = null;
                usedInjectedThrow = true;
                LookFade.RenderForTesting = (bitmap, _) =>
                {
                    captured = bitmap;
                    throw new InvalidOperationException("A40 injected render failure");
                };
                try { fade = LookFade.Capture(content, 1); }
                catch (Exception ex) { renderException = ex; }
            }

            var disposed = false;
            if (captured is not null)
            {
                try { using var frame = captured.CreateDrawingContext(); }
                catch (ObjectDisposedException) { disposed = true; }
            }
            report = $"render threw={renderException is not null}; bitmap disposed={disposed}; injected throw used={usedInjectedThrow}";
            return renderException is not null && disposed;
        }
        catch (Exception ex)
        {
            report = ex.Message;
            return false;
        }
        finally
        {
            fade?.Dispose();
            captured?.Dispose();
            LookFade.RenderForTesting = previousRender;
            Anim.Reduced = previousReduced;
        }
    }

    private static SettingsGroup MotionTestCard(Palette palette, string key)
    {
        var row = new SettingsItem(palette, new SettingsItemSpec { Title = key, Key = key, Kind = SettingsItemKind.Plain }) { Tag = key };
        return SettingsGroup.Make(palette, row);
    }

    private static StackPanel MotionTestPage(Palette palette, string key, params Button[] focusButtons)
    {
        var page = new StackPanel();
        page.Children.Add(MotionTestCard(palette, key));
        foreach (var button in focusButtons) page.Children.Add(button);
        page.Measure(new Size(700, 600));
        page.Arrange(new Rect(0, 0, 700, 600));
        return page;
    }

    private static Button MotionTestFocus(string name)
    {
        var button = new Button { Content = name, Focusable = true };
        AutomationProperties.SetName(button, name);
        return button;
    }

    /// <summary>Checks that posted Settings callbacks run while open and stop after close.</summary>
    private static bool SettingsClosedCallbacksChecks(out string report)
    {
        using var fixture = new DataSafetyFixture(reducedMotion: true);
        var notes = new NotesSession(fixture.Store, fixture.Folder, fixture.Folder, null, _ => { });
        var window = new UI.Settings.SettingsWindow(fixture.Store.SettingsService, fixture.Pad, true, notes) { ShowActivated = false, ShowInTaskbar = false };
        var pageHost = (Border)DataSafetyFixture.Get(window, "_pageHost")!;
        var identity = new UI.Settings.SettingsWindow.FocusIdentity(true, "focus", 0);
        var focusQueries = 0;
        var morphStarts = 0;
        try
        {
            var rebuild = typeof(UI.Settings.SettingsWindow).GetMethod("RebuildWithFocus", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
            void Queue()
            {
                var focus = MotionTestFocus("focus");
                rebuild.Invoke(window, [ (Action)(() => pageHost.Child = MotionTestPage(fixture.Pad.CurrentPalette, "replacement", focus)),
                    (Func<Control[]>)(() => { focusQueries++; return [focus]; }), identity, (Action)(() => morphStarts++) ]);
            }

            Queue();
            Dispatcher.UIThread.RunJobs(DispatcherPriority.Loaded);
            var openBehavior = morphStarts == 1 && focusQueries == 1;
            Queue();
            window.Show();
            window.Close();
            Dispatcher.UIThread.RunJobs();
            var closedBehavior = morphStarts == 1 && focusQueries == 1;
            report = $"open callback ran={openBehavior}; closed callback inert={closedBehavior}";
            return openBehavior && closedBehavior;
        }
        catch (Exception ex)
        {
            report = ex.ToString();
            return false;
        }
        finally
        {
            if (window.IsVisible) window.Close();
        }
    }
}
