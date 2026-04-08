using assessment2526.Services;
using assessment2526.ViewModels;

namespace assessment2526.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        BindingContext = new SettingsViewModel();
    }

    private void OnLogoutClicked(object sender, EventArgs e)
    {
        UserSessionService.Logout();
        new ProfileStorageService().ClearCurrentProfile();

        if (Application.Current?.Windows.FirstOrDefault() is Window window)
        {
            window.Page = new NavigationPage(new LoginPage());
        }
    }
}