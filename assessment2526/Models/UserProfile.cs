using CareerCoach.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assessment2526.Models;

public class UserProfile
{
    public string FullName { get; set; } = string.Empty;

    // e.g. "1st year", "2nd year", "Final year", "Graduate"
    public string StudyYear { get; set; } = string.Empty;

    // e.g. "Software Engineer", "Data Analyst", "Cybersecurity"
    public string TargetRole { get; set; } = string.Empty;

    // e.g. 3, 5, 10 hours/week
    public int HoursPerWeek { get; set; } = 5;

    public bool IsOnboardingComplete { get; set; } = false;

    public List<SkillProgress> Skills { get; set; } = new();

    public CVAnalysisResult? SavedCvAnalysis { get; set; }
}
