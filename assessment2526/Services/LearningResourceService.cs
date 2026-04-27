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
                    },
                    new LearningResourceItem
                    {
                        Title = "C# Full Course",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/learn-c-sharp-full-course/",
                        Description = "A practical full-course style resource for learning C#."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "Java for Beginners",
                        Provider = "Oracle",
                        Level = "Beginner",
                        Url = "https://dev.java/learn/",
                        Description = "Official Java learning resources for beginners."
                    },
                    new LearningResourceItem
                    {
                        Title = "Java OOP Tutorial",
                        Provider = "W3Schools",
                        Level = "Beginner",
                        Url = "https://www.w3schools.com/java/java_oop.asp",
                        Description = "A simple explanation of object-oriented programming in Java."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "Python Tutorial",
                        Provider = "W3Schools",
                        Level = "Beginner",
                        Url = "https://www.w3schools.com/python/",
                        Description = "A simple Python tutorial with examples."
                    },
                    new LearningResourceItem
                    {
                        Title = "Python Basics",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/training/paths/beginner-python/",
                        Description = "A structured beginner path for Python fundamentals."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "SQL Tutorial",
                        Provider = "W3Schools",
                        Level = "Beginner",
                        Url = "https://www.w3schools.com/sql/",
                        Description = "An easy SQL tutorial with practical examples."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "Git and GitHub fundamentals",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/contribute/content/git-github-fundamentals",
                        Description = "A practical guide to Git and GitHub workflow."
                    },
                    new LearningResourceItem
                    {
                        Title = "Git Tutorial",
                        Provider = "Atlassian",
                        Level = "Beginner",
                        Url = "https://www.atlassian.com/git/tutorials/what-is-version-control",
                        Description = "A beginner-friendly introduction to Git and version control."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "GitHub Skills",
                        Provider = "GitHub",
                        Level = "Beginner",
                        Url = "https://skills.github.com/",
                        Description = "Interactive GitHub learning exercises."
                    },
                    new LearningResourceItem
                    {
                        Title = "GitHub for Beginners",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/learn-the-basics-of-git-in-under-10-minutes-da548267cc91/",
                        Description = "A simple beginner-friendly introduction to GitHub workflow."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "HTML Tutorial",
                        Provider = "W3Schools",
                        Level = "Beginner",
                        Url = "https://www.w3schools.com/html/",
                        Description = "A beginner-friendly HTML reference with examples."
                    },
                    new LearningResourceItem
                    {
                        Title = "Introduction to HTML",
                        Provider = "MDN",
                        Level = "Beginner",
                        Url = "https://developer.mozilla.org/en-US/docs/Learn/HTML/Introduction_to_HTML",
                        Description = "A structured beginner introduction to HTML."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "CSS Tutorial",
                        Provider = "W3Schools",
                        Level = "Beginner",
                        Url = "https://www.w3schools.com/css/",
                        Description = "An easy CSS tutorial with practical examples."
                    },
                    new LearningResourceItem
                    {
                        Title = "CSS First Steps",
                        Provider = "MDN",
                        Level = "Beginner",
                        Url = "https://developer.mozilla.org/en-US/docs/Learn/CSS/First_steps",
                        Description = "A structured beginner introduction to CSS."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "JavaScript Tutorial",
                        Provider = "W3Schools",
                        Level = "Beginner",
                        Url = "https://www.w3schools.com/js/",
                        Description = "A simple JavaScript tutorial with examples."
                    },
                    new LearningResourceItem
                    {
                        Title = "JavaScript Full Course",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/learn-javascript-full-course/",
                        Description = "A full-course style JavaScript learning resource."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "Working with Web APIs",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/training/modules/intro-to-azure-fundamentals/",
                        Description = "A Microsoft learning resource relevant to web services and APIs."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "What is a Database?",
                        Provider = "Oracle",
                        Level = "Beginner",
                        Url = "https://www.oracle.com/database/what-is-database/",
                        Description = "A clear overview of what databases are and why they matter."
                    },
                    new LearningResourceItem
                    {
                        Title = "Relational Databases Explained",
                        Provider = "IBM",
                        Level = "Beginner",
                        Url = "https://www.ibm.com/topics/relational-databases",
                        Description = "An explanation of relational databases and their structure."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "OOP in C#",
                        Provider = "Microsoft Learn",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/",
                        Description = "An introduction to object-oriented programming in C#."
                    },
                    new LearningResourceItem
                    {
                        Title = "Java OOP Tutorial",
                        Provider = "W3Schools",
                        Level = "Beginner",
                        Url = "https://www.w3schools.com/java/java_oop.asp",
                        Description = "A simple explanation of OOP in Java."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "Data Structures Tutorial",
                        Provider = "GeeksforGeeks",
                        Level = "Beginner",
                        Url = "https://www.geeksforgeeks.org/data-structures/",
                        Description = "A structured guide to core data structures."
                    },
                    new LearningResourceItem
                    {
                        Title = "Intro to Stacks and Queues",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/intro-to-stacks-data-structure-and-algorithm-tutorial/",
                        Description = "A focused tutorial on important data structures."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "React Official Docs",
                        Provider = "React",
                        Level = "Beginner",
                        Url = "https://react.dev/learn",
                        Description = "The official React learning guide."
                    },
                    new LearningResourceItem
                    {
                        Title = "React Tutorial",
                        Provider = "W3Schools",
                        Level = "Beginner",
                        Url = "https://www.w3schools.com/react/",
                        Description = "A simple React tutorial with examples."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "Node.js Getting Started",
                        Provider = "Node.js",
                        Level = "Beginner",
                        Url = "https://nodejs.org/en/learn/getting-started/introduction-to-nodejs",
                        Description = "Official getting-started content for Node.js."
                    },
                    new LearningResourceItem
                    {
                        Title = "Node.js Tutorial",
                        Provider = "W3Schools",
                        Level = "Beginner",
                        Url = "https://www.w3schools.com/nodejs/",
                        Description = "A simple Node.js tutorial with examples."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "Docker Overview",
                        Provider = "Docker",
                        Level = "Beginner",
                        Url = "https://docs.docker.com/get-started/docker-overview/",
                        Description = "Official Docker overview and beginner guidance."
                    },
                    new LearningResourceItem
                    {
                        Title = "Docker Tutorial",
                        Provider = "GeeksforGeeks",
                        Level = "Beginner",
                        Url = "https://www.geeksforgeeks.org/docker-tutorial/",
                        Description = "A structured Docker tutorial for beginners."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "Azure Documentation",
                        Provider = "Microsoft",
                        Level = "Beginner",
                        Url = "https://learn.microsoft.com/en-us/azure/",
                        Description = "Official Azure learning and documentation portal."
                    },
                    new LearningResourceItem
                    {
                        Title = "Azure for Beginners",
                        Provider = "Microsoft Learn TV",
                        Level = "Beginner",
                        Url = "https://www.youtube.com/playlist?list=PLLasX02E8BPBKgXP4oflOL29TtqTzwhxR",
                        Description = "A video-based Azure for Beginners series."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "AWS Getting Started",
                        Provider = "AWS",
                        Level = "Beginner",
                        Url = "https://aws.amazon.com/getting-started/",
                        Description = "Official AWS getting started learning resources."
                    },
                    new LearningResourceItem
                    {
                        Title = "AWS Tutorial",
                        Provider = "GeeksforGeeks",
                        Level = "Beginner",
                        Url = "https://www.geeksforgeeks.org/aws-tutorial/",
                        Description = "A beginner-friendly AWS tutorial."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "Linux Journey",
                        Provider = "Linux Journey",
                        Level = "Beginner",
                        Url = "https://linuxjourney.com/",
                        Description = "A simple, beginner-friendly Linux learning site."
                    },
                    new LearningResourceItem
                    {
                        Title = "Linux Tutorial",
                        Provider = "W3Schools",
                        Level = "Beginner",
                        Url = "https://www.w3schools.com/linux/",
                        Description = "An easy Linux introduction."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "Machine Learning Basics",
                        Provider = "Google",
                        Level = "Beginner",
                        Url = "https://developers.google.com/machine-learning/crash-course",
                        Description = "Google’s beginner machine learning crash course."
                    },
                    new LearningResourceItem
                    {
                        Title = "ML Course",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/machine-learning-with-python-and-scikit-learn-full-course/",
                        Description = "A practical beginner-focused ML course."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "AI for Beginners",
                        Provider = "Microsoft",
                        Level = "Beginner",
                        Url = "https://github.com/microsoft/AI-For-Beginners",
                        Description = "A structured beginner AI curriculum."
                    },
                    new LearningResourceItem
                    {
                        Title = "Introduction to AI",
                        Provider = "IBM",
                        Level = "Beginner",
                        Url = "https://www.ibm.com/topics/artificial-intelligence",
                        Description = "A simple overview of AI concepts and use cases."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "Cybersecurity Course",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/what-is-cyber-security/",
                        Description = "A beginner-friendly cybersecurity introduction."
                    },
                    new LearningResourceItem
                    {
                        Title = "Cyber Security Basics",
                        Provider = "Cisco",
                        Level = "Beginner",
                        Url = "https://skillsforall.com/course/introduction-to-cybersecurity",
                        Description = "A beginner course on cybersecurity basics."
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
                    },
                    new LearningResourceItem
                    {
                        Title = "Cloud Computing Basics",
                        Provider = "IBM",
                        Level = "Beginner",
                        Url = "https://www.ibm.com/topics/cloud-computing",
                        Description = "A simple introduction to cloud computing."
                    },
                    new LearningResourceItem
                    {
                        Title = "Cloud Computing Full Course",
                        Provider = "freeCodeCamp",
                        Level = "Beginner",
                        Url = "https://www.freecodecamp.org/news/cloud-computing-course/",
                        Description = "A broader learning resource for cloud fundamentals."
                    }
                }
            };

        public static List<LearningResourceItem> GetResourcesForSkill(string skillName)
        {
            if (string.IsNullOrWhiteSpace(skillName))
                return new List<LearningResourceItem>();

            string normalisedSkill = NormaliseSkillName(skillName);

            return _resourceMap.TryGetValue(normalisedSkill, out var resources)
                ? resources
                : BuildGenericResources(normalisedSkill);
        }

        public static List<LearningResourceItem> GetResourcesForSkillAndConfidence(string skillName, int confidenceLevel)
        {
            if (string.IsNullOrWhiteSpace(skillName))
                return new List<LearningResourceItem>();

            string normalisedSkill = NormaliseSkillName(skillName);
            var allResources = GetResourcesForSkill(normalisedSkill);

            if (confidenceLevel <= 2)
            {
                return BuildLevelResources(
                    normalisedSkill,
                    "Beginner",
                    "Build the foundations",
                    allResources.Take(2).ToList());
            }

            if (confidenceLevel == 3)
            {
                return BuildLevelResources(
                    normalisedSkill,
                    "Intermediate",
                    "Practise with projects and applied examples",
                    allResources.Take(1).ToList());
            }

            return BuildLevelResources(
                normalisedSkill,
                "Advanced",
                "Polish your skill for portfolio, interviews, and job readiness",
                allResources.Take(1).ToList());
        }

        private static string NormaliseSkillName(string skillName)
        {
            return skillName.Trim() switch
            {
                ".NET MAUI" => "C#",
                "Mobile UI" => "C#",
                "Testing" => "C#",
                "Excel" => "Data Analyst",
                "Data Visualisation" => "Data Analyst",
                "Data Processing" => "Machine Learning",
                "Deep Learning" => "Machine Learning",
                "TensorFlow" => "Machine Learning",
                "Networking" => "Cyber Security",
                "Security Tools" => "Cyber Security",
                "Threat Analysis" => "Cyber Security",
                "CI/CD" => "DevOps",
                "DevOps" => "Cloud",
                "Communication" => "GitHub",
                "Problem Solving" => "Data Structures",
                _ => skillName.Trim()
            };
        }

        private static List<LearningResourceItem> BuildLevelResources(
            string skillName,
            string level,
            string purpose,
            List<LearningResourceItem> baseResources)
        {
            var resources = new List<LearningResourceItem>();

            resources.Add(new LearningResourceItem
            {
                Title = $"{skillName} - {level} learning path",
                Provider = "Career Coach Recommendation",
                Level = level,
                Url = baseResources.FirstOrDefault()?.Url ?? "https://www.freecodecamp.org/news/",
                Description = $"{purpose}. This recommendation is selected based on your confidence level."
            });

            resources.AddRange(baseResources);

            resources.Add(new LearningResourceItem
            {
                Title = $"{skillName} practice task",
                Provider = "Career Coach Project",
                Level = level == "Beginner" ? "Foundation Project" : "Project",
                Url = "https://www.freecodecamp.org/news/",
                Description = level switch
                {
                    "Beginner" => $"Create a small beginner exercise using {skillName} to build confidence.",
                    "Intermediate" => $"Build a portfolio-style mini project using {skillName}.",
                    _ => $"Polish an advanced portfolio project and prepare interview explanations for {skillName}."
                }
            });

            return resources
                .Where(r => !string.IsNullOrWhiteSpace(r.Title))
                .Take(3)
                .ToList();
        }

        private static List<LearningResourceItem> BuildGenericResources(string skillName)
        {
            return new List<LearningResourceItem>
            {
                new LearningResourceItem
                {
                    Title = $"Learn {skillName}",
                    Provider = "freeCodeCamp",
                    Level = "Beginner",
                    Url = "https://www.freecodecamp.org/news/",
                    Description = $"Start with a general learning resource and search for {skillName}-specific tutorials."
                },
                new LearningResourceItem
                {
                    Title = $"{skillName} project practice",
                    Provider = "Career Coach Project",
                    Level = "Project",
                    Url = "https://www.freecodecamp.org/news/",
                    Description = $"Apply {skillName} in a small project so you can add evidence to your portfolio."
                },
                new LearningResourceItem
                {
                    Title = $"{skillName} interview preparation",
                    Provider = "Career Coach Interview Prep",
                    Level = "Advanced",
                    Url = "https://www.freecodecamp.org/news/",
                    Description = $"Prepare examples explaining how you have used {skillName} in coursework or projects."
                }
            };
        }
    }
} 