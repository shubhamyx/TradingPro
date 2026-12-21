using Microsoft.AspNetCore.Identity;

namespace TradingPro.Infrastructure.Identity;

// IdentityUser already has Email, PasswordHash, LockoutEnd, etc.
// <Guid> makes the primary key a Guid instead of the default string.
// We just add what's missing.
public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
}