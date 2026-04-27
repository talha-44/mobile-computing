using System.Text;
using System.Text.Json;
using assessment2526.Models;

namespace assessment2526.Services
{
    public class JobSearchService
    {
        private readonly HttpClient _httpClient = new();

        private const string AppId = "840546f7";
        private const string AppKey = "e139d81e07fcb39998ce6a3865deaaed";
        private const string Country = "gb";

        public async Task<List<JobListing>> SearchJobsAsync(
            string role,
            string city,
            double userLatitude,
            double userLongitude,
            int resultsPerPage = 20,
            double maxDistanceMiles = 50)
        {
            if (string.IsNullOrWhiteSpace(role))
                throw new ArgumentException("Job role cannot be empty.");

            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City cannot be empty.");

            var what = Uri.EscapeDataString(role);
            var where = Uri.EscapeDataString(city);

            var url =
                $"https://api.adzuna.com/v1/api/jobs/{Country}/search/1" +
                $"?app_id={AppId}" +
                $"&app_key={AppKey}" +
                $"&what={what}" +
                $"&where={where}" +
                $"&results_per_page={resultsPerPage}" +
                $"&content-type=application/json";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var bytes = await response.Content.ReadAsByteArrayAsync();
            var json = Encoding.UTF8.GetString(bytes);

            var jobs = new List<JobListing>();

            using var doc = JsonDocument.Parse(json);

            if (!doc.RootElement.TryGetProperty("results", out var resultsElement))
                return jobs;

            bool hasUserCoordinates = userLatitude != 0 && userLongitude != 0;

            foreach (var item in resultsElement.EnumerateArray())
            {
                string title = item.TryGetProperty("title", out var titleEl)
                    ? titleEl.GetString() ?? ""
                    : "";

                string description = item.TryGetProperty("description", out var descEl)
                    ? descEl.GetString() ?? ""
                    : "";

                string applyUrl = item.TryGetProperty("redirect_url", out var urlEl)
                    ? urlEl.GetString() ?? ""
                    : "";

                string company = "Unknown company";
                string location = city;

                if (item.TryGetProperty("company", out var companyEl) &&
                    companyEl.TryGetProperty("display_name", out var companyNameEl))
                {
                    company = companyNameEl.GetString() ?? "Unknown company";
                }

                if (item.TryGetProperty("location", out var locationEl) &&
                    locationEl.TryGetProperty("display_name", out var locationNameEl))
                {
                    location = locationNameEl.GetString() ?? city;
                }

                double latitude = item.TryGetProperty("latitude", out var latEl) &&
                                  latEl.ValueKind != JsonValueKind.Null
                    ? latEl.GetDouble()
                    : 0;

                double longitude = item.TryGetProperty("longitude", out var lonEl) &&
                                   lonEl.ValueKind != JsonValueKind.Null
                    ? lonEl.GetDouble()
                    : 0;

                decimal? minSalary = item.TryGetProperty("salary_min", out var minEl) &&
                                     minEl.ValueKind != JsonValueKind.Null
                    ? minEl.GetDecimal()
                    : null;

                decimal? maxSalary = item.TryGetProperty("salary_max", out var maxEl) &&
                                     maxEl.ValueKind != JsonValueKind.Null
                    ? maxEl.GetDecimal()
                    : null;

                string salary;

                if (minSalary.HasValue && maxSalary.HasValue)
                    salary = $"£{minSalary.Value:N0} - £{maxSalary.Value:N0}";
                else if (minSalary.HasValue)
                    salary = $"From £{minSalary.Value:N0}";
                else if (maxSalary.HasValue)
                    salary = $"Up to £{maxSalary.Value:N0}";
                else
                    salary = "Salary not listed";

                double distanceMiles = 0;

                if (hasUserCoordinates && latitude != 0 && longitude != 0)
                {
                    distanceMiles = CalculateDistanceMiles(userLatitude, userLongitude, latitude, longitude);
                }

                jobs.Add(new JobListing
                {
                    Title = title,
                    Company = company,
                    Location = location,
                    Salary = salary,
                    Description = string.IsNullOrWhiteSpace(description)
                        ? "No description available."
                        : description,
                    ApplyUrl = applyUrl,
                    Latitude = latitude,
                    Longitude = longitude,
                    DistanceMiles = distanceMiles
                });
            }

            if (hasUserCoordinates)
            {
                return jobs
                    .Where(j => j.DistanceMiles > 0 && j.DistanceMiles <= maxDistanceMiles)
                    .OrderBy(j => j.DistanceMiles)
                    .ToList();
            }

            return jobs
                .OrderBy(j => j.Title)
                .ToList();
        }

        private double CalculateDistanceMiles(double lat1, double lon1, double lat2, double lon2)
        {
            const double earthRadiusMiles = 3958.8;

            double dLat = DegreesToRadians(lat2 - lat1);
            double dLon = DegreesToRadians(lon2 - lon1);

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return earthRadiusMiles * c;
        }

        private double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }
    }
}