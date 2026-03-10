using assessment2526.Models;
using assessment2526.Services;

namespace assessment2526.Views;

public partial class SkillsPage : ContentPage
{
    private readonly ProfileStorageService _storage = new();

    public SkillsPage()
    {
        InitializeComponent();
    }

    private async void OnSaveSkillsClicked(object sender, EventArgs e)
    {
        var profile = _storage.LoadProfile();

        if (profile == null)
        {
            await DisplayAlert("Error", "Profile not found. Please complete onboarding first.", "OK");
            return;
        }

        // Clear old skills
        profile.Skills.Clear();

        // Check which boxes are selected
        if (SkillCSharp.IsChecked)
            profile.Skills.Add("C#");

        if (SkillSql.IsChecked)
            profile.Skills.Add("SQL");

        if (SkillGit.IsChecked)
            profile.Skills.Add("Git");

        if (SkillApi.IsChecked)
            profile.Skills.Add("REST APIs");

        // Save profile again
        _storage.SaveProfile(profile);

        await DisplayAlert("Saved", "Your skills have been saved.", "OK");

        // Return to dashboard
        await Shell.Current.GoToAsync("..");
    }
}
