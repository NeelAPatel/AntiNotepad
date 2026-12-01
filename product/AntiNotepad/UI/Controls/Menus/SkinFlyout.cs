// Prebuilds the stock presenter so the first popup receives its final styled size.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.VisualTree;
using AntiNotepad.Theme;

namespace AntiNotepad.UI.Controls.Menus;

/// <summary>Prepares the MenuFlyout presenter in the overlay before its first open.</summary>
internal sealed class SkinFlyout : MenuFlyout
{
    private readonly Palette _palette;
    private readonly Action<Control>? _configurePopup;
    private Control? _presenter;
    private bool _ready;

    /// <summary>Creates a stock flyout whose first realized presenter is fully styled before show.</summary>
    public SkinFlyout(Palette palette, Action<Control>? configurePopup)
    {
        _palette = palette;
        _configurePopup = configurePopup;
        Placement = PlacementMode.BottomEdgeAlignedLeft;
        HorizontalOffset = -Shape.DropdownShadowBlur;
        Opened += (_, _) => Avalonia.Threading.Dispatcher.UIThread.Post(Apply, Avalonia.Threading.DispatcherPriority.Loaded);
    }

    public Control PreviewPresenter => CreatePresenter();

    /// <summary>Creates the native presenter once and installs its styles before visual realization.</summary>
    protected override Control CreatePresenter()
    {
        if (_presenter is not null) return _presenter;
        _presenter = base.CreatePresenter();
        TextOptions.SetTextRenderingMode(_presenter, TextRenderingMode.Antialias);
        MenuSkin.Styles(_presenter, _palette);
        return _presenter;
    }

    /// <summary>Measures and styles the presenter in the overlay before the native window sizes it.</summary>
    protected override bool ShowAtCore(Control placementTarget, bool showAtPointer = false)
    {
        if (!_ready && OverlayLayer.GetOverlayLayer(placementTarget) is { } layer)
        {
            _ready = true;
            var presenter = CreatePresenter();
            presenter.Opacity = 0;
            presenter.IsHitTestVisible = false;
            layer.Children.Add(presenter);
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                presenter.UpdateLayout();
                Style(presenter);
                presenter.UpdateLayout();
                layer.Children.Remove(presenter);
                presenter.Opacity = 1;
                presenter.IsHitTestVisible = true;
                ShowAt(placementTarget, showAtPointer);
            }, Avalonia.Threading.DispatcherPriority.Loaded);
            return true;
        }
        return base.ShowAtCore(placementTarget, showAtPointer);
    }

    /// <summary>Restyles the realized root card and applies its transparent-window configuration.</summary>
    private void Apply()
    {
        if (_presenter is null) return;
        Style(_presenter);
        _configurePopup?.Invoke(_presenter);
        var box = _presenter.GetVisualDescendants().OfType<Border>().FirstOrDefault(border => border.Name == "LayoutRoot");
        if (box is not null) MenuSkin.FadeIn(box);
    }

    /// <summary>Styles stock popup locals and realized item parts.</summary>
    private void Style(Control presenter)
    {
        var box = presenter.GetVisualDescendants().OfType<Border>().FirstOrDefault(border => border.Name == "LayoutRoot");
        if (box is null) return;
        MenuSkin.Skin(box, _palette);
        MenuSkin.Tighten(presenter);
        MenuSkin.Retheme(presenter, _palette);
        MenuSkin.HookSubmenus((ItemsControl)presenter, _palette, _configurePopup);
    }
}
