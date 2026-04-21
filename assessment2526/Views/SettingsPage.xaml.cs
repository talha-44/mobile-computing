using assessment2526.ViewModels;

namespace assessment2526.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        BindingContext = new SettingsViewModel();
    }

    private async void OnOpenHelpClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(HelpPage));
    }
}