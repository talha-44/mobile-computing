using assessment2526.Services;

namespace assessment2526;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        AppSettingsService.ApplySavedSettings();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}