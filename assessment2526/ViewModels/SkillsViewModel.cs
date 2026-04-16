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

                foreach (var skill in profile.Skills)
                    Skills.Add(skill);
            }

            UpdateSummaries();
            UpdateCvDetectedSkills();
        }

        private void UpdateSummaries()
        {
            int total = Skills.Count;
            int completed = Skills.Count(s => s.Status == SkillStatus.Completed);
            int inProgress = Skills.Count(s => s.Status == SkillStatus.InProgress);
            int notStarted = Skills.Count(s => s.Status == SkillStatus.NotStarted);

            ProgressSummaryText =
                $"Completed: {completed}   |   In Progress: {inProgress}   |   Not Started: {notStarted}";

            PageSummaryText =
                total > 0
                    ? "Use this page to confirm what the CV scanner found and update your real learning progress."
                    : "No tracked skills found yet. Scan your CV first or add skills through your profile flow.";
        }

        private void UpdateCvDetectedSkills()
        {
            var cv = CVAnalysisService.LastAnalysis;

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

            profile.Skills = Skills.ToList();

            bool success = _storageService.SaveProfile(profile);

            SaveStatusText = success
                ? "Skills saved successfully."
                : "Something went wrong while saving skills.";

            UpdateSummaries();
            UpdateCvDetectedSkills();
        }
    }
}