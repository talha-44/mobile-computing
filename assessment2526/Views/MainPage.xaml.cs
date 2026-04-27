using assessment2526.Services;
using assessment2526.ViewModels;

namespace assessment2526.Views;

public partial class MainPage : ContentPage
{
    private readonly ProfileStorageService _storageService;
    private readonly DashboardViewModel _viewModel;

    public MainPage()
    {
        InitializeComponent();

        _storageService = new ProfileStorageService();
        _viewModel = new DashboardViewModel(_storageService);

        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Refresh makes sure the dashboard updates after CV scan, skills, jobs, or settings changes.
        _viewModel.Refresh();
    }

    private static Task GoToShellTabAsync(string route)
    {
        return Shell.Current.GoToAsync($"///{route}");
    }

    private async void OnStartOnboardingClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(OnboardingPage));
    }

    private async void OnScanCVClicked(object sender, EventArgs e)
    {
        await GoToShellTabAsync("CVScannerPage");
    }

    private async void OnOpenSkillsClicked(object sender, EventArgs e)
    {
        await GoToShellTabAsync("SkillsPage");
    }

    private async void OnNearbyJobsClicked(object sender, EventArgs e)
    {
        await GoToShellTabAsync("NearbyJobsPage");
    }

    private async void OnLearningHubClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(LearningHubPage));
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await GoToShellTabAsync("SettingsPage");
    }

    private async void OnHelpClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(HelpPage));
    }

    private async void OnNextStepTapped(object sender, TappedEventArgs e)
    {
        var title = _viewModel.NextStepTitle ?? "";

        if (title.Contains("Scan", StringComparison.OrdinalIgnoreCase))
        {
            await GoToShellTabAsync("CVScannerPage");
            return;
        }

        if (title.Contains("Track", StringComparison.OrdinalIgnoreCase) ||
            title.Contains("Rating", StringComparison.OrdinalIgnoreCase))
        {
            await GoToShellTabAsync("SkillsPage");
            return;
        }

        if (title.Contains("Strengthen", StringComparison.OrdinalIgnoreCase) ||
            title.Contains("Learn", StringComparison.OrdinalIgnoreCase))
        {
            await Shell.Current.GoToAsync(nameof(LearningHubPage));
            return;
        }

        if (title.Contains("Job", StringComparison.OrdinalIgnoreCase))
        {
            await GoToShellTabAsync("NearbyJobsPage");
            return;
        }

        await Shell.Current.GoToAsync(nameof(LearningHubPage));
    }

    private async void OnFocusTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(LearningHubPage));
    }

    private async void OnSkillGapTapped(object sender, TappedEventArgs e)
    {
        await GoToShellTabAsync("SkillsPage");
    }

    private async void OnCvSummaryTapped(object sender, TappedEventArgs e)
    {
        await GoToShellTabAsync("CVScannerPage");
    }

    private async void OnJobMatchTapped(object sender, TappedEventArgs e)
    {
        await GoToShellTabAsync("NearbyJobsPage");
    }

    private async void OnRoadmapTapped(object sender, TappedEventArgs e)
    {
        await GoToShellTabAsync("SkillsPage");
    }
}