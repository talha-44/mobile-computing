using System.Text.Json;
using assessment2526.Models;
using CareerCoach.Models;

namespace assessment2526.Services
{
    public class UserAccountStorageService
    {
        private readonly string _filePath;

        public UserAccountStorageService()
        {
            _filePath = Path.Combine(FileSystem.AppDataDirectory, "users.json");
        }

        public List<LocalUserAccount> LoadUsers()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return new List<LocalUserAccount>();

                var json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<LocalUserAccount>>(json) ?? new List<LocalUserAccount>();
            }
            catch
            {
                return new List<LocalUserAccount>();
            }
        }

        public bool SaveUsers(List<LocalUserAccount> users)
        {
            try
            {
                var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool RegisterUser(string email, string password, UserProfile profile, out string errorMessage)
        {
            errorMessage = string.Empty;

            var users = LoadUsers();

            if (users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = "An account with this email already exists.";
                return false;
            }

            users.Add(new LocalUserAccount
            {
                Email = email.Trim(),
                Password = password,
                Profile = profile
            });

            if (!SaveUsers(users))
            {
                errorMessage = "Failed to save the new account.";
                return false;
            }

            return true;
        }

        public bool ValidateLogin(string email, string password, out LocalUserAccount? user)
        {
            user = null;

            var users = LoadUsers();

            user = users.FirstOrDefault(u =>
                u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);

            return user != null;
        }

        public void UpdateUserProfile(string email, UserProfile profile)
        {
            var users = LoadUsers();
            var existingUser = users.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (existingUser == null)
                return;

            existingUser.Profile = profile;
            SaveUsers(users);
        }

        public bool ChangePassword(string email, string currentPassword, string newPassword, out string errorMessage)
        {
            errorMessage = string.Empty;

            var users = LoadUsers();
            var existingUser = users.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (existingUser == null)
            {
                errorMessage = "User account not found.";
                return false;
            }

            if (existingUser.Password != currentPassword)
            {
                errorMessage = "Current password is incorrect.";
                return false;
            }

            existingUser.Password = newPassword;

            if (!SaveUsers(users))
            {
                errorMessage = "Failed to update password.";
                return false;
            }

            return true;
        }

        public void EnsureUserHasSkills(UserProfile profile)
        {
            profile.Skills ??= new List<SkillProgress>();

            var personalisedSkills = new List<string>();

            personalisedSkills.AddRange(RoleSkillsService.GetRequiredSkills(profile.TargetRole));

            personalisedSkills.Add("Git");
            personalisedSkills.Add("GitHub");
            personalisedSkills.Add("Problem Solving");

            if (CVAnalysisService.LastAnalysis != null)
            {
                personalisedSkills.AddRange(CVAnalysisService.LastAnalysis.Skills);
            }

            var finalSkills = personalisedSkills
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(10)
                .ToList();

            profile.Skills = finalSkills.Select(skill => new SkillProgress
            {
                SkillName = skill,
                Status = SkillStatus.NotStarted,
                ConfidenceLevel = 1,
                EstimatedHours = GetEstimatedHours(skill)
            }).ToList();
        }

        private int GetEstimatedHours(string skill)
        {
            return skill.ToLower() switch
            {
                "c#" => 12,
                "sql" => 10,
                "git" => 6,
                "github" => 5,
                "apis" => 10,
                "data structures" => 14,
                _ => 8
            };
        }
    }
}