// Connects notes-folder actions to the Settings window.
using AntiNotepad.Platform;
using Avalonia.Platform.Storage;

namespace AntiNotepad.UI.Settings;

internal sealed partial class SettingsWindow
{
    internal async void ChooseNotesFolder()
    {
        try
        {
            var selected = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = "Choose notes folder", AllowMultiple = false });
            var folder = selected.FirstOrDefault()?.Path.LocalPath;
            if (_notesFolder.Choose(folder, _notes.DataFolder)) Refresh();
        }
        catch (Exception ex) { _notesFolder.ChooseFailed(ex.Message); Refresh(); }
    }

    internal void MoveNotes(string target)
    {
        _notesFolder.Move(new NotesFolderPort(_host, _notes), target);
        Refresh();
    }

    internal void UseFolder(string target)
    {
        _notesFolder.UseFolder(new NotesFolderPort(_host, _notes), target);
        Refresh();
    }

    internal void OpenNotesFolder() => OpenFolder(_notes.DataFolder);

    internal void OpenFolder(string path)
    {
        try
        {
            if (!Directory.Exists(path)) { _host.Toast($"Folder is unavailable · {path}"); return; }
            DesktopPlatform.OpenFolder(path);
        }
        catch (Exception ex) { _host.Toast("Couldn't open folder · " + ex.Message); }
    }
}
