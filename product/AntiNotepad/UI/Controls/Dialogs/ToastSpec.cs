// Content and lifetime options for a transient message.
namespace AntiNotepad.UI.Controls.Dialogs;

/// <summary>Describes a toast and its optional action.</summary>
internal sealed record ToastSpec(string Text, ToastKind Kind = ToastKind.Neutral, string? Action = null,
    Action? OnAction = null, int? DurationMs = null, bool Persistent = false, TimerLook Look = TimerLook.Bar,
    bool Closable = true, bool Brief = false, bool EscDismisses = true);
