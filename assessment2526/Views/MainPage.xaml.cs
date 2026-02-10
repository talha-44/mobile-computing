using System;
using assessment2526.Views;

namespace assessment2526.Views;

public partial class MainPage : ContentPage
{
    private int count = 0;

    public MainPage()
    {
        InitializeComponent();
    }
    private async void OnStartOnboardingClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(OnboardingPage));
    }

    private void OnCounterClicked(object sender, EventArgs e)
    {
        count++;

        CounterBtn.Text = count == 1
            ? $"Clicked {count} time"
            : $"Clicked {count} times";

        SemanticScreenReader.Announce(CounterBtn.Text);
    }
}
