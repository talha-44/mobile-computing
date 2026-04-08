using assessment2526.Services;
using assessment2526.Views;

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
        if (UserSessionService.IsLoggedIn())
        {
            return new Window(new AppShell());
        }

        return new Window(new NavigationPage(new LoginPage()));
    }
}