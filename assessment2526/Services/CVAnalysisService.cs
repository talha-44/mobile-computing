using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using assessment2526.Models;

namespace assessment2526.Services
{
    public static class CVAnalysisService
    {
        public static CVAnalysisResult LastAnalysis { get; private set; }

        public static CVAnalysisResult AnalyseText(string text)
        {
            var result = new CVAnalysisResult();

            if (string.IsNullOrWhiteSpace(text))
            {
                LastAnalysis = result;
                return result;
            }

            string lower = text.ToLower();

            // Detect study level
            if (lower.Contains("final year"))
                result.StudyLevel = "Final Year";
            else if (lower.Contains("second year"))
                result.StudyLevel = "Second Year";
            else if (lower.Contains("first year"))
                result.StudyLevel = "First Year";
            else if (lower.Contains("graduate"))
                result.StudyLevel = "Graduate";

            // Detect degree subject
            if (lower.Contains("computer science"))
                result.DegreeSubject = "Computer Science";
            else if (lower.Contains("software engineering"))
                result.DegreeSubject = "Software Engineering";
            else if (lower.Contains("data science"))
                result.DegreeSubject = "Data Science";
            else if (lower.Contains("cyber security") || lower.Contains("cybersecurity"))
                result.DegreeSubject = "Cyber Security";

            // Detect location
            if (lower.Contains("manchester"))
                result.Location = "Manchester";
            else if (lower.Contains("london"))
                result.Location = "London";
            else if (lower.Contains("birmingham"))
                result.Location = "Birmingham";
            else if (lower.Contains("leeds"))
                result.Location = "Leeds";

            // Detect education summary
            if (lower.Contains("bsc") || lower.Contains("university") || lower.Contains("degree"))
            {
                result.EducationSummary = "Higher education details detected";
            }

            // Detect work experience
            if (lower.Contains("intern") || lower.Contains("placement") || lower.Contains("work experience") ||
                lower.Contains("cashier") || lower.Contains("retail") || lower.Contains("assistant"))
            {
                result.WorkExperienceSummary = "Work experience detected";
            }

            // Detect skills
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

            // Recommendations based on detected info
            BuildRecommendations(result);

            LastAnalysis = result;
            return result;
        }

        private static void AddSkillIfFound(string text, List<string> skills, string skillKeyword)
        {
            if (text.Contains(skillKeyword) && !skills.Any(s => s.Equals(skillKeyword, StringComparison.OrdinalIgnoreCase)))
            {
                skills.Add(skillKeyword);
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
                result.Recommendations.Add("Start learning Git and APIs.");
            }
            else if (result.StudyLevel == "First Year")
            {
                result.Recommendations.Add("Focus on programming fundamentals and problem solving.");
                result.Recommendations.Add("Learn version control and basic project structure.");
            }
            else if (result.StudyLevel == "Graduate")
            {
                result.Recommendations.Add("Focus on job applications, interview prep, and portfolio improvement.");
            }

            if (!result.Skills.Contains("git", StringComparer.OrdinalIgnoreCase))
            {
                result.Recommendations.Add("Learn Git and GitHub for version control.");
            }

            if (!result.Skills.Contains("sql", StringComparer.OrdinalIgnoreCase))
            {
                result.Recommendations.Add("Develop SQL and database skills.");
            }

            if (result.DegreeSubject == "Computer Science")
            {
                result.Recommendations.Add("Show practical CS skills through real-world projects.");
            }
        }
    }
}