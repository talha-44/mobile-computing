using assessment2526.Views;

namespace assessment2526;

public partial class AppShell : Shell
{
    public AppShell(MainPage mainPage)
    {
        InitializeComponent();

        Items.Clear();
        Items.Add(new ShellContent { Content = mainPage, Title = "Home", Route = "MainPage" });

        Routing.RegisterRoute(nameof(OnboardingPage), typeof(OnboardingPage));
        Routing.RegisterRoute(nameof(SkillsPage), typeof(SkillsPage));
        Routing.RegisterRoute(nameof(CVScannerPage), typeof(CVScannerPage));
        Routing.RegisterRoute(nameof(NearbyJobsPage), typeof(NearbyJobsPage));
    }
}
