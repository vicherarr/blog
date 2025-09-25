using Microsoft.EntityFrameworkCore;
using Portfolio.Api.Data;
using Portfolio.Api.Extensions;
using Portfolio.Contracts;

namespace Portfolio.Api.Services;

public class SearchService
{
    private readonly AppDbContext _dbContext;

    public SearchService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<SearchResultDto>> SearchAsync(string term, CancellationToken cancellationToken)
    {
        term = term.Trim();
        if (string.IsNullOrWhiteSpace(term))
        {
            return Array.Empty<SearchResultDto>();
        }

        var projectResults = await _dbContext.Projects
            .Where(p => p.Status == "published" && (EF.Functions.Like(p.Title, $"%{term}%") || EF.Functions.Like(p.Summary, $"%{term}%") || EF.Functions.Like(p.CaseStudyHtml, $"%{term}%")))
            .Select(p => new SearchResultDto("project", p.Title, p.Slug, p.Summary, p.PublishedAt))
            .ToListAsync(cancellationToken);

        var postResults = await _dbContext.Posts
            .Where(p => p.Status == "published" && (EF.Functions.Like(p.Title, $"%{term}%") || EF.Functions.Like(p.Summary, $"%{term}%") || EF.Functions.Like(p.ContentHtml, $"%{term}%")))
            .Select(p => new SearchResultDto("post", p.Title, p.Slug, p.Summary, p.PublishedAt))
            .ToListAsync(cancellationToken);

        return projectResults.Concat(postResults)
            .OrderByDescending(r => r.PublishedAt)
            .ToList();
    }
}
