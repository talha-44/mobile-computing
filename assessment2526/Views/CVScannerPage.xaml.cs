using assessment2526.ViewModels;

namespace assessment2526.Views;

public partial class CVScannerPage : ContentPage
{
    public CVScannerPage()
    {
        InitializeComponent();
        BindingContext = new CVScannerViewModel();
    }

    private async void OnReviewSkillsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///SkillsPage");
    }
}