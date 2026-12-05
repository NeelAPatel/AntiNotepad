// Pointer interaction with links and result chips in a pad.
using Avalonia.Input;
using AvaloniaEdit.Rendering;
using AntiNotepad.Model;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Tooltips;

namespace AntiNotepad.Editor;

/// <summary>Routes pointer interactions and presents their cursor and tooltip.</summary>
internal sealed class PadPointer(TextView view, Func<NoteMode> mode, Func<Palette> palette, ResultRenderer results, Timers timers, Func<string, bool> resetDoneTimer, Action<string> copy, Action<string> toast)
{
    private readonly TextView _view = view;
    private readonly Func<NoteMode> _mode = mode;
    private readonly Func<Palette> _palette = palette;
    private readonly ResultRenderer _results = results;
    private readonly Timers _timers = timers;
    private readonly Func<string, bool> _resetDoneTimer = resetDoneTimer;
    private readonly Action<string> _copy = copy;
    private readonly Action<string> _toast = toast;
    internal void OnViewPressed(object? sender, PointerPressedEventArgs e)
    {
        var view = _view;
        var point = e.GetPosition(view);
        if (LinkHitTesting.TryPressLink(LinkHitTesting.GlyphAt(view, point), e)) return;
        if (LinkHitTesting.TryPressUrl(LinkHitTesting.PlainUrlAt(view, point), e, Platform.DesktopPlatform.OpenUrl)) return;
        var chip = _results.Chips.FirstOrDefault(c => c.Kind != "error" && c.Bounds.Contains(point));
        if (chip.Bounds.Width <= 0) return;
        e.Handled = true;
        if (chip.Kind.StartsWith("timer"))
        {
            if (_timers.Get(chip.Value) is { } t) _timers.Toggle(t);
            else _resetDoneTimer(chip.Value);
        }
        else { _copy(chip.Value); _toast($"Copied {chip.Value}"); }
        view.InvalidateLayer(KnownLayer.Selection);
    }

    internal void OnViewMoved(object? sender, PointerEventArgs e)
    {
        var view = _view;
        var point = e.GetPosition(view);
        var over = _results.Chips.Any(c => c.Kind != "error" && c.Bounds.Contains(point));
        view.Cursor = over || LinkHitTesting.GlyphAt(view, point) is { Hand: true }
            || (e.KeyModifiers.HasFlag(KeyModifiers.Control) && LinkHitTesting.PlainUrlAt(view, point) is not null)
            ? new Cursor(StandardCursorType.Hand) : new Cursor(StandardCursorType.Ibeam);
        Tip.Set(view, over ? (_mode() == NoteMode.Timer ? "Start / pause" : "Click to copy") : null, palette: _palette());
    }

}
