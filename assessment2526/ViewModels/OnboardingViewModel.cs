using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using assessment2526.Models;
using assessment2526.Services;

namespace assessment2526.ViewModels;

public partial class OnboardingViewModel : ObservableObject
{
    private readonly ProfileStorageService _storage;

    public OnboardingViewModel(ProfileStorageService storage)
    {
        _storage = storage;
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

    [ObservableProperty] private string fullName = string.Empty;
    [ObservableProperty] private string selectedStudyYear = string.Empty;
    [ObservableProperty] private string selectedTargetRole = string.Empty;
    [ObservableProperty] private int hoursPerWeek = 5;

    [ObservableProperty] private string errorMessage = string.Empty;
    [ObservableProperty] private bool hasError = false;

    private bool Validate()
    {
        HasError = false;
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(FullName))
            return Fail("Please enter your full name.");

        if (string.IsNullOrWhiteSpace(SelectedStudyYear))
            return Fail("Please select your study year.");

        if (string.IsNullOrWhiteSpace(SelectedTargetRole))
            return Fail("Please select your target role.");

        if (HoursPerWeek < 1 || HoursPerWeek > 40)
            return Fail("Hours per week must be between 1 and 40.");

        return true;

        bool Fail(string msg)
        {
            HasError = true;
            ErrorMessage = msg;
            return false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!Validate())
            return;

        var profile = new UserProfile
        {
            FullName = FullName.Trim(),
            StudyYear = SelectedStudyYear,
            TargetRole = SelectedTargetRole,
            HoursPerWeek = HoursPerWeek,
            IsOnboardingComplete = true
        };

        var ok = _storage.SaveProfile(profile);
        if (!ok)
        {
            HasError = true;
            ErrorMessage = "Sorry, something went wrong while saving your profile.";
            return;
        }

        // Navigate back to dashboard
        await Shell.Current.GoToAsync("..");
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
