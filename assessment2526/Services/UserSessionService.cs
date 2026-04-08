using Microsoft.Maui.Storage;

namespace assessment2526.Services
{
    public static class UserSessionService
    {
        private const string CurrentUserEmailKey = "current_user_email";

        public static void SaveCurrentUser(string email)
        {
            Preferences.Default.Set(CurrentUserEmailKey, email);
        }

        public static string GetCurrentUser()
        {
            return Preferences.Default.Get(CurrentUserEmailKey, string.Empty);
        }

        public static bool IsLoggedIn()
        {
            return !string.IsNullOrWhiteSpace(GetCurrentUser());
        }

        public static void Logout()
        {
            Preferences.Default.Remove(CurrentUserEmailKey);
        }
    }
}