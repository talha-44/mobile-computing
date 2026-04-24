using assessment2526.Models;
using assessment2526.Services;
using CareerCoach.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace assessment2526.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly UserAccountStorageService _accountStorageService;
        private readonly ProfileStorageService _profileStorageService;

        public RegisterViewModel()
        {
            _accountStorageService = new UserAccountStorageService();
            _profileStorageService = new ProfileStorageService();

            StudyYears = new List<string> { "1st year", "2nd year", "Final year", "Graduate" };

            TargetRoles = new List<string>
            {
                "Software Engineer",
                "Backend Engineer",
                "Frontend Engineer",
                "Full Stack Developer",
                "Data Analyst",
                "Machine Learning Engineer",
                "AI Engineer",
                "Cybersecurity Analyst",
                "Cloud Engineer",
                "Mobile App Developer",
                "DevOps Engineer"
            };
        }

        public List<string> StudyYears { get; }
        public List<string> TargetRoles { get; }

        [ObservableProperty] private string fullName = "";
        [ObservableProperty] private string email = "";
        [ObservableProperty] private string password = "";
        [ObservableProperty] private string selectedStudyYear = "";
        [ObservableProperty] private string selectedTargetRole = "";
        [ObservableProperty] private int hoursPerWeek = 5;

        [ObservableProperty] private string errorMessage = "";
        [ObservableProperty] private bool hasError = false;

        private bool Validate()
        {
            HasError = false;
            ErrorMessage = "";

            if (string.IsNullOrWhiteSpace(FullName))
                return Fail("Please enter your full name.");

            if (string.IsNullOrWhiteSpace(Email))
                return Fail("Please enter your email.");

            if (string.IsNullOrWhiteSpace(Password) || Password.Length < 4)
                return Fail("Password must be at least 4 characters.");

            if (string.IsNullOrWhiteSpace(SelectedStudyYear))
                return Fail("Please select your study year.");

            if (string.IsNullOrWhiteSpace(SelectedTargetRole))
                return Fail("Please select your target role.");

            if (HoursPerWeek < 1 || HoursPerWeek > 40)
                return Fail("Hours per week must be between 1 and 40.");

            return true;

            bool Fail(string message)
            {
                HasError = true;
                ErrorMessage = message;
                return false;
            }
        }

        [RelayCommand]
        private void Register()
        {
            if (!Validate())
                return;

            var profile = new UserProfile
            {
                FullName = FullName.Trim(),
                StudyYear = SelectedStudyYear,
                TargetRole = SelectedTargetRole,
                HoursPerWeek = HoursPerWeek,
                IsOnboardingComplete = true,
                Skills = new List<SkillProgress>()
            };

            _accountStorageService.EnsureUserHasSkills(profile);

            if (!_accountStorageService.RegisterUser(Email, Password, profile, out var error))
            {
                HasError = true;
                ErrorMessage = error;
                return;
            }

            CVAnalysisService.ClearLastAnalysis();

            _profileStorageService.SaveProfile(profile);
            UserSessionService.SaveCurrentUser(Email);

            if (Application.Current?.Windows.FirstOrDefault() is Window window)
            {
                window.Page = new AppShell();
            }
        }

        [RelayCommand]
        private void IncreaseHours()
        {
            if (HoursPerWeek < 40)
                HoursPerWeek++;
        }

        [RelayCommand]
        private void DecreaseHours()
        {
            if (HoursPerWeek > 1)
                HoursPerWeek--;
        }
    }
}