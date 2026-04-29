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

        // Refresh keeps the dashboard updated after CV scan, skill edits, job searches, or settings changes.
        _viewModel.Refresh();
    }

    private async void OnStartOnboardingClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(OnboardingPage));
    }

    // Quick action buttons open detail routes, so the navbar back button appears.
    private async void OnScanCVClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("CVScannerPageDetail");
    }

    private async void OnOpenSkillsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("SkillsPageDetail");
    }

    private async void OnNearbyJobsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("NearbyJobsPageDetail");
    }

    private async void OnLearningHubClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(LearningHubPage));
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("SettingsPageDetail");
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
            await Shell.Current.GoToAsync("CVScannerPageDetail");
            return;
        }

        if (title.Contains("Track", StringComparison.OrdinalIgnoreCase) ||
            title.Contains("Rating", StringComparison.OrdinalIgnoreCase))
        {
            await Shell.Current.GoToAsync("SkillsPageDetail");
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
            await Shell.Current.GoToAsync("NearbyJobsPageDetail");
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
        await Shell.Current.GoToAsync("SkillsPageDetail");
    }

    private async void OnCvSummaryTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("CVScannerPageDetail");
    }

    private async void OnJobMatchTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("NearbyJobsPageDetail");
    }

    private async void OnRoadmapTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("SkillsPageDetail");
    }
}