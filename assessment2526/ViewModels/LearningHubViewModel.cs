using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using assessment2526.Models;
using assessment2526.Services;
using CareerCoach.Models;
using Microsoft.Maui.ApplicationModel;

namespace assessment2526.ViewModels
{
    public partial class LearningHubViewModel : ObservableObject
    {
        private readonly ProfileStorageService _storageService;

        public ObservableCollection<string> MissingSkills { get; } = new();
        public ObservableCollection<LearningResourceItem> Resources { get; } = new();

        [ObservableProperty] private string selectedSkill;
        [ObservableProperty] private string statusText = "Choose a skill to improve and view learning resources.";
        [ObservableProperty] private string selectedSkillSummary = "No skill selected yet.";

        public LearningHubViewModel()
        {
            _storageService = new ProfileStorageService();
            LoadMissingSkills();
        }

        public void LoadMissingSkills()
        {
            MissingSkills.Clear();
            Resources.Clear();

            var profile = _storageService.LoadProfile();

            if (profile?.Skills == null || !profile.Skills.Any())
            {
                StatusText = "No tracked skills found yet. Scan your CV or update your skills first.";
                SelectedSkillSummary = "No missing or incomplete skills available.";
                SelectedSkill = string.Empty;
                return;
            }

            var incompleteSkills = profile.Skills
                .Where(s => s.Status != SkillStatus.Completed || s.ConfidenceLevel <= 2)
                .Select(s => s.SkillName)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(s => s)
                .ToList();

            foreach (var skill in incompleteSkills)
            {
                MissingSkills.Add(skill);
            }

            if (!MissingSkills.Any())
            {
                StatusText = "You have completed all tracked skills and your confidence is strong 🎉";
                SelectedSkillSummary = "No missing or weak-confidence skills found.";
                SelectedSkill = string.Empty;
                return;
            }

            if (!string.IsNullOrWhiteSpace(LearningHubNavigationService.PreferredSkill) &&
                MissingSkills.Any(s => s.Equals(LearningHubNavigationService.PreferredSkill, StringComparison.OrdinalIgnoreCase)))
            {
                SelectedSkill = MissingSkills.First(s =>
                    s.Equals(LearningHubNavigationService.PreferredSkill, StringComparison.OrdinalIgnoreCase));

                LearningHubNavigationService.Clear();
            }
            else if (string.IsNullOrWhiteSpace(SelectedSkill) ||
                     !MissingSkills.Any(s => s.Equals(SelectedSkill, StringComparison.OrdinalIgnoreCase)))
            {
                SelectedSkill = MissingSkills.First();
            }

            UpdateSelectedSkillSummary();
            LoadResourcesForSelectedSkill();
        }

        partial void OnSelectedSkillChanged(string value)
        {
            UpdateSelectedSkillSummary();
            LoadResourcesForSelectedSkill();
        }

        private void UpdateSelectedSkillSummary()
        {
            if (string.IsNullOrWhiteSpace(SelectedSkill))
            {
                SelectedSkillSummary = "No skill selected yet.";
                return;
            }

            var profile = _storageService.LoadProfile();
            var skill = profile?.Skills?.FirstOrDefault(s =>
                s.SkillName.Equals(SelectedSkill, StringComparison.OrdinalIgnoreCase));

            if (skill == null)
            {
                SelectedSkillSummary = $"Selected skill: {SelectedSkill}";
                return;
            }

            SelectedSkillSummary =
                $"Selected skill: {skill.SkillName} | Status: {skill.Status} | Confidence: {skill.ConfidenceLevel}/5";
        }

        [RelayCommand]
        private void ShowResources()
        {
            LoadResourcesForSelectedSkill();
        }

        private void LoadResourcesForSelectedSkill()
        {
            Resources.Clear();

            if (string.IsNullOrWhiteSpace(SelectedSkill))
            {
                StatusText = "Please select a skill first.";
                return;
            }

            var resources = LearningResourceService.GetResourcesForSkill(SelectedSkill);

            foreach (var resource in resources)
            {
                Resources.Add(resource);
            }

            StatusText = resources.Any()
                ? $"Showing learning resources for {SelectedSkill}."
                : $"No resources found for {SelectedSkill} yet.";
        }

        [RelayCommand]
        private async Task OpenResourceAsync(LearningResourceItem resource)
        {
            if (resource == null || string.IsNullOrWhiteSpace(resource.Url))
                return;

            await Launcher.Default.OpenAsync(resource.Url);
        }

        [RelayCommand]
        private void MarkSkillInProgress()
        {
            UpdateSkillStatus(SkillStatus.InProgress);
        }

        [RelayCommand]
        private void MarkSkillCompleted()
        {
            UpdateSkillStatus(SkillStatus.Completed);
        }

        private void UpdateSkillStatus(SkillStatus newStatus)
        {
            if (string.IsNullOrWhiteSpace(SelectedSkill))
            {
                StatusText = "Please select a skill first.";
                return;
            }

            var profile = _storageService.LoadProfile();

            if (profile?.Skills == null)
            {
                StatusText = "No profile or skills found.";
                return;
            }

            var skill = profile.Skills.FirstOrDefault(s =>
                s.SkillName.Equals(SelectedSkill, StringComparison.OrdinalIgnoreCase));

            if (skill == null)
            {
                StatusText = "Selected skill was not found.";
                return;
            }

            skill.Status = newStatus;

            if (newStatus == SkillStatus.Completed)
            {
                skill.CompletedDate = DateTime.Now;

                if (skill.ConfidenceLevel < 3)
                    skill.ConfidenceLevel = 3;
            }

            _storageService.SaveProfile(profile);

            StatusText = $"{SelectedSkill} marked as {newStatus}.";
            LoadMissingSkills();
        }
    }
}