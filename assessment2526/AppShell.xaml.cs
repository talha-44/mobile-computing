using assessment2526.Views;

namespace assessment2526;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(OnboardingPage), typeof(OnboardingPage));
        Routing.RegisterRoute(nameof(SkillsPage), typeof(SkillsPage));
        Routing.RegisterRoute(nameof(CVScannerPage), typeof(CVScannerPage));
        Routing.RegisterRoute(nameof(NearbyJobsPage), typeof(NearbyJobsPage));
        Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
        Routing.RegisterRoute(nameof(HelpPage), typeof(HelpPage));
        Routing.RegisterRoute(nameof(LearningHubPage), typeof(LearningHubPage));
    }
}
