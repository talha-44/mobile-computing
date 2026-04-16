using assessment2526.ViewModels;

namespace assessment2526.Views;

public partial class SkillsPage : ContentPage
{
    private readonly SkillsViewModel _viewModel;

    public SkillsPage()
    {
        InitializeComponent();
        _viewModel = new SkillsViewModel();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadSkills();
    }
}