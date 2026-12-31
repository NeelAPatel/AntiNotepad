// Checks toast pointer feedback through Avalonia input.
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Dialogs;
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
public class HoverControlTests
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
}

