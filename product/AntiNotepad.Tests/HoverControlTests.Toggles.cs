// Checks toggle, segmented and chip pointer feedback through Avalonia input.
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Toggles;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Xunit;

namespace AntiNotepad.Tests;

public partial class HoverControlTests
{
    private static (Window Window, Canvas Parent, Control Control, Button Hit, Border Paint) MakeToggleControl(string kind)
    {
        var palette = Palette.Get("paper", false);
        Control control;
        Button hit;
        Border paint;
        if (kind == "toggle")
        {
            var toggle = new UiToggle(palette, new UiToggleSpec());
            control = toggle;
            hit = toggle.Hit;
            paint = (Border)toggle.Face;
        }
        else if (kind == "segmented")
        {
            var segmented = new SegmentedControl(palette, new SegmentedSpec { Options = ["One", "Two"] });
            control = segmented;
            hit = segmented.Hits[0];
            paint = (Border)((Grid)hit.Content!).Children[0];
            paint.Background = Brushes.Transparent;
        }
        else
        {
            var chips = new ChipGroup(palette, new ChipSpec { Options = ["One", "Two"] });
            control = chips;
            hit = chips.Hits[0];
            paint = (Border)((Grid)hit.Content!).Children[1];
            paint.Background = Brushes.Transparent;
        }
        var parent = new Canvas();
        Canvas.SetLeft(control, 100);
        Canvas.SetTop(control, 60);
        parent.Children.Add(control);
        var window = new Window { Width = 400, Height = 200, Content = parent };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        return (window, parent, control, hit, paint);
    }

    [AvaloniaTheory]
    [InlineData("toggle")]
    [InlineData("segmented")]
    [InlineData("chips")]
    public void ToggleFamilyPointerLifecycle(string kind)
    {
        var reduced = Anim.Reduced;
        Anim.Reduced = true;
        var (window, parent, control, hit, face) = MakeToggleControl(kind);
        try
        {
            var at = Center(hit, window);
            var away = new Point(1, 1);
            IPointer? pointer = null;
            hit.AddHandler(InputElement.PointerPressedEvent, (_, e) => pointer = e.Pointer, Avalonia.Interactivity.RoutingStrategies.Tunnel, true);
            var rest = Paint(face);
            window.MouseMove(at);
            var hover = Paint(face);
            Assert.NotEqual(rest, hover);
            window.MouseDown(at, MouseButton.Left);
            Assert.NotEqual(hover, Paint(face));
            pointer!.Capture(null);
            Assert.Equal(hover, Paint(face));
            window.MouseUp(at, MouseButton.Left);
            window.MouseDown(at, MouseButton.Left);
            window.MouseMove(away);
            pointer!.Capture(null);
            Assert.Equal(rest, Paint(face));
            window.MouseUp(away, MouseButton.Left);
            window.MouseMove(at);
            window.MouseDown(at, MouseButton.Left);
            window.MouseMove(away);
            window.MouseUp(away, MouseButton.Left);
            Assert.Equal(rest, Paint(face));
            window.MouseMove(at);
            window.MouseDown(at, MouseButton.Left);
            parent.Children.Remove(control);
            Assert.Equal(rest, Paint(face));
        }
        finally
        {
            window.Close();
            Anim.Reduced = reduced;
        }
    }

    [AvaloniaTheory]
    [InlineData("toggle", false)]
    [InlineData("toggle", true)]
    [InlineData("segmented", false)]
    [InlineData("segmented", true)]
    [InlineData("chips", false)]
    [InlineData("chips", true)]
    public void ToggleFamilyParentDisableClearsPaint(string kind, bool pressed)
    {
        var reduced = Anim.Reduced;
        Anim.Reduced = true;
        var (window, parent, _, hit, face) = MakeToggleControl(kind);
        try
        {
            var rest = Paint(face);
            var at = Center(hit, window);
            window.MouseMove(at);
            if (pressed) window.MouseDown(at, MouseButton.Left);
            parent.IsEnabled = false;
            Assert.Equal(rest, Paint(face));
        }
        finally
        {
            window.Close();
            Anim.Reduced = reduced;
        }
    }

    [AvaloniaTheory]
    [InlineData("toggle")]
    [InlineData("segmented")]
    [InlineData("chips")]
    public void ToggleFamilyClickStayAndKeyboardPaint(string kind)
    {
        var reduced = Anim.Reduced;
        Anim.Reduced = true;
        var (window, _, control, hit, face) = MakeToggleControl(kind);
        try
        {
            var at = Center(hit, window);
            window.MouseMove(at);
            window.MouseDown(at, MouseButton.Left);
            window.MouseUp(at, MouseButton.Left);
            if (control is UiToggle selectedToggle) Assert.True(selectedToggle.Value);
            if (control is SegmentedControl selectedSegment) Assert.Equal(0, selectedSegment.SelectedIndex);
            if (control is ChipGroup selectedChips) Assert.True(selectedChips.Selected[0]);
            var selectedHover = Paint(face);
            window.MouseMove(new Point(1, 1));
            var selectedRest = Paint(face);
            Assert.NotEqual(selectedRest, selectedHover);
            hit.Focus();
            window.KeyPress(Key.Space, RawInputModifiers.None, PhysicalKey.Space, null);
            Assert.Equal(selectedRest, Paint(face));
            window.KeyRelease(Key.Space, RawInputModifiers.None, PhysicalKey.Space, null);
            window.MouseMove(at);
            var hover = Paint(face);
            window.MouseDown(at, MouseButton.Left);
            var pressed = Paint(face);
            window.MouseUp(at, MouseButton.Left);
            if (control is UiToggle toggle) toggle.Value = !toggle.Value;
            window.KeyPress(Key.Space, RawInputModifiers.None, PhysicalKey.Space, null);
            Assert.Equal(pressed, Paint(face));
            window.KeyRelease(Key.Space, RawInputModifiers.None, PhysicalKey.Space, null);
        }
        finally
        {
            window.Close();
            Anim.Reduced = reduced;
        }
    }

    [AvaloniaTheory]
    [InlineData("toggle")]
    [InlineData("segmented")]
    [InlineData("chips")]
    public void ToggleFamilyPreviewPaintsHoverAndPressed(string kind)
    {
        var reduced = Anim.Reduced;
        Anim.Reduced = true;
        var (window, _, control, hit, face) = MakeToggleControl(kind);
        try
        {
            void Preview(string state)
            {
                if (control is UiToggle toggle) toggle.ForcePreview(state);
                else if (control is SegmentedControl segmented) segmented.ForcePreview(state);
                else ((ChipGroup)control).ForcePreview(state);
            }
            var at = Center(hit, window);
            window.MouseMove(at);
            var hover = Paint(face);
            window.MouseDown(at, MouseButton.Left);
            var pressed = Paint(face);
            window.MouseUp(at, MouseButton.Left);
            window.MouseMove(new Point(1, 1));
            Preview("Hover");
            AssertPaintClose(hover, Paint(face));
            Preview("Pressed");
            AssertPaintClose(pressed, Paint(face));
        }
        finally
        {
            window.Close();
            Anim.Reduced = reduced;
        }
    }

    [AvaloniaTheory]
    [InlineData("toggle")]
    [InlineData("segmented")]
    [InlineData("chips")]
    public void ToggleFamilyReversesFadeFromCurrentPaint(string kind)
    {
        var reduced = Anim.Reduced;
        var driver = Anim.FrameDriverForTesting;
        var frames = new List<Action<double>>();
        Anim.Reduced = false;
        // Fades are stepped by hand, so a slow PC cannot finish one before it is sampled.
        Anim.FrameDriverForTesting = frames.Add;
        var (window, _, _, hit, face) = MakeToggleControl(kind);
        try
        {
            // Moves the pointer, then steps only the fades that move started.
            List<Action<double>> Move(Point to, double progress)
            {
                var before = frames.Count;
                window.MouseMove(to);
                var started = frames.Skip(before).ToList();
                foreach (var frame in started) frame(progress);
                return started;
            }
            var at = Center(hit, window);
            var away = new Point(1, 1);
            Move(away, 1);
            var rest = Paint(face);
            Move(at, 1);
            var hover = Paint(face);
            Move(away, 1);
            var entering = Move(at, 0.5);
            var midway = Paint(face);
            Assert.NotEqual(rest, midway);
            Assert.NotEqual(hover, midway);
            var exiting = Move(away, 0);
            AssertPaintClose(midway, Paint(face));
            foreach (var frame in entering) frame(1);
            AssertPaintClose(midway, Paint(face));
            foreach (var frame in exiting) frame(1);
            Assert.Equal(rest, Paint(face));
        }
        finally
        {
            window.Close();
            Anim.FrameDriverForTesting = driver;
            Anim.Reduced = reduced;
        }
    }
}
