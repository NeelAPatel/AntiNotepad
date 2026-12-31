# A46a-test-project-trial: headless probe (2026-12-31)

Throwaway console program; ran against a copy of dev. Not part of any build.

```csharp
using AntiNotepad;
using AntiNotepad.Model;
using AntiNotepad.UI;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Avalonia.VisualTree;

var folder = Path.Combine(Path.GetTempPath(), "AntiNotepad-probe-" + Guid.NewGuid().ToString("N"));
Console.WriteLine("data folder: " + folder);
var skia = args.Contains("--skia");
var builder = AppBuilder.Configure<Application>();
if (skia) builder = builder.UseSkia().UseHarfBuzz();
builder.UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = !skia }).SetupWithoutStarting();
AntiNotepad.App.ConfigureFluentStyles(Application.Current!);
var log = new RuntimeLog();
var store = new Store(folder);
store.Load();
var settings = store.SettingsService;
settings.Current.ReduceMotion = true;
store.Data.Stack.Clear();
store.Data.Stack.Add(new Note { Text = "first note" });
store.Data.Stack.Add(new Note { Text = "probe note to delete" });
store.Data.Current = 1; store.Data.ViewSlot = 0;
var notes = new NotesSession(store, folder, folder, null, log.Write);
var pad = new PadWindow(store, settings, log, false, true, notes);
pad.ShowResident();
Pump();
Console.WriteLine($"shown: visible={pad.IsVisible} size={pad.Bounds.Width}x{pad.Bounds.Height} handle={pad.TryGetPlatformHandle()?.HandleDescriptor ?? "none"}");

var delete = Buttons().First(b => AutomationProperties.GetName(b) == "Delete note");
Click(delete, "Delete");
Report("after Delete");
var undo = Buttons().First(b => b.GetLogicalDescendants().OfType<TextBlock>().Any(t => t.Text == "Undo"));
Click(undo, "Undo");
Report("after Undo");
store.Save(); store.Flush(); log.Flush();
Console.WriteLine("files: " + string.Join(", ", Directory.GetFiles(folder, "*", SearchOption.AllDirectories).Select(f => Path.GetRelativePath(folder, f))));
var again = new Store(folder); again.Load();
Console.WriteLine($"reloaded: stack=[{string.Join(" | ", again.Data.Stack.Select(n => n.Text))}] trash={again.Data.Trash.Count}");
Directory.Delete(folder, true);

IEnumerable<Button> Buttons() => pad.GetVisualDescendants().OfType<Button>();
void Pump() { for (var i = 0; i < 20; i++) { Dispatcher.UIThread.RunJobs(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(); Thread.Sleep(20); } Dispatcher.UIThread.RunJobs(); }
void Click(Control c, string label)
{
    var at = c.TranslatePoint(new Point(c.Bounds.Width / 2, c.Bounds.Height / 2), pad)!.Value;
    pad.MouseMove(at); Pump();
    var hit = pad.InputHitTest(at) as Visual;
    var onTarget = hit is not null && (ReferenceEquals(hit, c) || c.IsVisualAncestorOf(hit));
    Console.WriteLine($"click {label}: at=({at.X:F0},{at.Y:F0}) size={c.Bounds.Width}x{c.Bounds.Height} pointer-lands-on-it={onTarget} hit={hit?.GetType().Name}");
    pad.MouseDown(at, MouseButton.Left); pad.MouseUp(at, MouseButton.Left); Pump();
}
void Report(string when) => Console.WriteLine($"{when}: stack=[{string.Join(" | ", store.Data.Stack.Select(n => n.Text))}] trash={store.Data.Trash.Count}");
```
