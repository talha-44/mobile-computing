using assessment2526.Services;
using assessment2526.ViewModels;

namespace assessment2526.Views;

public partial class MainPage : ContentPage
{
    private readonly DashboardViewModel _viewModel;

    public MainPage()
    {
        InitializeComponent();

        _viewModel = new DashboardViewModel(new ProfileStorageService());
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _viewModel.Refresh();

       
        ShowCVInsight();
    }

    private void ShowCVInsight()
    {
        if (!string.IsNullOrEmpty(CVAnalysisService.DetectedLevel))
        {
            _viewModel.TargetText += $" | CV Insight: {CVAnalysisService.DetectedLevel}";
        }
    }

    private async void OnStartOnboardingClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(OnboardingPage));
    }

    private async void OnOpenSkillsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SkillsPage));
    }

    private async void OnScanCVClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CVScannerPage));
    }
}