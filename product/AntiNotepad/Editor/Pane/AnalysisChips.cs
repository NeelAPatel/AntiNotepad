// Queries published analysis and formats the inline chips drawn beside note lines.
using Avalonia.Media;
using AntiNotepad.Calc;
using AntiNotepad.Model;
using AntiNotepad.Theme;

namespace AntiNotepad.Editor;

/// <summary>Provides the analysis values and result chips consumed by editor renderers.</summary>
internal sealed class AnalysisChips
{
    private readonly NoteAnalysis _analysis;
    private readonly Func<NoteMode> _mode;
    private readonly Func<Palette> _palette;
    private readonly Func<NoteStructure?> _structure;
    private readonly Timers _timers;

    internal AnalysisChips(NoteAnalysis analysis, Func<NoteMode> mode, Func<Palette> palette, Func<NoteStructure?> structure, Timers timers)
    {
        _analysis = analysis;
        _mode = mode;
        _palette = palette;
        _structure = structure;
        _timers = timers;
    }

    internal bool InFence(int line) => _structure() is { } structure && line < structure.InFence.Length && structure.InFence[line];
    internal LineEval? MathLine(int line) => line - 1 < _analysis.MathLines.Count ? _analysis.MathLines[line - 1] : null;
    internal LineEval? InlineLine(int line) => _analysis.InlineLines.GetValueOrDefault(line);
    internal CalcResult? InlineResult(int line) => InlineLine(line)?.Result;

    /// <summary>Returns the chip text, color and action value for one line.</summary>
    internal (string Text, string Kind, Color Color, string Value)? ChipFor(int line)
    {
        var palette = _palette();
        switch (_mode())
        {
            case NoteMode.Math when MathLine(line)?.Result is { } result:
                return (result.Display, "result", palette.Result, result.Display);
            case NoteMode.Math when MathLine(line)?.ErrorReason == CalcErrorReason.MixedCurrencies:
                return ("mixed currencies", "error", palette.Error, "");
            case NoteMode.Plain when InlineResult(line) is { } result:
                return (result.Display, "result", palette.Result, result.Display);
            case NoteMode.Plain when InlineLine(line)?.ErrorReason == CalcErrorReason.MixedCurrencies:
                return ("mixed currencies", "error", palette.Error, "");
            case NoteMode.Timer when line > 1:
                {
                    if (!_analysis.TimerKeys.TryGetValue(line, out var key)) return null;
                    if (_timers.IsDone(key)) return ("done", "timer:done", palette.Confirm, key);
                    if (_timers.Get(key) is not { } timer) return null;
                    if (timer.Done) return ("done", "timer:done", palette.Confirm, timer.Key);
                    if (timer.Running) return (Timers.Format(timer.Remaining), "timer:running", palette.Number, timer.Key);
                    if (timer.Paused is not null) return (Timers.Format(timer.Remaining), "timer:paused", palette.Muted, timer.Key);
                    return (Timers.Format(timer.Duration), "timer:ready", palette.Muted, timer.Key);
                }
        }
        return null;
    }
}
