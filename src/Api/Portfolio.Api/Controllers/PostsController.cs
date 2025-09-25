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
public class PostsController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly MarkdownService _markdownService;
    private readonly IDistributedCache _cache;

    public PostsController(AppDbContext dbContext, MarkdownService markdownService, IDistributedCache cache)
    {
        _dbContext = dbContext;
        _markdownService = markdownService;
        _cache = cache;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<PostDto>>> GetPosts([FromQuery] int page = 1, [FromQuery] int pageSize = 6)
    {
        var key = $"posts:{page}:{pageSize}";
        var cached = await _cache.GetStringAsync(key);
        if (cached is not null)
        {
            var payload = JsonSerializer.Deserialize<PagedResult<PostDto>>(cached);
            if (payload is not null)
            {
                return Ok(payload);
            }
        }

        var query = _dbContext.Posts.AsNoTracking().Where(p => p.Status == "published");
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(p => p.PublishedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => p.ToDto())
            .ToListAsync();

        var result = new PagedResult<PostDto>(items, page, pageSize, total);
        await _cache.SetStringAsync(key, JsonSerializer.Serialize(result), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        });

        return Ok(result);
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<PostDto>> GetBySlug(string slug)
    {
        var post = await _dbContext.Posts.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Slug == slug && p.Status == "published");
        if (post is null)
        {
            return NotFound();
        }
        return Ok(post.ToDto());
    }

    [Authorize(Policy = "RequireEditor")]
    [HttpPost]
    public async Task<ActionResult<PostDto>> CreatePost([FromBody] PostDto dto)
    {
        var entity = new Post
        {
            Id = Guid.NewGuid(),
            Slug = dto.Slug,
            Title = dto.Title,
            Summary = dto.Summary,
            ContentMarkdown = dto.ContentMarkdown,
            CoverImageUrl = dto.CoverImageUrl,
            PublishedAt = dto.PublishedAt,
            Status = dto.Status
        };

        var (html, readingTime) = _markdownService.Convert(dto.ContentMarkdown);
        entity.ContentHtml = html;
        entity.ReadingTime = readingTime;
        entity.Tags = (dto.Tags ?? Array.Empty<string>()).Select(t => new PostTag { Value = t }).ToList();

        await _dbContext.Posts.AddAsync(entity);
        await _dbContext.SaveChangesAsync();

        await _cache.RemoveAsync("posts:1:6");

        return CreatedAtAction(nameof(GetBySlug), new { slug = entity.Slug }, entity.ToDto());
    }
}
