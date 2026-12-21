namespace TradingPro.Application.Common.Models;

public record AuthTokens(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt);

public record UserInfo(Guid Id, string Email, string FullName, IReadOnlyList<string> Roles);

public record CreateUserResult(bool Succeeded, Guid UserId, IReadOnlyList<string> Errors)
{
    public static CreateUserResult Success(Guid userId) => new(true, userId, []);
    public static CreateUserResult Failure(IEnumerable<string> errors) => new(false, Guid.Empty, errors.ToList());
}
public record AuthResult(UserInfo User, AuthTokens Tokens);
