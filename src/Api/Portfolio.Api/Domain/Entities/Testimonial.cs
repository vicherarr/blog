namespace Portfolio.Api.Domain.Entities;

public class Testimonial
{
    public Guid Id { get; set; }
    public string AuthorName { get; set; } = default!;
    public string AuthorRole { get; set; } = default!;
    public string AvatarUrl { get; set; } = default!;
    public string Quote { get; set; } = default!;
    public string? Link { get; set; }
}
