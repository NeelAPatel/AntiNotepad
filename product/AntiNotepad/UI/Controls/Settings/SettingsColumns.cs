// Flows Settings cards into balanced columns when space allows.
using Avalonia;
using Avalonia.Controls;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Settings;

/// <summary>Places each visible card in the shortest available column.</summary>
internal sealed class SettingsColumns : Panel
{
    private readonly List<(Control Child, double X, double Y, double Width)> _slots = new();
    private int _maxColumns = 2;
    public int MaxColumns { get => _maxColumns; set { var next = Math.Clamp(value, 1, 2); if (next == _maxColumns) return; _maxColumns = next; InvalidateMeasure(); } }

    protected override Size MeasureOverride(Size available)
    {
        _slots.Clear();
        var width = double.IsInfinity(available.Width) ? SettingsTokens.ColumnMin : available.Width;
        var columns = Math.Clamp((int)((width + SettingsTokens.ColumnGap) / (SettingsTokens.ColumnMin + SettingsTokens.ColumnGap)), 1, _maxColumns);
        var columnWidth = (width - (columns - 1) * SettingsTokens.ColumnGap) / columns;
        var heights = new double[columns];
        foreach (var child in Children.OfType<Control>().Where(c => c.IsVisible))
        {
            var index = Array.IndexOf(heights, heights.Min());
            child.Measure(new Size(columnWidth, double.PositiveInfinity));
            _slots.Add((child, index * (columnWidth + SettingsTokens.ColumnGap), heights[index], columnWidth));
            heights[index] += child.DesiredSize.Height + SettingsTokens.ColumnGap;
        }
        return new Size(width, Math.Max(0, heights.Max() - SettingsTokens.ColumnGap));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        foreach (var slot in _slots) slot.Child.Arrange(new Rect(slot.X, slot.Y, slot.Width, slot.Child.DesiredSize.Height));
        return finalSize;
    }
}
