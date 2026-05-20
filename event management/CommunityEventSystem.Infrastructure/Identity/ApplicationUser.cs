using Microsoft.AspNetCore.Identity;

namespace CommunityEventSystem.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}
