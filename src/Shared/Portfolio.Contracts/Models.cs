namespace Portfolio.Contracts;

public record ProjectDto(Guid Id, string Slug, string Title, string Summary, string CaseStudyMarkdown, string CaseStudyHtml,
    string CoverImageUrl, IReadOnlyList<string> Gallery, IReadOnlyList<string> TechStack, string Role, string Duration,
    string Outcomes, IReadOnlyDictionary<string, string> Metrics, IReadOnlyDictionary<string, string> Links,
    DateTimeOffset? PublishedAt, string Status);

public record PostDto(Guid Id, string Slug, string Title, string Summary, string ContentMarkdown, string ContentHtml,
    string CoverImageUrl, IReadOnlyList<string> Tags, DateTimeOffset? PublishedAt, string Status, int ReadingTimeMinutes);

public record TalkDto(Guid Id, string Title, string Event, DateTimeOffset Date, string Location, string? SlideUrl, string? VideoUrl);

public record TestimonialDto(Guid Id, string AuthorName, string AuthorRole, string AvatarUrl, string Quote, string? Link);

public record SkillDto(Guid Id, string Name, string Area, int Level, int Years);

public record TimelineItemDto(Guid Id, string Type, string Title, string Org, DateOnly Start, DateOnly? End, string Description);

public record SearchResultDto(string Type, string Title, string Slug, string Summary, DateTimeOffset? PublishedAt);

public record ContactRequestDto(string Name, string Email, string Message);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
