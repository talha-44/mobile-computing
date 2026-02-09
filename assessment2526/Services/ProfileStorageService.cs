using System.Text.Json;
using assessment2526.Models;

namespace assessment2526.Services;

public class ProfileStorageService
{
    private const string ProfileKey = "user_profile_v1";

    public UserProfile? LoadProfile()
    {
        try
        {
            var json = Preferences.Get(ProfileKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
                return null;

            return JsonSerializer.Deserialize<UserProfile>(json);
        }
        catch
        {
            // If corrupted data exists, fail safely
            return null;
        }
    }

    public bool SaveProfile(UserProfile profile)
    {
        try
        {
            var json = JsonSerializer.Serialize(profile);
            Preferences.Set(ProfileKey, json);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void ClearProfile() => Preferences.Remove(ProfileKey);
}
