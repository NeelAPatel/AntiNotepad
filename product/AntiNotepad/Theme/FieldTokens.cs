// Measurements for text, number and slider faces from the approved lab.
namespace AntiNotepad.Theme;

/// <summary>Defines field geometry and paint strengths without embedding design values in views.</summary>
internal static class FieldTokens
{
    public const double FaceHeight = 32, BoxHeight = 30, Border = 1, FocusLine = 2;
    public const double TextMinWidth = 40, TextInset = 10, IconCell = 32, IconSize = 20;
    public const double NumberMinWidth = 56, StepperSize = 32, ErrorWash = .12;
    public const double DisabledFill = .07, Selection = .45, HintGap = 2;
    public const double RailWidth = 180, RailHeight = 32, TrackHeight = 4, TrackInset = 15;
    public const double ThumbSize = 18, ThumbBorder = 1, DotRest = 12, DotHover = 14, DotPressed = 10;
    public const double RingSize = 26, RingBorder = 2, TickLength = 5, TickTop = 24, TickLabelTop = 8, TickHeight = 40;
    public const int TickCount = 5, RepeatDelay = 400, RepeatInterval = 70;
}
