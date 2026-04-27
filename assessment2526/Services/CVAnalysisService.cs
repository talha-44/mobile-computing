using assessment2526.Models;

namespace assessment2526.Services
{
    public static class CVAnalysisService
    {
        public static CVAnalysisResult? LastAnalysis { get; private set; }

        public static void ClearLastAnalysis()
        {
            LastAnalysis = null;
        }

        public static CVAnalysisResult AnalyseText(string text, string? targetRole = null)
        {
            var result = new CVAnalysisResult();

            if (string.IsNullOrWhiteSpace(text))
            {
                LastAnalysis = result;
                return result;
            }

            string lower = text.ToLower();

            DetectStudyLevel(lower, result);
            DetectDegreeSubject(lower, result);
            DetectLocation(lower, result);
            DetectEducation(lower, result);
            DetectWorkExperience(lower, result);
            DetectSkills(lower, result);
            DetectStrengths(result);
            DetectMissingSkills(result, targetRole);
            BuildRecommendations(result, targetRole);

            LastAnalysis = result;
            return result;
        }

        private static void DetectStudyLevel(string text, CVAnalysisResult result)
        {
            if (text.Contains("final year") || text.Contains("third year"))
                result.StudyLevel = "Final Year";
            else if (text.Contains("second year"))
                result.StudyLevel = "Second Year";
            else if (text.Contains("first year"))
                result.StudyLevel = "First Year";
            else if (text.Contains("graduate") || text.Contains("graduated"))
                result.StudyLevel = "Graduate";
        }

        private static void DetectDegreeSubject(string text, CVAnalysisResult result)
        {
            if (text.Contains("computer science"))
                result.DegreeSubject = "Computer Science";
            else if (text.Contains("software engineering"))
                result.DegreeSubject = "Software Engineering";
            else if (text.Contains("data science"))
                result.DegreeSubject = "Data Science";
            else if (text.Contains("artificial intelligence") || text.Contains("ai"))
                result.DegreeSubject = "Artificial Intelligence";
            else if (text.Contains("cyber security") || text.Contains("cybersecurity"))
                result.DegreeSubject = "Cyber Security";
        }

        private static void DetectLocation(string text, CVAnalysisResult result)
        {
            string[] cities =
            {
                "manchester", "london", "birmingham", "leeds", "liverpool",
                "sheffield", "bristol", "nottingham", "glasgow", "edinburgh",
                "coventry", "cardiff", "newcastle", "leicester", "preston"
            };

            foreach (var city in cities)
            {
                if (text.Contains(city))
                {
                    result.Location = CapitalizeWords(city);
                    return;
                }
            }
        }

        private static void DetectEducation(string text, CVAnalysisResult result)
        {
            if (text.Contains("bsc") || text.Contains("bachelor") || text.Contains("university") || text.Contains("degree"))
                result.EducationSummary = "Higher education details detected";

            if (text.Contains("master") || text.Contains("msc"))
                result.EducationSummary = "Postgraduate education detected";
        }

        private static void DetectWorkExperience(string text, CVAnalysisResult result)
        {
            var experienceKeywords = new[]
            {
                "intern", "internship", "placement", "work experience", "retail",
                "assistant", "cashier", "customer service", "developer",
                "freelance", "part-time", "volunteer", "project"
            };

            if (experienceKeywords.Any(text.Contains))
                result.WorkExperienceSummary = "Work experience or practical project experience detected";
        }

        private static void DetectSkills(string text, CVAnalysisResult result)
        {
            var skillKeywords = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["c#"] = "C#",
                [".net"] = "C#",
                [".net maui"] = "C#",
                ["java"] = "Java",
                ["python"] = "Python",
                ["sql"] = "SQL",
                ["git"] = "Git",
                ["github"] = "GitHub",
                ["html"] = "HTML",
                ["css"] = "CSS",
                ["javascript"] = "JavaScript",
                ["js"] = "JavaScript",
                ["api"] = "APIs",
                ["apis"] = "APIs",
                ["rest api"] = "APIs",
                ["database"] = "Databases",
                ["databases"] = "Databases",
                ["oop"] = "OOP",
                ["object oriented"] = "OOP",
                ["data structures"] = "Data Structures",
                ["azure"] = "Azure",
                ["aws"] = "AWS",
                ["docker"] = "Docker",
                ["linux"] = "Linux",
                ["react"] = "React",
                ["node"] = "Node.js",
                ["node.js"] = "Node.js",
                ["machine learning"] = "Machine Learning",
                ["deep learning"] = "Machine Learning",
                ["tensorflow"] = "Machine Learning",
                ["artificial intelligence"] = "AI",
                [" ai "] = "AI",
                ["cyber security"] = "Cyber Security",
                ["cybersecurity"] = "Cyber Security",
                ["cloud"] = "Cloud",
                ["excel"] = "Excel",
                ["networking"] = "Networking",
                ["ci/cd"] = "CI/CD"
            };

            foreach (var entry in skillKeywords)
            {
                if (text.Contains(entry.Key) &&
                    !result.Skills.Any(s => s.Equals(entry.Value, StringComparison.OrdinalIgnoreCase)))
                {
                    result.Skills.Add(entry.Value);
                }
            }
        }

        private static void DetectStrengths(CVAnalysisResult result)
        {
            if (result.Skills.Contains("C#") || result.Skills.Contains("Java") || result.Skills.Contains("Python"))
                result.Strengths.Add("Programming");

            if (result.Skills.Contains("HTML") || result.Skills.Contains("CSS") || result.Skills.Contains("JavaScript") || result.Skills.Contains("React"))
                result.Strengths.Add("Web Development");

            if (result.Skills.Contains("SQL") || result.Skills.Contains("Databases"))
                result.Strengths.Add("Database Skills");

            if (result.Skills.Contains("Git") || result.Skills.Contains("GitHub"))
                result.Strengths.Add("Version Control");

            if (result.Skills.Contains("Machine Learning") || result.Skills.Contains("AI"))
                result.Strengths.Add("AI / ML");

            if (result.Skills.Contains("Cloud") || result.Skills.Contains("AWS") || result.Skills.Contains("Azure"))
                result.Strengths.Add("Cloud Technologies");

            if (result.Skills.Contains("Cyber Security") || result.Skills.Contains("Linux") || result.Skills.Contains("Networking"))
                result.Strengths.Add("Security / Infrastructure");
        }

        private static void DetectMissingSkills(CVAnalysisResult result, string? targetRole)
        {
            if (string.IsNullOrWhiteSpace(targetRole))
                return;

            var requiredSkills = RoleSkillsService.GetRequiredSkills(targetRole);

            foreach (var requiredSkill in requiredSkills)
            {
                bool hasSkill = result.Skills.Any(s =>
                    s.Equals(requiredSkill, StringComparison.OrdinalIgnoreCase));

                if (!hasSkill && !result.MissingSkills.Contains(requiredSkill))
                    result.MissingSkills.Add(requiredSkill);
            }
        }

        private static void BuildRecommendations(CVAnalysisResult result, string? targetRole)
        {
            if (result.StudyLevel == "Final Year")
                result.Recommendations.Add("Focus on job applications, technical interview preparation, and strong portfolio projects.");
            else if (result.StudyLevel == "Second Year")
                result.Recommendations.Add("Focus on building projects and strengthening core technical skills.");
            else if (result.StudyLevel == "First Year")
                result.Recommendations.Add("Focus on programming fundamentals and beginner projects.");
            else if (result.StudyLevel == "Graduate")
                result.Recommendations.Add("Focus on targeted job applications, portfolio polish, and interview preparation.");

            if (result.Strengths.Any())
                result.Recommendations.Add($"Your strongest current area appears to be: {result.Strengths.First()}.");

            if (!string.IsNullOrWhiteSpace(targetRole) && result.MissingSkills.Any())
            {
                result.Recommendations.Add(
                    $"For your target role '{targetRole}', focus next on: {string.Join(", ", result.MissingSkills.Take(3))}.");
            }

            if (!result.Skills.Contains("Git"))
                result.Recommendations.Add("Learn Git and GitHub to improve collaboration and version control skills.");

            if (!result.Skills.Contains("APIs"))
                result.Recommendations.Add("Learn APIs and backend communication, as these are valuable in many software roles.");

            if (!result.Skills.Contains("SQL"))
                result.Recommendations.Add("Develop SQL and database skills to improve employability.");

            if (result.WorkExperienceSummary == "Not detected")
                result.Recommendations.Add("Consider gaining practical experience through projects, internships, or part-time technical work.");
        }

        private static string CapitalizeWords(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            return string.Join(" ",
                value.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                     .Select(w => char.ToUpper(w[0]) + w.Substring(1)));
        }
    }
}