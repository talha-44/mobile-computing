using CommunityToolkit.Mvvm.ComponentModel;
using assessment2526.Services;
using CareerCoach.Models;

namespace assessment2526.ViewModels
{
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

        [ObservableProperty] private string cvSummaryText;
        [ObservableProperty] private string cvSkillsText;
        [ObservableProperty] private string cvRecommendationsText;

        [ObservableProperty] private string nearbyJobsSummaryText;
        [ObservableProperty] private string bestJobMatchText;
        [ObservableProperty] private string bestJobMissingSkillsText;

        [ObservableProperty] private bool showOnboardingButton;

        [ObservableProperty] private string nextStepTitle;
        [ObservableProperty] private string nextStepDescription;
        [ObservableProperty] private string nextStepReason;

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
                ShowOnboardingButton = true;
                WelcomeText = "Welcome! Please create or complete your profile.";
                TargetText = "Your personalised dashboard will appear after setup.";
                ReadinessProgress = 0;
                ReadinessText = "No progress data available yet.";
                SkillGapText = "Complete setup to see your skill gap.";
                RecommendationText = "Start by creating your account and setting your target role.";
                ResourcesText = "Your learning resources will appear after setup.";
                RoadmapText = "Your roadmap will be generated after setup.";
                EstimatedTimeText = "Set hours per week to estimate completion time.";
                CvSummaryText = "No CV analysis available yet.";
                CvSkillsText = "Scan or paste your CV to detect technical skills.";
                CvRecommendationsText = "CV-based recommendations will appear here.";
                NearbyJobsSummaryText = "No nearby jobs search completed yet.";
                BestJobMatchText = "Search for nearby jobs to see your best local opportunity.";
                BestJobMissingSkillsText = "Missing job skills will appear here after job search.";

                NextStepTitle = "Complete Profile Setup";
                NextStepDescription = "Create your account profile so the app can personalise your dashboard, roadmap, and recommendations.";
                NextStepReason = "The app needs your target role and study information before it can guide you properly.";
                return;
            }

            ShowOnboardingButton = false;

            WelcomeText = $"Hello, {profile.FullName}!";
            TargetText = $"Target: {profile.TargetRole} ({profile.StudyYear})";

            bool hasCvAnalysis = CVAnalysisService.LastAnalysis != null &&
                                 (!string.IsNullOrWhiteSpace(CVAnalysisService.LastAnalysis.StudyLevel) ||
                                  !string.IsNullOrWhiteSpace(CVAnalysisService.LastAnalysis.DegreeSubject) ||
                                  CVAnalysisService.LastAnalysis.Skills.Any() ||
                                  CVAnalysisService.LastAnalysis.Recommendations.Any());

            if (hasCvAnalysis)
            {
                var cv = CVAnalysisService.LastAnalysis;

                CvSummaryText =
                    $"Study Level: {cv.StudyLevel}\n" +
                    $"Degree Subject: {cv.DegreeSubject}\n" +
                    $"Location: {cv.Location}\n" +
                    $"Education: {cv.EducationSummary}\n" +
                    $"Work Experience: {cv.WorkExperienceSummary}";

                CvSkillsText = cv.Skills.Any()
                    ? string.Join(", ", cv.Skills)
                    : "No CV skills detected yet.";

                CvRecommendationsText = cv.Recommendations.Any()
                    ? string.Join("\n• ", cv.Recommendations)
                    : "No CV recommendations yet.";

                if (!string.IsNullOrWhiteSpace(cv.StudyLevel) && cv.StudyLevel != "Unknown")
                    TargetText += $" | CV: {cv.StudyLevel}";

                if (!string.IsNullOrWhiteSpace(cv.DegreeSubject) && cv.DegreeSubject != "Unknown")
                    TargetText += $" - {cv.DegreeSubject}";
            }
            else
            {
                CvSummaryText = "No CV analysis available yet.";
                CvSkillsText = "Scan your CV to detect current strengths and technical skills.";
                CvRecommendationsText = "CV-based recommendations will appear here after analysis.";
            }

            bool hasJobSearch = !string.IsNullOrWhiteSpace(NearbyJobsMemoryService.LastCity);

            if (hasJobSearch)
            {
                NearbyJobsSummaryText =
                    $"Last search city: {NearbyJobsMemoryService.LastCity}\n" +
                    $"Jobs found: {NearbyJobsMemoryService.LastResultCount}";

                if (NearbyJobsMemoryService.ClosestJob != null)
                {
                    NearbyJobsSummaryText +=
                        $"\nClosest job: {NearbyJobsMemoryService.ClosestJob.Title} " +
                        $"({NearbyJobsMemoryService.ClosestJob.DistanceMiles:F1} miles)";
                }

                if (NearbyJobsMemoryService.BestMatchJob != null)
                {
                    var best = NearbyJobsMemoryService.BestMatchJob;

                    BestJobMatchText =
                        $"Best Match: {best.Title}\n" +
                        $"Company: {best.Company}\n" +
                        $"Match Score: {best.MatchScore}%\n" +
                        $"Distance: {best.DistanceMiles:F1} miles\n" +
                        $"Why: {best.MatchSummary}";

                    BestJobMissingSkillsText = best.MissingSkillsText != "No major missing skills detected"
                        ? best.MissingSkillsText
                        : "No major missing skills detected";
                }
                else
                {
                    BestJobMatchText = "No best job match available yet.";
                    BestJobMissingSkillsText = "No missing skills identified yet.";
                }
            }
            else
            {
                NearbyJobsSummaryText = "Use Nearby Jobs to search live opportunities near you.";
                BestJobMatchText = "Your strongest local opportunity will appear here after a job search.";
                BestJobMissingSkillsText = "Missing job skills will appear here after a job search.";
            }

            var skills = profile.Skills ?? new List<SkillProgress>();

            if (!skills.Any())
            {
                ReadinessText = "No tracked skills available yet.";
                ReadinessProgress = 0;
                SkillGapText = "No tracked skills available yet.";
                RecommendationText = "Scan your CV or open the Skills page to begin tracking progress.";
                ResourcesText = "Learning resources will appear once your skills are tracked.";
                RoadmapText = "Your roadmap will be generated once skills are available.";
                EstimatedTimeText = "Set hours per week and skills to estimate completion time.";

                BuildNextStepGuidance(hasCvAnalysis, hasJobSearch, skills);
                return;
            }

            int total = skills.Count;
            int completed = skills.Count(s => s.Status == SkillStatus.Completed);
            int inProgress = skills.Count(s => s.Status == SkillStatus.InProgress);

            ReadinessProgress = (double)completed / total;
            ReadinessText = $"{completed}/{total} skills completed ({ReadinessProgress:P0})";

            var missing = skills
                .Where(s => s.Status != SkillStatus.Completed)
                .Select(s => s.SkillName)
                .ToList();

            SkillGapText = missing.Any()
                ? string.Join(", ", missing)
                : "No gaps 🎉";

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
                RecommendationText =
                    $"Strengthen {lowConfidenceSkill.SkillName} next. Your confidence is only {lowConfidenceSkill.ConfidenceLevel}/5, so this skill needs more work.";
            }
            else if (!string.IsNullOrWhiteSpace(BestJobMissingSkillsText) &&
                     BestJobMissingSkillsText != "No major missing skills detected")
            {
                RecommendationText =
                    $"To improve your best local job match, work on: {BestJobMissingSkillsText}.";
            }
            else if (hasCvAnalysis)
            {
                var cv = CVAnalysisService.LastAnalysis;

                if (cv.StudyLevel == "Final Year")
                {
                    RecommendationText = "Focus on job applications, strong portfolio projects, and interview preparation.";
                }
                else if (cv.StudyLevel == "Second Year")
                {
                    RecommendationText = "Focus on building projects and strengthening core technical skills.";
                }
                else if (cv.StudyLevel == "First Year")
                {
                    RecommendationText = "Focus on programming fundamentals, Git, and small beginner projects.";
                }
                else if (cv.StudyLevel == "Graduate")
                {
                    RecommendationText = "Focus on portfolio polishing, interview preparation, and targeted job applications.";
                }
                else
                {
                    RecommendationText = nextIncompleteSkill != null
                        ? $"{nextIncompleteSkill.SkillName} (Quick Win 🚀)"
                        : "All skills completed 🎉";
                }
            }
            else
            {
                RecommendationText = nextIncompleteSkill != null
                    ? $"{nextIncompleteSkill.SkillName} (Quick Win 🚀)"
                    : "All skills completed 🎉";
            }

            if (lowConfidenceSkill != null)
            {
                ResourcesText =
                    $"Open the Learning Hub and revisit {lowConfidenceSkill.SkillName}. Increasing your confidence here will improve your overall readiness.";
            }
            else if (nextIncompleteSkill != null)
            {
                ResourcesText =
                    $"Start learning {nextIncompleteSkill.SkillName} using the Learning Hub and guided tutorials.";
            }
            else
            {
                ResourcesText = "No additional resources needed right now.";
            }

            if (lowConfidenceSkill != null)
            {
                RoadmapText =
                    $"Strengthen {lowConfidenceSkill.SkillName} → Increase confidence → Improve readiness → Apply skills in projects";
            }
            else if (!string.IsNullOrWhiteSpace(BestJobMissingSkillsText) &&
                     BestJobMissingSkillsText != "No major missing skills detected")
            {
                RoadmapText = "Learn Missing Job Skills → Improve Portfolio → Recheck Nearby Jobs → Apply for Roles";
            }
            else if (hasCvAnalysis && CVAnalysisService.LastAnalysis.StudyLevel == "Final Year")
            {
                RoadmapText = "Build Projects → Apply for Jobs → Practice Interviews → Improve Portfolio";
            }
            else if (hasCvAnalysis && CVAnalysisService.LastAnalysis.StudyLevel == "Second Year")
            {
                RoadmapText = "Learn Core Skills → Build Small Projects → Improve Git/GitHub → Prepare for Placements";
            }
            else if (hasCvAnalysis && CVAnalysisService.LastAnalysis.StudyLevel == "First Year")
            {
                RoadmapText = "Learn Programming Basics → Practice Problem Solving → Build Beginner Projects";
            }
            else
            {
                RoadmapText = string.Join(" → ", skills.Select(s => s.SkillName));
            }

            var remainingHours = skills
                .Where(s => s.Status != SkillStatus.Completed || s.ConfidenceLevel <= 2)
                .Sum(s => s.EstimatedHours);

            if (profile.HoursPerWeek > 0)
            {
                var weeks = Math.Ceiling((double)remainingHours / profile.HoursPerWeek);
                EstimatedTimeText = $"Estimated completion: {weeks} weeks";
            }
            else
            {
                EstimatedTimeText = "Set hours per week to estimate time.";
            }

            BuildNextStepGuidance(hasCvAnalysis, hasJobSearch, skills);
        }

        private void BuildNextStepGuidance(bool hasCvAnalysis, bool hasJobSearch, List<SkillProgress> skills)
        {
            bool hasTrackedSkills = skills.Any();
            bool allSkillsCompleted = hasTrackedSkills && skills.All(s => s.Status == SkillStatus.Completed);
            bool anyInProgress = hasTrackedSkills && skills.Any(s => s.Status == SkillStatus.InProgress);
            bool anyLowConfidence = hasTrackedSkills && skills.Any(s => s.ConfidenceLevel <= 2);
            bool hasJobMissingSkills = !string.IsNullOrWhiteSpace(BestJobMissingSkillsText) &&
                                       BestJobMissingSkillsText != "Missing job skills will appear here after job search." &&
                                       BestJobMissingSkillsText != "No major missing skills detected";

            if (!hasCvAnalysis)
            {
                NextStepTitle = "Scan Your CV";
                NextStepDescription = "Upload, paste, or capture your CV so the app can detect your current skills and background.";
                NextStepReason = "This makes your dashboard, jobs, and learning recommendations much more personalised.";
                return;
            }

            if (!hasTrackedSkills)
            {
                NextStepTitle = "Start Tracking Skills";
                NextStepDescription = "Open the Skills page and confirm the technical skills detected from your CV.";
                NextStepReason = "Your skill statuses and confidence levels drive readiness score, roadmap, and recommendations.";
                return;
            }

            if (anyLowConfidence)
            {
                var lowConfidenceSkill = skills
                    .Where(s => s.ConfidenceLevel <= 2)
                    .OrderBy(s => s.ConfidenceLevel)
                    .First();

                NextStepTitle = "Strengthen Low-Confidence Skills";
                NextStepDescription = $"Focus on {lowConfidenceSkill.SkillName} next. You rated your confidence as {lowConfidenceSkill.ConfidenceLevel}/5.";
                NextStepReason = "Low-confidence skills can hold you back even if you have already started or completed them.";
                return;
            }

            if (!hasJobSearch)
            {
                NextStepTitle = "Search Nearby Jobs";
                NextStepDescription = "Use the Nearby Jobs page to see what employers near you are asking for.";
                NextStepReason = "This helps the app compare your profile with real opportunities and identify missing job skills.";
                return;
            }

            if (hasJobMissingSkills)
            {
                NextStepTitle = "Learn Your Missing Job Skills";
                NextStepDescription = $"Your best local job match is missing: {BestJobMissingSkillsText}. Open Learning Hub and start with the first gap.";
                NextStepReason = "Improving these skills will increase your job match score and employability.";
                return;
            }

            if (anyInProgress)
            {
                NextStepTitle = "Complete Skills In Progress";
                NextStepDescription = "You already have momentum. Finish the skills currently marked as In Progress.";
                NextStepReason = "Completing them will raise your readiness score and improve your local job fit.";
                return;
            }

            if (allSkillsCompleted)
            {
                NextStepTitle = "Apply and Build Strong Projects";
                NextStepDescription = "Your tracked skills are in a strong position. Focus on portfolio quality, interview prep, and targeted applications.";
                NextStepReason = "At this stage, real projects and applications matter most.";
                return;
            }

            NextStepTitle = "Update Your Skills";
            NextStepDescription = "Review your skills and rate both your progress and your confidence accurately.";
            NextStepReason = "The more accurate your skill tracking is, the better the dashboard guidance becomes.";
        }
    }
}