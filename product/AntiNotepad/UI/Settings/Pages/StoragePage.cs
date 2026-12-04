// Builds the Storage Settings page.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Automation;
using Avalonia.Layout;
using Avalonia.Media;
using AntiNotepad.Model;
using AntiNotepad.Platform;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Inputs;
using AntiNotepad.UI.Controls.Toggles;
using AntiNotepad.UI.Settings.Parts;

namespace AntiNotepad.UI.Settings.Pages;

/// <summary>Builds the Storage page.</summary>
internal sealed class StoragePage : ISettingsPage
{
    public string Id => "storage";
    public string Name => "Storage";
    public Icon Icon => Icons.StorageTab;
    public void Build(StackPanel page, SettingsContext context, bool withPreview)
    {
        page.Children.Add(context.Group("Notes folder"));
        Control NotesFolderDetails()
        {
            var details = new StackPanel { Spacing = Space.S };
            details.Children.Add(context.ReadOnlyPath(context.Notes.DataFolder));

            if (context.PendingNotesFolder is { } target)
            {
                var pending = Controls.UiText.Create($"New location: {target}", context.P.Muted, Typography.Small);
                pending.TextWrapping = TextWrapping.Wrap;
                details.Children.Add(pending);
            }

            var error = context.NotesError ?? (context.NotesFolderRestartPending ? null : context.Notes.NotesLocationError);
            if (!string.IsNullOrWhiteSpace(error)) details.Children.Add(InlineNote(context, error, context.P.Error));
            if (!string.IsNullOrWhiteSpace(context.NotesSuccess)) details.Children.Add(InlineNote(context, context.NotesSuccess, context.P.Confirm));
            if (!string.IsNullOrWhiteSpace(context.NotesNotice)) details.Children.Add(InlineNote(context, context.NotesNotice, context.P.Muted));

            var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = Space.S };
            if (context.PendingNotesFolder is { } destination)
            {
                // The pending folder action: Cancel, then the accent action button at the right edge.
                actions.HorizontalAlignment = HorizontalAlignment.Right;
                actions.Children.Add(context.TextButton("Cancel", () => { context.PendingNotesFolder = null; context.NotesError = null; context.NotesNotice = null; context.NotesFolderRestartPending = false; context.Refresh(); }));
                var unavailable = context.Notes.NotesLocationError is not null;
                actions.Children.Add(context.TextButton(unavailable ? "Use this folder" : "Migrate notes",
                    () => { if (unavailable) context.UseFolder(destination); else context.MoveNotes(destination); }, primary: true));
            }
            else
            {
                if (context.Notes.NotesLocationError is null) actions.Children.Add(context.TextButton("Open", context.OpenNotesFolder));
                actions.Children.Add(context.TextButton(context.Notes.NotesLocationError is null ? "Change location…" : "Choose folder", context.ChooseNotesFolder));
            }
            details.Children.Add(actions);
            return details;
        }

        page.Children.Add(context.Card(context.Row(() => SettingsIcons.Fl(context.P, Icons.NotesFolder), "Notes folder", "Your notes are plain files here, saved as you type.", null),
            context.SubRow(null, NotesFolderDetails, wide: true, searchTag: "sub Notes folder location and move notes")));

        page.Children.Add(context.Group("Other locations"));
        NotesLocation.EnsureRecovered(context.Notes.DataFolder);
        var recovered = Path.Combine(context.Notes.DataFolder, "recovered");
        int? recoveredCount = null;
        string? recoveredDescription = null;
        string RecoveryDescription()
        {
            recoveredCount ??= RecoveredFileCount(recovered);
            return recoveredDescription ??= $"{recovered}\n{(recoveredCount is null ? "Unavailable" : recoveredCount == 0 ? "Empty" : $"{recoveredCount} {(recoveredCount == 1 ? "file" : "files")}")}\nNote files the app couldn't place. Open them in any text editor.";
        }
        bool RecoveryDescriptionMatches(string query)
        {
            const string suffix = "\nNote files the app couldn't place. Open them in any text editor.";
            if (recovered.Contains(query, StringComparison.OrdinalIgnoreCase) || suffix.Contains(query, StringComparison.OrdinalIgnoreCase)) return true;
            if (query.Contains('\n') || query.Any(char.IsDigit)
                || "Unavailable".Contains(query, StringComparison.OrdinalIgnoreCase)
                || "Empty".Contains(query, StringComparison.OrdinalIgnoreCase))
                return RecoveryDescription().Contains(query, StringComparison.OrdinalIgnoreCase);
            return false;
        }
        page.Children.Add(context.Card(
            context.Row(() => SettingsIcons.Fl(context.P, Icons.RecoveredNotes), "Recovered notes", null,
                () => context.TextButton("Open", () => context.OpenFolder(recovered)),
                RecoveryDescription, RecoveryDescriptionMatches),
            context.Row(() => SettingsIcons.Fl(context.P, Icons.AppData), "App data", $"{context.Notes.AppHome}\nLog file and the pointer to your notes folder.",
                () => context.TextButton("Open", () => context.OpenFolder(context.Notes.AppHome)))));
    }

    private static Control InlineNote(SettingsContext context, string text, Color color)
    {
        var label = new TextBlock { Text = text, FontSize = Typography.Small, Foreground = new SolidColorBrush(color), TextWrapping = TextWrapping.Wrap };
        return label;
    }

    private static int? RecoveredFileCount(string folder)
    {
        try { return Directory.Exists(folder) ? Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Count() : 0; }
        catch { return null; }
    }

}
