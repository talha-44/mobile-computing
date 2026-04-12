using assessment2526.Models;

namespace assessment2526.Services
{
    public static class LearningResourceService
    {
        private static readonly Dictionary<string, List<LearningResourceItem>> _resourceMap =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["C#"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Get started with C#",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/training/paths/get-started-c-sharp-part-1/",
                        Description = "A beginner-friendly path covering C# syntax and programming fundamentals."
                    },
                    new LearningResourceItem
                    {
                        Title = "C# interactive tutorials",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/tutorials/",
                        Description = "Hands-on interactive C# tutorials with guided exercises."
                    }
                },

                ["Java"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Java Programming Basics",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/learn-java-free-java-courses-for-beginners/",
                        Description = "A beginner-friendly Java learning guide with free courses."
                    }
                },

                ["Python"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Python for Beginners",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/learn-python-free-python-courses-for-beginners/",
                        Description = "A collection of beginner-friendly Python learning resources."
                    }
                },

                ["SQL"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Beginner SQL Handbook",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/a-beginners-guide-to-sql/",
                        Description = "A practical beginner guide to learning SQL."
                    },
                    new LearningResourceItem
                    {
                        Title = "SQL and Databases Full Course",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/sql-and-databases-full-course/",
                        Description = "A full beginner course covering SQL and database concepts."
                    }
                },

                ["Git"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Introduction to Git",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/training/modules/intro-to-git/",
                        Description = "A short beginner module introducing Git and version control."
                    }
                },

                ["GitHub"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Introduction to GitHub",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/training/modules/introduction-to-github/",
                        Description = "A beginner module covering GitHub basics and workflow."
                    }
                },

                ["HTML"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "HTML for Beginners",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/html-crash-course/",
                        Description = "A simple beginner guide to HTML structure and tags."
                    }
                },

                ["CSS"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "CSS Crash Course",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/learn-css/",
                        Description = "A beginner-friendly introduction to CSS styling and layout."
                    }
                },

                ["JavaScript"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "JavaScript Basics",
                        Provider = "MDN",
                        Level = "Beginner",
                        Url = "https://developer.mozilla.org/en-US/docs/Learn/JavaScript/First_steps",
                        Description = "An introductory JavaScript learning path from MDN."
                    }
                },

                ["APIs"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "APIs for Beginners",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/apis-for-beginners/",
                        Description = "A beginner guide to understanding APIs and REST APIs."
                    },
                    new LearningResourceItem
                    {
                        Title = "How to Use REST APIs",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/how-to-use-rest-api/",
                        Description = "A practical introduction to working with REST APIs."
                    }
                },

                ["Databases"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Database Concepts for Beginners",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/database-management-basics/",
                        Description = "A beginner introduction to core database concepts."
                    }
                },

                ["OOP"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Object-Oriented Programming Explained",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/object-oriented-programming-concepts-21bb035f7260/",
                        Description = "A beginner-friendly explanation of OOP concepts."
                    }
                },

                ["Data Structures"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Learn Data Structures and Algorithms",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/learn-data-structures-and-algorithms/",
                        Description = "An introduction to data structures and algorithms."
                    }
                },

                ["React"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "React Beginner Course",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/learn-react-course/",
                        Description = "A beginner-friendly React guide and project-based course."
                    }
                },

                ["Node.js"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Node.js Crash Course",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/nodejs-crash-course/",
                        Description = "A practical beginner introduction to Node.js."
                    }
                },

                ["Docker"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Docker for Beginners",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/the-docker-handbook/",
                        Description = "A beginner-friendly guide to Docker fundamentals."
                    }
                },

                ["Azure"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Azure Fundamentals",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/training/paths/microsoft-azure-fundamentals-describe-cloud-concepts/",
                        Description = "A beginner path covering Microsoft Azure and cloud concepts."
                    }
                },

                ["AWS"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "AWS Cloud Practitioner Essentials",
                        Provider = "AWS",
                        Level = "Beginner",
                        Url = "https://aws.amazon.com/training/digital/aws-cloud-practitioner-essentials/",
                        Description = "An introductory AWS course for cloud beginners."
                    }
                },

                ["Linux"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Linux for Beginners",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/linux-command-line-bash-tutorial/",
                        Description = "A beginner introduction to Linux commands and terminal usage."
                    }
                },

                ["Machine Learning"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Machine Learning for Beginners",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/training/paths/machine-learning-foundations-using-data-science/",
                        Description = "A beginner learning path for machine learning foundations."
                    }
                },

                ["AI"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Introduction to AI Concepts",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/training/paths/get-started-with-artificial-intelligence-on-azure/",
                        Description = "A beginner introduction to key AI concepts and applications."
                    }
                },

                ["Cyber Security"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Cybersecurity Fundamentals",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/training/paths/security-compliance-and-identity-fundamentals/",
                        Description = "An introductory path covering cybersecurity basics."
                    }
                },

                ["Cloud"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "Cloud Concepts",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/training/paths/microsoft-azure-fundamentals-describe-cloud-concepts/",
                        Description = "A beginner guide to cloud computing concepts."
                    }
                }
            };

        public static List<LearningResourceItem> GetResourcesForSkill(string skillName)
        {
            if (string.IsNullOrWhiteSpace(skillName))
                return new List<LearningResourceItem>();

            return _resourceMap.TryGetValue(skillName, out var resources)
                ? resources
                : new List<LearningResourceItem>();
        }
    }
}