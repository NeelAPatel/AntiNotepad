// Exercises delete and undo through the real pad with disposable storage.
using AntiNotepad.Model;
using AntiNotepad.UI;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.VisualTree;
using Xunit;

namespace AntiNotepad.Tests;

/// <summary>Checks the pointer route and persisted result of deleting and restoring a note.</summary>
public class DeleteUndoJourney
{
    [AvaloniaFact]
    public void DeleteAndUndoRestoresNote()
    {
        using var harness = new PadHarness();
        var note = new Note { Text = "note to delete" };
        harness.Seed(data => data.Stack.AddRange([new Note { Text = "first note" }, note]));
        var store = harness.Store;
        var pad = harness.Open();
        PadHarness.WaitFor(() => pad.GetVisualDescendants().OfType<Button>().Any(b => AutomationProperties.GetName(b) == "Delete note" && b.Bounds.Width > 0));
        var delete = pad.GetVisualDescendants().OfType<Button>().First(b => AutomationProperties.GetName(b) == "Delete note");
        PadHarness.Click(pad, delete);
        PadHarness.WaitFor(() => store.Data.Trash.Contains(note));
        Assert.DoesNotContain(note, store.Data.Stack);
        Assert.Contains(note, store.Data.Trash);
        PadHarness.WaitFor(() => pad.GetVisualDescendants().OfType<Button>().Any(b => b.GetLogicalDescendants().OfType<TextBlock>().Any(t => t.Text == "Undo") && b.Bounds.Width > 0));
        var undo = pad.GetVisualDescendants().OfType<Button>().First(b => b.GetLogicalDescendants().OfType<TextBlock>().Any(t => t.Text == "Undo"));
        PadHarness.Click(pad, undo);
        PadHarness.WaitFor(() => store.Data.Stack.Contains(note));
        Assert.DoesNotContain(note, store.Data.Trash);
        Assert.Equal("note to delete", note.Text);
        Assert.True(store.Save());
        Assert.True(store.Flush());
        var reloaded = new Store(harness.Folder);
        reloaded.Load();
        Assert.Contains(reloaded.Data.Stack, n => n.Id == note.Id && n.Text == "note to delete");
        Assert.DoesNotContain(reloaded.Data.Trash, n => n.Id == note.Id);
    }
}
