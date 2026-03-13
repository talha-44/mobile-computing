namespace assessment2526.Services;

public static class RoleSkillsService
{
    public static List<string> GetRequiredSkills(string role)
    {
        return role switch
        {
            "Software Engineer" => new List<string>
            {
                "C#",
                "SQL",
                "Git",
                "APIs",
                "Data Structures"
            },

            "Data Analyst" => new List<string>
            {
                "Python",
                "SQL",
                "Excel",
                "Data Visualisation"
            },

            "AI Engineer" => new List<string>
            {
                "Python",
                "Machine Learning",
                "Deep Learning",
                "TensorFlow",
                "Data Processing"
            },

            "Cybersecurity Analyst" => new List<string>
            {
                "Networking",
                "Linux",
                "Security Tools",
                "Python",
                "Threat Analysis"
            },

            _ => new List<string>()
        };
    }
}