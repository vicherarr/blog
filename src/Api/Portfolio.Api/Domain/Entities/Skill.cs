namespace Portfolio.Api.Domain.Entities;

public class Skill
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Area { get; set; } = default!;
    public int Level { get; set; }
    public int Years { get; set; }
}
