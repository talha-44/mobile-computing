namespace assessment2526.Services
{
    public static class LearningHubNavigationService
    {
        public static string PreferredSkill { get; set; } = "";

        public static void Clear()
        {
            PreferredSkill = "";
        }
    }
}