// Shared geometry for the stock menu flyout and its custom action row.
namespace AntiNotepad.Theme;

/// <summary>Names the measurements used by flyout rows and action cells.</summary>
internal static class MenuTokens
{
    public const double RowHeight = 32;
    public const double Gap = 10;
    public const double IconSize = 20;
    public const double IconGlyphSize = 20;
    public const double ShortcutInset = 24;
    public const double SeparatorMargin = 4;
    public const double HeroWidth = 64;
    public const double HeroHeight = 56;
    public const double HeroIconSize = 20;
    public const double HeroLabelGap = 4;
    public const double HeroDividerColumn = 9;
    public const double HeroDividerInset = 12;
    public const double SubmenuChevronInset = 8;
    public const double SubmenuChevronOverlap = -4;
    public const double SubmenuHorizontalOffset = 2;
    public const double SubmenuVerticalOffset = -5;
    public const double DisabledInkAlpha = .62;
    public const double HeroDisabledOpacity = Paint.DisabledIcon;
    public const double HeroColumnsMinWidth = 4 * HeroWidth + 3 * HeroDividerColumn;
}
