// Rendered Settings rail geometry, input and motion checks.
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using AntiNotepad.Model;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Settings;
using AntiNotepad.UI.Settings;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks actual Settings sidebar gap geometry and selection independently of rail paint.</summary>
    private static bool SidebarGapChecks(out string report)
    {
        var errors = new List<string>();
        using var fixture = new DataSafetyFixture();
        var notes = new NotesSession(fixture.Store, fixture.Folder, fixture.Folder, null, _ => { });
        var window = new SettingsWindow(fixture.Store.SettingsService, fixture.Pad, true, notes, devControls: true)
        { ShowActivated = false, ShowInTaskbar = false, WindowStartupLocation = WindowStartupLocation.Manual };
        var reduced = Anim.Reduced;
        var driver = Anim.FrameDriverForTesting;
        try
        {
            Anim.Reduced = true;
            Anim.FrameDriverForTesting = null;
            window.Show();
            Thread.Sleep(40);
            Dispatcher.UIThread.RunJobs();
            var sidebar = ((Control)window.Content!).GetLogicalDescendants().OfType<SettingsSidebar>().Single();
            foreach (var compact in new[] { false, true })
            {
                sidebar.Compact = compact;
                window.UpdateLayout();
                for (var i = 0; i < sidebar.Buttons.Count; i++)
                {
                    var button = sidebar.Buttons[i];
                    var face = button.GetLogicalDescendants().OfType<Border>().First(b => b.Height == SettingsTokens.SidebarRow);
                    var y = face.TranslatePoint(default, sidebar)!.Value.Y;
                    if (Math.Abs(y - (SettingsSidebar.BarY(i) - (SettingsTokens.SidebarRow - SettingsTokens.BarHeight) / 2)) > .5)
                        errors.Add($"face {i} moved, compact={compact}");
                    sidebar.Selected = i;
                    if (sidebar.Bar.RenderTransform is not TranslateTransform slide || Math.Abs(slide.Y - SettingsSidebar.BarY(i)) > .5)
                        errors.Add($"bar {i} moved, compact={compact}");
                    if (i == sidebar.Buttons.Count - 1) continue;
                    var next = sidebar.Buttons[i + 1];
                    var bottom = button.TranslatePoint(new Point(0, button.Bounds.Height), sidebar)!.Value.Y;
                    var nextTop = next.TranslatePoint(default, sidebar)!.Value.Y;
                    if (Math.Abs(bottom - nextTop) > .5) errors.Add($"buttons {i} do not touch, compact={compact}");
                    var point = face.TranslatePoint(new Point(face.Bounds.Width / 2, face.Bounds.Height + SettingsTokens.SidebarGap / 2), window)!.Value;
                    var hitClock = Stopwatch.StartNew();
                    Visual? hit;
                    do
                    {
                        hit = window.InputHitTest(point) as Visual;
                        if (hit == button || (hit?.GetVisualAncestors().Contains(button) ?? false)) break;
                        Thread.Sleep(16);
                        Dispatcher.UIThread.RunJobs();
                    } while (hitClock.ElapsedMilliseconds < 1000);
                    if (hit != button && !(hit?.GetVisualAncestors().Contains(button) ?? false))
                        errors.Add($"gap {i} misses row above, compact={compact}");
                    else
                    {
                        sidebar.Selected = i + 1;
                        var target = (InputElement)hit!;
                        using var mouse = new Avalonia.Input.Pointer(19, PointerType.Mouse, true);
                        target.RaiseEvent(new PointerPressedEventArgs(target, mouse, window, point, 0,
                            new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed), KeyModifiers.None)
                        { RoutedEvent = InputElement.PointerPressedEvent });
                        target.RaiseEvent(new PointerReleasedEventArgs(target, mouse, window, point, 0,
                            new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased), KeyModifiers.None, MouseButton.Left)
                        { RoutedEvent = InputElement.PointerReleasedEvent });
                        mouse.Capture(null);
                        if (sidebar.Selected != i) errors.Add($"gap {i} click did not select, compact={compact}");
                    }
                }
            }
            report = errors.Count == 0 ? "ok" : string.Join("; ", errors);
            return errors.Count == 0;
        }
        finally
        {
            Anim.Reduced = reduced;
            Anim.FrameDriverForTesting = driver;
            if (window.IsVisible) window.Close();
        }
    }

    /// <summary>Checks the visible sidebar's row spacing, rendered washes and exit transition.</summary>
    private static bool VisualRailChecks(out string report)
    {
        var timer = Stopwatch.StartNew();
        var errors = new List<string>();
        using var fixture = new DataSafetyFixture();
        var notes = new NotesSession(fixture.Store, fixture.Folder, fixture.Folder, null, _ => { });
        var window = new SettingsWindow(fixture.Store.SettingsService, fixture.Pad, true, notes, devControls: true)
        { ShowActivated = false, ShowInTaskbar = false, WindowStartupLocation = WindowStartupLocation.Manual };
        var reduced = Anim.Reduced;
        var driver = Anim.FrameDriverForTesting;
        try
        {
            Anim.Reduced = false;
            Anim.FrameDriverForTesting = null;
            window.Show();
            Thread.Sleep(40);
            Dispatcher.UIThread.RunJobs();
            var root = (Control)window.Content!;
            var sidebar = root.GetLogicalDescendants().OfType<SettingsSidebar>().SingleOrDefault();
            if (sidebar is null)
            {
                report = "sidebar not found: check SettingsWindow still hosts SettingsSidebar";
                return false;
            }
            var button = sidebar.Buttons[1];
            var face = button.GetLogicalDescendants().OfType<Border>().FirstOrDefault(b => b.Height == SettingsTokens.SidebarRow);
            if (face is null)
            {
                report = "row face (Border of height SettingsTokens.SidebarRow) not found: check SettingsSidebar face";
                return false;
            }
            var palette = fixture.Pad.CurrentPalette;
            var positions = sidebar.Buttons.Select(b => b.GetLogicalDescendants().OfType<Border>().First(x => x.Height == SettingsTokens.SidebarRow).TranslatePoint(default, sidebar)!.Value.Y).ToArray();
            var gaps = positions.Zip(positions.Skip(1), (a, b) => b - a - SettingsTokens.SidebarRow).ToArray();
            if (gaps.Any(g => Math.Abs(g - SettingsTokens.SidebarGap) > .5)) errors.Add($"row gaps [{string.Join(",", gaps)}]: check SettingsTokens.SidebarGap and sidebar list spacing");
            var facePoint = face.TranslatePoint(new Point(face.Bounds.Width - 1, face.Bounds.Height / 2), button)!.Value;
            var inside = button.TranslatePoint(facePoint, window)!.Value;
            var rowInSidebar = button.TranslatePoint(new Point(0, button.Bounds.Height / 2), sidebar)!.Value;
            var outside = sidebar.TranslatePoint(new Point(sidebar.Bounds.Width + 1, rowInSidebar.Y), window)!.Value;
            // The compositor commits its hit-test tree a few frames after Show(); poll up to 1 s instead of a fixed sleep.
            var hitClock = Stopwatch.StartNew();
            IInputElement? insideHit;
            bool InsideButton(IInputElement? hit) => hit == button || ((hit as Visual)?.GetVisualAncestors().Contains(button) ?? false);
            while (!InsideButton(insideHit = window.InputHitTest(inside)) && hitClock.ElapsedMilliseconds < 1000)
            { Thread.Sleep(16); Dispatcher.UIThread.RunJobs(); }
            var outsideHit = window.InputHitTest(outside);
            Console.WriteLine($"RAIL HIT inside={insideHit?.GetType().FullName ?? "null"} outside={outsideHit?.GetType().FullName ?? "null"}");
            if (insideHit is null || outsideHit is null)
                Console.WriteLine($"RAIL VISUAL AT inside={window.GetVisualAt(inside)?.GetType().FullName ?? "null"} outside={window.GetVisualAt(outside)?.GetType().FullName ?? "null"}");
            bool Within(Visual? hit, Visual ancestor) => hit == ancestor || (hit?.GetVisualAncestors().Contains(ancestor) ?? false);
            if (!Within(insideHit as Visual, button) || sidebar.Buttons.Any(b => Within(outsideHit as Visual, b)))
                errors.Add("hit area invalid: check row button bounds, sidebar inset and hit-testable overlays");
            sidebar.Compact = false;
            window.UpdateLayout();
            var origin = face.TranslatePoint(default, root)!.Value;
            void Pointer(RoutedEvent ev)
            {
                var args = (PointerEventArgs)RuntimeHelpers.GetUninitializedObject(typeof(PointerEventArgs));
                args.RoutedEvent = ev;
                button.RaiseEvent(args);
            }
            var mediaType = typeof(AvaloniaObject).Assembly.GetType("Avalonia.Media.MediaContext");
            var instance = mediaType?.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            var media = instance?.GetValue(null);
            var clockField = mediaType?.GetField("_clock", BindingFlags.Instance | BindingFlags.NonPublic);
            var animationClock = media is null ? null : clockField?.GetValue(media);
            var pulse = animationClock?.GetType().GetMethod("Pulse", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, [typeof(TimeSpan)], null);
            var missing = mediaType is null ? "MediaContext" : instance is null || media is null ? "MediaContext.Instance" :
                clockField is null || animationClock is null ? "MediaContext._clock" : pulse is null ? "Pulse(TimeSpan)" : null;
            if (missing is not null)
            {
                report = $"animation clock member missing: {missing}";
                return false;
            }
            // Stay behind the real rendering clock so subsequent render pulses can advance normally.
            var clockTime = TimeSpan.Zero;
            void Pulse(double milliseconds) => pulse!.Invoke(animationClock, [clockTime + TimeSpan.FromMilliseconds(milliseconds)]);
            void Settle()
            {
                Pulse(0);
                Pulse(MotionTokens.Win11Faster + 1);
                clockTime += TimeSpan.FromMilliseconds(MotionTokens.Win11Faster + 2);
            }
            Color Pixel(string state, Color overlay)
            {
                var x = (int)(origin.X + face.Bounds.Width - 12);
                var y = (int)(origin.Y + face.Bounds.Height / 2);
                var pixels = VisualPixels(root, ((int)origin.X - 1, y), (x, y));
                var backdrop = pixels[0];
                var actual = pixels[1];
                var alpha = overlay.A / 255.0 + backdrop.A / 255.0 * (1 - overlay.A / 255.0);
                byte Mix(byte b, byte f) => (byte)Math.Round((f * overlay.A / 255.0 + b * backdrop.A / 255.0 * (1 - overlay.A / 255.0)) / alpha);
                var expected = Color.FromArgb((byte)Math.Round(alpha * 255), Mix(backdrop.R, overlay.R), Mix(backdrop.G, overlay.G), Mix(backdrop.B, overlay.B));
                Console.WriteLine($"RAIL PIXEL {state} backdrop={backdrop} expected={expected} actual={actual}");
                // Premultiplied-alpha blending and framebuffer conversion can accumulate rounding across layers.
                if (Math.Abs(actual.A - expected.A) > 8 || Math.Abs(actual.R - expected.R) > 8 || Math.Abs(actual.G - expected.G) > 8 || Math.Abs(actual.B - expected.B) > 8)
                    errors.Add($"{state} pixel expected={expected} actual={actual}: check SettingsPaint.Wash or sidebar selected tint and layer composition");
                return actual;
            }
            var rest = Pixel("rest", SettingsPaint.Wash(palette, false, false).Color);
            sidebar.Selected = 1;
            Settle();
            var selected = Pixel("selected", ((ISolidColorBrush)sidebar.Tints[1].Background!).Color);
            if (Math.Max(Math.Max(Math.Abs(selected.R - rest.R), Math.Abs(selected.G - rest.G)), Math.Max(Math.Abs(selected.B - rest.B), Math.Abs(selected.A - rest.A))) < 6)
                errors.Add("selected pixel too close to rest: check sidebar selected tint and layer composition");
            sidebar.Selected = 0;
            Settle();
            Pointer(InputElement.PointerEnteredEvent);
            Settle();
            var hover = ((ISolidColorBrush)face.Background!).Color.A;
            Pixel("hover", SettingsPaint.Wash(palette, true, false).Color);
            Pointer(InputElement.PointerExitedEvent);
            var duration = MotionTokens.Win11Faster;
            var sampleTimes = new[] { 0, duration / 2, duration - 5, duration };
            var samples = new List<(double Time, byte Alpha)>();
            foreach (var time in sampleTimes)
            {
                Pulse(time);
                samples.Add((time, ((ISolidColorBrush)face.Background!).Color.A));
            }
            var sampleText = string.Join(", ", samples.Select(s => $"{s.Time:0.###}:{s.Alpha}"));
            Console.WriteLine($"RAIL FADE [{sampleText}] IsPointerOver={button.IsPointerOver}");
            if (hover == 0 || samples[0].Alpha != hover || samples[1].Alpha <= 0 || samples[1].Alpha >= hover ||
                samples[2].Alpha == 0 || samples[3].Alpha != 0 ||
                samples.Zip(samples.Skip(1), (a, b) => b.Alpha > a.Alpha).Any(increased => increased))
                errors.Add($"exit fade missing or invalid [{sampleText}] IsPointerOver={button.IsPointerOver}: check SettingsSidebar face Transitions and Win11Faster");
            report = errors.Count == 0 ? "ok" : string.Join("; ", errors);
            return errors.Count == 0;
        }
        finally
        {
            Anim.Reduced = reduced;
            Anim.FrameDriverForTesting = driver;
            try { if (window.IsVisible) window.Close(); } catch { }
            Console.WriteLine($"RAIL CHECK TIME {timer.Elapsed.TotalSeconds:0.000} s");
        }
    }
}
