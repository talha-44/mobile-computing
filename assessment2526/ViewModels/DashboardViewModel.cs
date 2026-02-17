using CommunityToolkit.Mvvm.ComponentModel;
using assessment2526.Services;

namespace assessment2526.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly ProfileStorageService _storage;

    [ObservableProperty] private string welcomeText = "Welcome! Please complete onboarding.";
    [ObservableProperty] private string targetText = "";

    public DashboardViewModel(ProfileStorageService storage)
    {
        _storage = storage;
        Refresh();
    }

    public void Refresh()
    {
        var profile = _storage.LoadProfile();

        if (profile is null || !profile.IsOnboardingComplete)
        {
            WelcomeText = "Welcome! Please complete onboarding.";
            TargetText = "";
            return;
        }

        WelcomeText = $"Hello, {profile.FullName}!";
        TargetText = $"Target role: {profile.TargetRole} ({profile.StudyYear})";
    }
}
