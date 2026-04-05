using assessment2526.Models;

namespace assessment2526.Services
{
    public static class CVAnalysisService
    {
        public static CVAnalysisResult LastAnalysis { get; private set; } = new CVAnalysisResult();

        public static CVAnalysisResult AnalyseText(string text)
        {
            var result = new CVAnalysisResult();

            if (string.IsNullOrWhiteSpace(text))
            {
                LastAnalysis = result;
                return result;
            }

            string lower = text.ToLower();

            if (lower.Contains("final year"))
                result.StudyLevel = "Final Year";
            else if (lower.Contains("second year"))
                result.StudyLevel = "Second Year";
            else if (lower.Contains("first year"))
                result.StudyLevel = "First Year";
            else if (lower.Contains("graduate"))
                result.StudyLevel = "Graduate";

            if (lower.Contains("computer science"))
                result.DegreeSubject = "Computer Science";
            else if (lower.Contains("software engineering"))
                result.DegreeSubject = "Software Engineering";
            else if (lower.Contains("data science"))
                result.DegreeSubject = "Data Science";
            else if (lower.Contains("cyber security") || lower.Contains("cybersecurity"))
                result.DegreeSubject = "Cyber Security";

            if (lower.Contains("manchester"))
                result.Location = "Manchester";
            else if (lower.Contains("london"))
                result.Location = "London";
            else if (lower.Contains("birmingham"))
                result.Location = "Birmingham";
            else if (lower.Contains("leeds"))
                result.Location = "Leeds";

            if (lower.Contains("university") || lower.Contains("degree") || lower.Contains("bsc"))
                result.EducationSummary = "Higher education details detected";

            if (lower.Contains("intern") ||
                lower.Contains("placement") ||
                lower.Contains("work experience") ||
                lower.Contains("retail") ||
                lower.Contains("assistant") ||
                lower.Contains("cashier") ||
                lower.Contains("customer service"))
            {
                result.WorkExperienceSummary = "Work experience detected";
            }

            AddSkillIfFound(lower, result.Skills, "c#");
            AddSkillIfFound(lower, result.Skills, "java");
            AddSkillIfFound(lower, result.Skills, "python");
            AddSkillIfFound(lower, result.Skills, "sql");
            AddSkillIfFound(lower, result.Skills, "git");
            AddSkillIfFound(lower, result.Skills, "github");
            AddSkillIfFound(lower, result.Skills, "html");
            AddSkillIfFound(lower, result.Skills, "css");
            AddSkillIfFound(lower, result.Skills, "javascript");
            AddSkillIfFound(lower, result.Skills, "apis");
            AddSkillIfFound(lower, result.Skills, "rest api");
            AddSkillIfFound(lower, result.Skills, "database");
            AddSkillIfFound(lower, result.Skills, "oop");
            AddSkillIfFound(lower, result.Skills, "data structures");

            BuildRecommendations(result);

            LastAnalysis = result;
            return result;
        }

        private static void AddSkillIfFound(string text, List<string> skills, string keyword)
        {
            if (text.Contains(keyword) &&
                !skills.Any(s => s.Equals(keyword, StringComparison.OrdinalIgnoreCase)))
            {
                skills.Add(keyword);
            }
        }

        private static void BuildRecommendations(CVAnalysisResult result)
        {
            if (result.StudyLevel == "Final Year")
            {
                result.Recommendations.Add("Focus on job applications and interview preparation.");
                result.Recommendations.Add("Build 2-3 strong portfolio projects.");
                result.Recommendations.Add("Improve GitHub profile and CV quality.");
            }
            else if (result.StudyLevel == "Second Year")
            {
                result.Recommendations.Add("Strengthen core programming and database skills.");
                result.Recommendations.Add("Build smaller portfolio projects.");
                result.Recommendations.Add("Prepare for placement opportunities.");
            }
            else if (result.StudyLevel == "First Year")
            {
                result.Recommendations.Add("Focus on programming fundamentals and problem solving.");
                result.Recommendations.Add("Learn Git and start beginner projects.");
            }
            else if (result.StudyLevel == "Graduate")
            {
                result.Recommendations.Add("Focus on targeted job applications and portfolio improvement.");
                result.Recommendations.Add("Practise interview questions and technical tests.");
            }

            if (!result.Skills.Contains("git", StringComparer.OrdinalIgnoreCase))
                result.Recommendations.Add("Learn Git and GitHub for version control.");

            if (!result.Skills.Contains("sql", StringComparer.OrdinalIgnoreCase))
                result.Recommendations.Add("Develop SQL and database skills.");

            if (!result.Skills.Contains("apis", StringComparer.OrdinalIgnoreCase) &&
                !result.Skills.Contains("rest api", StringComparer.OrdinalIgnoreCase))
                result.Recommendations.Add("Learn how to work with APIs.");

            if (result.DegreeSubject == "Computer Science")
                result.Recommendations.Add("Demonstrate practical CS skills through real-world projects.");
        }
    }
}