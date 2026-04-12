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

   
}