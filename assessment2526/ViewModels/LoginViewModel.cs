using assessment2526.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace assessment2526.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly UserAccountStorageService _accountStorageService;
        private readonly ProfileStorageService _profileStorageService;

        [ObservableProperty] private string email = "";
        [ObservableProperty] private string password = "";
        [ObservableProperty] private string errorMessage = "";
        [ObservableProperty] private bool hasError = false;

        public LoginViewModel()
        {
            _accountStorageService = new UserAccountStorageService();
            _profileStorageService = new ProfileStorageService();
        }

        [RelayCommand]
        private void Login()
        {
            HasError = false;
            ErrorMessage = "";

            if (string.IsNullOrWhiteSpace(Email))
            {
                HasError = true;
                ErrorMessage = "Please enter your email.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                HasError = true;
                ErrorMessage = "Please enter your password.";
                return;
            }

            if (!_accountStorageService.ValidateLogin(Email, Password, out var user) || user == null)
            {
                HasError = true;
                ErrorMessage = "Invalid email or password.";
                return;
            }

            CVAnalysisService.ClearLastAnalysis();

            _profileStorageService.SaveProfile(user.Profile);
            UserSessionService.SaveCurrentUser(user.Email);

            if (Application.Current?.Windows.FirstOrDefault() is Window window)
            {
                window.Page = new AppShell();
            }
        }
    }
}