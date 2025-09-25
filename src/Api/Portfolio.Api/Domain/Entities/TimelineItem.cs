namespace Portfolio.Api.Domain.Entities;

public class TimelineItem
{
    public Guid Id { get; set; }
    public string Type { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Org { get; set; } = default!;
    public DateOnly Start { get; set; }
    public DateOnly? End { get; set; }
    public string Description { get; set; } = default!;
}
