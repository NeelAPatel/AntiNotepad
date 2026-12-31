// Checks input previews and keyboard behavior in a headless window.
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Lists;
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
    /// <summary>Reads the painted opacity of an input field's named wash.</summary>
    private static double InputWash(object control, string name)
    {
        var field = control.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        var border = (Border)field.GetValue(control)!;
        return ((ISolidColorBrush)border.Background!).Opacity;
    }

    [AvaloniaFact]
    public void InputPreviewPaintsRequestedStates()
    {
        var reduced = Anim.Reduced;
        Anim.Reduced = true;
        try
        {
            var palette = Palette.Get("paper", false);
            var text = new TextField(palette, new TextFieldSpec(Text: "hello", ClearButton: true));
            text.ForcePreview("Hover");
            Assert.True(InputWash(text, "_wash") > 0);
            text.ForcePreview("Clear hover");
            var clearHover = InputWash(text, "_clearWash");
            text.ForcePreview("Clear pressed");
            Assert.True(InputWash(text, "_clearWash") > clearHover);
            var number = new NumberField(palette, new NumberSpec());
            number.ForcePreview("Hover");
            var numberHover = InputWash(number, "_upWash");
            number.ForcePreview("Pressed (stepper)");
            Assert.True(InputWash(number, "_upWash") > numberHover);
            var slider = new SliderField(palette, new SliderSpec());
            slider.ForcePreview("Hover");
            var dot = (Border)((Border)slider.Thumb).Child!;
            Assert.Equal(FieldTokens.DotHover, dot.Width);
            slider.ForcePreview("Pressed/Dragging");
            Assert.Equal(FieldTokens.DotPressed, dot.Width);
        }
        finally
        {
            Anim.Reduced = reduced;
        }
    }

    [AvaloniaFact]
    public void InputKeyboardChangesValues()
    {
        var number = new NumberField(Palette.Get("paper", false), new NumberSpec(Value: 50));
        var slider = new SliderField(Palette.Get("paper", false), new SliderSpec(Value: 50));
        var panel = new StackPanel();
        panel.Children.Add(number);
        panel.Children.Add(slider);
        var window = new Window { Width = 400, Height = 200, Content = panel };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            number.Box.Focus();
            window.KeyPress(Key.Up, RawInputModifiers.None, PhysicalKey.ArrowUp, null);
            Assert.Equal(51, number.Value);
            slider.Rail.Focus();
            window.KeyPress(Key.Right, RawInputModifiers.None, PhysicalKey.ArrowRight, null);
            Assert.Equal(51, slider.Value);
        }
        finally
        {
            window.Close();
        }
    }
    [AvaloniaFact]
    public void ChoicePreviewHoverClearsWhenParentDisabled()
    {
        var reduced = Anim.Reduced;
        Anim.Reduced = true;
        var choice = new ChoiceField(Palette.Get("paper", false), new ChoiceSpec());
        var parent = new StackPanel();
        parent.Children.Add(choice);
        var window = new Window { Width = 400, Height = 200, Content = parent };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            choice.ForcePreview("Hover");
            Assert.NotEqual(0, Paint((Border)choice.GetType().GetField("_wash", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(choice)!).Color.A);
            parent.IsEnabled = false;
            Assert.Equal(0, Paint((Border)choice.GetType().GetField("_wash", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(choice)!).Color.A);
        }
        finally
        {
            window.Close();
            Anim.Reduced = reduced;
        }
    }

    [AvaloniaTheory]
    [InlineData("up")]
    [InlineData("down")]
    [InlineData("row")]
    public void InputPointerStatesPaintAfterInteraction(string kind)
    {
        var reduced = Anim.Reduced;
        Anim.Reduced = true;
        var palette = Palette.Get("paper", false);
        Control content;
        Control target;
        Border wash;
        if (kind == "row")
        {
            var row = new RowHighlight(palette, new TextBlock { Text = "row" });
            row.Background = Brushes.Transparent;
            row.Width = 150;
            row.Height = 40;
            content = target = row;
            wash = row.Wash;
        }
        else
        {
            var number = new NumberField(palette, new NumberSpec(Value: 50));
            content = number;
            target = kind == "up" ? number.Up : number.Down;
            var field = number.GetType().GetField(kind == "up" ? "_upWash" : "_downWash", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
            wash = (Border)field.GetValue(number)!;
        }
        var parent = new Canvas();
        Canvas.SetLeft(content, 100);
        Canvas.SetTop(content, 60);
        parent.Children.Add(content);
        var window = new Window { Width = 400, Height = 200, Content = parent };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            wash.Transitions = null;
            var at = target.TranslatePoint(new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), window)!.Value;
            var away = new Point(1, 1);
            window.MouseMove(at);
            var hover = Paint(wash);
            Assert.NotEqual(0, hover.Color.A * hover.Opacity);
            window.MouseDown(at, MouseButton.Left);
            window.MouseUp(at, MouseButton.Left);
            Assert.Equal(hover, Paint(wash));
            window.MouseDown(at, MouseButton.Left);
            window.MouseMove(away);
            window.MouseUp(away, MouseButton.Left);
            Assert.Equal(0, Paint(wash).Color.A * Paint(wash).Opacity);
            window.MouseMove(at);
            parent.IsEnabled = false;
            Assert.Equal(0, Paint(wash).Color.A * Paint(wash).Opacity);
        }
        finally
        {
            window.Close();
            Anim.Reduced = reduced;
        }
    }

}
