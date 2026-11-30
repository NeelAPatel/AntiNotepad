// Describes a bounded slider and its step.
namespace AntiNotepad.UI.Controls.Inputs;

/// <summary>Describes a bounded slider and its step.</summary>
internal sealed record SliderSpec(double Min = 0, double Max = 100, double Step = 1, double Value = 50, bool Ticks = false, Action<double>? Changed = null);
