namespace Portfolio.Api.Domain.Entities;

public class Project
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Summary { get; set; } = default!;
    public string CaseStudyMarkdown { get; set; } = default!;
    public string CaseStudyHtml { get; set; } = default!;
    public string CoverImageUrl { get; set; } = default!;
    public List<GalleryImage> Gallery { get; set; } = new();
    public List<TechStackItem> TechStack { get; set; } = new();
    public string Role { get; set; } = default!;
    public string Duration { get; set; } = default!;
    public string Outcomes { get; set; } = default!;
    public List<ProjectMetric> Metrics { get; set; } = new();
    public List<ProjectLink> Links { get; set; } = new();
    public DateTimeOffset? PublishedAt { get; set; }
    public string Status { get; set; } = "draft";
}

public class GalleryImage
{
    public string Url { get; set; } = default!;
}

public class TechStackItem
{
    public string Value { get; set; } = default!;
}

public class ProjectMetric
{
    public string Key { get; set; } = default!;
    public string Value { get; set; } = default!;
}

public class ProjectLink
{
    public string Key { get; set; } = default!;
    public string Value { get; set; } = default!;
}
