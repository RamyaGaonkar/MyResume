using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyResume.Models;

namespace MyResume.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var model = new ResumeViewModel
        {
            FullName = "RAMYA ANIL GAONKAR",
            CurrentTitle = "Senior Principal software Engineer",
            ProfileSummary =
                "8+ years building and enhancing Windows-based applications (WPF/WinForms) with focus on performance, scalability, POS and engineering tools, leading small teams and owning production support.",

            Phone = "+91-9538181312",
            Email = "ramyagaonkar4@gmail.com",
            Location = "Bangalore, India",
            Languages = new List<string> { "English", "Hindi", "Kannada", "Konkani" },

            Hobbies = new List<string> { "Gardening", "Cooking", "Reading (Fiction)" },

            TechnicalSkills = new List<string>
                {
                    ".NET Core (6 & 8)", ".NET Framework (4.6+)", "C#", "WPF", "WinForms",
                    "ASP.NET", "C", "Java",
                    "XML", "HTML", "JavaScript", "jQuery", "CSS", "REST APIs",
                    "Shell", "PowerShell",
                    "MS SQL", "SQLite",
                    "Jira", "Azure",
                    "Azure DevOps", "Web Apps", "Key Vault", "App Insights",
                    "Git", "Bitbucket",
                    "GCP", "Firestore",
                    "Android", "Linux"
                },

            Awards = new List<AwardItem>
                {
                    new AwardItem { Title = "Emerging Leader", YearOrContext = "2024" },
                    new AwardItem { Title = "Customer Centric Operations Excellence", YearOrContext = "2024" },
                    new AwardItem { Title = "Above & Beyond", YearOrContext = "2022–2023" },
                    new AwardItem { Title = "Best Profit Margin Winner – REAVAMPMANIA", YearOrContext = "2016" },
                    new AwardItem { Title = "Student of the Year – Science", YearOrContext = "2011–2012" },
                    new AwardItem { Title = "Best Web Designer – AAVISHKAR", YearOrContext = "2017" }
                },

            Experience = new List<ExperienceItem>
                {
                    new ExperienceItem
                    {
                        Company = "Mouri Tech Pvt Ltd",
                        Role = "Senior Software Engineer II",
                        Start = "09/2025",
                        End = "Present",
                        Responsibilities = new List<string>
                        {
                            "Working on DeWALT Design Assist, a WPF-based design tool for concrete anchoring.",
                            "Developing core features like anchor selection, comparisons, design summary and reporting.",
                            "Using .NET, C#, WPF, SQLite, MVVM and Azure DevOps (CI/CD) with Git for scalability."
                        },
                        TechStack = new List<string> { ".NET", "C#", "WPF", "SQLite", "MVVM", "Azure DevOps", "Git", "DevExpress" }
                    },
                    new ExperienceItem
                    {
                        Company = "SmartQ – Bottle Lab Technologies Pvt Ltd",
                        Role = "Senior Software Engineer II",
                        Start = "07/2021",
                        End = "04/2025",
                        Responsibilities = new List<string>
                        {
                            "Led a 4‑member team building SmartQ POS for corporate cafeterias and retail stores.",
                            "Implemented ordering, refunds, taxation, discounts and upselling in a WPF POS system.",
                            "Integrated FreedomPay, Octopus and Pepper middleware for 30+ payment devices.",
                            "Refactored the POS using Clean Architecture and SOLID principles and revamped the UI/UX.",
                            "Redesigned configuration using JSON for easier feature toggling and rollout."
                        },
                        TechStack = new List<string> { ".NET Core", "C#", "WPF", "MS SQL", "MVVM", "REST APIs", "Azure DevOps", "Git" }
                    },
                    new ExperienceItem
                    {
                        Company = "Accord Global Technology Solutions Pvt Ltd",
                        Role = "Senior Software Engineer",
                        Start = "07/2017",
                        End = "07/2021",
                        Responsibilities = new List<string>
                        {
                            "Designed and developed Air‑Cloud Select desktop/web apps for HVAC/VRF system design.",
                            "Implemented MVVM‑based WPF UI, piping and wiring diagrams using Lassalle Add‑flow.",
                            "Improved performance via refactoring and reusable components for CAD features.",
                            "Built Way‑Guide Manager, a WPF situation tracker with mapping, geofencing and tracking.",
                            "Worked on Linux and Android board bring‑up on i.MX6 using Yocto, C and Java."
                        },
                        TechStack = new List<string>
                        {
                            "WPF", "WinForms", "ASP.NET", "MS SQL",
                            "MVVM", "REST APIs", "Lassalle Add‑flow",
                            "Linux", "Yocto", "Android", "C", "Java"
                        }
                    }
                },

            HighlightProjects = new List<ProjectItem>
                {
                    new ProjectItem
                    {
                        Name = "SmartQ POS",
                        ShortDescription = "WPF .NET Core POS platform for corporate cafeterias and retail.",
                        Highlights = new List<string>
                        {
                            "Led global rollout across US and APAC with integrated payment devices.",
                            "Introduced clean architecture and configuration‑driven features.",
                            "Improved UX with a revamped UI for cashiers and supervisors."
                        },
                        TechStack = new List<string> { ".NET Core", "WPF", "MS SQL", "MVVM", "REST APIs" }
                    },
                    new ProjectItem
                    {
                        Name = "Air‑Cloud Select",
                        ShortDescription = "HVAC/VRF system design suite (desktop and web).",
                        Highlights = new List<string>
                        {
                            "Designed MVVM framework and CAD‑style piping diagrams.",
                            "Optimized algorithms for tree layouts, improving response time."
                        },
                        TechStack = new List<string> { "WPF", "WinForms", "ASP.NET", "MS SQL", "Lassalle Add‑flow" }
                    },
                    new ProjectItem
                    {
                        Name = "Linux/Android on i.MX6",
                        ShortDescription = "Custom Linux and Android bring‑up on VAR‑SOM‑MX6 boards.",
                        Highlights = new List<string>
                        {
                            "Built and flashed images with kernel and U‑Boot using Yocto.",
                            "Enabled Bluetooth and Wi‑Fi file transfer on the custom hardware."
                        },
                        TechStack = new List<string> { "Yocto", "Linux", "Android 7.1", "C", "Java" }
                    }
                },

            Education = new List<EducationItem>
                {
                    new EducationItem
                    {
                        Institution = "KLS Vishwanath Rao Deshpande Institute of Technology, Haliyal",
                        Degree = "B.E. – Computer Science & Engineering",
                        Period = "2013 – 2017",
                        ScoreOrGrade = "73.5%"
                    },
                    new EducationItem
                    {
                        Institution = "KLES Arts and Science Pre‑University College, Ankola",
                        Degree = "Pre‑University – Science",
                        Period = "",
                        ScoreOrGrade = "76%"
                    },
                    new EducationItem
                    {
                        Institution = "KLES VK Girls High School, Ankola",
                        Degree = "SSLC",
                        Period = "",
                        ScoreOrGrade = "94.88%"
                    }
                }
        };

        return View(model);
    }
}

