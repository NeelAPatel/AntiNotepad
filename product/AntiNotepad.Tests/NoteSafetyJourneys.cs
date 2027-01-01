// Walks the ways a note could be lost, through real keys and clicks, and checks what the app put on disk.
using AntiNotepad.Model;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using AvaloniaEdit;
using Xunit;

namespace AntiNotepad.Tests;

/// <summary>
/// One test per risk. None of them saves for the app: each waits for the app's own save or a normal quit,
/// then loads the folder with a new Store.
/// </summary>
public class NoteSafetyJourneys
{
    private const RawInputModifiers CtrlShift = RawInputModifiers.Control | RawInputModifiers.Shift;

    [AvaloniaFact]
    public async Task TypedTextIsAutosaved()
    {
        using var harness = new PadHarness();
        var note = new Note();
        harness.Seed(data => data.Stack.Add(note));
        var pad = harness.Open();
        await FocusEditor(harness);

        pad.KeyTextInput("typed by the robot");

        // The body is written before the index, so wait for both.
        await harness.WaitForDisk(
            disk => disk.TextOf(note.Id) == "typed by the robot" && disk.Index.Stack is [{ Blank: false }],
            "the typed text and its index entry");
        Assert.False(harness.HasQuit);
        Assert.Equal("typed by the robot", Assert.Single(harness.Reload().Stack).Text);
    }

    [AvaloniaFact]
    public async Task DeletedNoteCanBeRestoredAfterRestart()
    {
        using var harness = new PadHarness();
        var kept = new Note { Text = "kept note" };
        var note = new Note { Text = "note to restore" };
        harness.Seed(data => data.Stack.AddRange([kept, note]));
        harness.Open();

        harness.Click("Delete note");
        PadHarness.WaitFor(() => harness.Store.Data.Trash.Any(n => n.Id == note.Id));
        harness.Restart();
        var before = harness.Reload();
        Assert.Contains(before.Trash, n => n.Id == note.Id);
        Assert.DoesNotContain(before.Stack, n => n.Id == note.Id);

        await OpenTrash(harness, count: 1);
        harness.Press(PhysicalKey.Enter);

        await harness.WaitForDisk(disk => disk.Index.Stack.Any(n => n.Id == note.Id), "the note back in the stack");
        var after = harness.Reload();
        Assert.Equal("note to restore", Assert.Single(after.Stack, n => n.Id == note.Id).Text);
        Assert.DoesNotContain(after.Trash, n => n.Id == note.Id);
    }

    [AvaloniaFact]
    public async Task DeleteForeverRemovesOnlyTheChosenNote()
    {
        using var harness = new PadHarness();
        var current = new Note { Text = "current note" };
        var spared = new Note { Text = "spared trash note", Deleted = DateTime.Now };
        var chosen = new Note { Text = "chosen trash note", Deleted = DateTime.Now };
        harness.Seed(data =>
        {
            data.Stack.Add(current);
            data.Trash.AddRange([spared, chosen]);
        });
        harness.Open();
        Assert.True(File.Exists(harness.BodyPath(chosen.Id)));

        await OpenTrash(harness, count: 2);
        harness.Press(PhysicalKey.ArrowDown);
        harness.Press(PhysicalKey.Delete, RawInputModifiers.Control);

        await harness.WaitForDisk(
            disk => disk.Index.Trash.All(n => n.Id != chosen.Id) && !File.Exists(harness.BodyPath(chosen.Id)),
            "no trace of the chosen note");
        var after = harness.Reload();
        Assert.Equal("spared trash note", Assert.Single(after.Trash).Text);
        Assert.Equal("current note", Assert.Single(after.Stack).Text);
    }

    [AvaloniaFact]
    public async Task MovedNoteKeepsItsNewPlace()
    {
        using var harness = new PadHarness();
        Note[] notes = [new() { Text = "one" }, new() { Text = "two" }, new() { Text = "three" }];
        harness.Seed(data =>
        {
            data.Stack.AddRange(notes);
            // Move has no default key, so the disposable settings give it one.
            data.Settings.ShortcutOverrides["move-earlier"] = "F7";
            data.Settings.ShortcutOverrides["move-later"] = "F8";
        });
        harness.Open();

        // The newest note is current; moving it back and forth would end where it began, so check each move.
        harness.Press(PhysicalKey.F7);
        await harness.WaitForDisk(disk => Order(disk.Index.Stack) == Order([notes[0], notes[2], notes[1]]), "the note one place earlier");
        Assert.Equal(["one", "three", "two"], harness.Reload().Stack.Select(n => n.Text));

        harness.Press(PhysicalKey.F8);
        await harness.WaitForDisk(disk => Order(disk.Index.Stack) == Order(notes), "the note one place later");
        Assert.Equal(["one", "two", "three"], harness.Reload().Stack.Select(n => n.Text));
    }

    [AvaloniaFact]
    public async Task ClearedSlotCanBeUndone()
    {
        using var harness = new PadHarness();
        var note = new Note { Text = "slot note" };
        harness.Seed(data =>
        {
            data.Stack.AddRange([new Note { Text = "stack note" }, note]);
            // Keep in slot has no default key; one digit stands for all nine.
            data.Settings.ShortcutOverrides["keep-slot"] = "Ctrl+Shift+1";
        });
        harness.Open();

        harness.Press(PhysicalKey.Digit1, CtrlShift);
        await harness.WaitForDisk(disk => disk.Index.Slots[0].Id == note.Id, "the note in slot 1");
        harness.Click("Clear slot 1");
        await harness.WaitForDisk(disk => disk.TextOf(note.Id) == "" && disk.Index.Trash.Count == 1, "an empty slot 1");

        harness.Press(PhysicalKey.Z, RawInputModifiers.Control);

        await harness.WaitForDisk(disk => disk.TextOf(note.Id) == "slot note" && disk.Index.Trash.Count == 0, "the slot text back");
        var after = harness.Reload();
        Assert.Equal("slot note", after.Slots[0].Text);
        Assert.Empty(after.Trash);
    }

    [AvaloniaFact]
    public async Task BlockedSaveKeepsTextAndRetrySaves()
    {
        using var harness = new PadHarness();
        var note = new Note { Text = "old text" };
        harness.Seed(data => data.Stack.Add(note));
        var pad = harness.Open();
        var editor = await FocusEditor(harness);

        // Another program holding the files: they can be read but not replaced.
        using (Hold(Path.Combine(harness.Folder, "index.json")))
        {
            using (Hold(harness.BodyPath(note.Id)))
            {
                pad.KeyTextInput("new ");
                harness.Press(PhysicalKey.Q, CtrlShift);

                harness.ButtonNamed("Retry");
                Assert.True(harness.Shows("Couldn't save your notes"));
                Assert.False(harness.HasQuit);
                Assert.Equal("new old text", editor.Text);
                Assert.Equal("old text", Assert.Single(harness.Reload().Stack).Text);
            }

            // Only the note list is held now: the text can be written, but the save must still be reported.
            var prompt = harness.ButtonNamed("Retry");
            harness.Click("Retry");
            // The first prompt stays up for a moment. Only a Retry that ran and failed puts up a new one.
            PadHarness.WaitFor(() => !ReferenceEquals(harness.ButtonNamed("Retry"), prompt));
            Assert.Equal("new old text", Assert.Single(harness.Reload().Stack).Text);
            Assert.True(harness.Shows("Couldn't save your notes"));
            Assert.False(harness.HasQuit);
        }

        harness.Click("Retry");

        await PadHarness.WaitForAsync(() => harness.HasQuit, "Retry finishing the quit");
        Assert.Equal("new old text", Assert.Single(harness.Reload().Stack).Text);
    }

    private static async Task<TextEditor> FocusEditor(PadHarness harness)
    {
        TextEditor? editor = null;
        await PadHarness.WaitForAsync(() =>
        {
            editor = harness.Pad.GetVisualDescendants().OfType<TextEditor>().FirstOrDefault(e => e.IsEffectivelyVisible);
            return editor is { TextArea.IsFocused: true };
        }, "the editor having the keyboard");
        return editor!;
    }

    /// <summary>Opens Search with its key, clicks the Trash button and waits until Enter will act on a result.</summary>
    private static async Task OpenTrash(PadHarness harness, int count)
    {
        harness.Press(PhysicalKey.F, RawInputModifiers.Control);
        harness.Click("Trash");
        await PadHarness.WaitForAsync(
            () => harness.Shows($"{count} in trash")
                && harness.Pad.FocusManager?.GetFocusedElement() is TextBox { IsEffectivelyVisible: true },
            "the trash list");
    }

    private static FileStream Hold(string path) => new(path, FileMode.Open, FileAccess.Read, FileShare.Read);

    private static string Order(IEnumerable<Note> notes) => string.Join(' ', notes.Select(n => n.Id));
}
