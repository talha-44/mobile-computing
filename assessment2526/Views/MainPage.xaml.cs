using assessment2526.Models;
using assessment2526.Services;

namespace assessment2526.Views;

public partial class MainPage : ContentPage
{
    private readonly ProfileStorageService _storage = new();

    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshDashboard();
    }

    private void RefreshDashboard()
    {
        var profile = _storage.LoadProfile();

        if (profile == null || !profile.IsOnboardingComplete)
        {
            WelcomeLbl.Text = "Welcome! Please complete onboarding.";
            TargetLbl.Text = "";
            SkillGapLbl.Text = "";
            return;
        }

        WelcomeLbl.Text = $"Hello, {profile.FullName}!";
        TargetLbl.Text = $"Target role: {profile.TargetRole} ({profile.StudyYear})";

        ShowSkillGap(profile);
    }

    private void ShowSkillGap(UserProfile profile)
    {
        var requiredSkills = new List<string>
        {
            "C#",
            "SQL",
            "Git",
            "REST APIs"
        };

        var missingSkills = requiredSkills
            .Where(skill => !profile.Skills.Contains(skill))
            .ToList();

        if (missingSkills.Count == 0)
        {
            SkillGapLbl.Text = "You have all the core skills!";
        }
        else
        {
            SkillGapLbl.Text = "Missing skills: " + string.Join(", ", missingSkills);
        }
    }

    private async void OnStartOnboardingClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(OnboardingPage));
    }

    private async void OnOpenSkillsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SkillsPage));
    }
}

