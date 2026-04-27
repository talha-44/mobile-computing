using CareerCoach.Models;

namespace assessment2526.Models;

public class UserProfile
{
    public string FullName { get; set; } = string.Empty;

    // Used to personalise dashboard guidance and recommendations.
    public string StudyYear { get; set; } = string.Empty;

    // User's target career path.
    public string TargetRole { get; set; } = string.Empty;

    // Used to estimate learning completion time.
    public int HoursPerWeek { get; set; } = 5;

    public bool IsOnboardingComplete { get; set; } = false;

    public List<SkillProgress> Skills { get; set; } = new();

    // Saves the latest CV analysis so the dashboard does not lose CV state.
    public CVAnalysisResult? SavedCvAnalysis { get; set; }
}