// Content and behavior for a modal dialog.
namespace AntiNotepad.UI.Controls.Dialogs;

/// <summary>Describes a dialog and its available choices.</summary>
internal sealed record DialogSpec(string Title, string Body, string Primary, string? Secondary = null,
    string? Detail = null, bool Danger = false, bool ScrimDismiss = false);
