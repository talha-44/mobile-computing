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
                        Description = "A beginner-friendly Microsoft Learn path covering core C# syntax and fundamentals."
                    },
                    new LearningResourceItem
                    {
                        Title = "C# interactive tutorials",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/tutorials/",
                        Description = "Hands-on interactive C# tutorials you can work through step by step."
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
                        Description = "A short beginner module explaining version control and Git basics."
                    },
                    new LearningResourceItem
                    {
                        Title = "Git and GitHub fundamentals",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/contribute/content/git-github-fundamentals",
                        Description = "A practical guide to Git and GitHub workflows."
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
                        Description = "A beginner module covering repositories, branches, commits, and pull requests."
                    },
                    new LearningResourceItem
                    {
                        Title = "GitHub training",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/training/github/",
                        Description = "Official GitHub learning paths and foundational training."
                    }
                },

                ["SQL"] = new()
                {
                    new LearningResourceItem
                    {
                        Title = "SQL Handbook",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/a-beginners-guide-to-sql/",
                        Description = "A beginner-friendly SQL handbook with practical examples."
                    },
                    new LearningResourceItem
                    {
                        Title = "SQL and Databases Full Course",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/sql-and-databases-full-course/",
                        Description = "A full beginner course covering database concepts and SQL."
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
                        Description = "A beginner guide to understanding APIs and RESTful APIs."
                    },
                    new LearningResourceItem
                    {
                        Title = "How to Use REST APIs",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/how-to-use-rest-api/",
                        Description = "A clear beginner introduction to how REST APIs work."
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
                        Description = "An introduction and learning resource guide for data structures and algorithms."
                    },
                    new LearningResourceItem
                    {
                        Title = "Intro to Stacks",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/intro-to-stacks-data-structure-and-algorithm-tutorial/",
                        Description = "A focused tutorial on one key data structure with examples."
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

        public static List<string> GetSupportedSkills()
        {
            return _resourceMap.Keys.OrderBy(x => x).ToList();
        }
    }
}