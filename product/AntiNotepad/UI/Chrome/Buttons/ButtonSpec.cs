// Describes the content and geometry of a shared chrome button.
using Avalonia.Controls;
using Avalonia.Media;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Chrome.Buttons;

internal enum ButtonKind { Icon, Content, Text, Count, Dot }

/// <summary>Supplies the state and content needed to construct a chrome button.</summary>
internal sealed record ButtonSpec
{
    public ButtonKind Kind { get; init; } = ButtonKind.Icon;
    public string? Label { get; init; }
    public int Count { get; init; }
    public bool Selected { get; init; }
    public bool Filled { get; init; }
    public Color? FilledColor { get; init; }
    public Color? EmptyColor { get; init; }
    public FontWeight Weight { get; init; } = Typography.Regular;
    public bool Underline { get; init; }
    public Avalonia.Thickness LabelMargin { get; init; }
    public Control? Content { get; init; }
    public Icon? Icon { get; init; }
    public string? Name { get; init; }
    public Action? Click { get; init; }
    public double Width { get; init; } = ButtonTokens.Target;
    public double Height { get; init; } = ButtonTokens.Target;
    public double Radius { get; init; } = ButtonTokens.IconRadius;
    public bool Toggled { get; init; }
    public Icon? ToggledIcon { get; init; }
    public Color? Color { get; init; }
    public Color? Highlight { get; init; }
}
