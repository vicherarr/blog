namespace Portfolio.Api.Domain.Entities;

public class Post
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Summary { get; set; } = default!;
    public string ContentMarkdown { get; set; } = default!;
    public string ContentHtml { get; set; } = default!;
    public string CoverImageUrl { get; set; } = default!;
    public List<PostTag> Tags { get; set; } = new();
    public DateTimeOffset? PublishedAt { get; set; }
    public string Status { get; set; } = "draft";
    public int ReadingTime { get; set; }
}

public class PostTag
{
    public string Value { get; set; } = default!;
}
