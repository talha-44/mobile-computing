using assessment2526.Models;
using assessment2526.Services;
using CareerCoach.Models;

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
            ResourcesLbl.Text = "";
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
            ResourcesLbl.Text = "";
            return;
        }

        // ✅ Get completed skills only
        var completedSkills = profile.Skills?
            .Where(s => s.Status == SkillStatus.Completed)
            .Select(s => s.SkillName)
            .ToList() ?? new List<string>();

        // ✅ Calculate readiness
        int matchingSkills = requiredSkills.Count(req =>
            completedSkills.Any(cs => cs.Equals(req, StringComparison.OrdinalIgnoreCase)));

        int totalRequired = requiredSkills.Count;
        int readiness = (int)((double)matchingSkills / totalRequired * 100);

        ReadinessLbl.Text = $"Skill Readiness: {readiness}%";
        ReadinessBar.Progress = readiness / 100.0;

        // ✅ Missing skills
        var missingSkills = requiredSkills
            .Where(req => !completedSkills
            .Any(cs => cs.Equals(req, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (missingSkills.Count == 0)
        {
            SkillGapLbl.Text = "You have all the required skills!";
            RecommendationLbl.Text = "Great! You are ready to start building projects.";
            ResourcesLbl.Text = "";
        }
        else
        {
            SkillGapLbl.Text = "Missing skills: " + string.Join(", ", missingSkills);

            var nextSkill = missingSkills.First();

            RecommendationLbl.Text = $"Recommended next skill: {nextSkill}";

            var resources = LearningResourceService.GetResources(nextSkill);

            ResourcesLbl.Text = string.Join("\n• ", resources.Prepend("•"));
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