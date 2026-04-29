using assessment2526.ViewModels;

namespace assessment2526.Views;

public partial class CVScannerPage : ContentPage
{
    public CVScannerPage()
    {
        InitializeComponent();
        // Set the ViewModel as the binding context for data binding
        BindingContext = new CVScannerViewModel();
    }

    // Navigate to SkillsPage to review detected skills and confidence levels
    private async void OnReviewSkillsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///SkillsPage");
    }
}   