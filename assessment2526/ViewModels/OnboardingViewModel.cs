using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using assessment2526.Models;
using assessment2526.Services;
using CareerCoach.Models;

namespace assessment2526.ViewModels;

public partial class OnboardingViewModel : ObservableObject
{
    private readonly ProfileStorageService _storage;
    private readonly UserAccountStorageService _accountStorage;

    public OnboardingViewModel(ProfileStorageService storage)
    {
        _storage = storage;
        _accountStorage = new UserAccountStorageService();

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

        LoadExistingProfile();
    }

    public List<string> StudyYears { get; }
    public List<string> TargetRoles { get; }

    [ObservableProperty] private string fullName = string.Empty;
    [ObservableProperty] private string selectedStudyYear = string.Empty;
    [ObservableProperty] private string selectedTargetRole = string.Empty;
    [ObservableProperty] private int hoursPerWeek = 5;

    [ObservableProperty] private string errorMessage = string.Empty;
    [ObservableProperty] private bool hasError = false;

    private void LoadExistingProfile()
    {
        var profile = _storage.LoadProfile();

        if (profile == null)
            return;

        FullName = profile.FullName;
        SelectedStudyYear = profile.StudyYear;
        SelectedTargetRole = profile.TargetRole;
        HoursPerWeek = profile.HoursPerWeek > 0 ? profile.HoursPerWeek : 5;
    }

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

        bool Fail(string message)
        {
            HasError = true;
            ErrorMessage = message;
            return false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!Validate())
            return;

        var existingProfile = _storage.LoadProfile();

        var profile = existingProfile ?? new UserProfile();

        bool roleChanged = !profile.TargetRole.Equals(
            SelectedTargetRole,
            StringComparison.OrdinalIgnoreCase);

        profile.FullName = FullName.Trim();
        profile.StudyYear = SelectedStudyYear;
        profile.TargetRole = SelectedTargetRole;
        profile.HoursPerWeek = HoursPerWeek;
        profile.IsOnboardingComplete = true;

        profile.Skills ??= new List<SkillProgress>();

        if (!profile.Skills.Any() || roleChanged)
        {
            AddRoleSkills(profile);
        }

        bool saved = _storage.SaveProfile(profile);

        if (!saved)
        {
            HasError = true;
            ErrorMessage = "Sorry, something went wrong while saving your profile.";
            return;
        }

        await Shell.Current.GoToAsync("..");
    }

    private void AddRoleSkills(UserProfile profile)
    {
        var roleSkills = RoleSkillsService.GetRequiredSkills(profile.TargetRole);

        foreach (var skillName in roleSkills)
        {
            bool alreadyExists = profile.Skills.Any(s =>
                s.SkillName.Equals(skillName, StringComparison.OrdinalIgnoreCase));

            if (!alreadyExists)
            {
                profile.Skills.Add(new SkillProgress
                {
                    SkillName = skillName,
                    Status = SkillStatus.NotStarted,
                    ConfidenceLevel = 1,
                    EstimatedHours = GetEstimatedHours(skillName)
                });
            }
        }
    }

    private int GetEstimatedHours(string skill)
    {
        return skill.ToLower() switch
        {
            "c#" => 12,
            "sql" => 10,
            "git" => 6,
            "github" => 5,
            "apis" => 10,
            "data structures" => 14,
            "python" => 12,
            "machine learning" => 18,
            "cloud" => 14,
            "docker" => 10,
            _ => 8
        };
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