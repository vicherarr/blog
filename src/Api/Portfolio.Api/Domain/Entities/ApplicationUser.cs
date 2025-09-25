using Microsoft.AspNetCore.Identity;

namespace Portfolio.Api.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
    public string? AvatarUrl { get; set; }
}
