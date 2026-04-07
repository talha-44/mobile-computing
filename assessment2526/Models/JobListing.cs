namespace assessment2526.Models
{
    public class JobListing
    {
        public string Title { get; set; } = "";
        public string Company { get; set; } = "";
        public string Location { get; set; } = "";
        public string Salary { get; set; } = "";
        public string Description { get; set; } = "";
        public string ApplyUrl { get; set; } = "";

        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double DistanceMiles { get; set; }

        public int MatchScore { get; set; }
        public string MatchSummary { get; set; } = "";

        public string MissingSkillsText { get; set; } = "";
    }
}