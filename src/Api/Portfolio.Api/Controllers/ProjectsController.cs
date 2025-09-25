using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Portfolio.Api.Data;
using Portfolio.Api.Domain.Entities;
using Portfolio.Api.Extensions;
using Portfolio.Api.Services;
using Portfolio.Contracts;
using System.Text.Json;

namespace Portfolio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly MarkdownService _markdownService;
    private readonly IDistributedCache _cache;

    public ProjectsController(AppDbContext dbContext, MarkdownService markdownService, IDistributedCache cache)
    {
        _dbContext = dbContext;
        _markdownService = markdownService;
        _cache = cache;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProjectDto>>> GetProjects([FromQuery] string? stack, [FromQuery] int page = 1, [FromQuery] int pageSize = 9)
    {
        var key = $"projects:{stack}:{page}:{pageSize}";
        var cached = await _cache.GetStringAsync(key);
        if (cached is not null)
        {
            var payload = JsonSerializer.Deserialize<PagedResult<ProjectDto>>(cached);
            if (payload is not null)
            {
                return Ok(payload);
            }
        }

        var query = _dbContext.Projects.AsNoTracking().Where(p => p.Status == "published");
        if (!string.IsNullOrWhiteSpace(stack))
        {
            query = query.Where(p => p.TechStack.Any(t => t.Value == stack));
        }

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(p => p.PublishedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => p.ToDto())
            .ToListAsync();

        var result = new PagedResult<ProjectDto>(items, page, pageSize, total);
        await _cache.SetStringAsync(key, JsonSerializer.Serialize(result), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
        });

        return Ok(result);
    }

    [HttpGet("featured")]
    public async Task<ActionResult<IEnumerable<ProjectDto>>> GetFeatured()
    {
        var key = "projects:featured";
        var cached = await _cache.GetStringAsync(key);
        if (cached is not null)
        {
            var payload = JsonSerializer.Deserialize<List<ProjectDto>>(cached);
            if (payload is not null)
            {
                return Ok(payload);
            }
        }

        var projects = await _dbContext.Projects.AsNoTracking()
            .Where(p => p.Status == "published")
            .OrderByDescending(p => p.PublishedAt)
            .Take(3)
            .Select(p => p.ToDto())
            .ToListAsync();

        await _cache.SetStringAsync(key, JsonSerializer.Serialize(projects), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        });

        return Ok(projects);
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<ProjectDto>> GetBySlug(string slug)
    {
        var project = await _dbContext.Projects.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Slug == slug);
        if (project is null)
        {
            return NotFound();
        }
        return Ok(project.ToDto());
    }

    [Authorize(Policy = "RequireEditor")]
    [HttpPost]
    public async Task<ActionResult<ProjectDto>> CreateProject([FromBody] ProjectDto dto)
    {
        var entity = new Project
        {
            Id = Guid.NewGuid(),
            Slug = dto.Slug,
            Title = dto.Title,
            Summary = dto.Summary,
            CaseStudyMarkdown = dto.CaseStudyMarkdown,
            CoverImageUrl = dto.CoverImageUrl,
            Role = dto.Role,
            Duration = dto.Duration,
            Outcomes = dto.Outcomes,
            PublishedAt = dto.PublishedAt,
            Status = dto.Status
        };

        entity.TechStack = (dto.TechStack ?? Array.Empty<string>()).Select(t => new TechStackItem { Value = t }).ToList();
        entity.Gallery = (dto.Gallery ?? Array.Empty<string>()).Select(g => new GalleryImage { Url = g }).ToList();
        entity.Links = (dto.Links ?? new Dictionary<string, string>()).Select(l => new ProjectLink { Key = l.Key, Value = l.Value }).ToList();
        entity.Metrics = (dto.Metrics ?? new Dictionary<string, string>()).Select(m => new ProjectMetric { Key = m.Key, Value = m.Value }).ToList();

        var (html, _) = _markdownService.Convert(dto.CaseStudyMarkdown);
        entity.CaseStudyHtml = html;

        await _dbContext.Projects.AddAsync(entity);
        await _dbContext.SaveChangesAsync();

        await _cache.RemoveAsync("projects:featured");

        return CreatedAtAction(nameof(GetBySlug), new { slug = entity.Slug }, entity.ToDto());
    }
}
