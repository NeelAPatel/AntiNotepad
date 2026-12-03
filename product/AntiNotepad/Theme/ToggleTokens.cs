// Measurements and paint strengths for selection controls, shared with the approved lab.
namespace AntiNotepad.Theme;

/// <summary>Defines switch, segment and chip geometry.</summary>
internal static class ToggleTokens
{
    public const double FaceHeight = 32, HitHeight = 32, SegmentHitHeight = 40;
    public const double SegmentMinWidth = 32, SegmentInset = 14;
    public const double TrackWidth = 40, TrackHeight = 20, TrackBorder = 1, KnobInset = 4;
    public const double KnobTravel = TrackWidth - 2 * KnobInset;
    public const double KnobRest = 12, KnobHover = 14, KnobPressedWidth = 17;
    public const double FocusThickness = 2, FocusOutset = 4, FocusMargin = -FocusOutset;
    public static double Hover(bool dark) => dark ? .14 : .11;
    public static double Pressed(bool dark) => dark ? .28 : .24;
    public const double FilledHover = .12, FilledPressed = .24;
}
