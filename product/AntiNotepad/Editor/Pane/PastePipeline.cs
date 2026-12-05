// Serializes editor pastes and preserves the selection across clipboard reads.
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using AvaloniaEdit;

namespace AntiNotepad.Editor;

/// <summary>Reads clipboard content and applies a structured or fallback paste.</summary>
internal sealed class PastePipeline(TextEditor editor, Func<Task<ClipSnapshot?>> readClipboard, Action fallback, Action<string> toast)
{
    private const string PasteFormattingFound = "Paste Formatting Found";
    private const string PasteFormattingFallback = "Paste Formatting Fallback";
    private readonly SemaphoreSlim _pasteLock = new(1, 1);

    public async Task PasteAsync()
    {
        await _pasteLock.WaitAsync();
        try { await PasteCoreAsync(); }
        finally { _pasteLock.Release(); }
    }

    private async Task PasteCoreAsync()
    {
        var document = editor.Document;
        var selection = editor.TextArea.Selection;
        var caret = editor.CaretOffset;
        var outcome = new PasteOutcome(null, false);
        var preformatted = false;
        try
        {
            if (await readClipboard() is { } snapshot)
            {
                outcome = PasteEngine.Analyze(snapshot);
                preformatted = PasteEngine.IsPreformatted(snapshot);
            }
        }
        catch (Exception) { }
        if (editor.Document != document || editor.TextArea.Selection != selection || editor.CaretOffset != caret) return;
        if (outcome.Text is null)
        {
            fallback();
            if (outcome.StructureSeen && !preformatted) toast(PasteFormattingFallback);
        }
        else
        {
            editor.TextArea.Selection.ReplaceSelectionWithText(outcome.Text);
            toast(PasteFormattingFound);
        }
    }

    public void Insert(string text)
    {
        editor.Document.Insert(editor.CaretOffset, text);
        editor.TextArea.Caret.BringCaretToView();
    }

    /// <summary>Captures the current clipboard formats for analysis.</summary>
    internal static async Task<ClipSnapshot?> ReadClipboardAsync(Control owner)
    {
        if (TopLevel.GetTopLevel(owner)?.Clipboard is not { } clipboard) return null;
        var formats = (await clipboard.GetDataFormatsAsync()).ToArray();
        var plain = await clipboard.TryGetTextAsync();
        var htmlBytes = await clipboard.TryGetValueAsync(DataFormat.CreateBytesPlatformFormat("HTML Format"));
        var html = htmlBytes is null ? null : System.Text.Encoding.UTF8.GetString(htmlBytes).TrimEnd('\0');
        var files = await clipboard.TryGetFilesAsync();
        return new ClipSnapshot(plain, html, formats.Select(f => f.Identifier).ToArray(),
            formats.Contains(DataFormat.Bitmap), files?.Select(f => f.Path.LocalPath).ToArray() ?? []);
    }
}
