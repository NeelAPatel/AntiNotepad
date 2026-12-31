// Exercises toast feedback through the real pad's delete journey.
using AntiNotepad.Model;
using AntiNotepad.Motion;
using AntiNotepad.UI;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Xunit;

namespace AntiNotepad.Tests;

/// <summary>Checks that dragging away from Undo clears its pressed wash.</summary>
public class HoverJourney
{
    [AvaloniaFact]
    public void DeleteUndoDragAwayClearsWash()
    {
        using var harness = new PadHarness();
        var store = harness.Store;
        store.Load();
        store.SettingsService.Current.ReduceMotion = true;
        Anim.Reduced = true;
        store.Data.Stack.Clear();
        store.Data.Stack.Add(new Note { Text = "first note" });
        var note = new Note { Text = "note to delete" };
        store.Data.Stack.Add(note);
        store.Data.Current = 1;
        store.Data.ViewSlot = 0;
        var notes = new NotesSession(store, harness.Folder, harness.Folder, null, harness.Log.Write);
        var pad = new PadWindow(store, store.SettingsService, harness.Log, false, true, notes);
        try
        {
            pad.ShowResident();
            DeleteUndoJourney.WaitFor(() => pad.GetVisualDescendants().OfType<Button>().Any(b => AutomationProperties.GetName(b) == "Delete note" && b.Bounds.Width > 0));
            var delete = pad.GetVisualDescendants().OfType<Button>().First(b => AutomationProperties.GetName(b) == "Delete note");
            DeleteUndoJourney.Click(pad, delete);
            DeleteUndoJourney.WaitFor(() => store.Data.Trash.Contains(note));
            DeleteUndoJourney.WaitFor(() => pad.GetVisualDescendants().OfType<Button>().Any(b => AutomationProperties.GetName(b) == "Undo" && b.Bounds.Width > 0));
            var undo = pad.GetVisualDescendants().OfType<Button>().First(b => AutomationProperties.GetName(b) == "Undo");
            var face = (Border)undo.Content!;
            face.Transitions = null;
            var at = undo.TranslatePoint(new Point(undo.Bounds.Width / 2, undo.Bounds.Height / 2), pad)!.Value;
            pad.MouseMove(at);
            pad.MouseDown(at, MouseButton.Left);
            pad.MouseMove(new Point(1, 1));
            pad.MouseUp(new Point(1, 1), MouseButton.Left);
            Assert.Equal(0, ((ISolidColorBrush)face.Background!).Opacity);
            Assert.Contains(note, store.Data.Trash);
        }
        finally { pad.Quit(); }
    }
}
