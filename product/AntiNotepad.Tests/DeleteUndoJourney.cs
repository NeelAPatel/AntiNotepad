// Exercises delete and undo through the real pad with disposable storage.
using System.Diagnostics;
using AntiNotepad.Model;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace AntiNotepad.Tests;

/// <summary>Checks the pointer route and persisted result of deleting and restoring a note.</summary>
public class DeleteUndoJourney
{
    [AvaloniaFact]
    public void DeleteAndUndoRestoresNote()
    {
        var folder = Path.Combine(Path.GetTempPath(), "AntiNotepad-test-" + Guid.NewGuid().ToString("N"));
        var oldReduced = Anim.Reduced;
        var oldStrict = ControlContrast.Strict;
        var oldBox = ButtonTokens.Box;
        var oldLoad = Note.LoadBody;
        var oldInvalidate = Note.InvalidateSearchBody;
        using var log = new RuntimeLog();
        var store = new Store(folder);
        PadWindow? pad = null;
        try
        {
            store.Load();
            store.SettingsService.Current.ReduceMotion = true;
            Anim.Reduced = true;
            store.Data.Stack.Clear();
            store.Data.Stack.Add(new Note { Text = "first note" });
            var note = new Note { Text = "note to delete" };
            store.Data.Stack.Add(note);
            store.Data.Current = 1;
            store.Data.ViewSlot = 0;
            var notes = new NotesSession(store, folder, folder, null, log.Write);
            pad = new PadWindow(store, store.SettingsService, log, false, true, notes);
            pad.ShowResident();
            WaitFor(() => pad.GetVisualDescendants().OfType<Button>().Any(b => AutomationProperties.GetName(b) == "Delete note" && b.Bounds.Width > 0));
            var delete = pad.GetVisualDescendants().OfType<Button>().First(b => AutomationProperties.GetName(b) == "Delete note");
            Click(pad, delete);
            WaitFor(() => store.Data.Trash.Contains(note));
            Assert.DoesNotContain(note, store.Data.Stack);
            Assert.Contains(note, store.Data.Trash);
            WaitFor(() => pad.GetVisualDescendants().OfType<Button>().Any(b => b.GetLogicalDescendants().OfType<TextBlock>().Any(t => t.Text == "Undo") && b.Bounds.Width > 0));
            var undo = pad.GetVisualDescendants().OfType<Button>().First(b => b.GetLogicalDescendants().OfType<TextBlock>().Any(t => t.Text == "Undo"));
            Click(pad, undo);
            WaitFor(() => store.Data.Stack.Contains(note));
            Assert.DoesNotContain(note, store.Data.Trash);
            Assert.Equal("note to delete", note.Text);
            Assert.True(store.Save());
            Assert.True(store.Flush());
            var reloaded = new Store(folder);
            reloaded.Load();
            Assert.Contains(reloaded.Data.Stack, n => n.Id == note.Id && n.Text == "note to delete");
            Assert.DoesNotContain(reloaded.Data.Trash, n => n.Id == note.Id);
        }
        finally
        {
            pad?.Quit();
            store.Flush();
            log.Flush();
            Anim.Reduced = oldReduced;
            ControlContrast.Strict = oldStrict;
            ButtonTokens.Box = oldBox;
            Note.LoadBody = oldLoad;
            Note.InvalidateSearchBody = oldInvalidate;
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }

    /// <summary>Clicks a button at its visible center through Avalonia's input system.</summary>
    private static void Click(PadWindow pad, Button button)
    {
        var at = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), pad)!.Value;
        pad.MouseMove(at);
        var hit = pad.InputHitTest(at) as Visual;
        Assert.True(hit is not null && (ReferenceEquals(hit, button) || button.IsVisualAncestorOf(hit)));
        pad.MouseDown(at, MouseButton.Left);
        pad.MouseUp(at, MouseButton.Left);
    }

    /// <summary>Pumps headless layout until the expected state appears or the deadline expires.</summary>
    private static void WaitFor(Func<bool> condition)
    {
        var timer = Stopwatch.StartNew();
        while (!condition() && timer.Elapsed < TimeSpan.FromSeconds(5))
        {
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        }
        Assert.True(condition(), "The expected pad state did not appear within five seconds.");
    }
}
