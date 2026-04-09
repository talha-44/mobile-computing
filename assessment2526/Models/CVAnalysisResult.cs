namespace assessment2526.Models
{
    public class CVAnalysisResult
    {
        public string StudyLevel { get; set; } = "Unknown";
        public string DegreeSubject { get; set; } = "Unknown";
        public string Location { get; set; } = "Unknown";
        public string EducationSummary { get; set; } = "Not detected";
        public string WorkExperienceSummary { get; set; } = "Not detected";

        public List<string> Skills { get; set; } = new();
        public List<string> Strengths { get; set; } = new();
        public List<string> MissingSkills { get; set; } = new();
        public List<string> Recommendations { get; set; } = new();
    }
}