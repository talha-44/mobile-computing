using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace assessment2526.Services
{
    public static class AppSettingsService
    {
        private const string DarkModeKey = "dark_mode";
        private const string FontSizeKey = "font_size_option";

        public static bool GetDarkMode()
        {
            return Preferences.Default.Get(DarkModeKey, false);
        }

        public static string GetFontSizeOption()
        {
            return Preferences.Default.Get(FontSizeKey, "Medium");
        }

        public static void SaveSettings(bool isDarkMode, string fontSizeOption)
        {
            Preferences.Default.Set(DarkModeKey, isDarkMode);
            Preferences.Default.Set(FontSizeKey, fontSizeOption);
            ApplySavedSettings();
        }

        public static void ApplySavedSettings()
        {
            bool isDarkMode = GetDarkMode();
            string fontSizeOption = GetFontSizeOption();

            if (Application.Current != null)
            {
                Application.Current.UserAppTheme = isDarkMode ? AppTheme.Dark : AppTheme.Light;
            }

            double body = 14;
            double section = 18;
            double title = 26;

            switch (fontSizeOption)
            {
                case "Small":
                    body = 13;
                    section = 17;
                    title = 24;
                    break;
                case "Large":
                    body = 17;
                    section = 21;
                    title = 30;
                    break;
            }

            if (Application.Current?.Resources != null)
            {
                Application.Current.Resources["BodyFontSize"] = body;
                Application.Current.Resources["SectionFontSize"] = section;
                Application.Current.Resources["TitleFontSize"] = title;
            }
        }
    }
}