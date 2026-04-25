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

        [ObservableProperty] private string selectedSkill = "";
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
                StatusText = "No personalised skills found yet. Scan your CV or update your skills first.";
                SelectedSkillSummary = "No skills available.";
                SelectedSkill = "";
                return;
            }

            var orderedSkills = profile.Skills
                .Where(s => !string.IsNullOrWhiteSpace(s.SkillName))
                .Where(s => s.Status != SkillStatus.Completed || s.ConfidenceLevel <= 4)
                .OrderBy(s => GetPriorityScore(s))
                .ThenBy(s => s.SkillName)
                .Select(s => s.SkillName)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(12)
                .ToList();

            foreach (var skill in orderedSkills)
                MissingSkills.Add(skill);

            if (!MissingSkills.Any())
            {
                StatusText = "All tracked skills are completed and confidence is strong 🎉";
                SelectedSkillSummary = "No weak or incomplete skills found.";
                SelectedSkill = "";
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

        private int GetPriorityScore(SkillProgress skill)
        {
            if (skill.ConfidenceLevel <= 2)
                return 1;

            if (skill.Status == SkillStatus.NotStarted)
                return 2;

            if (skill.ConfidenceLevel == 3)
                return 3;

            if (skill.Status == SkillStatus.InProgress)
                return 4;

            return 5;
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

            var levelText = skill.ConfidenceLevel switch
            {
                <= 2 => "Beginner support recommended",
                3 => "Intermediate practice recommended",
                >= 4 => "Advanced polish recommended"
            };

            SelectedSkillSummary =
                $"{skill.SkillName} • {skill.Status} • Confidence {skill.ConfidenceLevel}/5 • {levelText}";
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

            int confidence = GetSelectedSkillConfidence();

            var resources = LearningResourceService.GetResourcesForSkillAndConfidence(
                SelectedSkill,
                confidence);

            foreach (var resource in resources)
                Resources.Add(resource);

            StatusText = resources.Any()
                ? $"Showing {resources.Count} resources for {SelectedSkill} based on confidence {confidence}/5."
                : $"No resources found for {SelectedSkill} yet.";
        }

        private int GetSelectedSkillConfidence()
        {
            var profile = _storageService.LoadProfile();

            var skill = profile?.Skills?.FirstOrDefault(s =>
                s.SkillName.Equals(SelectedSkill, StringComparison.OrdinalIgnoreCase));

            return skill?.ConfidenceLevel ?? 1;
        }

        [RelayCommand]
        private async Task OpenResourceAsync(LearningResourceItem resource)
        {
            if (resource == null || string.IsNullOrWhiteSpace(resource.Url))
            {
                StatusText = "This resource does not have a valid link.";
                return;
            }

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