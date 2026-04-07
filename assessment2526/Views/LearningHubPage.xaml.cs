using assessment2526.ViewModels;

namespace assessment2526.Views;

public partial class LearningHubPage : ContentPage
{
    public LearningHubPage()
    {
        InitializeComponent();
        BindingContext = new LearningHubViewModel();
    }
}