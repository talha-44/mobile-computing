using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assessment2526.Services;

public class RoleSkillsService
{
    public static List<string> GetRequiredSkills(string role)
    {
        return role switch
        {
            "Software Engineer" => new List<string>
            {
                "C#", "SQL", "Git", "REST APIs"
            },

            "Data Analyst" => new List<string>
            {
                "Python", "SQL", "Excel", "Data Visualisation"
            },

            "Cybersecurity" => new List<string>
            {
                "Networking", "Linux", "Security Fundamentals", "Python"
            },

            "AI/ML" => new List<string>
            {
                "Python", "Machine Learning", "Statistics", "Data Science"
            },

            "Product/PM" => new List<string>
            {
                "Agile", "Communication", "Roadmapping", "Stakeholder Management"
            },

            _ => new List<string>()
        };
    }
}

