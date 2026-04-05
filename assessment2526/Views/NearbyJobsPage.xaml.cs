using assessment2526.ViewModels;

namespace assessment2526.Views;

public partial class NearbyJobsPage : ContentPage
{
    public NearbyJobsPage()
    {
        InitializeComponent();
        BindingContext = new NearbyJobsViewModel();
    }
}