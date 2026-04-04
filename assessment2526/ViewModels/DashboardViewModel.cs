using CommunityToolkit.Mvvm.ComponentModel;
using assessment2526.Services;
using CareerCoach.Models;
using System.Collections.ObjectModel;

namespace assessment2526.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly ProfileStorageService _storage;

    [ObservableProperty] private string welcomeText;
    [ObservableProperty] private string targetText;

    [ObservableProperty] private double readinessProgress;
    [ObservableProperty] private string readinessText;

    [ObservableProperty] private string skillGapText;
    [ObservableProperty] private string recommendationText;
    [ObservableProperty] private string resourcesText;
    [ObservableProperty] private string roadmapText;

    [ObservableProperty] private string estimatedTimeText;

    public DashboardViewModel(ProfileStorageService storage)
    {
        _storage = storage;
        Refresh();
    }

    public void Refresh()
    {
        var profile = _storage.LoadProfile();

        if (profile == null || !profile.IsOnboardingComplete)
        {
            WelcomeText = "Welcome! Please complete onboarding.";
            return;
        }

        WelcomeText = $"Hello, {profile.FullName}!";
        TargetText = $"Target: {profile.TargetRole} ({profile.StudyYear})";

        var skills = profile.Skills ?? new List<SkillProgress>();

        if (!skills.Any())
            return;

        int total = skills.Count;
        int completed = skills.Count(s => s.Status == SkillStatus.Completed);

        // ✅ Progress
        ReadinessProgress = (double)completed / total;
        ReadinessText = $"{completed}/{total} skills completed ({ReadinessProgress:P0})";

        // ✅ Skill Gap
        var missing = skills.Where(s => s.Status != SkillStatus.Completed)
                            .Select(s => s.SkillName);

        SkillGapText = missing.Any()
            ? string.Join(", ", missing)
            : "No gaps 🎉";

        // ✅ Smart Recommendation (quick win)
        var nextSkill = skills
            .Where(s => s.Status != SkillStatus.Completed)
            .OrderBy(s => s.EstimatedHours)
            .FirstOrDefault();

        RecommendationText = nextSkill != null
            ? $"{nextSkill.SkillName} (Quick Win 🚀)"
            : "All skills completed 🎉";

        // ✅ Resources (basic for now)
        resourcesText = nextSkill != null
            ? $"Start learning {nextSkill.SkillName} using online tutorials."
            : "";

        // ✅ Roadmap
        roadmapText = string.Join(" → ", skills.Select(s => s.SkillName));

        // ✅ TIME ESTIMATION 🔥
        var remainingHours = skills
            .Where(s => s.Status != SkillStatus.Completed)
            .Sum(s => s.EstimatedHours);

        if (profile.HoursPerWeek > 0)
        {
            var weeks = Math.Ceiling((double)remainingHours / profile.HoursPerWeek);
            EstimatedTimeText = $"Estimated completion: {weeks} weeks";
        }
        else
        {
            EstimatedTimeText = "Set hours per week to estimate time";
        }
    }
}