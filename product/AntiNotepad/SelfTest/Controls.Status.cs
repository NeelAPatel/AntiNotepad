// Checks status control geometry and palette contrast.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Automation;
using Avalonia.Media;
using AntiNotepad.Theme;
using AntiNotepad.Motion;
using AntiNotepad.UI.Controls.Status;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Checks badge construction and status color contrast.</summary>
    private static bool ControlsStatusChecks(out string report)
    {
        if (Application.Current is null) AppBuilder.Configure<Application>().UsePlatformDetect().SetupWithoutStarting();
        App.ConfigureFluentStyles(Application.Current!);
        var failures = new List<string>();
        void Expect(bool ok, string name) { if (!ok) failures.Add(name); }
        var p = Palette.Get("paper", false);
        var dot = new Badge(p, BadgeSpec.Dot(BadgeColor.Red));
        var count = new Badge(p, BadgeSpec.CountBadge(BadgeColor.Red, 0));
        var label = new Badge(p, BadgeSpec.LabelBadge(BadgeColor.Red, "Saved"));
        Expect(dot.Width == BadgeTokens.DotSize && dot.Height == BadgeTokens.DotSize, "dot size");
        Expect(count.Height == BadgeTokens.CountHeight && !count.IsVisible, "empty count");
        Expect(label.Height == BadgeTokens.LabelHeight, "label size");
        var capped = new Badge(p, BadgeSpec.CountBadge(BadgeColor.Red, 100));
        Expect(capped.IsVisible && (capped.Child as TextBlock)?.Text == "99+", "count cap");
        var bar = new UiProgressBar(p, new ProgressSpec());
        var ring = new ProgressRing(p, new ProgressSpec());
        bar.Measure(new Size(BadgeTokens.BarWidth, BadgeTokens.ProgressThickness));
        bar.Arrange(new Rect(0, 0, BadgeTokens.BarWidth, BadgeTokens.ProgressThickness));
        var oldReduced = Anim.Reduced;
        var oldDriver = Anim.FrameDriverForTesting;
        try
        {
            Anim.Reduced = true;
            Action<double>? badgeFrame = null;
            Anim.FrameDriverForTesting = callback => badgeFrame = callback;
            count.SetCount(1);
            badgeFrame?.Invoke(1);
            badgeFrame = null;
            count.SetCount(2);
            Expect(badgeFrame is null && ((ScaleTransform)count.RenderTransform!).ScaleX == 1, "count pop skips reduced motion");
            Action<double>? frame = null;
            Anim.FrameDriverForTesting = callback => frame = callback;
            count.SetCount(100);
            Expect(AutomationProperties.GetName(count) == "99+", "count accessible name");
            count.SetCount(0);
            Expect(AutomationProperties.GetName(count) == "0", "zero accessible name");
            frame?.Invoke(1);
            Expect(!count.IsVisible, "count exit hides");
            ring.SetValue(1);
            frame?.Invoke(1);
            Expect(ring.HasArc, "full ring arc");
            bar.SetValue(.5);
            Expect(frame is not null && bar.FillWidth == 0, "progress fill animates with reduced motion");
            frame?.Invoke(1);
            Expect(Math.Abs(bar.FillWidth - BadgeTokens.BarWidth / 2) < .01, "half progress width");
            var original = ring.ArcColor;
            ring.SetTone(ProgressTone.Error);
            Expect(frame is not null && ring.ArcColor == original, "tone starts without snap");
            frame?.Invoke(1);
            Expect(ring.ArcColor == ProgressPaint.Tone(p, ProgressTone.Error), "tone fade completes");
            bar.SetIndeterminate(true); ring.SetIndeterminate(true);
            Expect(bar.TimerRunning && ring.TimerRunning, "progress timers run with reduced motion");
            Expect(bar.TimerIntervalMs == TimingTokens.ProgressTickMs, "progress timer interval");
            bar.SetIndeterminate(false); ring.SetIndeterminate(false);
        }
        finally { Anim.Reduced = oldReduced; Anim.FrameDriverForTesting = oldDriver; }
        foreach (var basePalette in Palette.All)
            foreach (var accent in Palette.Accents.Select(a => (string?)a.Hex).Prepend(null))
            {
                var palette = basePalette.Customize(accent, "default");
                foreach (var color in Enum.GetValues<BadgeColor>())
                {
                    foreach (var style in Enum.GetValues<BadgeStyle>())
                    {
                        var (fill, ink) = BadgePaint.Face(palette, color, style);
                        Expect(Contrast.Ratio(ink, fill) >= 4.5, $"{palette.Name} {color} {style} text");
                    }
                    Expect(Contrast.Ratio(BadgePaint.Mark(palette, color), palette.Surface) >= 3, $"{palette.Name} {color} mark");
                }
                Expect(ProgressPaint.Tone(palette, ProgressTone.Paused) == BadgePaint.Mark(palette, BadgeColor.Alert), "paused is alert");
            }
        report = failures.Count == 0 ? "status controls and contrast pass" : string.Join("; ", failures);
        return failures.Count == 0;
    }
}
