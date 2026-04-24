using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using assessment2526.Models;
using assessment2526.Services;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices;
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
                StatusText = "Getting your GPS location...";

                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                var location = await Geolocation.Default.GetLocationAsync(request);

                location ??= await Geolocation.Default.GetLastKnownLocationAsync();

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
                        "City could not be resolved. Enter a city manually.";
                    return;
                }

                CurrentCity = city;

                StatusText =
                    $"Detected location: {CurrentCity}\n" +
                    $"Latitude: {_currentLatitude:F5}, Longitude: {_currentLongitude:F5}";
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
                    $"Using smart role matches for: {TargetRole}";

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
                        // Continue with other role terms if one search fails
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
                        $"Try a broader role such as Software Developer, Data Analyst, or Graduate Developer.";
                    return;
                }

                StatusText =
                    $"Found {Jobs.Count} relevant jobs within 50 miles of {CurrentCity}.\n" +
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

        private List<string> BuildSearchTerms(string role)
        {
            var terms = new List<string>();
            string normalized = role.ToLower().Trim();

            normalized = normalized
                .Replace("graduate", "")
                .Replace("junior", "")
                .Replace("entry level", "")
                .Trim();

            if (normalized.Contains("ai engineer") || normalized.Contains("artificial intelligence"))
            {
                terms.AddRange(new[]
                {
                    "machine learning engineer",
                    "ai engineer",
                    "data scientist",
                    "python developer",
                    "graduate data scientist",
                    "graduate software engineer"
                });
            }
            else if (normalized.Contains("machine learning"))
            {
                terms.AddRange(new[]
                {
                    "machine learning engineer",
                    "data scientist",
                    "ai engineer",
                    "python developer",
                    "graduate data scientist"
                });
            }
            else if (normalized.Contains("software engineer"))
            {
                terms.AddRange(new[]
                {
                    "software engineer",
                    "software developer",
                    "graduate software engineer",
                    "junior developer",
                    "application developer"
                });
            }
            else if (normalized.Contains("backend"))
            {
                terms.AddRange(new[]
                {
                    "backend developer",
                    ".net developer",
                    "c# developer",
                    "api developer",
                    "software developer"
                });
            }
            else if (normalized.Contains("frontend"))
            {
                terms.AddRange(new[]
                {
                    "frontend developer",
                    "web developer",
                    "react developer",
                    "javascript developer",
                    "graduate frontend developer"
                });
            }
            else if (normalized.Contains("full stack"))
            {
                terms.AddRange(new[]
                {
                    "full stack developer",
                    "software developer",
                    "web developer",
                    "react developer",
                    ".net developer"
                });
            }
            else if (normalized.Contains("data analyst"))
            {
                terms.AddRange(new[]
                {
                    "data analyst",
                    "junior data analyst",
                    "graduate data analyst",
                    "business intelligence analyst",
                    "sql analyst"
                });
            }
            else if (normalized.Contains("cyber"))
            {
                terms.AddRange(new[]
                {
                    "cyber security analyst",
                    "security analyst",
                    "information security analyst",
                    "soc analyst",
                    "graduate cyber security"
                });
            }
            else if (normalized.Contains("cloud"))
            {
                terms.AddRange(new[]
                {
                    "cloud engineer",
                    "devops engineer",
                    "azure engineer",
                    "aws engineer",
                    "infrastructure engineer"
                });
            }
            else if (normalized.Contains("mobile"))
            {
                terms.AddRange(new[]
                {
                    "mobile developer",
                    "android developer",
                    "ios developer",
                    "app developer",
                    "software developer"
                });
            }
            else if (normalized.Contains("devops"))
            {
                terms.AddRange(new[]
                {
                    "devops engineer",
                    "cloud engineer",
                    "platform engineer",
                    "infrastructure engineer",
                    "graduate devops"
                });
            }
            else
            {
                terms.Add(role);
                terms.Add("graduate developer");
                terms.Add("junior developer");
                terms.Add("software developer");
            }

            terms.Add(role);
            terms.Add($"graduate {normalized}");
            terms.Add($"junior {normalized}");

            return terms
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(8)
                .ToList();
        }

        private List<JobListing> RemoveDuplicateJobs(List<JobListing> jobs)
        {
            return jobs
                .Where(j => !string.IsNullOrWhiteSpace(j.Title))
                .GroupBy(j =>
                    $"{j.Title.Trim().ToLower()}|{j.Company.Trim().ToLower()}|{j.Location.Trim().ToLower()}")
                .Select(g => g.First())
                .ToList();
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

            var roleAliases = BuildSearchTerms(TargetRole)
                .Select(t => t.ToLower())
                .ToList();

            foreach (var job in jobs)
            {
                int score = 0;
                var reasons = new List<string>();
                var missingSkills = new List<string>();

                var text = $"{job.Title} {job.Description}".ToLower();

                if (roleAliases.Any(alias => text.Contains(alias)))
                {
                    score += 25;
                    reasons.Add("role match");
                }
                else if (text.Contains("graduate") || text.Contains("junior") || text.Contains("developer") || text.Contains("engineer"))
                {
                    score += 12;
                    reasons.Add("related role");
                }

                foreach (var skill in detectedSkills)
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
                    else if (!detectedSkills.Any(s => s.Equals(roleSkill, StringComparison.OrdinalIgnoreCase)))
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
                else if (job.DistanceMiles <= 50 && job.DistanceMiles > 0)
                {
                    score += 5;
                    reasons.Add("within 50 miles");
                }

                score = Math.Clamp(score, 15, 100);

                job.MatchScore = score;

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