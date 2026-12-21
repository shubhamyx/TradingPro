using Microsoft.AspNetCore.Identity;
using TradingPro.Application.Common.Interfaces;
using TradingPro.Application.Common.Models;

namespace TradingPro.Infrastructure.Identity;

// The real implementation of IIdentityService, using ASP.NET Identity's UserManager.
public class IdentityService(UserManager<ApplicationUser> userManager) : IIdentityService
{
    public async Task<CreateUserResult> CreateUserAsync(string email, string password, string fullName, CancellationToken ct)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,     // we log in by email, so username = email
            Email = email,
            FullName = fullName
        };

        // Hashes the password, checks password rules + unique email, saves the user.
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            return CreateUserResult.Failure(result.Errors.Select(e => e.Description));

        var roleResult = await userManager.AddToRoleAsync(user, Roles.Trader);
        if (!roleResult.Succeeded)
            return CreateUserResult.Failure(roleResult.Errors.Select(e => e.Description));

        return CreateUserResult.Success(user.Id);
    }

    public async Task<UserInfo?> CheckPasswordAsync(string email, string password, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null) return null;

        // After 5 wrong passwords the account is locked for 15 minutes (brute-force protection).
        if (await userManager.IsLockedOutAsync(user)) return null;

        if (!await userManager.CheckPasswordAsync(user, password))
        {
            await userManager.AccessFailedAsync(user);   // counts the failed attempt
            return null;
        }

        await userManager.ResetAccessFailedCountAsync(user);
        return await ToUserInfoAsync(user);
    }

    public async Task<UserInfo?> GetUserAsync(Guid userId, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        return user is null ? null : await ToUserInfoAsync(user);
    }

    // Converts Identity's class into our plain UserInfo record.
    private async Task<UserInfo> ToUserInfoAsync(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        return new UserInfo(user.Id, user.Email!, user.FullName, roles.ToList());
    }
}