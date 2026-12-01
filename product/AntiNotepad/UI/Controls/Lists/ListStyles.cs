// Restyles stock ComboBox rows and popup parts with the shared list recipe.
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using AntiNotepad.Motion;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Lists;

/// <summary>Applies the selector and popup styles used by choice fields.</summary>
internal static class ListStyles
{
    /// <summary>Styles the stock ComboBoxItem template without replacing its behavior.</summary>
    public static void Apply(Control host, Palette palette)
    {
        var itemType = typeof(ComboBoxItem);
        var inner = new CornerRadius(Math.Max(Shape.Hairline, Shape.Popup - ListTokens.RowInset));
        host.Resources["OverlayCornerRadius"] = new CornerRadius(Shape.Popup);
        host.Resources["ControlCornerRadius"] = inner;
        var styles = host.Styles;

        var item = new Style(_ => Item(itemType));
        item.Setters.Add(new Setter(Layoutable.MinHeightProperty, ListTokens.RowHeight));
        item.Setters.Add(new Setter(Layoutable.MarginProperty, new Thickness(0)));
        item.Setters.Add(new Setter(TemplatedControl.PaddingProperty, new Thickness(0)));
        item.Setters.Add(new Setter(TemplatedControl.CornerRadiusProperty, inner));
        item.Setters.Add(new Setter(Layoutable.VerticalAlignmentProperty, VerticalAlignment.Stretch));
        item.Setters.Add(new Setter(TemplatedControl.BackgroundProperty, Brushes.Transparent));
        item.Setters.Add(new Setter(TemplatedControl.ForegroundProperty, new SolidColorBrush(palette.Ink)));
        styles.Add(item);

        var presenter = new Style(_ => Presenter(itemType));
        presenter.Setters.Add(new Setter(ContentPresenter.BackgroundProperty, RowPaint.Brush(palette.Ink, 0)));
        presenter.Setters.Add(new Setter(ContentPresenter.CornerRadiusProperty, inner));
        presenter.Setters.Add(new Setter(ContentPresenter.PaddingProperty, new Thickness(0)));
        presenter.Setters.Add(new Setter(ContentPresenter.VerticalContentAlignmentProperty, VerticalAlignment.Center));
        presenter.Setters.Add(new Setter(ContentPresenter.BorderThicknessProperty, new Thickness(0)));
        presenter.Setters.Add(new Setter(Animatable.TransitionsProperty, new Transitions
        {
            new BrushTransition { Property = ContentPresenter.BackgroundProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.HoverWash) },
            new BrushTransition { Property = ContentPresenter.BorderBrushProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.HoverWash) },
        }));
        styles.Add(presenter);

        // The template's system selection fill would cover the two custom row layers.
        foreach (var (first, second) in new (string, string?)[]
        {
            (":selected", null), (":selected", ":pointerover"), (":selected", ":pressed"),
            (":selected", ":focus"), (":selected", ":focus-visible"),
            (":pointerover", null), (":pressed", null), (":disabled", null), (":focus", null),
        })
            styles.Add(PresenterWash(itemType, first, second));

        var focus = new Style(_ => Presenter(itemType, ":focus-visible"));
        focus.Setters.Add(new Setter(ContentPresenter.BorderBrushProperty, RowPaint.Brush(palette.Ink, Paint.FocusBorder)));
        focus.Setters.Add(new Setter(ContentPresenter.BorderThicknessProperty, new Thickness(Shape.Thick)));
        styles.Add(focus);

        var stockFocus = new Style(_ => Item(itemType).Template().OfType<Avalonia.Controls.Shapes.Rectangle>());
        stockFocus.Setters.Add(new Setter(Visual.IsVisibleProperty, false));
        styles.Add(stockFocus);
        ApplyPopup(host, palette);
    }

    /// <summary>Builds row text and check content inside its own tint and wash layers.</summary>
    public static Control Content(string text, Palette palette, Type selectorItemType) => new ListRow(
        palette,
        new ListRowSpec { Label = text },
        selectorItemType);

    /// <summary>Sets popup card resources and the local template values that override Fluent defaults.</summary>
    private static void ApplyPopup(Control host, Palette palette)
    {
        host.Resources["ComboBoxDropDownBackground"] = new SolidColorBrush(palette.Surface);
        host.Resources["ComboBoxDropDownBorderBrush"] = RowPaint.Brush(palette.Faint, Paint.PopupBorder);
        host.Resources["ComboBoxDropdownBorderThickness"] = new Thickness(Shape.Thin);
        host.Resources["ComboBoxDropdownBorderPadding"] = new Thickness(ListTokens.PopupPadding);
        host.Resources["ComboBoxDropdownContentMargin"] = new Thickness(0);
        var popup = new Style(_ => ((Selector?)null).OfType<ComboBox>().Template().OfType<Border>().Name("PopupBorder"));
        popup.Setters.Add(new Setter(Border.BackgroundProperty, new SolidColorBrush(palette.Surface)));
        popup.Setters.Add(new Setter(Border.BorderBrushProperty, RowPaint.Brush(palette.Faint, Paint.PopupBorder)));
        popup.Setters.Add(new Setter(Border.BorderThicknessProperty, new Thickness(Shape.Thin)));
        popup.Setters.Add(new Setter(Border.CornerRadiusProperty, new CornerRadius(Shape.Popup)));
        popup.Setters.Add(new Setter(Border.PaddingProperty, new Thickness(ListTokens.PopupPadding)));
        popup.Setters.Add(new Setter(Border.BoxShadowProperty, Shadow(palette)));
        host.Styles.Add(popup);
    }

    /// <summary>Clears one stock selector background state so only the shared layers are visible.</summary>
    private static Style PresenterWash(Type itemType, string pseudo, string? second)
    {
        var style = new Style(_ => Presenter(itemType, pseudo, second));
        style.Setters.Add(new Setter(ContentPresenter.BackgroundProperty, RowPaint.Brush(Colors.Transparent, 0)));
        return style;
    }

    /// <summary>Builds a selector for a stock item or one of its template states.</summary>
    private static Selector Item(Type itemType, string? pseudo = null, string? second = null)
    {
        Selector? selector = ((Selector?)null).OfType(itemType);
        if (pseudo is not null) selector = selector.Class(pseudo);
        if (second is not null) selector = selector.Class(second);
        return selector;
    }

    /// <summary>Selects the stock item presenter used to paint its content and focus outline.</summary>
    private static Selector Presenter(Type itemType, string? pseudo = null, string? second = null) =>
        Item(itemType, pseudo, second).Template().OfType<ContentPresenter>().Name("PART_ContentPresenter");

    /// <summary>Returns the common popup shadow from the active palette mode.</summary>
    internal static BoxShadows Shadow(Palette palette) => new(new BoxShadow
    {
        Blur = Shape.DropdownShadowBlur,
        OffsetY = Shape.PopupShadowOffsetY,
        Color = Color.FromArgb(palette.Dark ? Shape.PopupShadowDarkAlpha : Shape.PopupShadowLightAlpha, Colors.Black.R, Colors.Black.G, Colors.Black.B),
    });
}
