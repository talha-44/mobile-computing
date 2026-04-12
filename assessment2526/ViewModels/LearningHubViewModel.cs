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
        [ObservableProperty] private string statusText = "Choose a missing skill and tap 'Show Resources'.";
        [ObservableProperty] private string selectedSkillSummary = "No skill selected yet.";

        public LearningHubViewModel()
        {
            _storageService = new ProfileStorageService();
            LoadMissingSkills();
        }

        private void LoadMissingSkills()
        {
            MissingSkills.Clear();

            var profile = _storageService.LoadProfile();

            if (profile?.Skills == null || !profile.Skills.Any())
            {
                StatusText = "No skills found yet. Add and update skills first.";
                return;
            }

            var missingSkills = profile.Skills
                .Where(s => s.Status != SkillStatus.Completed)
                .Select(s => s.SkillName)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var skill in missingSkills)
            {
                MissingSkills.Add(skill);
            }

            if (!MissingSkills.Any())
            {
                StatusText = "You have completed all tracked skills 🎉";
                SelectedSkillSummary = "No missing skills found.";
                return;
            }

            if (!string.IsNullOrWhiteSpace(LearningHubNavigationService.PreferredSkill) &&
                MissingSkills.Any(s => s.Equals(LearningHubNavigationService.PreferredSkill, StringComparison.OrdinalIgnoreCase)))
            {
                SelectedSkill = MissingSkills.First(s =>
                    s.Equals(LearningHubNavigationService.PreferredSkill, StringComparison.OrdinalIgnoreCase));

                LearningHubNavigationService.Clear();
            }
            else
            {
                SelectedSkill = MissingSkills.First();
            }

            SelectedSkillSummary = $"Selected skill: {SelectedSkill}";
            LoadResourcesForSelectedSkill();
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
                SelectedSkillSummary = "No skill selected yet.";
                return;
            }

            SelectedSkillSummary = $"Selected skill: {SelectedSkill}";

            var resources = LearningResourceService.GetResourcesForSkill(SelectedSkill);

            foreach (var resource in resources)
            {
                Resources.Add(resource);
            }

            StatusText = resources.Any()
                ? $"Showing learning resources for {SelectedSkill}."
                : $"No resources found for {SelectedSkill} yet. Add this skill to the service if needed.";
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
                skill.CompletedDate = DateTime.Now;

            _storageService.SaveProfile(profile);

            StatusText = $"{SelectedSkill} marked as {newStatus}.";
            LoadMissingSkills();
        }
    }
}