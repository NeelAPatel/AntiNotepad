// Shared whole-row interaction layers for Settings and navigation.
using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Settings;

namespace AntiNotepad.UI.Controls.Buttons;

/// <summary>Builds a row with independent tint, pointer wash and keyboard ring layers.</summary>
internal static class RowButton
{
    public static Button Create(Palette p, Border face, Border ring, string name, Border? tint = null)
    {
        var layers = new Grid();
        if (tint is not null) layers.Children.Add(tint);
        layers.Children.Add(face); layers.Children.Add(ring);
        var button = new Button
        {
            Content = layers,
            Padding = default,
            BorderThickness = default,
            Background = Brushes.Transparent,
            FocusAdorner = null,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch,
            Cursor = new Cursor(StandardCursorType.Hand),
            Template = new FuncControlTemplate<Button>((parent, _) => new ContentPresenter { Content = parent.Content })
        };
        AutomationProperties.SetName(button, name);
        void Wash() { if (button.IsEffectivelyEnabled) face.Background = SettingsPaint.Wash(p, button.IsPointerOver, button.IsPressed); }
        button.PointerEntered += (_, _) => Wash(); button.PointerExited += (_, _) => Wash();
        button.AddHandler(InputElement.PointerPressedEvent, (_, _) => Wash(), RoutingStrategies.Tunnel, true);
        button.AddHandler(InputElement.PointerReleasedEvent, (_, _) => Wash(), RoutingStrategies.Tunnel, true);
        button.GotFocus += (_, e) => ring.Opacity = e.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional ? 1 : 0;
        button.LostFocus += (_, _) => ring.Opacity = 0;
        return button;
    }

    public static Border Ring(Palette p) => new()
    {
        Margin = new Thickness(Shape.Thick),
        CornerRadius = new CornerRadius(Shape.Control),
        BorderThickness = new Thickness(Shape.Thick),
        BorderBrush = SettingsPaint.Ring(p),
        IsHitTestVisible = false,
        Opacity = 0,
        Transitions = new Transitions { new DoubleTransition { Property = Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.Win11Faster) } }
    };
}
