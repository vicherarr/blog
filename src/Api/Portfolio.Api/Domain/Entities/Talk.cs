namespace Portfolio.Api.Domain.Entities;

public class Talk
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public string Event { get; set; } = default!;
    public DateTimeOffset Date { get; set; }
    public string Location { get; set; } = default!;
    public string? SlideUrl { get; set; }
    public string? VideoUrl { get; set; }
}
