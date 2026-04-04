using assessment2526.Models;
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

        public List<string> AvailableSkills { get; } = new()
        {
            "C#", "SQL", "Git", "APIs", "Data Structures"
        };

        public List<SkillStatus> StatusOptions { get; } =
            Enum.GetValues(typeof(SkillStatus)).Cast<SkillStatus>().ToList();

        public SkillsViewModel()
        {
            _storageService = new ProfileStorageService();
            LoadSkills();
        }

        private void LoadSkills()
        {
            var profile = _storageService.LoadProfile();

            Skills.Clear();

            if (profile != null && profile.Skills != null && profile.Skills.Any())
            {
                foreach (var skill in profile.Skills)
                    Skills.Add(skill);
            }
            else
            {
                foreach (var skill in AvailableSkills)
                {
                    Skills.Add(new SkillProgress
                    {
                        SkillName = skill,
                        Status = SkillStatus.NotStarted
                    });
                }
            }
        }
        [RelayCommand]
        private void SaveSkills()
        {
            var profile = _storageService.LoadProfile();

            if (profile == null)
                return;

            // Track completion timestamps
            foreach (var skill in Skills)
            {
                if (skill.Status == SkillStatus.Completed && skill.CompletedDate == null)
                {
                    skill.CompletedDate = DateTime.Now;
                }
            }

            profile.Skills = Skills.ToList();

            _storageService.SaveProfile(profile);
        }
    }
}