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

    private async void OnNextStepTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(LearningHubPage));
    }

    private async void OnFocusTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(LearningHubPage));
    }

    private async void OnSkillGapTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SkillsPage));
    }

    private async void OnCvSummaryTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CVScannerPage));
    }

    private async void OnJobMatchTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(NearbyJobsPage));
    }

    private async void OnRoadmapTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SkillsPage));
    }
}