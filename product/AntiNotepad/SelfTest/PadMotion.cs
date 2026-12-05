// Checks note motion interruption and transition handle cleanup.
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using AntiNotepad.Editor;
using AntiNotepad.Model;
using AntiNotepad.Motion;
using AntiNotepad.Theme;

namespace AntiNotepad;

internal static partial class SelfTest
{
    /// <summary>Exercises note switching, interruption and cleanup without displaying a window.</summary>
    private static bool NoteSwitchChecks(out string report)
    {
        var failures = new List<string>();
        void Expect(bool ok, string name) { if (!ok) failures.Add(name); }
        var settings = new Settings();
        var folder = Path.Combine(Path.GetTempPath(), "AntiNotepad-swipe-" + Guid.NewGuid().ToString("N"));
        var store = new Store(folder, createDirectories: false);
        var notes = new NotesSession(store, folder, folder, null, _ => { });
        var timers = new Timers();
        var pad = new PadView(Palette.All[0], settings, timers, notes, new DocumentCache()) { Private = true };
        var reduced = Anim.Reduced;
        const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
        var motion = (NoteMotion)typeof(PadView).GetField("_motion", fields)!.GetValue(pad)!;
        var motionFields = typeof(NoteMotion);
        object? Read(string name) => motionFields.GetField(name, fields)!.GetValue(motion);
        void SeedHandle(string name, Anim.Handle handle) => motionFields.GetField(name, fields)!.SetValue(motion, handle);
        bool NoHandles() => Read("_arrive") is null && Read("_departure") is null;
        bool NoDepartureImage() => !pad.Children.OfType<Image>().Any();

        pad.PrepareSwipe(0, 1, 0);
        pad.SwitchTo(new Note(), 1);
        var content = (Grid)pad.Children.Single();
        var first = new Note { Text = "first" };
        var second = new Note { Text = "second" };
        bool Restored() => pad.RenderTransform is null && pad.Opacity == 1
            && content.RenderTransform is null && content.Opacity == 1 && pad.Children.Count == 1;
        try
        {
            foreach (var reduce in new[] { false, true })
            {
                Anim.Reduced = reduce;
                pad.Bind(first);
                pad.PrepareSwipe(-80, 0.6, 0);
                pad.SwitchTo(second, 1);
                Expect(ReferenceEquals(pad.Note, second) && pad.Editor.Text == "second" && Restored(),
                    $"reduced {reduce}: no-frame switch settles");
            }

            // Seed an in-flight departure, then send the next real gesture. The next switch must clear it.
            var departure = new Anim.Handle();
            var image = new Image { RenderTransform = new TranslateTransform(-80, 0), Opacity = 0.6 };
            pad.Children.Add(image);
            SeedHandle("_departure", departure);
            motionFields.GetField("_departureImage", fields)!.SetValue(motion, image);
            content.Opacity = 0;
            var calls = 0;
            var swipe = new UI.NoteSwipe(pad, () => pad, _ => true, direction =>
            {
                calls++;
                pad.SwitchTo(first, direction);
            });
            swipe.Input(-1);
            var interrupted = calls == 1 && departure.Cancelled && ReferenceEquals(pad.Note, first) && pad.Editor.Text == "first"
                && Restored() && NoDepartureImage();
            Expect(interrupted, $"second switch during departure leaves one bound note and no departure image (calls={calls}, canceled={departure.Cancelled}, bound={ReferenceEquals(pad.Note, first)}, text={pad.Editor.Text == "first"}, restored={Restored()}, imageClear={NoDepartureImage()})");
            swipe.Input(-1);
            Expect(calls == 1, "inertia does not double navigation");

            var stoppedArrive = new Anim.Handle();
            var stoppedDeparture = new Anim.Handle();
            SeedHandle("_arrive", stoppedArrive);
            SeedHandle("_departure", stoppedDeparture);
            pad.RenderTransform = new TranslateTransform(80, 0);
            pad.Opacity = 0.6;
            content.RenderTransform = new TranslateTransform(20, 0);
            content.Opacity = 0.5;
            pad.StopNoteMotion();
            var stopped = stoppedArrive.Cancelled && stoppedDeparture.Cancelled && NoHandles() && Restored() && !swipe.HasRunningTimer;
            Expect(stopped, "StopNoteMotion cancels and clears handles");
            var cancelArrive = new Anim.Handle();
            var cancelDeparture = new Anim.Handle();
            SeedHandle("_arrive", cancelArrive);
            SeedHandle("_departure", cancelDeparture);
            pad.RenderTransform = new TranslateTransform(80, 0);
            pad.Opacity = 0.6;
            content.RenderTransform = new TranslateTransform(20, 0);
            content.Opacity = 0.5;
            swipe.Cancel();
            Expect(cancelArrive.Cancelled && cancelDeparture.Cancelled && NoHandles() && Restored() && !swipe.HasRunningTimer, "cancel restores pane and content even when detached");

            var releasedArrive = new Anim.Handle();
            var releasedDeparture = new Anim.Handle();
            SeedHandle("_arrive", releasedArrive);
            SeedHandle("_departure", releasedDeparture);
            pad.Release();
            var released = releasedArrive.Cancelled && releasedDeparture.Cancelled && NoHandles() && NoDepartureImage();
            Expect(released, "Release cancels and clears handles");
            report = failures.Count == 0
                ? "reduced and no-frame switches, interrupted departure, StopNoteMotion and Release cleanup"
                : string.Join("; ", failures);
            return failures.Count == 0;
        }
        finally
        {
            Anim.Reduced = reduced;
            pad.Release();
            timers.Stop();
        }
    }
}
