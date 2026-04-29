using assessment2526.Services;
using assessment2526.Views;

namespace assessment2526;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Detail routes open from dashboard cards/buttons and show a native navbar back button.
        Routing.RegisterRoute("CVScannerPageDetail", typeof(CVScannerPage));
        Routing.RegisterRoute("SkillsPageDetail", typeof(SkillsPage));
        Routing.RegisterRoute("NearbyJobsPageDetail", typeof(NearbyJobsPage));
        Routing.RegisterRoute("SettingsPageDetail", typeof(SettingsPage));

        Routing.RegisterRoute(nameof(LearningHubPage), typeof(LearningHubPage));
        Routing.RegisterRoute(nameof(HelpPage), typeof(HelpPage));
        Routing.RegisterRoute(nameof(OnboardingPage), typeof(OnboardingPage));
    }

    private void OnLogoutClicked(object sender, EventArgs e)
    {
        UserSessionService.Logout();
        CVAnalysisService.ClearLastAnalysis();
        NearbyJobsMemoryService.Clear();
        new ProfileStorageService().ClearCurrentProfile();

        if (Application.Current?.Windows.FirstOrDefault() is Window window)
        {
            window.Page = new NavigationPage(new LoginPage());
        }
    }
}