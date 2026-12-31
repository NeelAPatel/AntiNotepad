// Supplies the headless Avalonia application used by the journey tests.
using Avalonia;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;

[assembly: AvaloniaTestApplication(typeof(AntiNotepad.Tests.TestApp))]

namespace AntiNotepad.Tests;

/// <summary>Configures the same Fluent styles as the pad without starting the app.</summary>
public static class TestApp
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<Application>()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = true })
        .AfterSetup(_ => App.ConfigureFluentStyles(Application.Current!));
}
