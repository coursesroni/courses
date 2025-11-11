using Microsoft.AspNetCore.Identity;

namespace MindTraining.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string? DisplayName { get; set; }

    public string? AvatarUrl { get; set; }
}

