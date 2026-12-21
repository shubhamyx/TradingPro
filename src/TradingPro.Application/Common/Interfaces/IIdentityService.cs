using TradingPro.Application.Common.Models;

namespace TradingPro.Application.Common.Interfaces;
public interface IIdentityService
{
    Task<CreateUserResult> CreateUserAsync(string email, string password, string fullName, CancellationToken ct);

    Task<UserInfo?> CheckPasswordAsync(string email, string password, CancellationToken ct);

    Task<UserInfo?> GetUserAsync(Guid userId, CancellationToken ct);
}