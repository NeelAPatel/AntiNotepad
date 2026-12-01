// Builds plain and actionable Settings rows.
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
using AntiNotepad.UI.Controls.Buttons;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Settings;

/// <summary>A Settings row with optional whole-row action and keyboard focus ring.</summary>
internal sealed class SettingsItem : ContentControl
{
    private readonly Border _face;
    private readonly Border _ring;
    private readonly RotateTransform _turn = new();
    private Anim.Handle? _turnAnimation;
    public Button? Button { get; }
    internal Border Ring => _ring;

    public SettingsItem(Palette p, SettingsItemSpec spec)
    {
        MinHeight = ChromeTokens.Size.SettingsPrimaryRowMinHeight;
        Control? trailing = spec.Trailing;
        if (spec.Kind != SettingsItemKind.Plain)
        {
            var trail = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.M, VerticalAlignment = VerticalAlignment.Center };
            if (trailing is not null) trail.Children.Add(trailing);
            if (spec.Value is not null) trail.Children.Add(Text(spec.Value, SettingsPaint.Muted(p), Typography.Body));
            trail.Children.Add(new Panel
            {
                Width = SettingsTokens.ChevronSize,
                Height = SettingsTokens.ChevronSize,
                RenderTransform = _turn,
                RenderTransformOrigin = RelativePoint.Center,
                Children = { Marks.Make(spec.Kind == SettingsItemKind.Expand ? Marks.ChevronDownData : Marks.ChevronRightData, new SolidColorBrush(SettingsPaint.Chevron(p))) }
            });
            trailing = trail;
        }
        _face = new Border
        {
            MinHeight = ChromeTokens.Size.SettingsPrimaryRowMinHeight,
            Padding = new Thickness(Space.L, Space.M),
            Background = SettingsPaint.Wash(p, false, false),
            Child = ContentGrid(p, spec, trailing),
            Transitions = new Transitions { new BrushTransition { Property = Border.BackgroundProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.Win11Faster) } }
        };
        _ring = RowButton.Ring(p);
        if (spec.Kind == SettingsItemKind.Plain) Content = _face;
        else
        {
            Button = RowButton.Create(p, _face, _ring, spec.Name ?? spec.Title);
            Content = Button;
        }
        Transitions = new Transitions { new DoubleTransition { Property = OpacityProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.PillFade) } };
        PropertyChanged += (_, e) => { if (e.Property != IsEffectivelyEnabledProperty) return; Opacity = IsEffectivelyEnabled ? 1 : Paint.DisabledIcon; if (Button is not null) Button.Cursor = new Cursor(IsEffectivelyEnabled ? StandardCursorType.Hand : StandardCursorType.Arrow); };
        IsEnabled = !spec.Disabled;
        Opacity = spec.Disabled ? Paint.DisabledIcon : 1;
    }
    internal void SetFocus(NavigationMethod method) => _ring.Opacity = method is NavigationMethod.Tab or NavigationMethod.Directional ? 1 : 0;
    /// <summary>Turns an expander's mark, respecting reduced motion.</summary>
    public void SetOpen(bool value, bool instant = false)
    {
        _turnAnimation?.Cancel();
        var from = _turn.Angle; var to = value ? 180 : 0;
        if (instant || Anim.Reduced) { _turn.Angle = to; return; }
        _turnAnimation = Anim.Run(this, MotionTokens.Win11Fast, t => _turn.Angle = from + (to - from) * t, () => _turn.Angle = to, easing: MotionTokens.Win11Enter);
    }
    internal static TextBlock Text(string text, Color color, double size, FontWeight? weight = null) => new() { Text = text, Foreground = new SolidColorBrush(color), FontSize = size, FontWeight = weight ?? Typography.Regular, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
    private static Grid ContentGrid(Palette p, SettingsItemSpec spec, Control? trailing)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        if (spec.IconSlot)
        {
            var slot = new Panel { Width = SettingsTokens.RowIconSlot, Height = SettingsTokens.RowIconSlot, Margin = new Thickness(0, 0, Space.L, 0), VerticalAlignment = VerticalAlignment.Center };
            if (spec.IconControl is { } iconControl) slot.Children.Add(iconControl);
            else if (spec.Icon is not null) slot.Children.Add(new GlyphIcon(spec.Icon, Contrast.EnsureOn(p.Ink, p.Surface, Contrast.Mark), SettingsTokens.RowIconSlot));
            grid.Children.Add(slot);
        }
        var text = new StackPanel { Spacing = Space.Nudge, VerticalAlignment = VerticalAlignment.Center };
        text.Children.Add(Text(spec.Title, SettingsPaint.Title(p), Typography.Large, Typography.Strong));
        if (!string.IsNullOrEmpty(spec.Description)) text.Children.Add(Text(spec.Description, SettingsPaint.Muted(p), Typography.Small));
        Grid.SetColumn(text, 1); grid.Children.Add(text);
        if (trailing is not null)
        {
            trailing.Margin = new Thickness(Space.L, 0, 0, 0); trailing.VerticalAlignment = VerticalAlignment.Center; Grid.SetColumn(trailing, 2); grid.Children.Add(trailing);
            if (trailing is not StackPanel)
            {
                grid.SizeChanged += (_, e) =>
                {
                    var thin = e.NewSize.Width < SettingsTokens.NarrowRow;
                    if (thin == (Grid.GetRow(trailing) == 1)) return;
                    grid.RowDefinitions = thin ? new RowDefinitions("Auto,Auto") : new RowDefinitions();
                    Grid.SetRow(trailing, thin ? 1 : 0); Grid.SetColumn(trailing, thin ? 1 : 2); Grid.SetColumnSpan(trailing, thin ? 2 : 1);
                    trailing.Margin = thin ? new Thickness(0, Space.S, 0, 0) : new Thickness(Space.L, 0, 0, 0);
                    trailing.HorizontalAlignment = thin ? HorizontalAlignment.Left : HorizontalAlignment.Right;
                };
            }
        }
        return grid;
    }
}



