using Microsoft.AspNetCore.Identity;

namespace CampusLink.Infrastructure;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}
