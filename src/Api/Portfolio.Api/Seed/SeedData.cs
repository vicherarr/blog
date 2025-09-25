using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portfolio.Api.Data;
using Portfolio.Api.Domain.Entities;
using Portfolio.Api.Services;

namespace Portfolio.Api.Seed;

public class SeedData
{
    private readonly AppDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly MarkdownService _markdownService;
    private readonly ILogger<SeedData> _logger;

    public SeedData(AppDbContext dbContext, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, MarkdownService markdownService, ILogger<SeedData> logger)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _roleManager = roleManager;
        _markdownService = markdownService;
        _logger = logger;
    }

    public async Task EnsureSeededAsync()
    {
        await _dbContext.Database.MigrateAsync();

        if (!await _roleManager.RoleExistsAsync("Owner"))
        {
            await _roleManager.CreateAsync(new IdentityRole("Owner"));
            await _roleManager.CreateAsync(new IdentityRole("Editor"));
            await _roleManager.CreateAsync(new IdentityRole("Viewer"));
        }

        if (await _userManager.FindByEmailAsync("admin@portfolio.dev") is null)
        {
            var owner = new ApplicationUser
            {
                UserName = "admin@portfolio.dev",
                Email = "admin@portfolio.dev",
                DisplayName = "Administrador",
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(owner, "Admin123!");
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(owner, "Owner");
            }
            else
            {
                _logger.LogError("Error creando usuario seed: {Errors}", string.Join(",", result.Errors.Select(e => e.Description)));
            }
        }

        if (!_dbContext.Projects.Any())
        {
            await SeedProjectsAsync();
        }

        if (!_dbContext.Posts.Any())
        {
            await SeedPostsAsync();
        }

        if (!_dbContext.Skills.Any())
        {
            await SeedSkillsAsync();
        }

        if (!_dbContext.Timeline.Any())
        {
            await SeedTimelineAsync();
        }

        if (!_dbContext.Talks.Any())
        {
            await SeedTalksAsync();
        }

        if (!_dbContext.Testimonials.Any())
        {
            await SeedTestimonialsAsync();
        }
    }

    private async Task SeedProjectsAsync()
    {
        var projects = new List<Project>
        {
            CreateProject(
                "slo-observability-platform",
                "Plataforma de observabilidad y SLOs para APIs críticas",
                "Implementación de métricas de disponibilidad y p95 para servicios .NET en Azure.",
                new [] {"ASP.NET Core", "Azure Monitor", "OpenTelemetry", "Redis", "Azure Service Bus"},
                "Backend .NET Tech Lead",
                "2023-2024",
                "Reducción del p95 en 42% y uptime contractual 99.95%",
                new Dictionary<string, string> { {"p95", "120ms"}, {"SLO", "99.95%"}, {"RPS", "850"} },
                new Dictionary<string, string> { {"Repositorio", "https://github.com/example/observability"} },
                "https://images.portfolio.dev/projects/observability-cover.jpg",
                "Case study: automatización de observabilidad, alerting basado en SLOs y resiliencia en colas.",
                publishedAt: DateTimeOffset.UtcNow.AddMonths(-2)),
            CreateProject(
                "kmp-field-service",
                "Field Service Suite con Kotlin Multiplatform",
                "Aplicación móvil y backend compartiendo dominio con KMP y .NET.",
                new [] {"Kotlin Multiplatform", "ASP.NET Core", "SQL Server", "Redis"},
                "Arquitecto de Solución",
                "2022-2023",
                "Sincronización offline resiliente para cuadrillas en LATAM.",
                new Dictionary<string, string> { {"Usuarios", "5k"}, {"Offline success", "99%"} },
                new Dictionary<string, string> { {"App", "https://play.google.com/store/apps/details?id=field"} },
                "https://images.portfolio.dev/projects/kmp-cover.jpg",
                "Caso completo: dominios compartidos KMP + .NET, autenticación híbrida y caching.",
                publishedAt: DateTimeOffset.UtcNow.AddMonths(-5)),
            CreateProject(
                "maui-banking-suite",
                "Suite bancaria híbrida con .NET MAUI",
                "Modernización de banca móvil Xamarin.Forms a .NET MAUI con backend CQRS.",
                new [] {".NET MAUI", "CQRS", "MediatR", "SQL Server"},
                "Líder Técnico",
                "2021-2022",
                "Mejora de NPS en 23 puntos y disminución de fallos en login en 80%.",
                new Dictionary<string, string> { {"NPS", "+23"}, {"CrashFree", "99.7%"} },
                new Dictionary<string, string> { {"Video", "https://youtu.be/demo"} },
                "https://images.portfolio.dev/projects/maui-cover.jpg",
                "Arquitectura clean con pipelines CI/CD en Azure DevOps.",
                publishedAt: DateTimeOffset.UtcNow.AddMonths(-11))
        };

        await _dbContext.Projects.AddRangeAsync(projects);
        await _dbContext.SaveChangesAsync();
    }

    private Project CreateProject(string slug, string title, string summary, IEnumerable<string> tech, string role, string duration, string outcomes, IDictionary<string, string> metrics, IDictionary<string, string> links, string cover, string caseStudyMarkdown, DateTimeOffset? publishedAt)
    {
        var (html, _) = _markdownService.Convert(caseStudyMarkdown);
        return new Project
        {
            Id = Guid.NewGuid(),
            Slug = slug,
            Title = title,
            Summary = summary,
            CaseStudyMarkdown = caseStudyMarkdown,
            CaseStudyHtml = html,
            CoverImageUrl = cover,
            TechStack = tech.Select(t => new TechStackItem { Value = t }).ToList(),
            Gallery = new List<GalleryImage>
            {
                new() { Url = cover },
                new() { Url = cover.Replace("-cover", "-detail1") }
            },
            Role = role,
            Duration = duration,
            Outcomes = outcomes,
            Metrics = metrics.Select(m => new ProjectMetric { Key = m.Key, Value = m.Value }).ToList(),
            Links = links.Select(l => new ProjectLink { Key = l.Key, Value = l.Value }).ToList(),
            PublishedAt = publishedAt,
            Status = "published"
        };
    }

    private async Task SeedPostsAsync()
    {
        var posts = new List<Post>
        {
            CreatePost(
                "defendiendo-slos-en-producto",
                "Defendiendo SLOs en producto",
                "Cómo posicionar SLOs como contratos vivos entre negocio y tecnología.",
                new [] {"SRE", "Azure", "Observabilidad"},
                DateTimeOffset.UtcNow.AddMonths(-3),
                "Argumentos prácticos para priorizar observabilidad desde el backlog.")
        };

        await _dbContext.Posts.AddRangeAsync(posts);
        await _dbContext.SaveChangesAsync();
    }

    private Post CreatePost(string slug, string title, string summary, IEnumerable<string> tags, DateTimeOffset? publishedAt, string markdown)
    {
        var (html, readingTime) = _markdownService.Convert(markdown);
        return new Post
        {
            Id = Guid.NewGuid(),
            Slug = slug,
            Title = title,
            Summary = summary,
            ContentMarkdown = markdown,
            ContentHtml = html,
            Tags = tags.Select(t => new PostTag { Value = t }).ToList(),
            PublishedAt = publishedAt,
            Status = "published",
            ReadingTime = readingTime,
            CoverImageUrl = "https://images.portfolio.dev/blog/slo.jpg"
        };
    }

    private async Task SeedSkillsAsync()
    {
        var skills = new List<Skill>
        {
            new() { Id = Guid.NewGuid(), Name = "ASP.NET Core", Area = "Backend", Level = 5, Years = 5 },
            new() { Id = Guid.NewGuid(), Name = "Entity Framework Core", Area = "Backend", Level = 5, Years = 5 },
            new() { Id = Guid.NewGuid(), Name = "CQRS/MediatR", Area = "Backend", Level = 4, Years = 4 },
            new() { Id = Guid.NewGuid(), Name = "Azure Service Bus", Area = "Backend", Level = 4, Years = 3 },
            new() { Id = Guid.NewGuid(), Name = "Kotlin Multiplatform", Area = "KMP", Level = 4, Years = 3 },
            new() { Id = Guid.NewGuid(), Name = "Android", Area = "Android", Level = 5, Years = 5 },
            new() { Id = Guid.NewGuid(), Name = ".NET MAUI", Area = "MAUI", Level = 4, Years = 2 },
            new() { Id = Guid.NewGuid(), Name = "Xamarin.Forms", Area = "XF", Level = 5, Years = 4 },
            new() { Id = Guid.NewGuid(), Name = "Arquitectura", Area = "Cloud", Level = 5, Years = 5 }
        };

        await _dbContext.Skills.AddRangeAsync(skills);
        await _dbContext.SaveChangesAsync();
    }

    private async Task SeedTimelineAsync()
    {
        var timeline = new List<TimelineItem>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Type = "Job",
                Title = "Senior Backend .NET Developer",
                Org = "TechFin Corp",
                Start = new DateOnly(2021, 4, 1),
                End = null,
                Description = "Liderando APIs críticas en Azure con CQRS, DDD y observabilidad end-to-end."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Type = "Job",
                Title = "Mobile Architect",
                Org = "Mobility Labs",
                Start = new DateOnly(2019, 6, 1),
                End = new DateOnly(2021, 3, 1),
                Description = "Diseño de aplicaciones Android, KMP y Xamarin.Forms para banca y logística."
            },
            new()
            {
                Id = Guid.NewGuid(),
                Type = "Education",
                Title = "Ingeniería en Sistemas",
                Org = "Universidad Nacional",
                Start = new DateOnly(2014, 2, 1),
                End = new DateOnly(2018, 12, 1),
                Description = "Enfoque en ingeniería de software, arquitectura y proyectos móviles."
            }
        };

        await _dbContext.Timeline.AddRangeAsync(timeline);
        await _dbContext.SaveChangesAsync();
    }

    private async Task SeedTalksAsync()
    {
        var talks = new List<Talk>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Title = "Construyendo APIs resilientes en Azure con .NET 8",
                Event = "Azure Summit",
                Date = DateTimeOffset.UtcNow.AddMonths(-4),
                Location = "CDMX",
                SlideUrl = "https://speakerdeck.com/backend-azure",
                VideoUrl = "https://youtube.com/watch?v=backend"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Title = "Kotlin Multiplatform en producción",
                Event = "Android Latam Conf",
                Date = DateTimeOffset.UtcNow.AddMonths(-10),
                Location = "Bogotá",
                SlideUrl = "https://speakerdeck.com/kmp", VideoUrl = null
            }
        };

        await _dbContext.Talks.AddRangeAsync(talks);
        await _dbContext.SaveChangesAsync();
    }

    private async Task SeedTestimonialsAsync()
    {
        var testimonials = new List<Testimonial>
        {
            new()
            {
                Id = Guid.NewGuid(),
                AuthorName = "Laura Méndez",
                AuthorRole = "CTO, TechFin Corp",
                AvatarUrl = "https://images.portfolio.dev/avatars/laura.jpg",
                Quote = "Aseguró los SLOs de nuestras APIs críticas y nos llevó a una observabilidad ejemplar.",
                Link = "https://linkedin.com/in/lauramendez"
            },
            new()
            {
                Id = Guid.NewGuid(),
                AuthorName = "Diego Salcedo",
                AuthorRole = "Lead Mobile, Mobility Labs",
                AvatarUrl = "https://images.portfolio.dev/avatars/diego.jpg",
                Quote = "Transformó nuestra suite Xamarin.Forms a .NET MAUI con cero downtime.",
                Link = "https://linkedin.com/in/diegosalcedo"
            }
        };

        await _dbContext.Testimonials.AddRangeAsync(testimonials);
        await _dbContext.SaveChangesAsync();
    }
}
