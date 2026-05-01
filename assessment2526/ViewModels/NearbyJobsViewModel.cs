using assessment2526.Models;
using assessment2526.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Devices.Sensors;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace assessment2526.ViewModels
{
    public partial class NearbyJobsViewModel : ObservableObject
    {
        private readonly JobSearchService _jobSearchService;
        private readonly ProfileStorageService _profileStorageService;

        private double _currentLatitude;
        private double _currentLongitude;

        public ObservableCollection<JobListing> Jobs { get; } = new();

        [ObservableProperty] private string statusText = "Use your location or type a city, then search for live jobs.";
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
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;
                StatusText = "Checking permissions...";

                // 1. Explicitly check and request permissions
                PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                    if (status != PermissionStatus.Granted)
                    {
                        StatusText = "Location permission denied. Please type a city manually.";
                        return;
                    }
                }

                StatusText = "Getting your GPS coordinates...";

                // 2. Get the raw GPS coordinates
                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                var location = await Geolocation.Default.GetLocationAsync(request);

                location ??= await Geolocation.Default.GetLastKnownLocationAsync();

                if (location == null)
                {
                    var profile = _profileStorageService.LoadProfile();
                    var savedCv = profile?.SavedCvAnalysis;

                    if (savedCv != null && !string.IsNullOrWhiteSpace(savedCv.Location) && savedCv.Location != "Unknown")
                    {
                        CurrentCity = savedCv.Location;
                        StatusText = $"GPS unavailable. Using CV location: {CurrentCity}";
                        return;
                    }

                    StatusText = "Could not get GPS location. Enter a city manually.";
                    return;
                }

                _currentLatitude = location.Latitude;
                _currentLongitude = location.Longitude;

                // 3. SECURE GEOCODING: Using Google Maps API Directly
                string city = "";
                try
                {
                    // PASTE YOUR NEW REGENERATED API KEY HERE
                    string apiKey = "";

                    // Always use InvariantCulture for GPS coordinates in URLs so commas don't break the request
                    string lat = _currentLatitude.ToString(CultureInfo.InvariantCulture);
                    string lon = _currentLongitude.ToString(CultureInfo.InvariantCulture);
                    string url = $"https://maps.googleapis.com/maps/api/geocode/json?latlng={lat},{lon}&key={apiKey}";

                    using var client = new HttpClient();
                    var response = await client.GetStringAsync(url);
                    using var doc = JsonDocument.Parse(response);

                    var apiStatus = doc.RootElement.GetProperty("status").GetString();

                    if (apiStatus == "OK")
                    {
                        var results = doc.RootElement.GetProperty("results");
                        if (results.GetArrayLength() > 0)
                        {
                            var addressComponents = results[0].GetProperty("address_components");
                            foreach (var component in addressComponents.EnumerateArray())
                            {
                                var types = component.GetProperty("types");
                                foreach (var type in types.EnumerateArray())
                                {
                                    string typeString = type.GetString();
                                    if (typeString == "locality" || typeString == "postal_town")
                                    {
                                        city = component.GetProperty("long_name").GetString();
                                        break;
                                    }
                                }
                                if (!string.IsNullOrWhiteSpace(city)) break;
                            }
                        }
                    }
                    else
                    {
                        StatusText = $"Google API Status: {apiStatus}. Enter city manually.";
                        return;
                    }
                }
                catch (Exception) // Removed 'ex' to prevent variable hiding warnings
                {
                    StatusText = $"Coordinates found ({_currentLatitude:F2}, {_currentLongitude:F2}).\nNetwork error. Please type city manually.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(city))
                {
                    StatusText = $"Coordinates detected: {_currentLatitude:F5}, {_currentLongitude:F5}\nCity could not be resolved. Enter a city manually.";
                    return;
                }

                CurrentCity = city;
                StatusText = $"Detected location: {CurrentCity}\nLatitude: {_currentLatitude:F5}, Longitude: {_currentLongitude:F5}";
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
            if (IsBusy)
                return;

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
                    StatusText = "No city selected. Use GPS or type a city first.";
                    return;
                }

                Jobs.Clear();

                var searchTerms = BuildSearchTerms(TargetRole);

                StatusText =
                    $"Searching live jobs near {CurrentCity}...\n" +
                    $"Using broader matches for: {TargetRole}";

                var allJobs = new List<JobListing>();

                foreach (var term in searchTerms)
                {
                    try
                    {
                        var jobs = await _jobSearchService.SearchJobsAsync(
                            term,
                            CurrentCity,
                            _currentLatitude,
                            _currentLongitude,
                            10,
                            50);

                        allJobs.AddRange(jobs);
                    }
                    catch
                    {
                        // Keep searching other terms even if one fails.
                    }
                }

                if (!allJobs.Any())
                {
                    var fallbackTerms = BuildFallbackSearchTerms(TargetRole);

                    foreach (var term in fallbackTerms)
                    {
                        try
                        {
                            var jobs = await _jobSearchService.SearchJobsAsync(
                                term,
                                CurrentCity,
                                _currentLatitude,
                                _currentLongitude,
                                10,
                                50);

                            allJobs.AddRange(jobs);
                        }
                        catch
                        {
                            // Continue fallback search.
                        }
                    }
                }

                var uniqueJobs = RemoveDuplicateJobs(allJobs);

                AddMatchScores(uniqueJobs);

                var orderedJobs = uniqueJobs
                    .OrderByDescending(j => j.MatchScore)
                    .ThenBy(j => j.DistanceMiles <= 0 ? double.MaxValue : j.DistanceMiles)
                    .Take(20)
                    .ToList();

                foreach (var job in orderedJobs)
                    Jobs.Add(job);

                NearbyJobsMemoryService.SaveSearch(CurrentCity, Jobs.ToList());

                if (Jobs.Count == 0)
                {
                    StatusText =
                        $"No jobs found within 50 miles of {CurrentCity}.\n" +
                        "Try a broader role such as Software Developer, Data Scientist, Python Developer, or Graduate Developer.";
                    return;
                }

                StatusText =
                    $"Found {Jobs.Count} relevant jobs within 50 miles of {CurrentCity}.\n" +
                    $"Best match: {Jobs.First().MatchScore}%.";

                try
                {
                    Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(150));
                }
                catch { }

                try
                {
                    await TextToSpeech.Default.SpeakAsync($"Found {Jobs.Count} jobs near {CurrentCity}");
                }
                catch { }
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

        private List<string> BuildSearchTerms(string role)
        {
            var terms = new List<string>();
            string original = role.Trim();
            string normalized = role.ToLower().Trim();

            normalized = normalized
                .Replace("graduate", "")
                .Replace("junior", "")
                .Replace("entry level", "")
                .Replace("entry-level", "")
                .Trim();

            if (normalized.Contains("ai") || normalized.Contains("artificial intelligence"))
            {
                terms.AddRange(new[]
                {
                    "machine learning", "data scientist", "python developer",
                    "software engineer", "software developer", "graduate developer",
                    "junior developer", "data analyst"
                });
            }
            else if (normalized.Contains("machine learning"))
            {
                terms.AddRange(new[]
                {
                    "machine learning", "data scientist", "python developer",
                    "software engineer", "graduate developer", "junior developer"
                });
            }
            else if (normalized.Contains("software engineer") || normalized.Contains("software developer"))
            {
                terms.AddRange(new[]
                {
                    "software engineer", "software developer", "graduate software engineer",
                    "graduate developer", "junior developer", "application developer"
                });
            }
            else if (normalized.Contains("backend"))
            {
                terms.AddRange(new[]
                {
                    "backend developer", "software developer", ".net developer",
                    "c# developer", "api developer", "graduate developer"
                });
            }
            else if (normalized.Contains("frontend"))
            {
                terms.AddRange(new[]
                {
                    "frontend developer", "web developer", "javascript developer",
                    "react developer", "graduate developer"
                });
            }
            else if (normalized.Contains("full stack"))
            {
                terms.AddRange(new[]
                {
                    "full stack developer", "software developer", "web developer",
                    "react developer", ".net developer", "graduate developer"
                });
            }
            else if (normalized.Contains("data analyst"))
            {
                terms.AddRange(new[]
                {
                    "data analyst", "junior data analyst", "graduate data analyst",
                    "business intelligence", "sql analyst"
                });
            }
            else if (normalized.Contains("cyber"))
            {
                terms.AddRange(new[]
                {
                    "cyber security", "security analyst", "soc analyst",
                    "information security", "graduate cyber security"
                });
            }
            else if (normalized.Contains("cloud"))
            {
                terms.AddRange(new[]
                {
                    "cloud engineer", "devops engineer", "azure engineer",
                    "aws engineer", "infrastructure engineer"
                });
            }
            else if (normalized.Contains("mobile"))
            {
                terms.AddRange(new[]
                {
                    "mobile developer", "android developer", "ios developer",
                    "app developer", "software developer"
                });
            }
            else if (normalized.Contains("devops"))
            {
                terms.AddRange(new[]
                {
                    "devops engineer", "cloud engineer", "platform engineer",
                    "infrastructure engineer", "graduate devops"
                });
            }
            else
            {
                terms.Add(original);
                terms.Add("software developer");
                terms.Add("graduate developer");
                terms.Add("junior developer");
            }

            terms.Add(original);

            if (!string.IsNullOrWhiteSpace(normalized))
            {
                terms.Add($"graduate {normalized}");
                terms.Add($"junior {normalized}");
            }

            return terms
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(10)
                .ToList();
        }

        private List<string> BuildFallbackSearchTerms(string role)
        {
            return new List<string>
            {
                "software developer", "software engineer", "graduate developer",
                "junior developer", "data analyst", "python developer"
            }
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        }

        private List<JobListing> RemoveDuplicateJobs(List<JobListing> jobs)
        {
            return jobs
                .Where(j => !string.IsNullOrWhiteSpace(j.Title))
                .GroupBy(j => $"{Safe(j.Title)}|{Safe(j.Company)}|{Safe(j.Location)}")
                .Select(g => g.First())
                .ToList();

            static string Safe(string value)
            {
                return string.IsNullOrWhiteSpace(value)
                    ? ""
                    : value.Trim().ToLower();
            }
        }

        private void AddMatchScores(List<JobListing> jobs)
        {
            var profile = _profileStorageService.LoadProfile();
            var cv = profile?.SavedCvAnalysis;

            var detectedSkills = cv?.Skills
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();

            var profileSkills = profile?.Skills?
                .Select(s => s.SkillName)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();

            // Added null coalescing here to prevent ArgumentNullExceptions just in case
            var trackedRoleSkills = RoleSkillsService.GetRequiredSkills(TargetRole)?
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();

            var allKnownSkills = detectedSkills
                .Concat(profileSkills)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var roleAliases = BuildSearchTerms(TargetRole)
                .Select(t => t.ToLower())
                .ToList();

            foreach (var job in jobs)
            {
                int score = 15;
                var reasons = new List<string>();
                var missingSkills = new List<string>();

                var text = $"{job.Title} {job.Description}".ToLower();

                if (roleAliases.Any(alias => text.Contains(alias)))
                {
                    score += 25;
                    reasons.Add("role match");
                }
                else if (text.Contains("graduate") || text.Contains("junior") || text.Contains("developer") || text.Contains("engineer") || text.Contains("analyst"))
                {
                    score += 12;
                    reasons.Add("related role");
                }

                foreach (var skill in allKnownSkills)
                {
                    if (!string.IsNullOrWhiteSpace(skill) && text.Contains(skill.ToLower()))
                    {
                        score += 8;
                        reasons.Add(skill);
                    }
                }

                foreach (var roleSkill in trackedRoleSkills)
                {
                    if (string.IsNullOrWhiteSpace(roleSkill))
                        continue;

                    if (text.Contains(roleSkill.ToLower()))
                    {
                        bool alreadyHasSkill =
                            allKnownSkills.Any(s => s.Equals(roleSkill, StringComparison.OrdinalIgnoreCase));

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
                    else if (!allKnownSkills.Any(s => s.Equals(roleSkill, StringComparison.OrdinalIgnoreCase)))
                    {
                        missingSkills.Add(roleSkill);
                    }
                }

                if (cv != null)
                {
                    if ((cv.StudyLevel == "Final Year" || cv.StudyLevel == "Graduate") &&
                        (text.Contains("junior") || text.Contains("graduate") || text.Contains("entry")))
                    {
                        score += 15;
                        reasons.Add("early-career match");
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
                else if (job.DistanceMiles <= 50 && job.DistanceMiles > 0)
                {
                    score += 5;
                    reasons.Add("within 50 miles");
                }

                job.MatchScore = Math.Clamp(score, 15, 100);

                job.MatchSummary = reasons.Any()
                    ? string.Join(", ", reasons.Distinct(StringComparer.OrdinalIgnoreCase).Take(4))
                    : "basic role/location match";

                job.MissingSkillsText = missingSkills.Any()
                    ? string.Join(", ", missingSkills.Distinct(StringComparer.OrdinalIgnoreCase).Take(5))
                    : "No major missing skills detected";
            }
        }

        [RelayCommand]
        private async Task OpenJobAsync(JobListing job)
        {
            if (job == null || string.IsNullOrWhiteSpace(job.ApplyUrl))
            {
                StatusText = "This job does not have a valid apply link.";
                return;
            }

            await Launcher.Default.OpenAsync(job.ApplyUrl);
        }
    }
}