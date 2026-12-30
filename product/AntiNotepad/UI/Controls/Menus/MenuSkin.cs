// Applies the approved row and popup recipe to stock MenuFlyout templates.
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using AntiNotepad.Motion;
using AntiNotepad.Theme;
using AntiNotepad.UI.Controls.Lists;

namespace AntiNotepad.UI.Controls.Menus;

/// <summary>Restyles stock menu rows, submenu cards, and hero action cells.</summary>
internal static class MenuSkin
{
    private static readonly ConditionalWeakTable<MenuItem, object> Wired = new();
    private static readonly ConditionalWeakTable<MenuItem, object> Hooked = new();
    private static double Shadow => Shape.DropdownShadowBlur;

    /// <summary>Installs row templates and hero-cell styles on the flyout presenter.</summary>
    public static void Styles(Control host, Palette palette)
    {
        var inner = new CornerRadius(Math.Max(Shape.Hairline, Shape.Popup - ListTokens.PopupPadding));
        var styles = host.Styles;
        var room = new Style(_ => ((Selector?)null).OfType<Border>().Name("LayoutRoot"));
        room.Setters.Add(new Setter(Layoutable.MarginProperty,
            new Thickness(Shadow, ListTokens.PopupOffset, Shadow, Shadow + Shape.PopupShadowOffsetY)));
        styles.Add(room);

        var item = new Style(_ => Item());
        item.Setters.Add(new Setter(Layoutable.MinHeightProperty, MenuTokens.RowHeight));
        item.Setters.Add(new Setter(Layoutable.MarginProperty, new Thickness(0)));
        item.Setters.Add(new Setter(TemplatedControl.PaddingProperty, new Thickness(MenuTokens.Gap, 0)));
        item.Setters.Add(new Setter(TemplatedControl.ForegroundProperty, new SolidColorBrush(palette.Ink)));
        item.Setters.Add(new Setter(TemplatedControl.CornerRadiusProperty, inner));
        styles.Add(item);

        var root = new Style(_ => Root());
        root.Setters.Add(new Setter(Border.BackgroundProperty, RowPaint.Brush(palette.Ink, 0)));
        root.Setters.Add(new Setter(Border.CornerRadiusProperty, inner));
        root.Setters.Add(new Setter(Layoutable.VerticalAlignmentProperty, VerticalAlignment.Stretch));
        root.Setters.Add(new Setter(Layoutable.MinHeightProperty, MenuTokens.RowHeight));
        root.Setters.Add(new Setter(Animatable.TransitionsProperty, new Transitions
        {
            new BrushTransition { Property = Border.BackgroundProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.HoverWash) },
        }));
        styles.Add(root);

        var grid = new Style(_ => Item().Template().OfType<Grid>());
        grid.Setters.Add(new Setter(Layoutable.VerticalAlignmentProperty, VerticalAlignment.Center));
        styles.Add(grid);

        var disabled = new Style(_ => Item(":disabled"));
        disabled.Setters.Add(new Setter(TemplatedControl.ForegroundProperty, new SolidColorBrush(palette.Ink)));
        styles.Add(disabled);
        var disabledRoot = new Style(_ => Root(":disabled"));
        disabledRoot.Setters.Add(new Setter(Border.BackgroundProperty, RowPaint.Brush(palette.Ink, 0)));
        styles.Add(disabledRoot);

        var toggle = new Style(_ => Item().Template().OfType<ContentControl>().Name("PART_ToggleIconPresenter"));
        toggle.Setters.Add(new Setter(TemplatedControl.ForegroundProperty,
            new SolidColorBrush(Contrast.EnsureOn(palette.Accent, palette.Surface, Contrast.Mark))));
        styles.Add(toggle);
        var gesture = new Style(_ => Item().Template().OfType<TextBlock>().Name("PART_InputGestureText"));
        gesture.Setters.Add(new Setter(TextBlock.ForegroundProperty,
            new SolidColorBrush(Contrast.EnsureOn(palette.Muted, palette.Surface, Contrast.Mark))));
        gesture.Setters.Add(new Setter(Layoutable.MarginProperty, new Thickness(MenuTokens.ShortcutInset, 0, 0, 0)));
        styles.Add(gesture);
        var chevron = new Style(_ => Item().Template().OfType<Avalonia.Controls.Shapes.Path>().Name("PART_ChevronPath"));
        chevron.Setters.Add(new Setter(Avalonia.Controls.Shapes.Shape.FillProperty,
            new SolidColorBrush(Contrast.EnsureOn(palette.Muted, palette.Surface, Contrast.Mark))));
        styles.Add(chevron);
        // The stock theme also grays these parts; the whole-row fade is the only disabled dimming.
        var disabledHeader = new Style(_ => Item(":disabled").Template().OfType<ContentPresenter>().Name("PART_HeaderPresenter"));
        disabledHeader.Setters.Add(new Setter(ContentPresenter.ForegroundProperty, new SolidColorBrush(palette.Ink)));
        styles.Add(disabledHeader);
        var disabledGesture = new Style(_ => Item(":disabled").Template().OfType<TextBlock>().Name("PART_InputGestureText"));
        disabledGesture.Setters.Add(new Setter(TextBlock.ForegroundProperty,
            new DynamicResourceExtension("MenuFlyoutItemKeyboardAcceleratorTextForeground")));
        styles.Add(disabledGesture);

        var separator = new Style(_ => ((Selector?)null).OfType<Separator>());
        separator.Setters.Add(new Setter(TemplatedControl.BackgroundProperty, RowPaint.Brush(palette.Faint, Paint.PopupBorder)));
        separator.Setters.Add(new Setter(Layoutable.HeightProperty, Shape.Thin));
        separator.Setters.Add(new Setter(Layoutable.MarginProperty,
            new Thickness(MenuTokens.Gap, ListTokens.PopupPadding, MenuTokens.Gap, ListTokens.PopupPadding)));
        styles.Add(separator);

        var heroHost = new Style(_ => ((Selector?)null).OfType<MenuItem>().Class("herohost"));
        heroHost.Setters.Add(new Setter(Layoutable.MinHeightProperty, 0.0));
        heroHost.Setters.Add(new Setter(TemplatedControl.PaddingProperty, new Thickness(0)));
        styles.Add(heroHost);
        foreach (var pseudo in new[] { ":pointerover", ":selected", ":pressed" })
        {
            var clear = new Style(_ => ((Selector?)null).OfType<MenuItem>().Class("herohost").Class(pseudo)
                .Template().OfType<Border>().Name("PART_LayoutRoot"));
            clear.Setters.Add(new Setter(Border.BackgroundProperty, RowPaint.Brush(palette.Ink, 0)));
            styles.Add(clear);
        }
        var hostRoot = new Style(_ => ((Selector?)null).OfType<MenuItem>().Class("herohost")
            .Template().OfType<Border>().Name("PART_LayoutRoot"));
        hostRoot.Setters.Add(new Setter(Layoutable.MinHeightProperty, 0.0));
        styles.Add(hostRoot);

        var hero = Hero();
        var heroPresenter = new Style(_ => hero);
        heroPresenter.Setters.Add(new Setter(ContentPresenter.BackgroundProperty, RowPaint.Brush(palette.Ink, 0)));
        heroPresenter.Setters.Add(new Setter(ContentPresenter.CornerRadiusProperty, inner));
        heroPresenter.Setters.Add(new Setter(ContentPresenter.BorderThicknessProperty, new Thickness(0)));
        heroPresenter.Setters.Add(new Setter(ContentPresenter.PaddingProperty, new Thickness(0)));
        heroPresenter.Setters.Add(new Setter(Animatable.TransitionsProperty, new Transitions
        {
            new BrushTransition { Property = ContentPresenter.BackgroundProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.HoverWash) },
        }));
        styles.Add(heroPresenter);
        styles.Add(HeroWash(palette, ":pointerover", RowPaint.HoverAlpha(palette)));
        styles.Add(HeroWash(palette, ":pressed", RowPaint.PressedAlpha(palette)));
        var focus = new Style(_ => Hero(":focus-visible"));
        focus.Setters.Add(new Setter(ContentPresenter.BorderBrushProperty, RowPaint.Brush(palette.Ink, Paint.FocusBorder)));
        focus.Setters.Add(new Setter(ContentPresenter.BorderThicknessProperty, new Thickness(Shape.Thick)));
        styles.Add(focus);
    }

    /// <summary>Applies the card values that stock popup templates set locally.</summary>
    public static void Skin(Border box, Palette palette)
    {
        box.CornerRadius = new CornerRadius(Shape.Popup);
        box.Padding = new Thickness(ListTokens.PopupPadding);
        box.BorderThickness = new Thickness(Shape.Thin);
        box.BorderBrush = RowPaint.Brush(palette.Faint, Paint.PopupBorder);
        box.Background = new SolidColorBrush(palette.Surface);
        box.BoxShadow = new BoxShadows(new BoxShadow
        {
            Blur = Shape.DropdownShadowBlur,
            OffsetY = Shape.PopupShadowOffsetY,
            Color = Color.FromArgb(palette.Dark ? Shape.PopupShadowDarkAlpha : Shape.PopupShadowLightAlpha, Colors.Black.R, Colors.Black.G, Colors.Black.B),
        });
        box.Margin = new Thickness(Shadow, ListTokens.PopupOffset, Shadow, Shadow + Shape.PopupShadowOffsetY);
    }

    /// <summary>Removes stock presenter margins so popup card gaps remain even.</summary>
    public static void Tighten(Visual scope)
    {
        foreach (var presenter in scope.GetVisualDescendants().OfType<ItemsPresenter>().Where(item => item.Name == "PART_ItemsPresenter"))
            presenter.Margin = new Thickness(0);
    }

    /// <summary>Applies custom row state and the shared glyph dimensions to realized menu items.</summary>
    public static void Retheme(Control scope, Palette palette)
    {
        foreach (var item in scope.GetVisualDescendants().OfType<MenuItem>().Append(scope as MenuItem).Where(item => item is not null).Cast<MenuItem>().Distinct())
        {
            var root = item.GetVisualDescendants().OfType<Border>().FirstOrDefault(border => border.Name == "PART_LayoutRoot");
            var grid = root?.GetVisualDescendants().OfType<Grid>().FirstOrDefault();
            if (grid is null) continue;
            if (item.Classes.Contains("herohost"))
            {
                if (root is not null)
                {
                    root.Background = Brushes.Transparent;
                    root.Transitions = null;
                }
                foreach (var column in new[] { 0, 1, 3, 4 })
                    if (column < grid.ColumnDefinitions.Count)
                    {
                        grid.ColumnDefinitions[column].SharedSizeGroup = null;
                        grid.ColumnDefinitions[column].Width = new GridLength(0);
                    }
                continue;
            }
            if (root is not null && !Wired.TryGetValue(item, out _))
            {
                Wired.Add(item, new object());
                var rowRoot = root;
                Anim.Handle? disabledAnimation = null;
                item.Opacity = item.IsEffectivelyEnabled ? 1 : Paint.DisabledIcon;
                item.PropertyChanged += (_, change) =>
                {
                    if (change.Property != Avalonia.Input.InputElement.IsEffectivelyEnabledProperty) return;
                    disabledAnimation?.Cancel();
                    var from = item.Opacity;
                    var target = item.IsEffectivelyEnabled ? 1 : Paint.DisabledIcon;
                    disabledAnimation = Anim.Run(item, MotionTokens.PillFade, t => item.Opacity = from + (target - from) * t);
                    Sync();
                };
                void Sync()
                {
                    var classes = item.Classes;
                    var alpha = !item.IsEffectivelyEnabled ? 0
                        : classes.Contains(":pressed") ? RowPaint.PressedAlpha(palette)
                        : classes.Contains(":pointerover") || classes.Contains(":selected") ? RowPaint.HoverAlpha(palette) : 0;
                    rowRoot.Background = RowPaint.Brush(palette.Ink, alpha);
                }
                Sync();
                rowRoot.Transitions = new Transitions
                {
                    new BrushTransition { Property = Border.BackgroundProperty, Duration = TimeSpan.FromMilliseconds(MotionTokens.HoverWash) },
                };
                item.Classes.CollectionChanged += (_, _) => Sync();
            }
            var gesture = grid.Children.OfType<TextBlock>().FirstOrDefault(child => child.Name == "PART_InputGestureText");
            if (gesture is not null && item.Tag is string keys) gesture.Text = keys;
            foreach (var slot in grid.Children.OfType<ContentControl>().Where(child =>
                child.Name is "PART_IconPresenter" or "PART_ToggleIconPresenter"))
            {
                slot.Width = MenuTokens.IconSize;
                slot.Height = MenuTokens.IconSize;
                slot.Margin = new Thickness(0, 0, MenuTokens.Gap, 0);
            }
            var toggle = grid.Children.OfType<ContentControl>().FirstOrDefault(child => child.Name == "PART_ToggleIconPresenter");
            if (toggle is not null)
                toggle.Content = new Panel
                {
                    Width = Marks.Size,
                    Height = Marks.Size,
                    Children = { Marks.Make(Marks.TickData, new SolidColorBrush(Contrast.EnsureOn(palette.Accent, palette.Surface, Contrast.Mark))) },
                };
            var submenu = grid.Children.OfType<Avalonia.Controls.Shapes.Path>().FirstOrDefault(child => child.Name == "PART_ChevronPath");
            if (submenu is not null)
            {
                submenu.Data = Geometry.Parse(Marks.ChevronRightData);
                submenu.Fill = null;
                submenu.Stroke = new SolidColorBrush(Contrast.EnsureOn(palette.Muted, palette.Surface, Contrast.Mark));
                submenu.StrokeThickness = Marks.Stroke;
                submenu.StrokeLineCap = PenLineCap.Round;
                submenu.StrokeJoin = PenLineJoin.Round;
                submenu.Width = Marks.Size;
                submenu.Height = Marks.Size;
                submenu.Stretch = Stretch.None;
                submenu.Margin = new Thickness(MenuTokens.SubmenuChevronInset, 0, MenuTokens.SubmenuChevronOverlap, 0);
            }
        }
    }

    /// <summary>Styles every child popup and keeps its transparent native window configuration.</summary>
    public static void HookSubmenus(ItemsControl menu, Palette palette, Action<Control>? configurePopup)
    {
        foreach (var child in menu.Items.OfType<MenuItem>())
        {
            HookSubmenus(child, palette, configurePopup);
            if (Hooked.TryGetValue(child, out _)) continue;
            Hooked.Add(child, new object());
            child.SubmenuOpened += (_, e) =>
            {
                if (!ReferenceEquals(e.Source, child)) return;
                Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    var popup = child.GetVisualDescendants().OfType<Popup>().FirstOrDefault(item => item.Name == "PART_Popup");
                    if (popup?.Child is not Border border) return;
                    Skin(border, palette);
                    Tighten(border);
                    Retheme(border, palette);
                    popup.HorizontalOffset = MenuTokens.SubmenuHorizontalOffset;
                    popup.VerticalOffset = MenuTokens.SubmenuVerticalOffset;
                    configurePopup?.Invoke(border);
                    FadeIn(border);
                }, Avalonia.Threading.DispatcherPriority.Loaded);
            };
        }
    }

    /// <summary>Fades a newly opened submenu card upward by the shared popup rise.</summary>
    public static void FadeIn(Control box)
    {
        if (Anim.Reduced) return;
        var shift = new TranslateTransform(0, ListTokens.PopupRise);
        box.RenderTransform = shift;
        box.Opacity = 0;
        Anim.Run(box, MotionTokens.Win11Fast, t =>
        {
            box.Opacity = t;
            shift.Y = ListTokens.PopupRise * (1 - t);
        }, () => { box.Opacity = 1; shift.Y = 0; }, easing: MotionTokens.Win11Enter);
    }

    /// <summary>Selects a stock MenuItem root and its optional state classes.</summary>
    private static Selector Item(string? pseudo = null, string? second = null)
    {
        Selector? selector = ((Selector?)null).OfType<MenuItem>();
        if (pseudo is not null) selector = selector.Class(pseudo);
        if (second is not null) selector = selector.Class(second);
        return selector;
    }

    /// <summary>Selects the root border inside a stock MenuItem template.</summary>
    private static Selector Root(string? pseudo = null, string? second = null) =>
        Item(pseudo, second).Template().OfType<Border>().Name("PART_LayoutRoot");

    /// <summary>Selects a hero button's stock content presenter.</summary>
    private static Selector Hero(string? pseudo = null)
    {
        Selector? selector = ((Selector?)null).OfType<Button>().Class("hero");
        if (pseudo is not null) selector = selector.Class(pseudo);
        return selector.Template().OfType<ContentPresenter>().Name("PART_ContentPresenter");
    }

    /// <summary>Builds the hover or pressed state for a hero cell's stock presenter.</summary>
    private static Style HeroWash(Palette palette, string pseudo, double alpha)
    {
        var style = new Style(_ => Hero(pseudo));
        style.Setters.Add(new Setter(ContentPresenter.BackgroundProperty, RowPaint.Brush(palette.Ink, alpha)));
        return style;
    }
}
