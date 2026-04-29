using CommunityToolkit.Mvvm.ComponentModel;
using assessment2526.Services;
using CareerCoach.Models;

namespace assessment2526.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly ProfileStorageService _storage;

        [ObservableProperty] private string welcomeText = "";
        [ObservableProperty] private string targetText = "";

        [ObservableProperty] private double readinessProgress;
        [ObservableProperty] private string readinessText = "";

        [ObservableProperty] private int careerReadinessScore;
        [ObservableProperty] private double careerReadinessProgress;
        [ObservableProperty] private string careerReadinessText = "";
        [ObservableProperty] private string readinessBadgeText = "";

        [ObservableProperty] private string skillGapText = "";
        [ObservableProperty] private string recommendationText = "";
        [ObservableProperty] private string resourcesText = "";
        [ObservableProperty] private string roadmapText = "";
        [ObservableProperty] private string estimatedTimeText = "";

        [ObservableProperty] private string cvSummaryText = "";
        [ObservableProperty] private string cvSkillsText = "";
        [ObservableProperty] private string cvRecommendationsText = "";

        [ObservableProperty] private string nearbyJobsSummaryText = "";
        [ObservableProperty] private string bestJobMatchText = "";
        [ObservableProperty] private string bestJobMissingSkillsText = "";

        [ObservableProperty] private bool showOnboardingButton;

        [ObservableProperty] private string nextStepTitle = "";
        [ObservableProperty] private string nextStepDescription = "";
        [ObservableProperty] private string nextStepReason = "";

        [ObservableProperty] private string appGuideTitle = "How to use Career Coach";
        [ObservableProperty] private string appGuideText = "";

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
                SetEmptyState();
                return;
            }

            ShowOnboardingButton = false;

            var cvAnalysis = profile.SavedCvAnalysis;
            var skills = profile.Skills ?? new List<SkillProgress>();

            WelcomeText = $"Hello, {profile.FullName}!";
            TargetText = $"{profile.TargetRole} • {profile.StudyYear}";

            bool hasCvAnalysis = cvAnalysis != null &&
                                 (cvAnalysis.Skills.Any() ||
                                  cvAnalysis.Recommendations.Any() ||
                                  !string.IsNullOrWhiteSpace(cvAnalysis.StudyLevel) ||
                                  !string.IsNullOrWhiteSpace(cvAnalysis.DegreeSubject));

            BuildCvSummary(cvAnalysis, hasCvAnalysis);
            BuildJobSummary();

            bool hasJobSearch = !string.IsNullOrWhiteSpace(NearbyJobsMemoryService.LastCity);

            AppGuideText =
                "Best flow: 1) Scan your CV, 2) review your skills and confidence, 3) use Learning Hub, 4) search nearby jobs.";

            if (!skills.Any())
            {
                ReadinessProgress = 0;
                ReadinessText = "No tracked skills yet";

                CareerReadinessScore = hasCvAnalysis ? 20 : 0;
                UpdateCareerReadinessDisplay();

                SkillGapText = "No skill data yet";
                RecommendationText = hasCvAnalysis ? "Confirm CV skills" : "Scan your CV";
                ResourcesText = "Learning resources will appear here";
                RoadmapText = "Build your roadmap by tracking skills";
                EstimatedTimeText = "Set hours and skills to estimate time";

                BuildNextStepGuidance(hasCvAnalysis, hasJobSearch, skills);
                return;
            }

            int total = skills.Count;
            int completed = skills.Count(s => s.Status == SkillStatus.Completed);

            ReadinessProgress = total == 0 ? 0 : (double)completed / total;
            ReadinessText = $"{(int)(ReadinessProgress * 100)}% ready";

            var missing = skills
                .Where(s => s.Status != SkillStatus.Completed || s.ConfidenceLevel <= 2)
                .OrderBy(s => s.ConfidenceLevel)
                .ThenBy(s => s.SkillName)
                .Select(s => s.SkillName)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            SkillGapText = missing.Any()
                ? string.Join(", ", missing.Take(3)) + (missing.Count > 3 ? "..." : "")
                : "No major gaps";

            var lowConfidenceSkill = skills
                .Where(s => s.ConfidenceLevel <= 2)
                .OrderBy(s => s.ConfidenceLevel)
                .ThenBy(s => s.EstimatedHours)
                .FirstOrDefault();

            var nextIncompleteSkill = skills
                .Where(s => s.Status != SkillStatus.Completed)
                .OrderBy(s => s.EstimatedHours)
                .FirstOrDefault();

            if (lowConfidenceSkill != null)
            {
                RecommendationText = $"Improve {lowConfidenceSkill.SkillName}";
                ResourcesText = $"{lowConfidenceSkill.SkillName} confidence: {lowConfidenceSkill.ConfidenceLevel}/5";
            }
            else if (HasUsefulJobMissingSkills())
            {
                RecommendationText = "Improve job match";
                ResourcesText = BestJobMissingSkillsText;
            }
            else if (nextIncompleteSkill != null)
            {
                RecommendationText = $"Learn {nextIncompleteSkill.SkillName}";
                ResourcesText = "Open Learning Hub for guided resources";
            }
            else
            {
                RecommendationText = "Keep building projects";
                ResourcesText = "Your tracked skills are strong";
            }

            if (lowConfidenceSkill != null)
            {
                RoadmapText = $"{lowConfidenceSkill.SkillName} → confidence → projects";
            }
            else if (HasUsefulJobMissingSkills())
            {
                RoadmapText = "Missing skills → portfolio → job search";
            }
            else if (hasCvAnalysis && cvAnalysis?.StudyLevel == "Final Year")
            {
                RoadmapText = "Projects → applications → interviews";
            }
            else
            {
                RoadmapText = "Skills → projects → opportunities";
            }

            var remainingHours = skills
                .Where(s => s.Status != SkillStatus.Completed || s.ConfidenceLevel <= 2)
                .Sum(s => s.EstimatedHours);

            EstimatedTimeText = profile.HoursPerWeek > 0
                ? $"{Math.Ceiling((double)remainingHours / profile.HoursPerWeek)} weeks remaining"
                : "Set hours per week";

            CareerReadinessScore = CalculateCareerReadinessScore(
                skills,
                hasCvAnalysis,
                hasJobSearch,
                BestJobMissingSkillsText);

            UpdateCareerReadinessDisplay();

            BuildNextStepGuidance(hasCvAnalysis, hasJobSearch, skills);
        }

        private void SetEmptyState()
        {
            ShowOnboardingButton = true;

            WelcomeText = "Welcome!";
            TargetText = "Complete your profile to personalise the app.";

            ReadinessProgress = 0;
            ReadinessText = "No progress yet";

            CareerReadinessScore = 0;
            UpdateCareerReadinessDisplay();

            SkillGapText = "Profile setup needed";
            RecommendationText = "Create your profile";
            ResourcesText = "Resources appear after setup";
            RoadmapText = "Roadmap appears after setup";
            EstimatedTimeText = "Set hours per week";

            CvSummaryText = "No CV analysis yet";
            CvSkillsText = "Scan a CV to detect skills";
            CvRecommendationsText = "CV insights appear here";

            NearbyJobsSummaryText = "No job search yet";
            BestJobMatchText = "Search nearby jobs";
            BestJobMissingSkillsText = "Missing job skills appear here";

            NextStepTitle = "Complete Profile Setup";
            NextStepDescription = "Create your profile to unlock personalised career guidance.";
            NextStepReason = "Your target role and study details are needed first.";

            AppGuideText = "Create your profile, then scan your CV to begin personalised career guidance.";
        }

        private void UpdateCareerReadinessDisplay()
        {
            CareerReadinessText = $"{CareerReadinessScore}/100";
            CareerReadinessProgress = CareerReadinessScore / 100.0;
            ReadinessBadgeText = GetReadinessBadge(CareerReadinessScore);
        }

        private void BuildCvSummary(assessment2526.Models.CVAnalysisResult? cv, bool hasCvAnalysis)
        {
            if (hasCvAnalysis && cv != null)
            {
                CvSummaryText =
                    $"{SafeValue(cv.StudyLevel)} • {SafeValue(cv.DegreeSubject)} • {SafeValue(cv.Location)}";

                CvSkillsText = cv.Skills.Any()
                    ? $"{cv.Skills.Count} skills detected: {string.Join(", ", cv.Skills.Take(4))}{(cv.Skills.Count > 4 ? "..." : "")}"
                    : "No CV skills detected";

                CvRecommendationsText = cv.Recommendations.Any()
                    ? cv.Recommendations.First()
                    : "No CV recommendations yet";
            }
            else
            {
                CvSummaryText = "No CV analysis yet";
                CvSkillsText = "Scan your CV to detect strengths";
                CvRecommendationsText = "CV insights appear here";
            }
        }

        private void BuildJobSummary()
        {
            bool hasJobSearch = !string.IsNullOrWhiteSpace(NearbyJobsMemoryService.LastCity);

            if (!hasJobSearch)
            {
                NearbyJobsSummaryText = "Search jobs near you";
                BestJobMatchText = "No job match yet";
                BestJobMissingSkillsText = "Job skill gaps appear here";
                return;
            }

            NearbyJobsSummaryText =
                $"{NearbyJobsMemoryService.LastResultCount} jobs in {NearbyJobsMemoryService.LastCity}";

            if (NearbyJobsMemoryService.BestMatchJob != null)
            {
                var best = NearbyJobsMemoryService.BestMatchJob;

                BestJobMatchText = $"{best.Title} • {best.MatchScore}% match";

                BestJobMissingSkillsText =
                    best.MissingSkillsText != "No major missing skills detected"
                        ? best.MissingSkillsText
                        : "No major missing skills";
            }
            else
            {
                BestJobMatchText = "No best job match yet";
                BestJobMissingSkillsText = "No missing skills identified";
            }
        }

        private int CalculateCareerReadinessScore(
            List<SkillProgress> skills,
            bool hasCvAnalysis,
            bool hasJobSearch,
            string bestJobMissingSkillsText)
        {
            int score = 0;

            if (skills.Any())
            {
                double completedRatio = (double)skills.Count(s => s.Status == SkillStatus.Completed) / skills.Count;
                score += (int)Math.Round(completedRatio * 40);

                double averageConfidence = skills.Average(s => Math.Clamp(s.ConfidenceLevel, 1, 5));
                score += (int)Math.Round((averageConfidence / 5.0) * 25);
            }

            if (hasCvAnalysis)
                score += 15;

            if (hasJobSearch)
                score += 10;

            if (HasUsefulJobMissingSkills(bestJobMissingSkillsText))
                score -= 10;
            else if (hasJobSearch)
                score += 10;

            return Math.Clamp(score, 0, 100);
        }

        private string GetReadinessBadge(int score)
        {
            if (score >= 85) return "Job Ready";
            if (score >= 70) return "Strong Progress";
            if (score >= 50) return "Developing Well";
            if (score >= 30) return "Building Foundations";

            return "Getting Started";
        }

        private void BuildNextStepGuidance(bool hasCvAnalysis, bool hasJobSearch, List<SkillProgress> skills)
        {
            bool hasTrackedSkills = skills.Any();
            bool allSkillsCompleted = hasTrackedSkills && skills.All(s => s.Status == SkillStatus.Completed);
            bool anyInProgress = hasTrackedSkills && skills.Any(s => s.Status == SkillStatus.InProgress);
            bool anyLowConfidence = hasTrackedSkills && skills.Any(s => s.ConfidenceLevel <= 2);
            bool hasJobMissingSkills = HasUsefulJobMissingSkills();

            if (!hasCvAnalysis)
            {
                NextStepTitle = "Scan Your CV";
                NextStepDescription = "Analyse your CV to detect skills and personalise guidance.";
                NextStepReason = "This unlocks better recommendations across the app.";
                return;
            }

            if (!hasTrackedSkills)
            {
                NextStepTitle = "Track Your Skills";
                NextStepDescription = "Confirm the skills detected from your CV.";
                NextStepReason = "Tracked skills power your readiness and roadmap.";
                return;
            }

            if (anyLowConfidence)
            {
                var lowConfidenceSkill = skills
                    .Where(s => s.ConfidenceLevel <= 2)
                    .OrderBy(s => s.ConfidenceLevel)
                    .First();

                NextStepTitle = "Strengthen Weak Skills";
                NextStepDescription = $"Focus on {lowConfidenceSkill.SkillName} next.";
                NextStepReason = $"Your confidence is only {lowConfidenceSkill.ConfidenceLevel}/5.";
                return;
            }

            if (!hasJobSearch)
            {
                NextStepTitle = "Search Nearby Jobs";
                NextStepDescription = "Find real opportunities near your location.";
                NextStepReason = "This shows what employers currently want.";
                return;
            }

            if (hasJobMissingSkills)
            {
                NextStepTitle = "Learn Missing Job Skills";
                NextStepDescription = "Use Learning Hub to improve the missing skills from your best job match.";
                NextStepReason = "This will increase your employability.";
                return;
            }

            if (anyInProgress)
            {
                NextStepTitle = "Finish Skills In Progress";
                NextStepDescription = "Complete the skills you have already started.";
                NextStepReason = "This will raise your readiness faster.";
                return;
            }

            if (allSkillsCompleted)
            {
                NextStepTitle = "Apply and Build Projects";
                NextStepDescription = "Your skills are in a strong place. Focus on portfolio and applications.";
                NextStepReason = "Now real evidence and job applications matter most.";
                return;
            }

            NextStepTitle = "Update Skill Ratings";
            NextStepDescription = "Review your progress and confidence for each skill.";
            NextStepReason = "Accurate data gives better recommendations.";
        }

        private bool HasUsefulJobMissingSkills()
        {
            return HasUsefulJobMissingSkills(BestJobMissingSkillsText);
        }

        private bool HasUsefulJobMissingSkills(string value)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                   value != "Job skill gaps appear here" &&
                   value != "No major missing skills" &&
                   value != "No major missing skills detected" &&
                   value != "Missing job skills appear here" &&
                   value != "No missing skills identified";
        }

        private static string SafeValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) || value == "Unknown"
                ? "Unknown"
                : value;
        }
    }
}