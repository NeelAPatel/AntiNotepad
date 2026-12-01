// Carries Settings control states across same-page row and restyle rebuilds.
using Avalonia;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Settings;

namespace AntiNotepad.UI.Motion;

/// <summary>Captures card dimensions and selection state before rebuilding a Settings page.</summary>
internal sealed class LayoutMorph
{
    private sealed record CardState(
        double Height,
        HashSet<string> RowKeys,
        Dictionary<string, bool> Selections,
        Dictionary<string, double> Bodies,
        Dictionary<string, SettingsItemTextState> Text,
        IReadOnlyList<RowState> Rows);

    private sealed record IncomingRow(Control Control, double TargetOpacity);
    private sealed record RowState(string Key, Control Control, int Position, double Height);
    private sealed record RowMorph(Border Shell, Control Row, double From, bool Appearing);

    private sealed record PreparedCard(
        SettingsGroup Group,
        CardState Before,
        IReadOnlyList<(SettingsSelectionFade Fade, bool Selected)> Selections,
        IReadOnlyList<SettingsItem> TextChanges,
        IReadOnlyList<RowMorph> RowChanges,
        IReadOnlyList<IncomingRow> Incoming);

    private readonly Dictionary<int, CardState> _before;
    private readonly bool _includeLayout;
    private readonly List<PreparedCard> _prepared = [];
    private int _nextCard;
    private bool _started;

    private LayoutMorph(Dictionary<int, CardState> before, bool includeLayout)
    {
        _before = before;
        _includeLayout = includeLayout;
    }

    /// <summary>Stores card heights when needed and always records picture-choice state before replacement.</summary>
    public static LayoutMorph? Capture(Control? page, bool includeLayout = true)
    {
        if (Anim.Reduced || page is null) return null;
        var cards = page.GetLogicalDescendants().OfType<SettingsGroup>().ToArray();
        if (cards.Length == 0) return null;
        var before = new Dictionary<int, CardState>();
        for (var i = 0; i < cards.Length; i++)
        {
            var card = cards[i];
            var controls = card.GetLogicalDescendants().OfType<Control>().ToArray();
            if (includeLayout)
            {
                card.CancelMorph();
                foreach (var expander in controls.OfType<SettingsExpander>()) expander.CancelMorph();
            }
            var selections = controls.Select(SettingsSelectionFade.For).OfType<SettingsSelectionFade>().Distinct()
                .GroupBy(fade => fade.Key, StringComparer.Ordinal)
                .ToDictionary(group => group.Key, group => group.Last().Selected, StringComparer.Ordinal);
            if (includeLayout)
                foreach (var fade in controls.Select(SettingsSelectionFade.For).OfType<SettingsSelectionFade>().Distinct()) fade.Cancel();
            var bodies = includeLayout
                ? controls.OfType<SettingsExpander>()
                    .Where(expander => expander.Key is not null && expander.Body.IsVisible && expander.Body.Bounds.Height > 0)
                    .ToDictionary(expander => expander.Key!, expander => expander.Body.Bounds.Height, StringComparer.Ordinal)
                : [];
            var rowKeys = includeLayout
                ? controls.Where(control => control.Tag is string tag && !string.IsNullOrEmpty(tag))
                    .Select(StableRowKey).Where(key => key is not null).Cast<string>().ToHashSet(StringComparer.Ordinal)
                : [];
            var text = controls.OfType<SettingsItem>().Where(item => item.StableKey.Length > 0)
                .GroupBy(item => item.StableKey, StringComparer.Ordinal)
                .ToDictionary(group => group.Key, group => group.Last().CaptureTextState(), StringComparer.Ordinal);
            var rows = includeLayout
                ? DirectRows(card).Select((row, position) => new RowState(StableRowKey(row)!, row, position,
                    row.Bounds.Height > 0 ? row.Bounds.Height : row.DesiredSize.Height)).ToArray()
                : [];
            before.Add(i, new CardState(includeLayout ? card.Bounds.Height : 0, rowKeys, selections, bodies, text, rows));
        }
        return new LayoutMorph(before, includeLayout);
    }

    /// <summary>Seeds a rebuilt card with prior dimensions and selection colors before attachment.</summary>
    public void Prepare(SettingsGroup card)
    {
        var index = _nextCard++;
        if (!_before.TryGetValue(index, out var before)) return;
        _prepared.Add(PrepareCard(card, before));
    }

    /// <summary>Seeds a replacement card with the state captured for its position.</summary>
    private PreparedCard PrepareCard(SettingsGroup card, CardState before)
    {
        if (_includeLayout && before.Height > 0) card.Height = before.Height;
        var expanders = card.GetLogicalDescendants().OfType<SettingsExpander>().ToArray();
        if (_includeLayout)
            foreach (var expander in expanders)
                if (expander.Key is { } key && before.Bodies.TryGetValue(key, out var height))
                    expander.PrepareBodyMorph(height);

        var selections = card.GetLogicalDescendants().OfType<Control>()
            .Select(SettingsSelectionFade.For).OfType<SettingsSelectionFade>()
            .Where(fade => before.Selections.ContainsKey(fade.Key))
            .Select(fade => (fade, before.Selections[fade.Key])).ToArray();
        foreach (var (fade, selected) in selections) fade.PrepareFrom(selected);

        var textChanges = card.GetLogicalDescendants().OfType<SettingsItem>()
            .Where(item => before.Text.TryGetValue(item.StableKey, out var previous) && item.PrepareTextMorph(previous))
            .ToArray();

        var rowChanges = new List<RowMorph>();
        var preparedRows = new HashSet<Control>();
        if (_includeLayout && before.Height > 0 && card.Child is StackPanel stack)
            foreach (var row in DirectRows(card))
            {
                var key = StableRowKey(row)!;
                if (before.Rows.Any(old => old.Key == key)) continue;
                var rowIndex = stack.Children.IndexOf(row);
                stack.Children.RemoveAt(rowIndex);
                var shell = new Border { Tag = "layout-morph-row", ClipToBounds = true, Height = 0, Opacity = 0, Child = row };
                stack.Children.Insert(rowIndex, shell);
                rowChanges.Add(new RowMorph(shell, row, 0, true));
                preparedRows.Add(row);
            }

        var newRows = _includeLayout
            ? card.GetLogicalDescendants().OfType<Control>()
                .Where(control => control is SettingsItem or SettingsExpander or SettingsSubItem)
                .Where(control => control.Tag is string tag && !string.IsNullOrEmpty(tag))
                .Where(control => StableRowKey(control) is { } key && !before.RowKeys.Contains(key))
                .Where(control => !preparedRows.Any(row => ReferenceEquals(row, control)
                    || row.GetLogicalDescendants().OfType<Control>().Any(child => ReferenceEquals(child, control))))
                .Distinct().ToArray()
            : [];
        var incoming = newRows.Where(row => !HasIncomingAncestor(row, newRows))
            .Select(row =>
            {
                var opacity = row.Opacity;
                row.Opacity = 0;
                return new IncomingRow(row, opacity);
            }).ToArray();
        return new PreparedCard(card, before, selections, textChanges, rowChanges, incoming);
    }

    /// <summary>Measures and animates prepared cards after the replacement page is attached.</summary>
    public void Start(Control? page)
    {
        if (_started || page is null) return;
        _started = true;
        var prepared = _prepared.ToDictionary(item => item.Group);
        var current = page.GetLogicalDescendants().OfType<SettingsGroup>().ToArray();
        for (var index = 0; index < current.Length; index++)
        {
            if (!_before.TryGetValue(index, out var before)) continue;
            var group = current[index];
            if (!prepared.TryGetValue(group, out var item)) item = PrepareCard(group, before);
            var rowChanges = item.RowChanges.ToList();
            if (_includeLayout && item.Before.Height > 0)
            {
                AddRemovedRows(item.Group, item.Before, rowChanges);
                var targets = rowChanges.Select(change => (change, to: change.Appearing ? MeasureRow(change) : 0)).ToArray();
                foreach (var (change, to) in targets) change.Shell.Height = to;
                var naturalHeight = item.Group.MeasureNaturalHeight(out var bodyHeights);
                foreach (var change in rowChanges) change.Shell.Height = change.From;
                item.Group.AnimateHeight(item.Before.Height, naturalHeight);
                foreach (var expander in item.Group.GetLogicalDescendants().OfType<SettingsExpander>())
                    if (expander.Key is { } key && item.Before.Bodies.TryGetValue(key, out var oldHeight)
                        && bodyHeights.TryGetValue(key, out var newHeight))
                        expander.AnimateBodyHeight(oldHeight, newHeight);
                foreach (var (change, to) in targets) AnimateRow(change, to);
            }
            foreach (var (fade, selected) in item.Selections) fade.AnimateFrom(selected);
            foreach (var row in item.TextChanges) row.StartTextMorph();
            foreach (var incoming in item.Incoming)
                Anim.Run(incoming.Control, MotionTokens.Win11Fast,
                    amount => incoming.Control.Opacity = incoming.TargetOpacity * amount,
                    () => incoming.Control.Opacity = incoming.TargetOpacity,
                    easing: MotionTokens.Win11Enter);
        }
    }

    /// <summary>Checks whether a new row already fades with one of its incoming ancestors.</summary>
    private static bool HasIncomingAncestor(Control control, IReadOnlyCollection<Control> incoming)
    {
        for (var parent = control.Parent as Control; parent is not null; parent = parent.Parent as Control)
            if (incoming.Contains(parent)) return true;
        return false;
    }

    /// <summary>Finds direct card rows while ignoring the temporary shell used by a row morph.</summary>
    private static Control[] DirectRows(SettingsGroup card) => (card.Child as StackPanel)?.Children
        .Select(child => child is Border { Tag: "layout-morph-row", Child: Control row } ? row : child)
        .Where(control => control is SettingsItem or SettingsExpander or SettingsSubItem)
        .Where(control => control.Tag is string tag && !string.IsNullOrEmpty(tag) && StableRowKey(control) is not null)
        .ToArray() ?? [];

    /// <summary>Moves disappearing direct rows into clipped shells so they can fade and shrink in place.</summary>
    private static void AddRemovedRows(SettingsGroup group, CardState before, List<RowMorph> rowChanges)
    {
        if (group.Child is not StackPanel stack) return;
        var currentKeys = DirectRows(group).Select(StableRowKey).ToHashSet(StringComparer.Ordinal);
        foreach (var row in before.Rows.Where(row => !currentKeys.Contains(row.Key)).OrderBy(row => row.Position))
        {
            if (row.Control.Parent is not StackPanel oldStack) continue;
            oldStack.Children.Remove(row.Control);
            row.Control.IsHitTestVisible = false;
            var shell = new Border { Tag = "layout-morph-row", ClipToBounds = true, Height = row.Height, Opacity = 1, Child = row.Control };
            var following = before.Rows.Skip(row.Position + 1).FirstOrDefault(candidate => currentKeys.Contains(candidate.Key));
            var followingNow = following is null ? null : DirectRows(group).FirstOrDefault(control => string.Equals(StableRowKey(control), following.Key, StringComparison.Ordinal));
            InsertRowShell(stack, shell, followingNow);
            rowChanges.Add(new RowMorph(shell, row.Control, row.Height, false));
        }
    }

    /// <summary>Inserts an outgoing row before its next stable neighbor and keeps a hairline between rows.</summary>
    private static void InsertRowShell(StackPanel stack, Border shell, Control? following)
    {
        var nextIndex = following is null ? -1 : FindRowHost(stack, following);
        if (nextIndex < 0)
        {
            if (stack.Children.Count > 0) stack.Children.Add(CloneSeparator(stack));
            stack.Children.Add(shell);
            return;
        }
        stack.Children.Insert(nextIndex, shell);
        stack.Children.Insert(nextIndex + 1, CloneSeparator(stack));
    }

    private static int FindRowHost(StackPanel stack, Control row)
    {
        for (var index = 0; index < stack.Children.Count; index++)
        {
            var child = stack.Children[index];
            if (ReferenceEquals(child, row) || child is Border { Tag: "layout-morph-row", Child: Control inner } && ReferenceEquals(inner, row)) return index;
        }
        return -1;
    }

    private static Border CloneSeparator(StackPanel stack)
    {
        var line = stack.Children.OfType<Border>().FirstOrDefault(child => child.Child is null && !child.IsHitTestVisible);
        return new Border { Height = line?.Height ?? Shape.Thin, Background = line?.Background, IsHitTestVisible = false };
    }

    private static double MeasureRow(RowMorph change)
    {
        change.Row.Measure(new Size(Math.Max(1, change.Shell.Bounds.Width), double.PositiveInfinity));
        return Math.Max(change.Row.DesiredSize.Height, change.Row.MinHeight);
    }

    /// <summary>Animates one row shell and restores or removes it when the layout settles.</summary>
    private static void AnimateRow(RowMorph change, double to)
    {
        var growing = to > change.From;
        Anim.Run(change.Shell, growing ? MotionTokens.Win11Fast : MotionTokens.Win11Faster, amount =>
        {
            change.Shell.Height = change.From + (to - change.From) * amount;
            change.Shell.Opacity = change.Appearing ? amount : 1 - amount;
        }, () =>
        {
            if (change.Shell.Parent is not StackPanel stack) return;
            var index = stack.Children.IndexOf(change.Shell);
            if (index < 0) return;
            if (to <= 0)
            {
                if (index + 1 < stack.Children.Count && IsSeparator(stack.Children[index + 1])) stack.Children.RemoveAt(index + 1);
                else if (index > 0 && IsSeparator(stack.Children[index - 1])) { stack.Children.RemoveAt(index - 1); index--; }
                stack.Children.Remove(change.Shell);
                return;
            }
            change.Row.IsHitTestVisible = true;
            change.Shell.Child = null;
            stack.Children[index] = change.Row;
        }, easing: growing ? MotionTokens.Win11Enter : MotionTokens.Win11Exit);
    }

    private static bool IsSeparator(Control control) => control is Border { Child: null, IsHitTestVisible: false };

    /// <summary>Returns the stable row title or expander key without using its searchable description.</summary>
    private static string? StableRowKey(Control control) => control switch
    {
        SettingsItem item when item.StableKey.Length > 0 => "row:" + item.StableKey,
        SettingsExpander { Key: { Length: > 0 } key } => "row:" + key,
        SettingsSubItem { Key: { Length: > 0 } key } => "sub:" + key,
        _ => null,
    };
}
