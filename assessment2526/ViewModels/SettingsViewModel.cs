using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using assessment2526.Services;

namespace assessment2526.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        [ObservableProperty] private bool isDarkMode;
        [ObservableProperty] private string selectedFontSize;
        [ObservableProperty] private string statusText = "";

        public List<string> FontSizeOptions { get; } = new() { "Small", "Medium", "Large" };

        public SettingsViewModel()
        {
            IsDarkMode = AppSettingsService.GetDarkMode();
            SelectedFontSize = AppSettingsService.GetFontSizeOption();
        }

        [RelayCommand]
        private void SaveSettings()
        {
            AppSettingsService.SaveSettings(IsDarkMode, SelectedFontSize);
            StatusText = "Settings saved successfully.";
        }
    }
}