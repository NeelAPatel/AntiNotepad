// Shared timing values for tooltips and transient feedback.
namespace AntiNotepad.Motion;

/// <summary>Names delays and durations for transient UI elements.</summary>
internal static class TimingTokens
{
    public const int ProgressCycleMs = 1600, RingSpinMs = 1100, ProgressTickMs = 16;
    public const int ToastTickMs = 16;
    public const int ToastMinimumMs = 200;
    public const int TooltipDelayMs = 450;
    public const int ToastBriefMs = 1300;
    public const int ToastDefaultMs = 2400;
    public const int ToastActionMs = 7000;
}
