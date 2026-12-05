// One note editor, its cached document, decorations, and interruptible note transitions.
using Avalonia.Input.Platform;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Folding;
using AvaloniaEdit.Highlighting;
using AvaloniaEdit.Rendering;
using AntiNotepad;
using AntiNotepad.Calc;
using AntiNotepad.Model;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Tooltips;

namespace AntiNotepad.Editor;

/// <summary>One editing pane bound to one note. Documents are cached per note so each note keeps its own undo history.</summary>
internal sealed class PadView : Grid
{
    private static readonly Dictionary<string, TextDocument> Documents = [];

    private readonly PastePipeline _paste;
    private readonly PadKeyActions _keys;
    private readonly Timers _timers;
    private readonly INotesLocation _notesLocation;
    private Action? _timerTick;
    private readonly LoadHint _hint;
    private readonly ResultRenderer _results;
    private readonly SmoothCaret _caret;
    private readonly SmoothScroll _smoothScroll;
    private readonly NoteAnalysis _analysis = new();
    private readonly AnalysisScheduler _analysisScheduler;
    private readonly NoteMotion _motion;
    private readonly Folding _folding;
    private PaperLayer _paper = null!;
    private readonly FenceColorizer _fences;
    private readonly EdgeFade _edgeFade;
    public NoteStructure? Structure { get; private set; }
    private bool _binding;
    private string? _loadHint;
    private bool _loadHintError;
    private int _lastCaretLine;

    public TextEditor Editor { get; }
    public AnalysisChips Chips { get; }
    public Note? Note { get; private set; }
    public Palette Palette { get; private set; }
    public Settings Settings { get; private set; }
    public NoteMode Mode { get; private set; }
    public string? CodeLanguage { get; private set; }
    public int ModeKeywordLength { get; private set; }
    public bool Decorate => Mode != NoteMode.Code;
    public int CaretLine => Editor.TextArea.Caret.Line;

    public event Action? Edited;
    public event Action? ModeChanged;
    public event Action<string>? Toast;
    public event Action? FocusedPane;
    /// <summary>Copies go through the window so clipboard-capture notes don't record AntiNotepad's own copies.</summary>
    public event Action<string>? Copy;
    /// <summary>The pad's own items for the right-click menu (new note, search, pin...), added below the editing ones.</summary>
    public Func<IEnumerable<MenuEntry>>? AppMenu { get; set; }
    public Action<Control, IReadOnlyList<MenuEntry>>? ShowMenu { get; set; }

    public PadView(Palette palette, Settings settings, Timers timers, INotesLocation notesLocation)
    {
        Palette = palette; Settings = settings; _timers = timers; _notesLocation = notesLocation;
        Chips = new AnalysisChips(_analysis, () => Mode, () => Palette, () => Structure, _timers);
        Editor = new ScrollableTopInsetTextEditor
        {
            WordWrap = true,
            ShowLineNumbers = false,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Padding = new Thickness(0),
            Background = Brushes.Transparent,
            Margin = new Thickness(Space.EditorTextInsetLeft, Space.Xs, Space.EditorTextInsetRight, ChromeTokens.PagerStripHeight),
        };
        _motion = new NoteMotion(this, Bind);
        _folding = new Folding(this, ApplyMargins);
        _edgeFade = new EdgeFade(Editor, () => Settings);
        _paste = new PastePipeline(Editor, () => PastePipeline.ReadClipboardAsync(this), Editor.Paste, RaiseToast);
        _keys = new PadKeyActions(Editor, () => Mode, () => Settings, () => Note, ToggleCheckbox, RaiseToast, _paste, _timers, _analysis);
        Editor.Options.EnableHyperlinks = false;
        Editor.Options.EnableEmailHyperlinks = false;
        Editor.Options.HighlightCurrentLine = false;
        Editor.Options.AllowScrollBelowDocument = false;
        Editor.Options.ShowBoxForControlCharacters = false;
        Editor.Options.IndentationSize = 2;
        Editor.Options.ConvertTabsToSpaces = true;
        Editor.Options.CutCopyWholeLine = true;
        Avalonia.Automation.AutomationProperties.SetName(Editor, "Note text");
        var view = Editor.TextArea.TextView;
        WrapIndent.Configure(view);
        view.BackgroundRenderers.Add(new IndentGuideRenderer(this));
        _results = new ResultRenderer(this);
        view.BackgroundRenderers.Add(_results);
        view.BackgroundRenderers.Add(new CheckboxRenderer(this));
        view.BackgroundRenderers.Add(new DividerRenderer(this));
        _caret = new SmoothCaret(this);
        view.BackgroundRenderers.Add(_caret);
        _smoothScroll = new SmoothScroll(Editor, () => Settings);
        view.LineTransformers.Add(new NoteColorizer(this));
        view.LineTransformers.Add(new MathColorizer(this));
        _fences = new FenceColorizer(this);
        view.LineTransformers.Add(_fences);
        view.ElementGenerators.Add(new CheckboxGenerator(this));
        view.ElementGenerators.Add(new BulletGenerator(this));
        view.ElementGenerators.Add(new LinkGenerator(this));
        view.ElementGenerators.Add(new MarkerGenerator(this));
        _hint = new LoadHint();
        _analysisScheduler = new AnalysisScheduler(Editor, _analysis, _timers, () => Note, () => _binding,
            () => Settings.InlineMath, () => (Mode, CodeLanguage), PublishAnalysis, () => Edited?.Invoke());
        _paper = new PaperLayer(this).Init();
        Children.Add(_paper);
        Children.Add(Editor);
        ((ScrollableTopInsetTextEditor)Editor).InsetTextArea.ScrollOffsetChanged += (_, _) => _paper.InvalidateVisual();
        view.VisualLinesChanged += (_, _) => _paper.InvalidateVisual();
        Children.Add(_hint.View);
        DetachedFromVisualTree += (_, _) => _motion.StopNoteMotion();
        ((ScrollableTopInsetTextEditor)Editor).InsetTextArea.ScrollOffsetChanged += (_, _) => _edgeFade.UpdateEdgeFade();
        view.DocumentChanged += (_, _) => _edgeFade.UpdateEdgeFade();
        // After a note loads or text reflows, the amount left to scroll changes without a scroll.
        view.VisualLinesChanged += (_, _) => _edgeFade.UpdateEdgeFade();
        Editor.SizeChanged += (_, _) => _edgeFade.UpdateEdgeFade();
        SizeChanged += (_, e) => { if (Math.Abs(e.NewSize.Width - e.PreviousSize.Width) > 0.5) ApplyMargins(); };
        Editor.TextArea.AddHandler(KeyDownEvent, _keys.OnKeyDown, RoutingStrategies.Tunnel);
        Editor.TextArea.TextEntered += OnTextEntered;
        Editor.TextArea.Caret.PositionChanged += (_, _) => OnCaretMoved();
        Editor.TextArea.GotFocus += (_, _) => FocusedPane?.Invoke();
        var pointer = new PadPointer(view, () => Mode, () => Palette, _results, _timers, _keys.ResetDoneTimer, value => Copy?.Invoke(value), RaiseToast);
        view.AddHandler(PointerPressedEvent, pointer.OnViewPressed, RoutingStrategies.Tunnel);
        Editor.TextArea.ContextRequested += (_, e) => { var items = PadContextMenu.Build(Editor, AppMenu, () => _ = _paste.PasteAsync()); ShowMenu?.Invoke(Editor, items); e.Handled = true; };
        view.PointerMoved += pointer.OnViewMoved;
        // Fold chevrons show while the pointer is over the note.
        PointerEntered += (_, _) => { _folding.SetHover(true); };
        PointerExited += (_, _) => { _folding.SetHover(false); };
        Editor.TemplateApplied += (_, _) => Dispatcher.UIThread.Post(ClearBackgrounds, DispatcherPriority.Loaded);
        Editor.Loaded += (_, _) => ClearBackgrounds();
        _timerTick = () => { if (Mode == NoteMode.Timer) view.InvalidateLayer(KnownLayer.Selection); };
        _timers.Tick += _timerTick;
        ApplyLook(palette, settings);
    }

    // AvaloniaEdit templates paint opaque backgrounds; the window material must show through.
    private void ClearBackgrounds()
    {
        Editor.Background = Brushes.Transparent; Editor.TextArea.Background = Brushes.Transparent;
        foreach (var visual in Editor.GetVisualDescendants())
        {
            if (visual is ScrollBar) continue;
            if (visual is Panel panel) panel.Background = Brushes.Transparent;
            else if (visual is Border border) border.Background = Brushes.Transparent;
            else if (visual is ContentPresenter presenter) presenter.Background = Brushes.Transparent;
        }
    }

    public void ApplyLook(Palette palette, Settings settings)
    {
        Palette = palette; Settings = settings;
        _caret.SettingsChanged();
        _paper?.InvalidateVisual();
        Editor.FontFamily = new FontFamily(settings.Font + Typography.EditorFallback);
        Editor.FontSize = settings.FontSize;
        Editor.Foreground = new SolidColorBrush(palette.Ink);
        Editor.TextArea.SelectionBrush = new SolidColorBrush(palette.Selection);
        Editor.TextArea.SelectionForeground = null;
        Editor.TextArea.SelectionBorder = null;
        Editor.TextArea.SelectionCornerRadius = 3;
        // SmoothCaret draws the caret; the built-in one stays (for IME placement) but invisible.
        Editor.TextArea.Caret.CaretBrush = Brushes.Transparent;
        _hint.ApplyLook(Editor.FontFamily, settings.FontSize, palette, _loadHintError);
        if (Math.Abs(Editor.Options.LineHeightFactor - settings.LineSpacing) > 0.001) Editor.Options.LineHeightFactor = settings.LineSpacing;
        ApplyMargins();
        ApplyCodeHighlighting();
        Redraw();
    }

    /// <summary>Most recently used first; only these notes keep an editor document (and undo history) in memory.</summary>
    private static readonly LinkedList<string> Recent = new();
    private static readonly Dictionary<string, Note> Owners = [];

    public static TextDocument DocumentFor(Note note)
    {
        if (!Documents.TryGetValue(note.Id, out var doc))
        {
            doc = new TextDocument(note.Text);
            doc.UndoStack.SizeLimit = 400;
            // The note reads the live document instead of copying it on every keystroke.
            note.Attach(() => doc.Text);
            doc.TextChanged += (_, _) => note.Touched(IsBlank(doc), Modes.Detect(FirstLine(doc)).Mode);
            Documents[note.Id] = doc;
            Owners[note.Id] = note;
        }
        Recent.Remove(note.Id);
        Recent.AddFirst(note.Id);
        return doc;
    }

    private static bool IsBlank(TextDocument doc) => doc.TextLength == 0 || doc.TextLength < 256 && string.IsNullOrWhiteSpace(doc.Text);

    private static string FirstLine(TextDocument doc) => doc.GetText(doc.GetLineByNumber(1));

    public static void Forget(Note note)
    {
        Documents.Remove(note.Id); Owners.Remove(note.Id); Recent.Remove(note.Id);
        note.Detach();
    }

    /// <summary>
    /// Drops editor documents beyond the <paramref name="keep"/> most recent, except notes on screen.
    /// Call after a save, so released notes leave nothing in memory (their text reloads from disk on demand).
    /// </summary>
    public static int Evict(int keep, IReadOnlyCollection<Note?> onScreen)
    {
        var released = 0;
        var index = 0;
        foreach (var id in Recent.ToList())
        {
            index++;
            if (index <= keep || onScreen.Any(n => n?.Id == id) || !Owners.TryGetValue(id, out var note) || note.Dirty) continue;
            Documents.Remove(id); Owners.Remove(id); Recent.Remove(id);
            note.Detach();
            released++;
        }
        return released;
    }

    public static int CachedDocuments => Documents.Count;

    /// <summary>
    /// A preview editor (Settings) keeps its sample documents to itself: out of the shared cache, so samples never push
    /// real notes' documents (and their undo history) out, and nothing static holds on to the preview once it's gone.
    /// </summary>
    private bool _isPrivate;
    public bool Private
    {
        get => _isPrivate;
        init
        {
            _isPrivate = value;
            if (Editor is ScrollableTopInsetTextEditor insetEditor) UpdateTopInset(insetEditor);
        }
    }
    private readonly Dictionary<Note, TextDocument> _private = [];

    /// <summary>Stops obsolete motion and binds a note while preserving its cached undo history.</summary>
    public void Bind(Note note)
    {
        _motion.StopNoteMotion();
        if (ReferenceEquals(Note, note)) return;
        _smoothScroll.Stop();
        Flush();
        _binding = true;
        if (Editor.Document is { } old) _analysisScheduler.Detach(old);
        _analysisScheduler.Reset();
        Note = note;
        var locationError = _notesLocation.NotesLocationError;
        if (locationError is null) _ = note.PeekText();
        var unavailable = locationError is not null || note.BodyUnavailable;
        _loadHintError = unavailable;
        _loadHint = locationError is not null
            ? $"Error: Notes folder not found\n\n{_notesLocation.DataFolder}\n\nChoose a folder in Settings › Storage"
            : note.BodyUnavailable ? "Error: Note not found\n\nCheck recovered folder in Settings › Storage" : null;
        _hint.ApplyLook(Editor.FontFamily, Settings.FontSize, Palette, _loadHintError);
        Editor.IsReadOnly = unavailable;
        var doc = unavailable ? new TextDocument() : Private
            ? _private.TryGetValue(note, out var own) ? own : _private[note] = new TextDocument(note.PeekText())
            : DocumentFor(note);
        // Folding state belongs to a document: the old manager must go before the swap (its generator rejects other documents).
        _folding.Uninstall();
        Editor.Document = doc;
        _analysisScheduler.Attach(doc);
        _folding.Install(Settings.Folding);
        _fences.Reset();
        Editor.CaretOffset = Math.Clamp(note.Caret, 0, doc.TextLength);
        _binding = false;
        _analysisScheduler.Analyse();
        var scroll = note.Scroll;
        var token = _motion.NextBindToken();
        SmoothScroll.SetOffset(Editor, scroll);
        // Layout may not be ready yet; re-apply once, unless another note was bound meanwhile.
        Dispatcher.UIThread.Post(() => { if (_motion.IsCurrentBind(token)) SmoothScroll.SetOffset(Editor, scroll); }, DispatcherPriority.Loaded);
    }

    internal void SetTopBackdropMask(double editorOffset, double opacity) => _edgeFade.SetTopBackdropMask(editorOffset, opacity);

    /// <summary>Lets go of the document (a preview being closed), so nothing it was listening to keeps it alive.</summary>
    public void Release()
    {
        _motion.StopNoteMotion();
        _smoothScroll.Stop();
        if (Editor.Document is { } doc) _analysisScheduler.Detach(doc);
        if (_timerTick is { } tick) { _timers.Tick -= tick; _timerTick = null; }
        _edgeFade.ClearEdgeFade();
        _analysisScheduler.Reset();
        _caret.Stop();
        _private.Clear();
    }

    /// <summary>Copies caret and scroll back into the note (text is already live).</summary>
    public void Flush()
    {
        if (Note is null) return;
        Note.Caret = Editor.CaretOffset;
        Note.Scroll = Editor.VerticalOffset;
    }

    internal void PrepareSwipe(double x, double opacity, double velocity) => _motion.PrepareSwipe(x, opacity, velocity);
    internal void DiscardSwipe() => _motion.DiscardSwipe();
    public void SwitchTo(Note note, int direction) => _motion.SwitchTo(note, direction);
    internal void StopNoteMotion() => _motion.StopNoteMotion();

    public void FocusText() => Editor.TextArea.Focus();

    private void PublishAnalysis(NoteMode previousMode, string? previousLanguage)
    {
        Mode = _analysis.Mode;
        CodeLanguage = _analysis.CodeLanguage;
        ModeKeywordLength = _analysis.ModeKeywordLength;
        Structure = _analysis.Structure!;
        var lines = _analysis.Lines;
        var changed = previousMode != Mode || previousLanguage != CodeLanguage;
        _fences.UpdateStructure(Structure);
        _folding.UpdateFolds(lines);
        _hint.Update(_loadHint, _loadHintError, Editor.Document.TextLength == 0, Note?.Slot ?? 0);
        if (changed) { ApplyCodeHighlighting(); ModeChanged?.Invoke(); }
        Redraw();
    }

    private void Redraw() => Editor.TextArea.TextView.Redraw();

    public bool InFence(int line) => Chips.InFence(line);
    public LineEval? MathLine(int line) => Chips.MathLine(line);
    public CalcResult? InlineResult(int line) => Chips.InlineResult(line);

    private void OnCaretMoved()
    {
        // Links expand on the caret line; re-render the lines the caret left and entered.
        // Links expand and markdown markers reappear on the caret line; re-render when the caret changes line.
        if (CaretLine != _lastCaretLine) { _lastCaretLine = CaretLine; if (Settings.ShortenLinks || Settings.CleanMarkdown) Redraw(); }
    }

    public void ToggleCheckbox(int lineNumber)
        => DocumentCommands.ToggleCheckbox(Editor.Document, lineNumber);

    internal void ToggleCheckboxAtCaret() => _keys.ToggleCheckboxAtCaret();
    internal bool FoldAtCaretShortcut(bool collapse) => FoldAtCaret(collapse);

    /// <summary>
    /// Text sits 36 px from the left (the fold gutter takes 16 of those) and 30 px from the right. With a text width set,
    /// a pad wider than that many characters adds the spare room to both sides, so the column stays centred.
    /// The paper pattern, code panels and bubbles follow the text edges, so they centre with it.
    /// </summary>
    private void ApplyMargins()
    {
        double left = Space.EditorTextInsetLeft, right = Space.EditorTextInsetRight;
        if (Settings.TextWidth > 0 && Bounds.Width > 0)
        {
            var glyph = new FormattedText("0", System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                new Typeface(Editor.FontFamily), Settings.FontSize, null);
            // Room for the editor's own scrollbar and rounding, so a full-width line doesn't wrap one character early.
            var spare = Bounds.Width - left - right - (glyph.WidthIncludingTrailingWhitespace * Settings.TextWidth + 15);
            if (spare > 0) { left += spare / 2; right += spare / 2; }
        }
        // Docked keeps text above the reserved pager strip; sliding bars and private previews keep their current inset.
        var bottom = Private ? 6 : Settings.Bars is "overlay" or "float" ? 10 : ChromeTokens.PagerStripHeight;
        Editor.Margin = new Thickness(_folding.HasGutter ? left - Space.L : left, Space.Xs, right, bottom);
        if (Editor is ScrollableTopInsetTextEditor insetEditor) UpdateTopInset(insetEditor);
        _edgeFade.UpdateEdgeFade();
        _hint.ApplyMargin(left, right);
    }

    private void UpdateTopInset(ScrollableTopInsetTextEditor editor) =>
        editor.InsetTextArea.TopInset = !Private && Settings.Bars is "overlay" or "float"
            ? ChromeTokens.TopScrollableWhitespace : 0;

    public bool FoldAtCaret(bool fold) => _folding.FoldAtCaret(fold);

    private void ApplyCodeHighlighting()
    {
        if (Mode != NoteMode.Code) { Editor.SyntaxHighlighting = null; return; }
        var definition = CodeColors.Definition(CodeLanguage, Palette) ?? CodeColors.Definition("py", Palette);
        if (definition is null) { Editor.SyntaxHighlighting = null; return; }
        Editor.SyntaxHighlighting = null;
        Editor.SyntaxHighlighting = definition;
    }

    private void OnTextEntered(object? sender, TextInputEventArgs e) => Completion.OnTextEntered(this, e.Text);

    public void RaiseToast(string text) => Toast?.Invoke(text);
}
