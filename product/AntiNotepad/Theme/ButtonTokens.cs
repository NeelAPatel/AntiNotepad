// Shared dimensions for chrome buttons.
using Avalonia.Media;

namespace AntiNotepad.Theme;

/// <summary>Names shared button dimensions, colors and state amounts.</summary>
internal static class ButtonTokens
{
    public const double CountBaseWidth = ChromeTokens.PagerCountBaseWidth;
    public const double CountDigitWidth = ChromeTokens.PagerCountDigitWidth;
    public const double CountHeight = ChromeTokens.PagerCountButtonHeight;
    public const double CountRadius = ChromeTokens.PagerCountHoverRadius;
    public const double CountFontSize = ChromeTokens.PagerCountFontSize;
    public const double DotTargetWidth = ChromeTokens.PagerDotTargetWidth;
    public const double DotTargetHeight = ChromeTokens.PagerDotButtonHeight;
    public const double DotHoverRadius = ChromeTokens.PagerDotHoverRadius;
    public const double DotWidth = ChromeTokens.PagerDotWidth;
    public const double DotSelectedWidth = ChromeTokens.PagerDotSelectedWidth;
    public const double DotHeight = ChromeTokens.PagerDotHeight;
    public const double DotRadius = ChromeTokens.PagerDotRadius;
    public const double DotBorderThickness = ChromeTokens.PagerDotBorderThickness;
    public const double Target = ChromeTokens.ButtonSize;
    public const double LargeTarget = 40;
    /// <summary>Box of the pad's top-row icon buttons: Target or LargeTarget, set from the Chrome button size setting.</summary>
    public static double Box { get; set; } = Target;
    /// <summary>Centers a button box in the fixed top row and keeps its corner inset equal to that center gap.</summary>
    public static double CornerGap => Math.Max(0, (ChromeTokens.DockedRowHeight - Box) / 2);
    public const double IconSize = 20;
    public const double IconRadius = Shape.Control;
    public const double PlainRadius = Shape.Control;
    public const double SaveRetryWidth = 88;
    public const double SaveQuitWidth = 104;

    public const double InkRest = 0;
    public const double InkHoverDark = .14, InkHoverLight = .11;
    public const double InkPressedDark = .28, InkPressedLight = .24;
    public const double SelectedTintDark = Paint.SelectedTintDark, SelectedTintLight = Paint.SelectedTintLight;
    public static readonly Color FilledText = Color.Parse("#111111");
    public const double FilledHover = .24, FilledPressed = .12;
    public const double FilledPastelLift = .25, FilledPastelLightness = .86, FilledPastelChroma = .09;
    public const double FilledPinkStart = .06;
    public const double FilledTuneStep = .005;
    public const double TonalRestDark = .18, TonalRestLight = .14;
    public const double TonalHoverDark = .34, TonalHoverLight = .30;
    public const double TonalPressedDark = .52, TonalPressedLight = .48;
}
