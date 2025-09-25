using Microsoft.EntityFrameworkCore;
using Portfolio.Api.Data;
using Portfolio.Api.Domain.Entities;
using Portfolio.Api.Services;
using Xunit;

namespace Portfolio.Api.Tests;

public class SearchServiceTests
{
    [Fact]
    public async Task SearchAsync_ReturnsProjectsAndPosts()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);
        context.Projects.Add(new Project
        {
            Id = Guid.NewGuid(),
            Slug = "demo",
            Title = "API resiliente",
            Summary = "Proyecto demo",
            CaseStudyMarkdown = "",
            CaseStudyHtml = "Contenido resiliente",
            CoverImageUrl = "",
            Role = "Lead",
            Duration = "2024",
            Outcomes = "",
            Status = "published"
        });
        context.Posts.Add(new Post
        {
            Id = Guid.NewGuid(),
            Slug = "observabilidad",
            Title = "Observabilidad",
            Summary = "Post demo",
            ContentMarkdown = "",
            ContentHtml = "Observabilidad",
            CoverImageUrl = "",
            Status = "published"
        });
        await context.SaveChangesAsync();

        var service = new SearchService(context);
        var result = await service.SearchAsync("demo", CancellationToken.None);

        Assert.Equal(2, result.Count);
    }
}
