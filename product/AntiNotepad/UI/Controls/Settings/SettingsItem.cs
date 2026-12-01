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

/// <summary>Captures display text that can change while a Settings row stays in place.</summary>
internal sealed record SettingsItemTextState(
    string? Description,
    Color DescriptionColor,
    double DescriptionHeight,
    string? Value,
    Color ValueColor,
    double ValueHeight);

/// <summary>A Settings row with optional whole-row action and keyboard focus ring.</summary>
internal sealed class SettingsItem : ContentControl
{
    private readonly Border _face;
    private readonly Border _ring;
    private readonly Grid? _descriptionHost;
    private readonly TextBlock? _descriptionText;
    private readonly Grid? _valueHost;
    private readonly TextBlock? _valueText;
    private readonly RotateTransform _turn = new();
    private Anim.Handle? _turnAnimation;
    private Anim.Handle? _textAnimation;
    private readonly List<TextChange> _textChanges = [];

    private sealed record TextChange(Grid Host, TextBlock Previous, TextBlock Current, double PreviousHeight);

    public Button? Button { get; }
    internal string StableKey { get; }
    internal Grid? DescriptionHost => _descriptionHost;
    internal TextBlock? DescriptionText => _descriptionText;
    internal TextBlock? ValueText => _valueText;
    internal Border Ring => _ring;

    public SettingsItem(Palette p, SettingsItemSpec spec)
    {
        StableKey = spec.Key ?? spec.Title;
        MinHeight = ChromeTokens.Size.SettingsPrimaryRowMinHeight;
        Control? trailing = spec.Trailing;
        Grid? valueHost = null;
        TextBlock? valueText = null;
        if (spec.Kind != SettingsItemKind.Plain)
        {
            var trail = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.M, VerticalAlignment = VerticalAlignment.Center };
            if (trailing is not null) trail.Children.Add(trailing);
            if (spec.Value is not null)
            {
                valueText = Text(spec.Value, SettingsPaint.Muted(p), Typography.Body);
                valueHost = TextHost(valueText);
                trail.Children.Add(valueHost);
            }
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
        _valueHost = valueHost;
        _valueText = valueText;
        var content = ContentGrid(p, spec, trailing, out var descriptionHost, out var descriptionText);
        _descriptionHost = descriptionHost;
        _descriptionText = descriptionText;
        _face = new Border
        {
            MinHeight = ChromeTokens.Size.SettingsPrimaryRowMinHeight,
            Padding = new Thickness(Space.L, Space.M),
            Background = SettingsPaint.Wash(p, false, false),
            Child = content,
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

    /// <summary>Captures the text that can change while this row keeps its identity.</summary>
    internal SettingsItemTextState CaptureTextState() => new(
        _descriptionText is null ? null : EmptyAsNull(_descriptionText.Text), _descriptionText is null ? default : TextColor(_descriptionText), _descriptionText?.Bounds.Height ?? 0,
        _valueText is null ? null : EmptyAsNull(_valueText.Text), _valueText is null ? default : TextColor(_valueText), _valueText?.Bounds.Height ?? 0);

    /// <summary>Layers changed text over its prior value until the rebuilt row is attached.</summary>
    internal bool PrepareTextMorph(SettingsItemTextState previous)
    {
        _textChanges.Clear();
        if (_descriptionHost is not null && _descriptionText is not null && previous.Description is not null)
            AddTextChange(_descriptionHost, _descriptionText, previous.Description, previous.DescriptionColor, previous.DescriptionHeight);
        if (_valueHost is not null && _valueText is not null && previous.Value is not null)
            AddTextChange(_valueHost, _valueText, previous.Value, previous.ValueColor, previous.ValueHeight);
        return _textChanges.Count > 0;
    }

    /// <summary>Fades changed text over 83 ms while its host moves between the old and new heights.</summary>
    internal void StartTextMorph()
    {
        if (_textChanges.Count == 0) return;
        _textAnimation?.Cancel();
        var changes = _textChanges.ToArray();
        var heights = changes.Select(change =>
        {
            change.Current.Measure(new Size(Math.Max(1, change.Host.Bounds.Width), double.PositiveInfinity));
            var from = change.PreviousHeight > 0 ? change.PreviousHeight : change.Host.Bounds.Height;
            return (change, from, to: change.Current.DesiredSize.Height);
        }).ToArray();

        void Step(double amount)
        {
            foreach (var (change, from, to) in heights)
            {
                change.Previous.Opacity = 1 - amount;
                change.Current.Opacity = amount;
                change.Host.Height = from + (to - from) * amount;
            }
        }
        void Finish()
        {
            foreach (var (change, _, _) in heights)
            {
                change.Host.Children.Remove(change.Previous);
                change.Current.Opacity = 1;
                change.Host.Height = double.NaN;
            }
            _textChanges.Clear();
        }
        _textAnimation = Anim.Run(this, MotionTokens.HoverWash, Step, Finish, easing: MotionTokens.Win11Enter);
    }

    private void AddTextChange(Grid host, TextBlock current, string? previous, Color previousColor, double previousHeight)
    {
        if (string.Equals(previous, EmptyAsNull(current.Text), StringComparison.Ordinal)) return;
        var prior = new TextBlock
        {
            Text = previous ?? "",
            Foreground = new SolidColorBrush(previousColor),
            FontSize = current.FontSize,
            FontWeight = current.FontWeight,
            TextWrapping = current.TextWrapping,
            VerticalAlignment = current.VerticalAlignment,
            HorizontalAlignment = current.HorizontalAlignment,
            Opacity = string.IsNullOrEmpty(previous) ? 0 : 1,
        };
        current.Opacity = 0;
        host.Children.Insert(0, prior);
        host.ClipToBounds = true;
        if (previousHeight > 0) host.Height = previousHeight;
        _textChanges.Add(new TextChange(host, prior, current, previousHeight));
    }

    private static Grid TextHost(TextBlock text) => new() { ClipToBounds = true, Children = { text } };

    private static string? EmptyAsNull(string? value) => string.IsNullOrEmpty(value) ? null : value;

    private static Color TextColor(TextBlock text) => (text.Foreground as SolidColorBrush)?.Color ?? default;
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
    private static Grid ContentGrid(Palette p, SettingsItemSpec spec, Control? trailing, out Grid? descriptionHost, out TextBlock? descriptionText)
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
        descriptionHost = null;
        descriptionText = null;
        if (!string.IsNullOrEmpty(spec.Description))
        {
            descriptionText = Text(spec.Description, SettingsPaint.Muted(p), Typography.Small);
            descriptionHost = TextHost(descriptionText);
            text.Children.Add(descriptionHost);
        }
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



