using assessment2526.Models;

namespace assessment2526.Services
{
    public static class NearbyJobsMemoryService
    {
        public static string LastCity { get; private set; } = "";
        public static int LastResultCount { get; private set; }
        public static JobListing? ClosestJob { get; private set; }
        public static JobListing? BestMatchJob { get; private set; }

        public static void SaveSearch(string city, List<JobListing> jobs)
        {
            LastCity = city;
            LastResultCount = jobs.Count;
            ClosestJob = jobs.OrderBy(j => j.DistanceMiles).FirstOrDefault();
            BestMatchJob = jobs
                .OrderByDescending(j => j.MatchScore)
                .ThenBy(j => j.DistanceMiles)
                .FirstOrDefault();
        }

        public static void Clear()
        {
            LastCity = "";
            LastResultCount = 0;
            ClosestJob = null;
            BestMatchJob = null;
        }
    }
}