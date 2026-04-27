namespace assessment2526.Services;

public static class RoleSkillsService
{
    public static List<string> GetRequiredSkills(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
            return new List<string>();

        return role switch
        {
            "Software Engineer" => new List<string>
            {
                "C#",
                "SQL",
                "Git",
                "GitHub",
                "APIs",
                "Data Structures",
                "OOP"
            },

            "Backend Engineer" => new List<string>
            {
                "C#",
                "SQL",
                "APIs",
                "Databases",
                "Git",
                "Docker",
                "Cloud"
            },

            "Frontend Engineer" => new List<string>
            {
                "HTML",
                "CSS",
                "JavaScript",
                "React",
                "Git",
                "GitHub",
                "APIs"
            },

            "Full Stack Developer" => new List<string>
            {
                "HTML",
                "CSS",
                "JavaScript",
                "React",
                "C#",
                "SQL",
                "APIs",
                "Git"
            },

            "Data Analyst" => new List<string>
            {
                "Python",
                "SQL",
                "Excel",
                "Data Visualisation",
                "Databases",
                "Problem Solving"
            },

            "Machine Learning Engineer" => new List<string>
            {
                "Python",
                "Machine Learning",
                "SQL",
                "Data Processing",
                "APIs",
                "Git"
            },

            "AI Engineer" => new List<string>
            {
                "Python",
                "AI",
                "Machine Learning",
                "Data Processing",
                "APIs",
                "Git",
                "Cloud"
            },

            "Cybersecurity Analyst" => new List<string>
            {
                "Networking",
                "Linux",
                "Cyber Security",
                "Security Tools",
                "Python",
                "Threat Analysis"
            },

            "Cloud Engineer" => new List<string>
            {
                "Cloud",
                "Azure",
                "AWS",
                "Linux",
                "Networking",
                "Docker",
                "DevOps"
            },

            "Mobile App Developer" => new List<string>
            {
                "C#",
                ".NET MAUI",
                "APIs",
                "Git",
                "Mobile UI",
                "Testing"
            },

            "DevOps Engineer" => new List<string>
            {
                "Git",
                "Linux",
                "Docker",
                "Cloud",
                "Azure",
                "AWS",
                "CI/CD"
            },

            _ => new List<string>
            {
                "Git",
                "GitHub",
                "Problem Solving",
                "Communication"
            }
        };
    }
}