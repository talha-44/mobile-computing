using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assessment2526.Services;

public static class LearningResourceService
{
    public static List<string> GetResources(string skill)
    {
        return skill switch
        {
            "C#" => new List<string>
            {
                "C# Fundamentals – Microsoft Learn",
                "C# Tutorial – freeCodeCamp YouTube",
                "C# Basics – Codecademy"
            },

            "SQL" => new List<string>
            {
                "SQL for Beginners – Khan Academy",
                "SQL Tutorial – W3Schools",
                "SQL Bootcamp – Udemy"
            },

            "Git" => new List<string>
            {
                "Git & GitHub Crash Course – YouTube",
                "Git Handbook – freeCodeCamp",
                "Git Tutorial – Atlassian"
            },

            "APIs" => new List<string>
            {
                "REST API Tutorial – YouTube",
                "API Design Guide – Postman",
                "Build APIs with .NET – Microsoft Learn"
            },

            _ => new List<string>()
        };
    }
}
