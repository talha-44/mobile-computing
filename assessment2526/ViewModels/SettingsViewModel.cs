using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using assessment2526.Services;

namespace assessment2526.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly UserAccountStorageService _accountStorageService;

        [ObservableProperty] private bool isDarkMode;
        [ObservableProperty] private string selectedFontSize = "Medium";
        [ObservableProperty] private string statusText = "";
        [ObservableProperty] private string currentUserEmail = "";

        [ObservableProperty] private string currentPassword = "";
        [ObservableProperty] private string newPassword = "";
        [ObservableProperty] private string confirmNewPassword = "";

        public List<string> FontSizeOptions { get; } = new() { "Small", "Medium", "Large" };

        public SettingsViewModel()
        {
            _accountStorageService = new UserAccountStorageService();

            IsDarkMode = AppSettingsService.GetDarkMode();
            SelectedFontSize = AppSettingsService.GetFontSizeOption();
            CurrentUserEmail = UserSessionService.GetCurrentUser();
        }

        [RelayCommand]
        private void SaveSettings()
        {
            AppSettingsService.SaveSettings(IsDarkMode, SelectedFontSize);
            StatusText = "Settings saved successfully.";
        }

        [RelayCommand]
        private void ChangePassword()
        {
            StatusText = "";

            if (string.IsNullOrWhiteSpace(CurrentUserEmail))
            {
                StatusText = "No logged-in user found.";
                return;
            }

            if (string.IsNullOrWhiteSpace(CurrentPassword))
            {
                StatusText = "Please enter your current password.";
                return;
            }

            if (string.IsNullOrWhiteSpace(NewPassword) || NewPassword.Length < 4)
            {
                StatusText = "New password must be at least 4 characters.";
                return;
            }

            if (NewPassword != ConfirmNewPassword)
            {
                StatusText = "New password and confirmation do not match.";
                return;
            }

            bool success = _accountStorageService.ChangePassword(
                CurrentUserEmail,
                CurrentPassword,
                NewPassword,
                out string errorMessage);

            if (!success)
            {
                StatusText = errorMessage;
                return;
            }

            CurrentPassword = "";
            NewPassword = "";
            ConfirmNewPassword = "";

            StatusText = "Password changed successfully.";
        }
    }
}