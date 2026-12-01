// Describes the options and current value for a stock choice field.
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Lists;

/// <summary>Pairs the stored value with its visible label.</summary>
internal sealed record ChoiceOption(string Value, string Label);

/// <summary>Supplies the choices, selected value, and accessible name for a field.</summary>
internal sealed record ChoiceSpec
{
    public IReadOnlyList<ChoiceOption> Options { get; init; } = [];
    public string SelectedValue { get; init; } = "";
    public string Placeholder { get; init; } = "Choose an option";
    public string? FallbackLabel { get; init; }
    public string Name { get; init; } = "Choice";
    public Action<string>? Changed { get; init; }
    public double MinWidth { get; init; } = ListTokens.ChoiceMinWidth;
}
