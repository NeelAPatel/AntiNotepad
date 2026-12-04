// Forwards shared page operations to the Settings window.
using Avalonia.Controls;
using AntiNotepad.Model;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Lists;
namespace AntiNotepad.UI.Settings;
/// <summary>Provides shared page services without owning their state.</summary>
internal sealed class SettingsContext(SettingsWindow window)
{
    internal SettingsWindow Window => window;
    internal string? ShortcutUndoTarget => window.ShortcutUndoTarget;
    internal bool ApplyShortcut(ShortcutDefinition definition, string text) => window.ApplyShortcut(definition, text);
    internal void ResetShortcut(string id) => window.ResetShortcut(id);
    internal void ResetAllShortcuts() => window.ResetAllShortcuts();
    internal void UndoShortcutReset() => window.UndoShortcutReset();
    internal string? PendingNotesFolder { get => window.PendingNotesFolder; set => window.PendingNotesFolder = value; }
    internal string? NotesError { get => window.NotesError; set => window.NotesError = value; }
    internal string? NotesSuccess => window.NotesSuccess;
    internal string? NotesNotice { get => window.NotesNotice; set => window.NotesNotice = value; }
    internal bool NotesFolderRestartPending { get => window.NotesFolderRestartPending; set => window.NotesFolderRestartPending = value; }
    internal void ChooseNotesFolder() => window.ChooseNotesFolder();
    internal void MoveNotes(string target) => window.MoveNotes(target);
    internal void UseFolder(string target) => window.UseFolder(target);
    internal void OpenNotesFolder() => window.OpenNotesFolder();
    internal void OpenFolder(string path) => window.OpenFolder(path);

    internal Palette P => window.P;
    internal Model.Settings S => window.S;
    internal SettingsService SettingsService => window.Service;
    internal ShortcutMap Shortcuts => window.Shortcuts;
    internal ISettingsHost Host => window.Host;
    internal NotesSession Notes => window.Notes;
    internal MotionPreview Preview => window.SharedPreview;
    internal bool SoftwareRendering => window.SoftwareRendering;
    internal Control PreparePreview(bool feel)
    {
        if (Preview.Parent is Panel old) old.Children.Remove(Preview);
        Preview.UseSamples(feel);
        return Preview;
    }
    internal void Set(Action change, bool rows = false) => window.Set(change, rows);
    internal void SetLanguageEnabled(string id) => window.SetLanguageEnabled(id);
    internal void Refresh() => window.Refresh();
    internal void RebuildWithFocus(Action rebuild) => window.RebuildWithFocus(rebuild);
    internal SettingsEntry? Row(Func<Control?>? icon, string title, string? description, Func<Control?>? control, Func<string?>? describe = null, Func<string, bool>? descriptionMatches = null) => window.Row(icon, title, description, control, describe, descriptionMatches);
    internal SettingsEntry? SubRow(string? title, Func<Control> control, bool wide = false, string? searchTag = null, string? stableKey = null) => window.SubRow(title, control, wide, searchTag, stableKey);
    internal SettingsEntry?[] Expander(string key, Func<Control?>? icon, string title, string? description, string value, params Func<SettingsEntry?>?[] subs) => window.Expander(key, icon, title, description, value, subs);
    internal Border Card(params SettingsEntry?[] entries) => window.Card(entries);
    internal Button TextButton(string text, Action click, bool primary = false) => window.TextButton(text, click, primary);
    internal Control Choices(IReadOnlyList<(string Value, string Label)> options, string current, Action<string> pick) => window.Choices(options, current, pick);
    internal Control Dropdown(IReadOnlyList<(string Value, string Label)> options, string current, Action<string> pick, double minWidth = ListTokens.ChoiceMinWidth) => window.Dropdown(options, current, pick, minWidth);
    internal Control ReadOnlyPath(string path) => window.ReadOnlyPath(path);
    internal Control Tile(Control picture, string label, bool selected, Action click, double width) => window.Tile(picture, label, selected, click, width);
    internal Control Heading(string text) => window.Heading(text);
    internal Control Group(string text) => window.Group(text);
    internal Control Fl(Icon icon) => Parts.SettingsIcons.Fl(P, icon);
}
