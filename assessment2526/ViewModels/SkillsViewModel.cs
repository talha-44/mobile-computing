using assessment2526.Services;
using CareerCoach.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace assessment2526.ViewModels
{
    public partial class SkillsViewModel : ObservableObject
    {
        private readonly ProfileStorageService _storageService;

        public ObservableCollection<SkillProgress> Skills { get; set; } = new();

        public List<SkillStatus> StatusOptions { get; } =
            Enum.GetValues(typeof(SkillStatus)).Cast<SkillStatus>().ToList();

        public List<int> ConfidenceOptions { get; } = new() { 1, 2, 3, 4, 5 };

        [ObservableProperty] private string pageSummaryText = "Track and verify your technical skills.";
        [ObservableProperty] private string progressSummaryText = "";
        [ObservableProperty] private string saveStatusText = "";
        [ObservableProperty] private string cvDetectedSkillsText = "No CV-detected skills available yet.";

        public SkillsViewModel()
        {
            _storageService = new ProfileStorageService();
            LoadSkills();
        }

        public void LoadSkills()
        {
            var profile = _storageService.LoadProfile();

            Skills.Clear();

            if (profile != null)
            {
                profile.Skills ??= new List<SkillProgress>();

                foreach (var skill in profile.Skills
                             .Where(s => !string.IsNullOrWhiteSpace(s.SkillName))
                             .OrderBy(s => s.Status)
                             .ThenBy(s => s.ConfidenceLevel)
                             .ThenBy(s => s.SkillName))
                {
                    if (skill.ConfidenceLevel < 1)
                        skill.ConfidenceLevel = 1;

                    if (skill.ConfidenceLevel > 5)
                        skill.ConfidenceLevel = 5;

                    Skills.Add(skill);
                }
            }

            UpdateSummaries();
            UpdateCvDetectedSkills(profile);
        }

        private void UpdateSummaries()
        {
            int total = Skills.Count;
            int completed = Skills.Count(s => s.Status == SkillStatus.Completed);
            int inProgress = Skills.Count(s => s.Status == SkillStatus.InProgress);
            int notStarted = Skills.Count(s => s.Status == SkillStatus.NotStarted);

            double averageConfidence = Skills.Any()
                ? Skills.Average(s => s.ConfidenceLevel)
                : 0;

            ProgressSummaryText =
                total > 0
                    ? $"Completed: {completed} | In Progress: {inProgress} | Not Started: {notStarted}\nAverage Confidence: {averageConfidence:F1}/5"
                    : "No skills are being tracked yet.";

            PageSummaryText =
                total > 0
                    ? "Review the skills detected from your CV, then rate your progress and confidence so the app can recommend the right learning resources."
                    : "No tracked skills found yet. Scan your CV first to generate a personalised skills list.";
        }

        private void UpdateCvDetectedSkills(assessment2526.Models.UserProfile? profile)
        {
            var cv = profile?.SavedCvAnalysis;

            if (cv != null && cv.Skills.Any())
            {
                CvDetectedSkillsText = $"Detected from CV: {string.Join(", ", cv.Skills)}";
            }
            else
            {
                CvDetectedSkillsText = "No CV-detected skills available yet. Scan your CV to auto-detect skills.";
            }
        }

        [RelayCommand]
        private void SaveSkills()
        {
            var profile = _storageService.LoadProfile();

            if (profile == null)
            {
                SaveStatusText = "No profile found.";
                return;
            }

            foreach (var skill in Skills)
            {
                if (skill.ConfidenceLevel < 1)
                    skill.ConfidenceLevel = 1;

                if (skill.ConfidenceLevel > 5)
                    skill.ConfidenceLevel = 5;

                if (skill.Status == SkillStatus.Completed && skill.CompletedDate == null)
                    skill.CompletedDate = DateTime.Now;
            }

            profile.Skills = Skills.ToList();

            bool success = _storageService.SaveProfile(profile);

            SaveStatusText = success
                ? "Skills saved successfully. Learning Hub and dashboard recommendations are now updated."
                : "Something went wrong while saving skills.";

            UpdateSummaries();
            UpdateCvDetectedSkills(profile);
        }
    }
}