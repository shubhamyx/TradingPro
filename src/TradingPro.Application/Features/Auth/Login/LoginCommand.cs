using FluentValidation;
using MediatR;
using TradingPro.Application.Common.Interfaces;
using TradingPro.Application.Common.Models;

namespace TradingPro.Application.Features.Auth.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResult>;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class LoginCommandHandler(IIdentityService identity, ITokenService tokens)
    : IRequestHandler<LoginCommand, AuthResult>
{
    public async Task<AuthResult> Handle(LoginCommand request, CancellationToken ct)
    {
        // Same message whether the email or the password is wrong,
        // so attackers can't discover which emails are registered.
        var user = await identity.CheckPasswordAsync(request.Email, request.Password, ct)
                   ?? throw new UnauthorizedAccessException("Invalid email or password.");

        var authTokens = await tokens.CreateTokensAsync(user, ct);
        return new AuthResult(user, authTokens);
    }
}