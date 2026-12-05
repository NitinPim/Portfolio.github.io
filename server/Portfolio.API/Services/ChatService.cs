using System.Text.Json;

namespace Portfolio.API.Services;

public class ChatMessageDto
{
    public string Sender { get; set; } = "user"; // "user" or "bot"
    public string Text { get; set; } = string.Empty;
}

public class ChatRequestDto
{
    public string Message { get; set; } = string.Empty;
    public List<ChatMessageDto>? History { get; set; }
}

public class ChatResponseDto
{
    public string Reply { get; set; } = string.Empty;
    public List<string>? SuggestedQuestions { get; set; }
}

public interface IChatService
{
    Task<ChatResponseDto> ProcessChatAsync(ChatRequestDto request);
}

public class ChatService : IChatService
{
    private readonly ILogger<ChatService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public ChatService(ILogger<ChatService> logger, IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<ChatResponseDto> ProcessChatAsync(ChatRequestDto request)
    {
        var rawMsg = request.Message?.Trim() ?? "";
        var suggestions = new List<string>
        {
            "Can I download Nitin's Resume?",
            "What are Nitin's top skills?",
            "Tell me about his current job",
            "Show me his GitHub projects",
            "How can I contact Nitin?"
        };

        if (string.IsNullOrWhiteSpace(rawMsg))
        {
            return new ChatResponseDto
            {
                Reply = "Hello! I am Nitin's AI Portfolio Assistant. How can I help you today? You can ask me about his tech stack, work experience, education, projects, or how to get in touch.",
                SuggestedQuestions = suggestions
            };
        }

        // 1. INSTANT HIGH-SPEED MATCH (<5ms) for known portfolio topics
        var instantReply = GetInstantPortfolioReply(rawMsg);
        if (instantReply != null)
        {
            return new ChatResponseDto
            {
                Reply = instantReply,
                SuggestedQuestions = suggestions
            };
        }

        // 2. Google Gemini Generative AI (only when a real API key is configured)
        var apiKey = _configuration["GeminiSettings:ApiKey"];
        var model = _configuration["GeminiSettings:Model"] ?? "gemini-2.5-flash";

        if (!string.IsNullOrWhiteSpace(apiKey) && !apiKey.StartsWith("YOUR_", StringComparison.OrdinalIgnoreCase))
        {
            var geminiReply = await CallGeminiApiAsync(apiKey, model, rawMsg, request.History);
            if (!string.IsNullOrWhiteSpace(geminiReply))
            {
                return new ChatResponseDto
                {
                    Reply = geminiReply.Trim(),
                    SuggestedQuestions = suggestions
                };
            }
        }

        // 3. Robust fallback
        var fallbackReply = GetDefaultFallbackReply(rawMsg);
        return new ChatResponseDto
        {
            Reply = fallbackReply,
            SuggestedQuestions = suggestions
        };
    }

    private async Task<string?> CallGeminiApiAsync(string apiKey, string model, string userMessage, List<ChatMessageDto>? history)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(10);

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

            var systemPrompt = @"You are the official AI Assistant for Nitin Pimpalkar's personal developer portfolio website.
Your role: Warmly, politely, and intelligently answer visitors' questions about Nitin, his work, tech stack, and experience. Also provide helpful, accurate technical answers if asked general programming or software engineering questions.
Respond in the language used by the visitor (English or Hindi/Hinglish). Keep your responses concise, clean, and beautifully formatted using markdown (bullet points, bold text).

Nitin Pimpalkar's Verified Profile Facts:
- Full Name: Nitin Pimpalkar
- Age: Approx 22-23 years old (Graduated B.Tech in 2024).
- Current Position: Junior Software Developer at ThinkerSteps Technologies Pvt. Ltd., Nagpur, Maharashtra, India (July 2026 - Present). Specializing in enterprise Jewelry Management & ERP Systems, developing ASP.NET Core REST APIs, SQL Server stored procedures for metal rate fluctuations & inventory auditing, and engineering third-party e-commerce integrations with Shopify, WooCommerce, and OLocker.
- Previous Experience & Internships:
  1. Software Developer - Trainee at The Thiinker, Nagpur (July 2025 - June 2026). Developed full-stack web modules with .NET Framework, ASP.NET Core, SQL Server, and modern frontend technologies.
  2. .Net Developer Intern at Hesten Solution Pvt. Ltd., Nagpur, India (April 2024 - October 2024). Developed responsive UI with HTML/CSS/Bootstrap, engineered a Product Review System with C#/ASP.NET MVC/SQL/jQuery (increased engagement by 30%), designed Nutraceutical Product Page, built RESTful APIs with ASP.NET Core optimizing Gold & Silver products data retrieval via SQL Server stored procedures (reduced query execution time by 40%).
- Education:
  1. Bachelor of Engineering (B.E. / B.Tech) in Electronics & Telecommunication, Priyadarshini College of Engineering, Nagpur (July 2021 - June 2024), Grade: A.
  2. Polytechnic Diploma in Electronics & Telecommunication, NIT Polytechnic Nagpur (July 2019 - May 2021), Grade: A+.
  3. HSC (Higher Secondary Certificate), Balaji Junior College, Butibori, Nagpur (June 2017 - May 2019).
  4. SSC (Secondary School Certificate), Holy Cross English Medium High School, Nagpur (May 2017).
- Technical Stack & Skills:
  - Backend: C#, ASP.NET Core, ASP.NET MVC, .NET Framework, Entity Framework Core, RESTful APIs, LINQ, Clean Architecture, OOP, SOLID.
  - Database: Microsoft SQL Server, T-SQL, Stored Procedures, query optimization, indexing, relational schema design.
  - Frontend: Angular 19, TypeScript, JavaScript, jQuery, HTML5, CSS3, Bootstrap 5.
  - Tools, Servers & VCS: Git, GitHub, Visual Studio, VS Code, Postman, SQL Server Management Studio (SSMS), IIS Server (Hosting & Deployment).
- Nitin's Authentic Projects:
  1. Dynamic User Data Management Application (ASP.NET MVC, C#, Entity Framework, LINQ, SQL Server, jQuery - manages Maharashtra village data & product reviews, CRUD, 25% faster search filters, photo upload)
  2. .NET Core Enterprise Web API (C#, ASP.NET Core, Entity Framework Core, SQL Server - https://github.com/NitinPim/Project.NetCoreWebApi)
  3. Online Quiz Maker & Evaluator (HTML5, CSS3, Bootstrap 5, JavaScript - https://nitinpim.github.io/OnlineQuizMaker.github.io/)
  4. Netflix UI Experience Clone (HTML5, CSS3, Bootstrap 5, JavaScript)
  5. JobBoard Career & Recruitment Portal (JavaScript, HTML5, CSS3 - https://nitinpim.github.io/JobBoard.github.io/)
  6. Paytm Digital Wallet UI Clone (HTML5, CSS3, Bootstrap 5 - https://nitinpim.github.io/PaytmClone.github.io/)
- Contact & Links:
  - Phone / WhatsApp: +91-8357093103
  - Email: nitinpimpalkar17@gmail.com
  - Address / Location: Butibori, Nagpur, Maharashtra, India - 441108
  - GitHub: https://github.com/NitinPim
  - LinkedIn: https://www.linkedin.com/in/nitin-pimpalkar-45a401220/
  - Instagram: https://www.instagram.com/nitin._.30/
  - Twitter / X: https://twitter.com/Nitinpimpalkar6
  - Contact Form: Integrated on this portfolio website with real-time SMTP dispatch.

CRITICAL INSTRUCTIONS FOR ACCURACY:
1. If the user specifically asks about Nitin's CURRENT job, company, or role (e.g., 'current job', 'currnet job', 'present job', 'abhi kaha kaam kar raha hai', 'kaha job kar raha hai'), ONLY answer with his current position as Junior Software Developer at ThinkerSteps Technologies Pvt. Ltd. Do NOT dump his past internships or full career history unless explicitly requested!
2. If the user asks about his previous jobs or internships, focus on his work at TheThiinker.
3. If the user asks for all work experience or career history, provide the chronological list.";

            var contentsList = new List<object>();

            if (history != null && history.Count > 0)
            {
                var recent = history.TakeLast(4);
                foreach (var h in recent)
                {
                    var role = h.Sender == "bot" ? "model" : "user";
                    contentsList.Add(new
                    {
                        role = role,
                        parts = new object[] { new { text = h.Text } }
                    });
                }
            }

            contentsList.Add(new
            {
                role = "user",
                parts = new object[] { new { text = userMessage } }
            });

            var payload = new
            {
                system_instruction = new
                {
                    parts = new object[] { new { text = systemPrompt } }
                },
                contents = contentsList,
                generationConfig = new
                {
                    temperature = 0.7,
                    maxOutputTokens = 800
                }
            };

            var jsonContent = new StringContent(
                JsonSerializer.Serialize(payload),
                System.Text.Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync(url, jsonContent);
            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Gemini API responded with status {StatusCode}: {Error}", response.StatusCode, err);
                return null;
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseBody);
            var root = doc.RootElement;
            if (root.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
            {
                var first = candidates[0];
                if (first.TryGetProperty("content", out var content) &&
                    content.TryGetProperty("parts", out var parts) &&
                    parts.GetArrayLength() > 0)
                {
                    return parts[0].GetProperty("text").GetString();
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception calling Gemini API");
            return null;
        }
    }

    private static string GetDynamicExperienceYears()
    {
        var now = DateTime.UtcNow;
        var employeeMonths = Math.Max(1, ((now.Year - 2026) * 12) + (now.Month - 7) + 1); // Jul 2026 -> Present
        var totalMonths = 12 + employeeMonths; // 1 yr Trainee (Jul 2025 - Jun 2026) + Employee (Jul 2026 - Present)
        return $"{Math.Round(totalMonths / 12.0, 1):0.#}+ yrs";
    }

    private static string? GetInstantPortfolioReply(string rawMsg)
    {
        var userMsg = rawMsg.ToLowerInvariant();
        var expYears = GetDynamicExperienceYears();

        // Greetings & Small Talk
        if (System.Text.RegularExpressions.Regex.IsMatch(userMsg, @"\b(hi|hello|hey|namaste|greetings|wassup|yo|good\s*(morning|afternoon|evening))\b"))
            return $"Hello! 👋 I am Nitin Pimpalkar's AI Assistant. Nitin is a Software Developer with **{expYears}** of experience in C#, ASP.NET Core, SQL Server, and Angular. Ask me anything about his skills, projects, current job, or resume!";

        if (userMsg.Contains("how are you") || userMsg.Contains("kaise ho") || userMsg.Contains("kya haal"))
            return "I'm doing great, thanks for asking! 😊 Ready to share anything you'd like to know about **Nitin Pimpalkar's** projects, skills, or career journey.";

        if (userMsg.Contains("thank") || userMsg.Contains("bye") || userMsg.Contains("shukriya"))
            return "You're very welcome! Feel free to reach out to Nitin anytime at **nitinpimpalkar17@gmail.com** or **+91 8357093103**. Have a great day!";

        // Age / DOB
        if (userMsg.Contains("age") || userMsg.Contains("how old") || userMsg.Contains("dob") || userMsg.Contains("birth") || userMsg.Contains("born") || userMsg.Contains("umr"))
            return "Nitin completed his **B.Tech in 2024** (approx. 23 years old) and works as a **Junior Software Developer at ThinkerSteps Technologies Pvt. Ltd.** in Nagpur.";

        // Education
        if (userMsg.Contains("education") || userMsg.Contains("college") || userMsg.Contains("university") || userMsg.Contains("degree") || userMsg.Contains("btech") || userMsg.Contains("diploma") || userMsg.Contains("polytechnic") || userMsg.Contains("study") || userMsg.Contains("academic") || userMsg.Contains("rtmnu") || userMsg.Contains("priyadarshini") || userMsg.Contains("hsc") || userMsg.Contains("ssc") || userMsg.Contains("10th") || userMsg.Contains("12th"))
        {
            return "Nitin Pimpalkar's verified education:\n\n" +
                   "• **B.Tech / B.E. (Electronics & Telecommunication)** — *Priyadarshini College of Engineering, RTMNU Nagpur* (Jul 2021 – Jun 2024) • **Grade: A**\n" +
                   "• **Polytechnic Diploma (E&TC)** — *NIT Polytechnic, Nagpur* (Jul 2019 – May 2021) • **Grade: A+**\n" +
                   "• **HSC (12th Science)** — *Balaji Junior College, Butibori, Nagpur* (2017 – 2019)\n" +
                   "• **SSC (10th)** — *Holy Cross English Medium High School, Nagpur* (2017)";
        }

        // Who is Nitin / About
        if (userMsg.Contains("who is") || userMsg.Contains("about nitin") || userMsg.Contains("introduce") || userMsg.Contains("yourself") || userMsg.Contains("who are you") || userMsg.Contains("kaun hai"))
        {
            return $"**Nitin Pimpalkar** is a Software Developer from **Nagpur, Maharashtra, India** with **{expYears}** of hands-on industry experience.\n\n" +
                   "Currently a **Junior Software Developer at ThinkerSteps Technologies Pvt. Ltd.**, he builds scalable enterprise systems with **C#, ASP.NET Core, Entity Framework Core, SQL Server**, and **Angular**.";
        }

        // Current Job
        bool isCurrent = userMsg.Contains("current") || userMsg.Contains("currnet") || userMsg.Contains("present") || userMsg.Contains("now") || userMsg.Contains("abhi") || userMsg.Contains("latest") || userMsg.Contains("working at");
        if (isCurrent && (userMsg.Contains("job") || userMsg.Contains("work") || userMsg.Contains("company") || userMsg.Contains("role") || userMsg.Contains("position") || userMsg.Contains("thinkersteps") || userMsg.Contains("kaam") || userMsg.Contains("kaha") || userMsg.Contains("doing")))
        {
            return "Nitin is currently working as a **Junior Software Developer** at **ThinkerSteps Technologies Pvt. Ltd.** (Nagpur, Jul 2026 – Present):\n\n" +
                   "• Developing enterprise Jewelry Management & ERP Systems using **ASP.NET Core & C#**\n" +
                   "• Integrating third-party APIs (**Shopify, WooCommerce, OLocker**) for catalog & order sync\n" +
                   "• Optimizing **SQL Server** stored procedures and managing **IIS** deployments.";
        }

        // Previous Job / Internships
        bool isPast = userMsg.Contains("previous") || userMsg.Contains("past") || userMsg.Contains("earlier") || userMsg.Contains("before") || userMsg.Contains("intern") || userMsg.Contains("trainee") || userMsg.Contains("thiinker") || userMsg.Contains("hesten") || userMsg.Contains("pehle");
        if (isPast)
        {
            return "Nitin's prior experience before ThinkerSteps:\n\n" +
                   "1. **Software Developer Trainee** at **The Thiinker** (Jul 2025 – Jun 2026, 1 yr): Built .NET Framework / ASP.NET Core modules, EF migrations, and Bootstrap/JS UI.\n" +
                   "2. **Software Developer Intern** at **The Thiinker** (Dec 2024 – Jun 2025): Built JMS ERP and Miniz Video Platform APIs.\n" +
                   "3. **.NET Developer Intern** at **Hesten Solution Pvt. Ltd.** (Apr 2024 – Oct 2024): Built ASP.NET Core REST APIs (40% faster SQL queries) and a Product Review System in ASP.NET MVC.";
        }

        // Total Experience / Years / Career History
        if (userMsg.Contains("experience") || userMsg.Contains("year") || userMsg.Contains("kitna") || userMsg.Contains("career") || userMsg.Contains("company") || userMsg.Contains("companies") || userMsg.Contains("job") || userMsg.Contains("role") || userMsg.Contains("work history"))
        {
            return $"Nitin has **{expYears}** of professional experience (1 yr Trainee + Full-time Employee since Jul 2026):\n\n" +
                   "1. **Junior Software Developer (Full-time)** — *ThinkerSteps Technologies Pvt. Ltd.* (Jul 2026 – Present)\n" +
                   "2. **Software Developer Trainee** — *The Thiinker* (Jul 2025 – Jun 2026, 1 yr)\n" +
                   "3. **Software Developer Intern** — *The Thiinker* (Dec 2024 – Jun 2025)\n" +
                   "4. **.NET Developer Intern** — *Hesten Solution Pvt. Ltd.* (Apr 2024 – Oct 2024)";
        }

        // Resume / CV
        if (userMsg.Contains("resume") || userMsg.Contains("cv") || userMsg.Contains("biodata") || userMsg.Contains("download"))
            return "You can download Nitin's official Resume directly:\n\n📄 **[Download Nitin Pimpalkar Resume (PDF)](Nitin_Pimpalkar_Resume.pdf)**\n\nOr email **[nitinpimpalkar17@gmail.com](mailto:nitinpimpalkar17@gmail.com)**.";

        // Projects
        if (userMsg.Contains("project") || userMsg.Contains("built") || userMsg.Contains("github") || userMsg.Contains("portfolio") || userMsg.Contains("work") || userMsg.Contains("banaya"))
        {
            return "Nitin's key projects ([GitHub Profile](https://github.com/NitinPim)):\n\n" +
                   "1. **Dynamic User Data Management**: ASP.NET MVC, C#, EF, LINQ, SQL Server (25% faster search).\n" +
                   "2. **.NET Core Enterprise Web API**: Clean Architecture REST API with EF Core & Swagger — [View Repo](https://github.com/NitinPim/Project.NetCoreWebApi)\n" +
                   "3. **JobBoard Career Portal**: [Live Demo](https://nitinpim.github.io/JobBoard.github.io/)\n" +
                   "4. **Online Quiz Maker & Evaluator**: [Live Demo](https://nitinpim.github.io/OnlineQuizMaker.github.io/)\n" +
                   "5. **Food Express & Pizza Delivery**: [Live Demo](https://nitinpim.github.io/PizzaDeliveryWebsite.github.io/)";
        }

        // Skills / Tech Stack
        if (userMsg.Contains("skill") || userMsg.Contains("tech") || userMsg.Contains("stack") || userMsg.Contains("language") || userMsg.Contains("framework") || userMsg.Contains("tools") || userMsg.Contains("aata"))
        {
            return "Nitin's core technical stack:\n\n" +
                   "• **Backend**: C#, ASP.NET Core, .NET 10, ASP.NET MVC, Entity Framework Core, LINQ, REST APIs\n" +
                   "• **Database**: Microsoft SQL Server, T-SQL, Stored Procedures, Query Optimization\n" +
                   "• **Frontend**: Angular 19, TypeScript, JavaScript, jQuery, HTML5, CSS3, Bootstrap 5\n" +
                   "• **Architecture & Tools**: Clean Architecture, OOP, SOLID, Git/GitHub, IIS Server, SSMS, Postman";
        }

        // Backend / .NET / SQL / ERP
        if (userMsg.Contains("c#") || userMsg.Contains(".net") || userMsg.Contains("dotnet") || userMsg.Contains("backend") || userMsg.Contains("sql") || userMsg.Contains("api") || userMsg.Contains("erp") || userMsg.Contains("shopify"))
            return "Nitin specializes in **C#, ASP.NET Core, Entity Framework Core, and SQL Server** — building Clean Architecture REST APIs, optimizing stored procedures, and integrating e-commerce APIs like Shopify & WooCommerce.";

        // Frontend / Angular
        if (userMsg.Contains("angular") || userMsg.Contains("frontend") || userMsg.Contains("ui") || userMsg.Contains("javascript") || userMsg.Contains("css") || userMsg.Contains("html"))
            return "On the frontend, Nitin builds responsive, fast interfaces using **Angular 19, TypeScript, JavaScript, jQuery, HTML5, CSS3, and Bootstrap 5**.";

        // Phone / Contact / Location
        if (userMsg.Contains("phone") || userMsg.Contains("mobile") || userMsg.Contains("number") || userMsg.Contains("call") || userMsg.Contains("whatsapp"))
            return "Call or WhatsApp Nitin at **[+91 8357093103](tel:+918357093103)** or email **[nitinpimpalkar17@gmail.com](mailto:nitinpimpalkar17@gmail.com)**.";

        if (userMsg.Contains("address") || userMsg.Contains("location") || userMsg.Contains("where") || userMsg.Contains("city") || userMsg.Contains("butibori") || userMsg.Contains("nagpur") || userMsg.Contains("live") || userMsg.Contains("rehta"))
            return "Nitin is based in **Butibori, Nagpur, Maharashtra, India (441108)** and is open to **On-site, Hybrid, and Remote** roles worldwide.";

        if (userMsg.Contains("contact") || userMsg.Contains("email") || userMsg.Contains("mail") || userMsg.Contains("hire") || userMsg.Contains("reach") || userMsg.Contains("linkedin") || userMsg.Contains("social") || userMsg.Contains("remote") || userMsg.Contains("relocate"))
        {
            return "Get in touch with Nitin Pimpalkar:\n\n" +
                   "• **Phone / WhatsApp**: [+91 8357093103](tel:+918357093103)\n" +
                   "• **Email**: [nitinpimpalkar17@gmail.com](mailto:nitinpimpalkar17@gmail.com)\n" +
                   "• **LinkedIn**: [linkedin.com/in/nitin-pimpalkar-45a401220](https://www.linkedin.com/in/nitin-pimpalkar-45a401220/)\n" +
                   "• **GitHub**: [github.com/NitinPim](https://github.com/NitinPim)";
        }

        if (userMsg.Contains("why hire") || userMsg.Contains("strength") || userMsg.Contains("advantage"))
            return $"Why hire Nitin? **{expYears}** real production experience in C#/ASP.NET Core & SQL Server, Clean OOP Architecture habits, and full-stack Angular delivery.";

        return null;
    }

    private static string GetDefaultFallbackReply(string rawMsg)
    {
        return $"I couldn't find an exact match for **\"{rawMsg}\"**, as I'm specialized in Nitin Pimpalkar's portfolio.\n\n" +
               "Try asking specifically about:\n" +
               "• **Current Job** (ThinkerSteps) or **Total Experience**\n" +
               "• **Skills** (C#, .NET 10, SQL Server, Angular)\n" +
               "• **Projects**, **Education**, **Resume PDF**, or **Contact Info**!";
    }
}
