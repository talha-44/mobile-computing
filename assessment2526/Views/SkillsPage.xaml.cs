using assessment2526.ViewModels;

namespace assessment2526.Views;

public partial class SkillsPage : ContentPage
{
    public SkillsPage()
    {
        InitializeComponent();

        BindingContext = new SkillsViewModel();
    }
}