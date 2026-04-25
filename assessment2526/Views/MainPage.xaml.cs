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
        _viewModel.Refresh();
    }

    private async void OnStartOnboardingClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(OnboardingPage));
    }

    private async void OnScanCVClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///CVScannerPage");
    }

    private async void OnOpenSkillsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///SkillsPage");
    }

    private async void OnNearbyJobsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///NearbyJobsPage");
    }

    private async void OnLearningHubClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(LearningHubPage));
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///SettingsPage");
    }

    private async void OnHelpClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(HelpPage));
    }

    private async void OnNextStepTapped(object sender, TappedEventArgs e)
    {
        if (_viewModel.NextStepTitle.Contains("Scan", StringComparison.OrdinalIgnoreCase))
        {
            await Shell.Current.GoToAsync("///CVScannerPage");
            return;
        }

        if (_viewModel.NextStepTitle.Contains("Track", StringComparison.OrdinalIgnoreCase) ||
            _viewModel.NextStepTitle.Contains("Rating", StringComparison.OrdinalIgnoreCase))
        {
            await Shell.Current.GoToAsync("///SkillsPage");
            return;
        }

        if (_viewModel.NextStepTitle.Contains("Strengthen", StringComparison.OrdinalIgnoreCase) ||
            _viewModel.NextStepTitle.Contains("Learn", StringComparison.OrdinalIgnoreCase))
        {
            await Shell.Current.GoToAsync(nameof(LearningHubPage));
            return;
        }

        if (_viewModel.NextStepTitle.Contains("Job", StringComparison.OrdinalIgnoreCase))
        {
            await Shell.Current.GoToAsync("///NearbyJobsPage");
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
        await Shell.Current.GoToAsync("///SkillsPage");
    }

    private async void OnCvSummaryTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("///CVScannerPage");
    }

    private async void OnJobMatchTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("///NearbyJobsPage");
    }

    private async void OnRoadmapTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("///SkillsPage");
    }
}