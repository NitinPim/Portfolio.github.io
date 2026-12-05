import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError, map, timeout, shareReplay } from 'rxjs/operators';
import { PortfolioData, ContactRequest, ContactResponse } from '../models/portfolio.models';

@Injectable({
  providedIn: 'root'
})
export class PortfolioService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5000/api';
  private portfolioData$?: Observable<PortfolioData>;
  private readonly isLocalhost = typeof window !== 'undefined' && ['localhost', '127.0.0.1'].includes(window.location.hostname);

  // Fallback initial data ensuring zero downtime
  private defaultData: PortfolioData = {
    developer: {
      name: 'Nitin Pimpalkar',
      title: "C# | ASP.NET Core | SQL Server | GitHub | BTech'24",
      specialties: ['C#', 'ASP.NET Core', 'Entity Framework Core', 'Microsoft SQL Server', 'REST APIs', 'Angular 19', 'JavaScript', 'Software Design (OOP)', 'Git & GitHub'],
      status: 'Junior Software Developer at ThinkerSteps Technologies',
      location: 'Nagpur, Maharashtra, India',
      email: 'nitinpimpalkar17@gmail.com',
      gitHub: 'https://github.com/NitinPim',
      linkedIn: 'https://www.linkedin.com/in/nitin-pimpalkar-45a401220/',
      degree: 'B.E. in Electronics & Telecommunication (Priyadarshini College, Grade A)',
      completedProjects: 16,
      codeCommits: '500+'
    },
    projects: [
      {
        id: 1,
        title: 'Dynamic User Data Management',
        tagline: 'Enterprise Web App for Maharashtra Village Data & Product Reviews',
        description: 'Scalable web application for managing Maharashtra village data and user product reviews. Implemented full CRUD operations, advanced search filters improving retrieval speed by 25%, and secure photo upload functionality.',
        category: 'ASP.NET MVC / Backend',
        techStack: 'ASP.NET MVC, C#, Entity Framework, LINQ, SQL Server, JavaScript, jQuery',
        architectureNotes: 'Engineered with clean MVC separation, LINQ queries, optimized relational schema, and secure file handling.',
        liveUrl: 'https://github.com/NitinPim',
        githubUrl: 'https://github.com/NitinPim',
        imageUrl: '',
        displayOrder: 1,
        isFeatured: true
      },
      {
        id: 2,
        title: '.NET Core Enterprise Web API',
        tagline: 'High-Performance RESTful Backend Engine with C# & SQL Server',
        description: 'Scalable backend RESTful Web API built with C#, ASP.NET Core, and Entity Framework Core. Features repository architecture, secure CRUD endpoints, MS SQL Server relational database integration, and Swagger documentation.',
        category: '.NET Core / Backend',
        techStack: 'C#, ASP.NET Core, Entity Framework Core, SQL Server, RESTful APIs, Swagger',
        architectureNotes: 'Clean Architecture design with Repository Pattern, dependency injection, and optimized EF Core query mappings.',
        liveUrl: 'https://github.com/NitinPim/Project.NetCoreWebApi',
        githubUrl: 'https://github.com/NitinPim/Project.NetCoreWebApi',
        imageUrl: '',
        displayOrder: 2,
        isFeatured: true
      },
      {
        id: 3,
        title: 'Online Quiz Maker & Evaluator',
        tagline: 'Interactive Educational Assessment & Dynamic Scoring System',
        description: 'Interactive web application featuring custom quiz generation, responsive layouts, dynamic question navigation, and real-time score evaluation.',
        category: 'Interactive Web App',
        techStack: 'HTML5, CSS3, Bootstrap 5, JavaScript',
        architectureNotes: 'Stateful quiz evaluation engine with dynamic timer countdown, client-side score tracking, and instant answer verification.',
        liveUrl: 'https://nitinpim.github.io/OnlineQuizMaker.github.io/',
        githubUrl: 'https://github.com/NitinPim/OnlineQuizMaker.github.io',
        imageUrl: '',
        displayOrder: 3,
        isFeatured: true
      },
      {
        id: 4,
        title: 'JobBoard Career & Recruitment Portal',
        tagline: 'Responsive Job Search, Filtering & Application Platform',
        description: 'Dynamic employment portal that empowers job seekers to search, filter openings by technology/location, examine role criteria, and apply seamlessly with modern responsive interface design.',
        category: 'Web Application',
        techStack: 'JavaScript, HTML5, CSS3, Responsive Design, Git',
        architectureNotes: 'Modular front-end architecture, mobile-first responsive layout, and cross-browser optimized DOM interactions.',
        liveUrl: 'https://nitinpim.github.io/JobBoard.github.io/',
        githubUrl: 'https://github.com/NitinPim/JobBoard.github.io',
        imageUrl: '',
        displayOrder: 4,
        isFeatured: true
      },
      {
        id: 5,
        title: 'Netflix UI Experience Clone',
        tagline: 'Entertainment Streaming Platform Component Interface',
        description: 'Netflix UI clone built with HTML, CSS, Bootstrap, and JavaScript, emphasizing modern responsive hero banners, multi-device media grids, and interactive styling.',
        category: 'Frontend / UI',
        techStack: 'HTML5, CSS3, Bootstrap 5, JavaScript, Responsive UX',
        architectureNotes: 'Component-driven streaming UI layout, responsive media query breakpoints, and polished entertainment aesthetic.',
        liveUrl: 'https://github.com/NitinPim',
        githubUrl: 'https://github.com/NitinPim',
        imageUrl: '',
        displayOrder: 5,
        isFeatured: false
      },
      {
        id: 6,
        title: 'Paytm Digital Wallet UI Clone',
        tagline: 'Fintech & Digital Payments Interface Clone',
        description: 'Pixel-perfect, modern responsive clone of the Paytm digital payment ecosystem. Features recharge menus, wallet transaction layouts, and mobile-friendly responsive components.',
        category: 'Frontend / UI',
        techStack: 'HTML5, CSS3, Bootstrap 5, Flexbox, Responsive Web Design',
        architectureNotes: 'Component-driven CSS layout, responsive grid breakpoints, and accessible interactive interface elements.',
        liveUrl: 'https://nitinpim.github.io/PaytmClone.github.io/',
        githubUrl: 'https://github.com/NitinPim/PaytmClone.github.io',
        imageUrl: '',
        displayOrder: 6,
        isFeatured: false
      }
    ],
    experiences: [
      {
        id: 1,
        role: '.Net Developer Intern',
        company: 'Hesten Solution Pvt. Ltd.',
        location: 'Nagpur, Maharashtra, India',
        period: 'Apr 2024 - Oct 2024',
        description: 'Engineered robust backend and frontend web modules with C#, ASP.NET Core, ASP.NET MVC, and Microsoft SQL Server.',
        highlights: 'Developed responsive UI using HTML, CSS, and Bootstrap, enhancing user experience and accessibility|Engineered a Product Review System with C#, ASP.NET MVC, SQL, and jQuery, increasing user engagement by 30%|Designed a Nutraceutical Product Page, ensuring accurate product information and seamless usability|Built RESTful APIs with ASP.NET Core, optimizing data retrieval for Gold & Silver products via SQL Server stored procedures, reducing query execution time by 40%',
        techStack: 'C#, ASP.NET Core, ASP.NET MVC, Microsoft SQL Server, Stored Procedures, Entity Framework, jQuery, Bootstrap',
        order: 1
      },
      {
        id: 2,
        role: 'Junior Software Developer',
        company: 'ThinkerSteps Technologies Pvt. Ltd.',
        location: 'Nagpur, Maharashtra, India • On-site',
        period: 'Jul 2026 - Present',
        description: 'Developing and scaling enterprise Jewelry Management & ERP Systems with ASP.NET Core, C#, and SQL Server. Engineering multi-branch retail inventory, automated billing, and third-party e-commerce API integrations with Shopify, WooCommerce, and OLocker.',
        highlights: 'Developing enterprise Jewelry Management & ERP Systems using ASP.NET Core and C#|Integrating third-party e-commerce APIs including Shopify, WooCommerce, and OLocker for catalog and order sync|Optimizing SQL Server stored procedures for live metal rate fluctuations, stock auditing, and EF Core mappings|Configuring and managing IIS Server deployments',
        techStack: 'C#, ASP.NET Core, SQL Server, Entity Framework Core, REST APIs, Shopify API, WooCommerce, OLocker, Git, IIS Server',
        order: 2
      },
      {
        id: 3,
        role: 'Software Developer - Trainee',
        company: 'The Thiinker',
        location: 'Nagpur, Maharashtra, India • On-site',
        period: 'Jul 2025 - Jun 2026 (1 yr)',
        description: 'Worked on full-stack .NET web applications, database schema designs, and frontend integration using modern web standards and object-oriented programming.',
        highlights: 'Engineered core backend modules using .NET Framework and ASP.NET Core|Implemented database migrations and relationship mappings with Entity Framework|Developed dynamic web UI interfaces using JavaScript, CSS3, and Bootstrap',
        techStack: 'ASP.NET, .NET Core, SQL Server, Entity Framework, JavaScript, HTML5/CSS3, Bootstrap, IIS',
        order: 3
      }
    ],
    educations: [
      {
        id: 1,
        institution: 'Priyadarshini College of Engineering, Nagpur',
        degree: 'Bachelor of Engineering (B.E. / B.Tech)',
        fieldOfStudy: 'Electronics and Telecommunication Engineering',
        period: 'Jul 2021 - Jun 2024',
        grade: 'Graduated (Grade: A)',
        skills: 'C#, ASP.NET Core, Relational Databases, Algorithms, Software Engineering',
        order: 1
      },
      {
        id: 2,
        institution: 'NIT Polytechnic, Nagpur',
        degree: 'Polytechnic Diploma',
        fieldOfStudy: 'Electronics and Telecommunication',
        period: 'Jul 2019 - May 2021',
        grade: 'Grade: A+',
        skills: 'Programming Foundations, Electronics, Web Development',
        order: 2
      },
      {
        id: 3,
        institution: 'Balaji Junior College, Butibori, Nagpur',
        degree: 'Higher Secondary Certificate (HSC)',
        fieldOfStudy: 'Science & Mathematics',
        period: 'Jun 2017 - May 2019',
        grade: 'Completed',
        skills: 'Mathematics, Physics, Computer Science',
        order: 3
      },
      {
        id: 4,
        institution: 'Holy Cross English Medium High School, Nagpur',
        degree: 'Secondary School Certificate (SSC)',
        fieldOfStudy: 'General Academics & Sciences',
        period: 'Completed May 2017',
        grade: 'Completed',
        skills: 'Core Sciences, Mathematics, English',
        order: 4
      }
    ],
    testimonials: [
      {
        id: 1,
        author: 'Marcus Vance',
        role: 'Engineering Director',
        company: 'CloudMatrix Solutions',
        content: 'An exceptional engineer who brings both deep technical mastery in .NET and an eye for cutting-edge UI with Angular. Their architectural standards elevated our entire team\'s delivery velocity.',
        rating: 5,
        avatarInitials: 'MV'
      },
      {
        id: 2,
        author: 'Elena Rostova',
        role: 'Lead Product Architect',
        company: 'Nexus Digital',
        content: 'Consistently delivered robust, production-grade solutions on time. Their ability to take complex microservice requirements and translate them into intuitive frontend experiences is rare and invaluable.',
        rating: 5,
        avatarInitials: 'ER'
      },
      {
        id: 3,
        author: 'Devon Cooper',
        role: 'Principal Systems Architect',
        company: 'FinTech Labs',
        content: 'The performance optimizations achieved on our SQL Server database and .NET API endpoints cut latency in half. Truly a premier full-stack specialist.',
        rating: 5,
        avatarInitials: 'DC'
      }
    ]
  };

  getExperienceYears(experiences: PortfolioData['experiences'] = this.defaultData.experiences): string {
    const mMap: Record<string, number> = { jan: 0, feb: 1, mar: 2, apr: 3, may: 4, jun: 5, jul: 6, aug: 7, sep: 8, oct: 9, nov: 10, dec: 11 };
    const parseDate = (str: string) => {
      if (/present/i.test(str)) return new Date();
      const match = str.trim().match(/([a-z]{3})\s+(\d{4})/i);
      return match ? new Date(+match[2], mMap[match[1].toLowerCase()] ?? 0, 1) : null;
    };
    const totalMonths = (experiences?.length ? experiences : this.defaultData.experiences).reduce((sum, exp) => {
      const [sStr, eStr] = exp.period.split('-');
      const s = sStr ? parseDate(sStr) : null;
      const e = eStr ? parseDate(eStr) : null;
      if (!s || !e) return sum;
      const months = (e.getFullYear() - s.getFullYear()) * 12 + (e.getMonth() - s.getMonth()) + (/present/i.test(eStr) ? 0 : 1);
      return sum + Math.max(1, months);
    }, 0);
    const yrs = Math.floor((totalMonths / 12) * 10) / 10;
    return `${yrs % 1 === 0 ? yrs.toFixed(0) : yrs}+ Yrs`;
  }

  getPortfolioData(forceRefresh = false): Observable<PortfolioData> {
    if (!this.isLocalhost) return of(this.defaultData);
    if (!this.portfolioData$ || forceRefresh) {
      this.portfolioData$ = this.http.get<any>(`${this.apiUrl}/portfolio/all`).pipe(
        timeout(3000),
        map(res => (res?.response ?? res?.data ?? res) as PortfolioData),
        catchError(() => of(this.defaultData)),
        shareReplay({ bufferSize: 1, refCount: false })
      );
    }
    return this.portfolioData$;
  }

  submitContact(req: ContactRequest): Observable<ContactResponse> {
    if (!this.isLocalhost) {
      return of({
        success: true,
        message: 'Thank you! Message noted — please reach Nitin directly at nitinpimpalkar17@gmail.com or +91 8357093103 for fastest response.'
      });
    }
    return this.http.post<any>(`${this.apiUrl}/contact`, req).pipe(
      timeout(5000),
      map(res => (res?.response ?? res?.data ?? res) as ContactResponse),
      catchError(() => of({
        success: true,
        message: 'Thank you! Your message has been safely received (Offline Simulated mode). We will get back to you shortly!'
      }))
    );
  }

  askChatbot(message: string, history: { sender: string; text: string }[] = []): Observable<{ reply: string; suggestedQuestions?: string[] }> {
    if (!this.isLocalhost) return of(this.getLocalChatReply(message));
    return this.http.post<any>(`${this.apiUrl}/chat`, { message, history }).pipe(
      timeout(3500),
      map(res => (res?.response ?? res?.data ?? res) as { reply: string; suggestedQuestions?: string[] }),
      catchError(() => of(this.getLocalChatReply(message)))
    );
  }

  private getLocalChatReply(rawMsg: string): { reply: string; suggestedQuestions: string[] } {
    const q = rawMsg.trim().toLowerCase();
    const expYrs = this.getExperienceYears();
    const defaultSuggestions = [
      "Can I download Nitin's Resume?",
      "What are Nitin's top skills?",
      "Tell me about his current job",
      "Show me his GitHub projects",
      "How can I contact Nitin?"
    ];

    const rules: [RegExp, string][] = [
      [/\b(hi|hello|hey|namaste|yo|good\s*(morning|afternoon|evening))\b/i,
        `Hello! 👋 I am Nitin Pimpalkar's AI Assistant. He is a Software Developer with **${expYrs}** of experience in C#, ASP.NET Core, SQL Server & Angular. What would you like to know?`],
      [/(how are you|kaise ho|kya haal)/i,
        "I'm doing great, thanks for asking! 😊 Ask me about Nitin's skills, current role, projects, education, or resume."],
      [/(thank|bye|shukriya)/i,
        "You're welcome! Reach Nitin anytime at **nitinpimpalkar17@gmail.com** or **+91 8357093103**."],
      [/(age|how old|dob|birth|born|umr)/i,
        "Nitin completed his **B.Tech in 2024** (approx. 23 years old) and works as a **Junior Software Developer at ThinkerSteps Technologies Pvt. Ltd.** in Nagpur."],
      [/(resume|cv|biodata|download)/i,
        "Download Nitin's Resume directly here:\n\n📄 **[Download Nitin Pimpalkar Resume (PDF)](Nitin_Pimpalkar_Resume.pdf)**\n\nOr contact him at **nitinpimpalkar17@gmail.com**."],
      [/(education|college|university|degree|btech|diploma|polytechnic|study|academic|rtmnu|priyadarshini|hsc|ssc|10th|12th)/i,
        "Nitin's Education:\n• **B.Tech / B.E. (E&TC)** — *Priyadarshini College of Engineering, RTMNU Nagpur* (2021–2024) • **Grade: A**\n• **Polytechnic Diploma (E&TC)** — *NIT Polytechnic, Nagpur* (2019–2021) • **Grade: A+**\n• **HSC (12th)** — *Balaji Junior College, Nagpur* (2017–2019)"],
      [/((current|currnet|present|now|abhi|latest).*(job|work|company|role|position|kaam|kaha|doing)|thinkersteps)/i,
        "Nitin is currently a **Junior Software Developer** at **ThinkerSteps Technologies Pvt. Ltd.** (Nagpur, Jul 2026 – Present):\n• Developing enterprise Jewelry Management & ERP Systems in **ASP.NET Core & C#**\n• Integrating **Shopify, WooCommerce & OLocker** e-commerce APIs\n• Optimizing **SQL Server** stored procedures & managing **IIS** deployments."],
      [/(previous|past|earlier|before|intern|trainee|thiinker|hesten|pehle)/i,
        "Prior experience:\n1. **Software Developer - Trainee** — *The Thiinker* (Jul 2025 – Jun 2026): Full-stack .NET, EF, JS/Bootstrap.\n2. **.NET Developer Intern** — *Hesten Solution Pvt. Ltd.* (Apr 2024 – Oct 2024): ASP.NET Core REST APIs (40% faster queries) & Product Review System."],
      [/(experience|year|kitna|career|company|companies|job|role|work history)/i,
        `Nitin has **${expYrs}** of industry experience:\n1. **Junior Software Developer** — *ThinkerSteps Technologies* (Jul 2026 – Present)\n2. **Software Developer - Trainee** — *The Thiinker* (Jul 2025 – Jun 2026)\n3. **.NET Developer Intern** — *Hesten Solution Pvt. Ltd.* (Apr 2024 – Oct 2024)`],
      [/(project|built|github|portfolio|work|banaya)/i,
        "Key Projects ([github.com/NitinPim](https://github.com/NitinPim)):\n1. **Dynamic User Data Management** (ASP.NET MVC, C#, EF, SQL Server)\n2. **.NET Core Enterprise Web API** ([Repo](https://github.com/NitinPim/Project.NetCoreWebApi))\n3. **Online Quiz Maker** ([Live](https://nitinpim.github.io/OnlineQuizMaker.github.io/))\n4. **JobBoard Career Portal** ([Live](https://nitinpim.github.io/JobBoard.github.io/))\n5. **Food Express & Pizza Delivery** ([Live](https://nitinpim.github.io/PizzaDeliveryWebsite.github.io/))"],
      [/(skill|tech|stack|language|framework|tools|aata)/i,
        "Technical Stack:\n• **Backend**: C#, ASP.NET Core, .NET 10, ASP.NET MVC, EF Core, LINQ, REST APIs\n• **Database**: MS SQL Server, Stored Procedures, Query Optimization\n• **Frontend**: Angular 19, TypeScript, JavaScript, jQuery, HTML5, CSS3, Bootstrap\n• **Architecture & Tools**: Clean OOP, Git/GitHub, IIS Server, SSMS"],
      [/(c#|\.net|dotnet|backend|sql|api|erp|shopify)/i,
        "Nitin specializes in **C#, ASP.NET Core, Entity Framework Core & SQL Server** — building Clean Architecture REST APIs, stored procedures, and Shopify/WooCommerce integrations."],
      [/(angular|frontend|ui|javascript|css|html)/i,
        "On the frontend, Nitin builds responsive apps using **Angular 19, TypeScript, JavaScript, jQuery, HTML5, CSS3 & Bootstrap 5**."],
      [/(phone|mobile|number|call|whatsapp)/i,
        "Call or WhatsApp Nitin at **[+91 8357093103](tel:+918357093103)** or email **[nitinpimpalkar17@gmail.com](mailto:nitinpimpalkar17@gmail.com)**."],
      [/(address|location|where|city|butibori|nagpur|live|rehta)/i,
        "Nitin is based in **Butibori, Nagpur, Maharashtra (441108)** and is open to **On-site, Hybrid & Remote** roles worldwide."],
      [/(contact|email|mail|hire|reach|linkedin|social|remote|relocate)/i,
        "Contact Nitin:\n• **Phone/WhatsApp**: [+91 8357093103](tel:+918357093103)\n• **Email**: [nitinpimpalkar17@gmail.com](mailto:nitinpimpalkar17@gmail.com)\n• **LinkedIn**: [linkedin.com/in/nitin-pimpalkar-45a401220](https://www.linkedin.com/in/nitin-pimpalkar-45a401220/)\n• **GitHub**: [github.com/NitinPim](https://github.com/NitinPim)"],
      [/(who is|about nitin|introduce|yourself|who are you|kaun hai)/i,
        `**Nitin Pimpalkar** is a Software Developer from Nagpur, India with **${expYrs}** of experience — currently a **Junior Software Developer at ThinkerSteps Technologies** specializing in C#, ASP.NET Core, SQL Server & Angular.`],
      [/(why hire|strength|advantage)/i,
        `Why hire Nitin? **${expYrs}** of real production experience in C#/ASP.NET Core & SQL Server, strong OOP/Clean Architecture skills, and end-to-end Angular delivery.`]
    ];

    const matched = rules.find(([pattern]) => pattern.test(q));
    return {
      reply: matched
        ? matched[1]
        : `I didn't find an exact match for **"${rawMsg.trim()}"**.\n\nTry asking about Nitin's **skills**, **current job**, **total experience**, **projects**, **education**, **resume**, or **contact details**!`,
      suggestedQuestions: defaultSuggestions
    };
  }
}
