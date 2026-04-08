using System.Text.Json;
using assessment2526.Models;

namespace assessment2526.Services
{
    public class ProfileStorageService
    {
        private readonly string _filePath;
        private readonly UserAccountStorageService _accountStorageService;

        public ProfileStorageService()
        {
            _filePath = Path.Combine(FileSystem.AppDataDirectory, "current_profile.json");
            _accountStorageService = new UserAccountStorageService();
        }

        public bool SaveProfile(UserProfile profile)
        {
            try
            {
                var json = JsonSerializer.Serialize(profile, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);

                var currentEmail = UserSessionService.GetCurrentUser();
                if (!string.IsNullOrWhiteSpace(currentEmail))
                {
                    _accountStorageService.UpdateUserProfile(currentEmail, profile);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public UserProfile? LoadProfile()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return null;

                var json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<UserProfile>(json);
            }
            catch
            {
                return null;
            }
        }

        public void ClearCurrentProfile()
        {
            try
            {
                if (File.Exists(_filePath))
                    File.Delete(_filePath);
            }
            catch
            {
            }
        }
    }
}