// Describes a text field and its callbacks.
namespace AntiNotepad.UI.Controls.Inputs;

/// <summary>Describes a text field and its callbacks.</summary>
internal sealed record TextFieldSpec(string Text = "", string Placeholder = "", bool Search = false, bool ClearButton = false, bool ReadOnly = false, string? Name = null, Action<string>? Changed = null, Action<string>? Commit = null);
