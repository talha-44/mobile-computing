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
            ReadinessLbl.Text = "";
            ReadinessBar.Progress = 0;
            RecommendationLbl.Text = "";
            RoadmapLbl.Text = "";
            return;
        }

        WelcomeLbl.Text = $"Hello, {profile.FullName}!";
        TargetLbl.Text = $"Target role: {profile.TargetRole} ({profile.StudyYear})";

        ShowSkillGap(profile);
    }

    private void ShowSkillGap(UserProfile profile)
    {
        var requiredSkills = RoleSkillsService.GetRequiredSkills(profile.TargetRole);

        if (requiredSkills.Count == 0)
        {
            SkillGapLbl.Text = "";
            ReadinessLbl.Text = "";
            RecommendationLbl.Text = "";
            return;
        }

        // Calculate readiness percentage
        int userSkillCount = profile.Skills
            .Count(userSkill => requiredSkills
            .Any(req => req.Equals(userSkill, StringComparison.OrdinalIgnoreCase)));
        int totalRequired = requiredSkills.Count;

        int readiness = (int)((double)userSkillCount / totalRequired * 100);

        ReadinessLbl.Text = $"Skill Readiness: {readiness}%";
        ReadinessBar.Progress = readiness / 100.0;

        // Find missing skills
        var missingSkills = requiredSkills
            .Where(req => !profile.Skills
            .Any(user => user.Equals(req, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (missingSkills.Count == 0)
        {
            SkillGapLbl.Text = "You have all the required skills!";
            RecommendationLbl.Text = "Great! You are ready to start building projects.";
        }
        else
        {
            SkillGapLbl.Text = "Missing skills: " + string.Join(", ", missingSkills);

            RecommendationLbl.Text = $"Recommended next skill: {missingSkills.First()}";
        }

        GenerateRoadmap(missingSkills);
    }
    private void GenerateRoadmap(List<string> missingSkills)
    {
        if (missingSkills.Count == 0)
        {
            RoadmapLbl.Text = "You are ready to start building real projects!";
            return;
        }

        var steps = new List<string>();

        int stepNumber = 1;

        foreach (var skill in missingSkills)
        {
            steps.Add($"{stepNumber}. Learn {skill}");
            stepNumber++;
        }

        RoadmapLbl.Text = string.Join("\n", steps);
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
