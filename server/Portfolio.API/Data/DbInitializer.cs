using Microsoft.EntityFrameworkCore;
using Portfolio.API.Models;

namespace Portfolio.API.Data;

public static class DbInitializer
{
    public static void Initialize(PortfolioDbContext context)
    {
        // Automatically ensure DB exists in SQL Server
        context.Database.EnsureCreated();

        // Ensure Educations table exists if adding to existing DB
        context.Database.ExecuteSqlRaw(@"
        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Educations')
        BEGIN
            CREATE TABLE [Educations] (
                [Id] int NOT NULL IDENTITY,
                [Institution] nvarchar(max) NOT NULL,
                [Degree] nvarchar(max) NOT NULL,
                [FieldOfStudy] nvarchar(max) NOT NULL,
                [Period] nvarchar(max) NOT NULL,
                [Grade] nvarchar(max) NOT NULL,
                [Skills] nvarchar(max) NOT NULL,
                [Order] int NOT NULL,
                CONSTRAINT [PK_Educations] PRIMARY KEY ([Id])
            );
        END
        ");

        if (!context.Experiences.Any() || context.Experiences.Any(e => e.Company.Contains("TheThiinker") || e.Period.Contains("Jan 2025")))
        {
            var oldExp = context.Experiences.ToList();
            if (oldExp.Any())
            {
                context.Experiences.RemoveRange(oldExp);
                context.SaveChanges();
            }
            var experiences = new List<Experience>
            {
                new Experience
                {
                    Role = "Junior Software Developer",
                    Company = "ThinkerSteps Technologies Pvt. Ltd.",
                    Location = "Nagpur, Maharashtra, India • On-site",
                    Period = "Jul 2026 - Present",
                    Description = "Developing and scaling enterprise Jewelry Management & ERP Systems with ASP.NET Core, C#, and SQL Server. Engineering multi-branch retail inventory, automated billing, and third-party e-commerce API integrations with Shopify, WooCommerce, and OLocker.",
                    Highlights = "Developing enterprise Jewelry Management & ERP Systems using ASP.NET Core and C#|Integrating third-party e-commerce APIs including Shopify, WooCommerce, and OLocker for catalog and order sync|Optimizing SQL Server stored procedures for live metal rate fluctuations, stock auditing, and EF Core mappings|Configuring and managing IIS Server deployments",
                    TechStack = "C#, ASP.NET Core, SQL Server, Entity Framework Core, REST APIs, Shopify API, WooCommerce, OLocker, Git, IIS Server",
                    Order = 1
                },
                new Experience
                {
                    Role = "Software Developer Trainee",
                    Company = "The Thiinker",
                    Location = "Nagpur, Maharashtra, India • On-site",
                    Period = "Jul 2025 - Jun 2026",
                    Description = "Worked on full-stack .NET web applications, database schema designs, and frontend integration using modern web standards and object-oriented programming.",
                    Highlights = "Engineered core backend modules using .NET Framework and ASP.NET Core|Implemented database migrations and relationship mappings with Entity Framework|Developed dynamic web UI interfaces using JavaScript, CSS3, and Bootstrap",
                    TechStack = "ASP.NET, .NET Core, SQL Server, Entity Framework, JavaScript, HTML5/CSS3, Bootstrap, IIS",
                    Order = 2
                },
                new Experience
                {
                    Role = "Software Developer Intern",
                    Company = "The Thiinker",
                    Location = "Nagpur, Maharashtra, India • On-site",
                    Period = "Dec 2024 - Jun 2025",
                    Description = "Developed enterprise ERP modules including Jewellery Management System (JMS) ERP and the Miniz Video Platform streaming APIs.",
                    Highlights = "Developed JMS ERP managing inventory, sales, purchases, stock tracking, invoicing, and financial reporting|Built high-performance .NET Core RESTful APIs for Miniz Video Platform upload, storage, and streaming",
                    TechStack = "C#, .NET Core, ASP.NET Core, Microsoft SQL Server, REST APIs, ERP Systems",
                    Order = 3
                },
                new Experience
                {
                    Role = ".NET Developer Intern",
                    Company = "Hesten Solution Pvt. Ltd.",
                    Location = "Nagpur, Maharashtra, India",
                    Period = "Apr 2024 - Oct 2024",
                    Description = "Engineered robust backend and frontend web modules with C#, ASP.NET Core, ASP.NET MVC, and Microsoft SQL Server.",
                    Highlights = "Built RESTful APIs with ASP.NET Core, reducing query execution time by 40% via SQL Server stored procedures|Engineered Product Review System with C#, ASP.NET MVC, SQL, and jQuery|Developed responsive product UI using HTML, CSS, and Bootstrap",
                    TechStack = "C#, ASP.NET Core, ASP.NET MVC, Microsoft SQL Server, Stored Procedures, Entity Framework, jQuery, Bootstrap",
                    Order = 4
                }
            };
            context.Experiences.AddRange(experiences);
        }

        if (!context.Educations.Any())
        {
            var educations = new List<Education>
            {
                new Education
                {
                    Institution = "Priyadarshini College of Engineering, RTMNU Nagpur",
                    Degree = "Bachelor of Technology (B.Tech)",
                    FieldOfStudy = "Electronics and Telecommunication Engineering",
                    Period = "Jul 2021 - Jun 2024",
                    Grade = "Grade: A",
                    Skills = "C#, ASP.NET Core, Relational Databases, Algorithms, Software Engineering",
                    Order = 1
                },
                new Education
                {
                    Institution = "NIT Polytechnic, Nagpur",
                    Degree = "Polytechnic Diploma",
                    FieldOfStudy = "Electronics and Telecommunication Engineering",
                    Period = "Jul 2019 - May 2021",
                    Grade = "Grade: A+",
                    Skills = "Programming Fundamentals, Electronics, Web Development",
                    Order = 2
                },
                new Education
                {
                    Institution = "Balaji Junior College, Butibori, Nagpur",
                    Degree = "Higher Secondary Certificate (HSC - 12th)",
                    FieldOfStudy = "Science & Mathematics",
                    Period = "Jun 2017 - May 2019",
                    Grade = "Completed",
                    Skills = "Mathematics, Physics, Chemistry, Computer Science",
                    Order = 3
                }
            };
            context.Educations.AddRange(educations);
        }

        // Re-seed Projects if placeholder projects exist or if table is empty
        if (!context.Projects.Any() || context.Projects.Any(p => p.Title.Contains("ApexCommerce") || p.Title.Contains("QuantumPulse")))
        {
            var oldProjects = context.Projects.ToList();
            if (oldProjects.Any())
            {
                context.Projects.RemoveRange(oldProjects);
                context.SaveChanges();
            }

            var projects = new List<Project>
            {
                new Project
                {
                    Title = ".NET Core Enterprise Web API",
                    Tagline = "High-Performance RESTful Backend Engine with C# & SQL Server",
                    Description = "Scalable backend RESTful Web API built with C#, ASP.NET Core, and Entity Framework Core. Features repository architecture, secure CRUD endpoints, MS SQL Server relational database integration, and Swagger documentation.",
                    Category = ".NET Core / Backend",
                    TechStack = "C#, ASP.NET Core, Entity Framework Core, SQL Server, RESTful APIs, Swagger",
                    ArchitectureNotes = "Clean Architecture design with Repository Pattern, dependency injection, and optimized EF Core query mappings.",
                    LiveUrl = "https://github.com/NitinPim/Project.NetCoreWebApi",
                    GithubUrl = "https://github.com/NitinPim/Project.NetCoreWebApi",
                    ImageUrl = "assets/projects/project1.png",
                    DisplayOrder = 1,
                    IsFeatured = true
                },
                new Project
                {
                    Title = "JobBoard Career & Recruitment Portal",
                    Tagline = "Responsive Job Search, Filtering & Application Platform",
                    Description = "Dynamic employment portal that empowers job seekers to search, filter openings by technology/location, examine role criteria, and apply seamlessly with modern responsive interface design.",
                    Category = "Web Application",
                    TechStack = "JavaScript, HTML5, CSS3, Responsive Design, Git",
                    ArchitectureNotes = "Modular front-end architecture, mobile-first responsive layout, and cross-browser optimized DOM interactions.",
                    LiveUrl = "https://nitinpim.github.io/JobBoard.github.io/",
                    GithubUrl = "https://github.com/NitinPim/JobBoard.github.io",
                    ImageUrl = "assets/projects/project2.png",
                    DisplayOrder = 2,
                    IsFeatured = true
                },
                new Project
                {
                    Title = "Online Quiz Maker & Evaluator",
                    Tagline = "Interactive Educational Assessment & Dynamic Scoring System",
                    Description = "Interactive web application featuring custom quiz generation, timed question navigation, automatic score computation, and real-time result analysis.",
                    Category = "Interactive Web App",
                    TechStack = "JavaScript, HTML5, CSS3, DOM Manipulation, LocalStorage",
                    ArchitectureNotes = "Stateful quiz evaluation engine with dynamic timer countdown, client-side score tracking, and instant answer verification.",
                    LiveUrl = "https://nitinpim.github.io/OnlineQuizMaker.github.io/",
                    GithubUrl = "https://github.com/NitinPim/OnlineQuizMaker.github.io",
                    ImageUrl = "assets/projects/project4.png",
                    DisplayOrder = 4,
                    IsFeatured = true
                },
                new Project
                {
                    Title = "Food Express & Pizza Delivery",
                    Tagline = "Interactive Online Food Ordering & Cart Management Portal",
                    Description = "Responsive food delivery web application featuring category browsing, dynamic shopping cart calculation, customizable toppings, and order summary checkout.",
                    Category = "Web Application",
                    TechStack = "JavaScript, HTML5, CSS3, Cart State Engine",
                    ArchitectureNotes = "Reactive cart state handling, dynamic pricing calculation, and clean UX feedback loops.",
                    LiveUrl = "https://nitinpim.github.io/PizzaDeliveryWebsite.github.io/",
                    GithubUrl = "https://github.com/NitinPim/PizzaDeliveryWebsite.github.io",
                    ImageUrl = "assets/projects/project1.png",
                    DisplayOrder = 5,
                    IsFeatured = false
                }
            };
            context.Projects.AddRange(projects);
        }

        if (!context.Testimonials.Any())
        {
            var testimonials = new List<Testimonial>
            {
                new Testimonial
                {
                    Author = "Engineering Lead",
                    Role = "Technical Lead",
                    Company = "ThinkerSteps Technologies",
                    Content = "Nitin is a highly motivated .NET engineer with deep grasp of ASP.NET Core, Entity Framework, and SQL Server. His clean code standards and rapid problem-solving skills consistently stand out.",
                    Rating = 5,
                    AvatarInitials = "TT"
                },
                new Testimonial
                {
                    Author = "Senior Architect",
                    Role = "Lead Developer",
                    Company = "TheThiinker",
                    Content = "During his tenure, Nitin showed tremendous growth in building scalable REST APIs and full-stack web solutions. A dependable developer who delivers high-quality software.",
                    Rating = 5,
                    AvatarInitials = "TH"
                },
                new Testimonial
                {
                    Author = "Project Manager",
                    Role = "Delivery Lead",
                    Company = "Technology Services",
                    Content = "Nitin's dedication to mastering .NET technologies, SQL performance optimization, and modern frontend development makes him an invaluable asset to any engineering team.",
                    Rating = 5,
                    AvatarInitials = "PM"
                }
            };
            context.Testimonials.AddRange(testimonials);
        }

        context.SaveChanges();
    }
}
