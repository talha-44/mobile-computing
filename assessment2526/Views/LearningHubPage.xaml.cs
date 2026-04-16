using assessment2526.ViewModels;

namespace assessment2526.Views;

public partial class LearningHubPage : ContentPage
{
    private readonly LearningHubViewModel _viewModel;

    public LearningHubPage()
    {
        InitializeComponent();
        _viewModel = new LearningHubViewModel();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadMissingSkills();
    }
}