// Checks toast pointer feedback through Avalonia input.
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Dialogs;
using AntiNotepad.UI.Controls.Settings;
using AntiNotepad.UI.Controls.Lists;
using AntiNotepad.UI.Controls.Buttons;
using AntiNotepad.Motion;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Automation;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using Xunit;

namespace AntiNotepad.Tests;

/// <summary>Checks the action cell while held and after a drag away.</summary>
public partial class HoverControlTests
{
    [AvaloniaTheory]
    [InlineData("shared")]
    [InlineData("row")]
    [InlineData("toast")]
    public void ClickAndStayKeepsHover(string kind)
    {
        var reduced = Anim.Reduced;
        Anim.Reduced = true;
        var palette = Palette.Get("paper", false);
        Border face;
        Button button;
        Control? host = null;
        if (kind == "shared")
        {
            button = UiButton.Plain(new TextBlock { Text = "button" }, palette, 100, 40);
            face = (Border)button.Content!;
        }
        else if (kind == "row")
        {
            face = new Border { Background = Brushes.Transparent };
            button = RowButton.Create(palette, face, new Border(), "row");
            button.Width = 100;
            button.Height = 40;
        }
        else
        {
            var pill = Toast.Pill(palette, new ToastSpec("message", Action: "Undo"), null, out _);
            host = pill;
            button = pill.GetLogicalDescendants().OfType<Button>().Single(b => AutomationProperties.GetName(b) == "Undo");
            face = (Border)button.Content!;
        }
        face.Transitions = null;
        var window = new Window { Width = 400, Height = 200, Content = host ?? button };
        try
        {
            window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
            var at = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
            window.MouseMove(at);
            var hover = (ISolidColorBrush)face.Background!;
            var color = hover.Color;
            var opacity = hover.Opacity;
            window.MouseDown(at, MouseButton.Left);
            window.MouseUp(at, MouseButton.Left);
            var after = (ISolidColorBrush)face.Background!;
            Assert.Equal((color, opacity), (after.Color, after.Opacity));
        }
        finally { window.Close(); Anim.Reduced = reduced; }
    }

    [AvaloniaFact]
    public void SharedButtonShowsKeyboardPressAwayFromPointer()
    {
        var reduced = Anim.Reduced;
        Anim.Reduced = true;
        var palette = Palette.Get("paper", false);
        var button = UiButton.Plain(new TextBlock { Text = "button" }, palette, 100, 40);
        var face = (Border)button.Content!;
        var window = new Window { Width = 400, Height = 200, Content = button };
        try
        {
            window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
            window.MouseMove(new Point(1, 1));
            button.Focus();
            window.KeyPress(Key.Space, RawInputModifiers.None, PhysicalKey.Space, null);
            Assert.Equal(ButtonPaint.Face(ButtonStyle.Plain, ButtonState.Pressed, palette).Fill,
                ((ISolidColorBrush)face.Background!).Color);
        }
        finally { window.Close(); Anim.Reduced = reduced; }
    }

    [AvaloniaFact]
    public void AttachedSelectedRowPaintsImmediately()
    {
        var row = new RowHighlight(Palette.Get("paper", false), new TextBlock { Text = "row" }, typeof(ListBoxItem));
        var item = new ListBoxItem { IsSelected = true, Content = row };
        var window = new Window { Content = item };
        try
        {
            window.Show();
            Assert.NotEqual(0, ((ISolidColorBrush)row.Tint.Background!).Color.A);
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void ToastPressClearsAfterDrag(bool dark)
    {
        var pill = Toast.Pill(Palette.Get("paper", dark), new ToastSpec("message", Action: "Undo"), null, out _);
        var button = pill.GetLogicalDescendants().OfType<Button>().Single(b => AutomationProperties.GetName(b) == "Undo");
        var face = (Border)button.Content!;
        face.Transitions = null;
        var window = new Window { Width = 400, Height = 200, Content = pill };
        try
        {
            window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
            var at = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
            window.MouseMove(at);
            var hover = ((ISolidColorBrush)face.Background!).Opacity;
            window.MouseDown(at, MouseButton.Left);
            var pressed = ((ISolidColorBrush)face.Background!).Opacity;
            window.MouseMove(new Point(1, 1));
            window.MouseUp(new Point(1, 1), MouseButton.Left);
            var released = ((ISolidColorBrush)face.Background!).Opacity;
            Assert.True(pressed > hover, $"held: hover={hover}, pressed={pressed}");
            Assert.Equal(0, released);
        }
        finally { window.Close(); }
    }
    /// <summary>Creates each control in a bounded host for input and paint checks.</summary>
    private static (Window Window, Panel Parent, Button Button, Border Face) MakeControl(string kind, bool instant = true)
    {
        var palette = Palette.Get("paper", false);
        Button button;
        Border face;
        Control content;
        if (kind == "shared")
        {
            button = UiButton.Plain(new TextBlock { Text = "button" }, palette, 100, 40);
            face = (Border)button.Content!;
            content = button;
        }
        else if (kind == "row")
        {
            face = new Border { Background = Brushes.Transparent };
            button = RowButton.Create(palette, face, new Border(), "row");
            button.Width = 100;
            button.Height = 40;
            content = button;
        }
        else
        {
            content = Toast.Pill(palette, new ToastSpec("message", Action: "Undo"), null, out _);
            button = content.GetLogicalDescendants().OfType<Button>().Single(b => AutomationProperties.GetName(b) == "Undo");
            face = (Border)button.Content!;
        }
        if (instant) face.Transitions = null;
        var parent = new Canvas();
        Canvas.SetLeft(content, 100);
        Canvas.SetTop(content, 60);
        parent.Children.Add(content);
        var window = new Window { Width = 400, Height = 200, Content = parent };
        window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
        return (window, parent, button, face);
    }

    private static (Color Color, double Opacity, double FaceOpacity) Paint(Border face)
    {
        var brush = (ISolidColorBrush)face.Background!;
        return (brush.Opacity == 0 || brush.Color.A == 0 ? Colors.Transparent : brush.Color, brush.Opacity == 0 || brush.Color.A == 0 ? 0 : brush.Opacity, face.Opacity);
    }

    private static Point Center(Button button, Window window) =>
        button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;

    [AvaloniaTheory]
    [InlineData("shared")]
    [InlineData("row")]
    [InlineData("toast")]
    public void DragReleaseAndCaptureLossPaintCorrectly(string kind)
    {
        var reduced = Anim.Reduced; Anim.Reduced = true;
        var (window, _, button, face) = MakeControl(kind);
        try
        {
            var at = Center(button, window);
            var away = new Point(1, 1);
            var rest = Paint(face);
            IPointer? pointer = null;
            button.AddHandler(InputElement.PointerPressedEvent, (_, e) => pointer = e.Pointer, Avalonia.Interactivity.RoutingStrategies.Tunnel, true);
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
            Assert.Equal(rest, Paint(face));
            window.MouseMove(at);
            window.MouseDown(at, MouseButton.Left);
            window.MouseMove(away);
            window.MouseUp(away, MouseButton.Left);
            Assert.Equal(rest, Paint(face));
        }
        finally { window.Close(); Anim.Reduced = reduced; }
    }

    [AvaloniaTheory]
    [InlineData("shared", false)]
    [InlineData("shared", true)]
    [InlineData("row", false)]
    [InlineData("row", true)]
    [InlineData("toast", false)]
    [InlineData("toast", true)]
    public void ParentDisableClearsInteraction(string kind, bool pressed)
    {
        var reduced = Anim.Reduced; Anim.Reduced = true;
        var (window, parent, button, face) = MakeControl(kind);
        try
        {
            var at = Center(button, window);
            var rest = Paint(face);
            window.MouseMove(at);
            if (pressed) window.MouseDown(at, MouseButton.Left);
            parent.IsEnabled = false;
            var disabled = Paint(face);
            if (kind == "shared") Assert.True(disabled.FaceOpacity < rest.FaceOpacity);
            else Assert.Equal(rest, disabled);
        }
        finally { window.Close(); Anim.Reduced = reduced; }
    }

    [AvaloniaTheory]
    [InlineData("shared")]
    [InlineData("row")]
    [InlineData("toast")]
    public void RemovalClearsPressedPaint(string kind)
    {
        var reduced = Anim.Reduced; Anim.Reduced = true;
        var (window, parent, button, face) = MakeControl(kind);
        try
        {
            var rest = Paint(face);
            var at = Center(button, window);
            window.MouseMove(at);
            window.MouseDown(at, MouseButton.Left);
            Assert.NotEqual(rest, Paint(face));
            parent.Children.Clear();
            Assert.Equal(rest, Paint(face));
        }
        finally { window.Close(); Anim.Reduced = reduced; }
    }

    [AvaloniaTheory]
    [InlineData("shared")]
    [InlineData("row")]
    [InlineData("toast")]
    public void KeyboardPressAndReleaseAwayFromPointer(string kind)
    {
        var reduced = Anim.Reduced; Anim.Reduced = true;
        var (window, _, button, face) = MakeControl(kind);
        try
        {
            window.MouseMove(new Point(1, 1));
            var rest = Paint(face);
            button.Focus();
            window.KeyPress(Key.Space, RawInputModifiers.None, PhysicalKey.Space, null);
            if (kind == "shared") Assert.NotEqual(rest, Paint(face));
            else Assert.Equal(rest, Paint(face));
            window.KeyRelease(Key.Space, RawInputModifiers.None, PhysicalKey.Space, null);
            Assert.Equal(rest, Paint(face));
        }
        finally { window.Close(); Anim.Reduced = reduced; }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void SharedKeyboardPressClearsOnFocusLossOrDisable(bool disable)
    {
        var reduced = Anim.Reduced; Anim.Reduced = true;
        var (window, parent, button, face) = MakeControl("shared");
        try
        {
            var rest = Paint(face);
            window.MouseMove(new Point(1, 1));
            button.Focus();
            window.KeyPress(Key.Space, RawInputModifiers.None, PhysicalKey.Space, null);
            Assert.NotEqual(rest, Paint(face));
            if (disable)
            {
                parent.IsEnabled = false;
                Assert.True(face.Opacity < rest.FaceOpacity);
                parent.IsEnabled = true;
                Assert.Equal(rest, Paint(face));
            }
            else
            {
                var other = new Button { Width = 50, Height = 30 };
                parent.Children.Add(other);
                other.Focus();
                Assert.Equal(rest, Paint(face));
            }
        }
        finally { window.Close(); Anim.Reduced = reduced; }
    }

    [AvaloniaTheory]
    [InlineData("row")]
    [InlineData("toast")]
    public void KeyboardPressWithPointerOverUsesPressedPaint(string kind)
    {
        var reduced = Anim.Reduced; Anim.Reduced = true;
        var (window, _, button, face) = MakeControl(kind);
        try
        {
            var at = Center(button, window);
            window.MouseMove(at);
            var hover = Paint(face);
            window.MouseDown(at, MouseButton.Left);
            var pressed = Paint(face);
            window.MouseUp(at, MouseButton.Left);
            button.Focus();
            window.KeyPress(Key.Space, RawInputModifiers.None, PhysicalKey.Space, null);
            Assert.Equal(pressed, Paint(face));
            window.KeyRelease(Key.Space, RawInputModifiers.None, PhysicalKey.Space, null);
            Assert.Equal(hover, Paint(face));
        }
        finally { window.Close(); Anim.Reduced = reduced; }
    }

    [AvaloniaFact]
    public void ToggledSharedButtonKeepsTonalPaintOnHover()
    {
        var reduced = Anim.Reduced; Anim.Reduced = true;
        var palette = Palette.Get("paper", false);
        var button = UiButton.Create(new ButtonSpec { Kind = ButtonKind.Content, Content = new TextBlock { Text = "pin" }, Toggled = true, Width = 100, Height = 40 }, palette);
        var face = (Border)button.Content!;
        var parent = new Canvas(); Canvas.SetLeft(button, 100); Canvas.SetTop(button, 60); parent.Children.Add(button);
        var window = new Window { Width = 400, Height = 200, Content = parent };
        try
        {
            window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
            window.MouseMove(Center(button, window));
            Assert.Equal(ButtonPaint.Face(ButtonStyle.Tonal, ButtonState.Hover, palette).Fill, ((ISolidColorBrush)face.Background!).Color);
        }
        finally { window.Close(); Anim.Reduced = reduced; }
    }

    [AvaloniaFact]
    public void SharedButtonReversesMidFadeFromCurrentPaint()
    {
        var reduced = Anim.Reduced; Anim.Reduced = false;
        var frames = new List<Action<double>>();
        Anim.FrameDriverForTesting = frame => frames.Add(frame);
        var (window, _, button, face) = MakeControl("shared");
        try
        {
            window.MouseMove(new Point(1, 1));
            foreach (var frame in frames.ToArray()) frame(1);
            var rest = Paint(face);
            window.MouseMove(Center(button, window));
            var entering = frames[^1];
            entering(0.5);
            var midway = Paint(face);
            Assert.NotEqual(rest, midway);
            window.MouseMove(new Point(1, 1));
            var exiting = frames[^1];
            Assert.Equal(midway, Paint(face));
            entering(1);
            Assert.Equal(midway, Paint(face));
            exiting(1);
            Assert.Equal(rest, Paint(face));
        }
        finally { window.Close(); Anim.FrameDriverForTesting = null; Anim.Reduced = reduced; }
    }

    [AvaloniaFact]
    public void SelectedRowRetainsTintWhileHovered()
    {
        var palette = Palette.Get("paper", false);
        var tint = new Border { Background = Brushes.Red };
        var face = new Border { Background = Brushes.Transparent };
        var button = RowButton.Create(palette, face, new Border(), "row", tint);
        button.Width = 100; button.Height = 40;
        var parent = new Canvas(); Canvas.SetLeft(button, 100); Canvas.SetTop(button, 60); parent.Children.Add(button);
        var window = new Window { Width = 400, Height = 200, Content = parent };
        try
        {
            window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
            window.MouseMove(Center(button, window));
            Assert.Equal(Colors.Red, ((ISolidColorBrush)tint.Background!).Color);
            Assert.NotEqual(0, ((ISolidColorBrush)face.Background!).Color.A);
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData("row")]
    [InlineData("toast")]
    public void BrushTransitionReversesFromCurrentPaint(string kind)
    {
        Window window;
        Button button;
        Border face;
        if (kind == "row")
        {
            var item = new SettingsItem(Palette.Get("paper", false), new SettingsItemSpec { Title = "row", Kind = SettingsItemKind.Navigate });
            button = item.Button!;
            face = (Border)((Grid)button.Content!).Children[0];
            item.Width = 200;
            var parent = new Canvas(); Canvas.SetLeft(item, 100); Canvas.SetTop(item, 60); parent.Children.Add(item);
            window = new Window { Width = 400, Height = 200, Content = parent };
            window.Show(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
        }
        else (window, _, button, face) = MakeControl(kind, instant: false);
        // A long fade leaves room for a slow PC: the mid-fade sample lands well before the end.
        foreach (var fade in face.Transitions!.OfType<Avalonia.Animation.TransitionBase>()) fade.Duration = TimeSpan.FromMilliseconds(600);
        try
        {
            var at = Center(button, window);
            double Alpha() { var brush = (ISolidColorBrush)face.Background!; return brush.Color.A / 255.0 * brush.Opacity; }
            // The headless clock stops asking for frames mid-fade unless the window is invalidated each step.
            void Tick(int delay) { for (var elapsed = 0; elapsed <= delay; elapsed += 10) { window.InvalidateVisual(); Dispatcher.UIThread.RunJobs(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(); Dispatcher.UIThread.RunJobs(); System.Threading.Thread.Sleep(10); } }
            window.MouseMove(new Point(1, 1));
            window.MouseMove(at); Tick(700);
            Assert.True(button.IsPointerOver);
            var hover = Alpha();
            window.MouseMove(new Point(1, 1)); Tick(700);
            window.MouseMove(at); Tick(200);
            var midway = Alpha();
            Assert.InRange(midway, 0.001, hover - 0.001);
            window.MouseMove(new Point(1, 1));
            Assert.InRange(Math.Abs(Alpha() - midway), 0, 0.01);
            Tick(700);
            Assert.InRange(Alpha(), 0, 0.001);
        }
        finally { window.Close(); }
    }

    private static void AssertPaintClose((Color Color, double Opacity, double FaceOpacity) expected, (Color Color, double Opacity, double FaceOpacity) actual, double tolerance = 0.005)
    {
        Assert.InRange(Math.Abs(expected.Color.A / 255.0 * expected.Opacity - actual.Color.A / 255.0 * actual.Opacity), 0, tolerance);
        Assert.InRange(Math.Abs(expected.Color.R - actual.Color.R) / 255.0, 0, tolerance);
        Assert.InRange(Math.Abs(expected.Color.G - actual.Color.G) / 255.0, 0, tolerance);
        Assert.InRange(Math.Abs(expected.Color.B - actual.Color.B) / 255.0, 0, tolerance);
    }

}

