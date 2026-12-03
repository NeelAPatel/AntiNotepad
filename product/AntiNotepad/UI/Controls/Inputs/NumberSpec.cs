// Describes a bounded number field.
namespace AntiNotepad.UI.Controls.Inputs;

/// <summary>Describes a bounded number field.</summary>
internal sealed record NumberSpec(double Min = 0, double Max = 100, double Step = 1, double Value = 50, string Format = "0.################", Action<double>? Changed = null);
