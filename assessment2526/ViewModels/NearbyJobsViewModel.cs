using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using assessment2526.Models;
using assessment2526.Services;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;

namespace assessment2526.ViewModels
{
    public partial class NearbyJobsViewModel : ObservableObject
    {
        private readonly JobSearchService _jobSearchService;
        private readonly ProfileStorageService _profileStorageService;

        private double _currentLatitude;
        private double _currentLongitude;

        public ObservableCollection<JobListing> Jobs { get; } = new();

        [ObservableProperty] private string statusText = "Tap 'Use My Location' or type a city, then search for live jobs.";
        [ObservableProperty] private string currentCity = "";
        [ObservableProperty] private string targetRole = "";
        [ObservableProperty] private bool isBusy;

        public NearbyJobsViewModel()
        {
            _jobSearchService = new JobSearchService();
            _profileStorageService = new ProfileStorageService();

            var profile = _profileStorageService.LoadProfile();
            TargetRole = profile?.TargetRole ?? "Software Engineer";
        }

        [RelayCommand]
        private async Task UseMyLocationAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                StatusText = "Getting your GPS location...";

                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                var location = await Geolocation.Default.GetLocationAsync(request);

                if (location == null)
                    location = await Geolocation.Default.GetLastKnownLocationAsync();

                if (location == null)
                {
                    if (CVAnalysisService.LastAnalysis != null &&
                        !string.IsNullOrWhiteSpace(CVAnalysisService.LastAnalysis.Location) &&
                        CVAnalysisService.LastAnalysis.Location != "Unknown")
                    {
                        CurrentCity = CVAnalysisService.LastAnalysis.Location;
                        StatusText = $"GPS unavailable. Using CV location: {CurrentCity}";
                        return;
                    }

                    StatusText = "Could not get GPS location. Enter a city manually.";
                    return;
                }

                _currentLatitude = location.Latitude;
                _currentLongitude = location.Longitude;

                var placemarks = await Geocoding.Default.GetPlacemarksAsync(location.Latitude, location.Longitude);
                var placemark = placemarks?.FirstOrDefault();

                var city =
                    placemark?.Locality ??
                    placemark?.SubAdminArea ??
                    placemark?.AdminArea ??
                    "";

                if (string.IsNullOrWhiteSpace(city))
                {
                    StatusText =
                        $"Coordinates detected: {_currentLatitude:F5}, {_currentLongitude:F5}\n" +
                        "City could not be resolved. Enter a city manually if needed.";
                    return;
                }

                CurrentCity = city;
                StatusText =
                    $"Detected location:\n" +
                    $"City: {CurrentCity}\n" +
                    $"Latitude: {_currentLatitude:F5}\n" +
                    $"Longitude: {_currentLongitude:F5}";
            }
            catch (Exception ex)
            {
                StatusText = $"Location error: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task FindJobsAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                if (string.IsNullOrWhiteSpace(TargetRole))
                {
                    StatusText = "Please enter a job role first.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(CurrentCity))
                {
                    StatusText = "No city selected. Tap 'Use My Location' or type a city first.";
                    return;
                }

                Jobs.Clear();

                StatusText = $"Searching live jobs for '{TargetRole}' within 50 miles of {CurrentCity}...";

                var jobs = await _jobSearchService.SearchJobsAsync(
                    TargetRole,
                    CurrentCity,
                    _currentLatitude,
                    _currentLongitude,
                    20,
                    50);

                AddMatchScores(jobs);

                foreach (var job in jobs.OrderByDescending(j => j.MatchScore).ThenBy(j => j.DistanceMiles))
                {
                    Jobs.Add(job);
                }

                NearbyJobsMemoryService.SaveSearch(CurrentCity, Jobs.ToList());

                if (Jobs.Count == 0)
                {
                    StatusText = $"No jobs found within 50 miles of {CurrentCity} for '{TargetRole}'.";
                    return;
                }

                StatusText =
                    $"Found {Jobs.Count} live jobs within 50 miles of {CurrentCity}.\n" +
                    $"Best match: {Jobs.First().MatchScore}%.";

                try
                {
                    Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(150));
                }
                catch
                {
                }

                try
                {
                    await TextToSpeech.Default.SpeakAsync($"Found {Jobs.Count} jobs near {CurrentCity}");
                }
                catch
                {
                }
            }
            catch (Exception ex)
            {
                StatusText = $"Job search error: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void AddMatchScores(List<JobListing> jobs)
        {
            var cv = CVAnalysisService.LastAnalysis;
            var detectedSkills = cv?.Skills
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();

            var trackedRoleSkills = RoleSkillsService.GetRequiredSkills(TargetRole)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var job in jobs)
            {
                int score = 0;
                var reasons = new List<string>();
                var missingSkills = new List<string>();

                var text = $"{job.Title} {job.Description}".ToLower();

                if (!string.IsNullOrWhiteSpace(TargetRole) && text.Contains(TargetRole.ToLower()))
                {
                    score += 25;
                    reasons.Add("role match");
                }

                foreach (var skill in detectedSkills)
                {
                    if (text.Contains(skill.ToLower()))
                    {
                        score += 10;
                        reasons.Add(skill);
                    }
                }

                foreach (var roleSkill in trackedRoleSkills)
                {
                    if (text.Contains(roleSkill.ToLower()))
                    {
                        bool alreadyHasSkill =
                            detectedSkills.Any(s => s.Equals(roleSkill, StringComparison.OrdinalIgnoreCase));

                        if (alreadyHasSkill)
                        {
                            score += 8;
                            reasons.Add(roleSkill);
                        }
                        else
                        {
                            missingSkills.Add(roleSkill);
                        }
                    }
                }

                if (cv != null)
                {
                    if ((cv.StudyLevel == "Final Year" || cv.StudyLevel == "Graduate") &&
                        (text.Contains("junior") || text.Contains("graduate") || text.Contains("entry")))
                    {
                        score += 15;
                        reasons.Add("experience level match");
                    }
                }

                if (job.DistanceMiles <= 10 && job.DistanceMiles > 0)
                {
                    score += 15;
                    reasons.Add("very close");
                }
                else if (job.DistanceMiles <= 25 && job.DistanceMiles > 0)
                {
                    score += 10;
                    reasons.Add("close");
                }

                score = Math.Min(score, 100);
                if (score == 0)
                    score = 20;

                job.MatchScore = score;

                job.MatchSummary = reasons.Any()
                    ? string.Join(", ", reasons.Distinct(StringComparer.OrdinalIgnoreCase))
                    : "basic role/location match";

                job.MissingSkillsText = missingSkills.Any()
                    ? string.Join(", ", missingSkills.Distinct(StringComparer.OrdinalIgnoreCase))
                    : "No major missing skills detected";
            }
        }

        [RelayCommand]
        private async Task OpenJobAsync(JobListing job)
        {
            if (job == null || string.IsNullOrWhiteSpace(job.ApplyUrl))
                return;

            await Launcher.Default.OpenAsync(job.ApplyUrl);
        }
    }
}