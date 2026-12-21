using FluentValidation;
using FluentValidation.Results;
using MediatR;
using TradingPro.Application.Common.Interfaces;
using TradingPro.Application.Common.Models;
using TradingPro.Domain.Entities;

namespace TradingPro.Application.Features.Auth.Register;

// 1) The COMMAND: just the input data. IRequest<AuthResult> tells MediatR
//    "sending this returns an AuthResult".
public record RegisterCommand(string Email, string Password, string FullName) : IRequest<AuthResult>;

// 2) The VALIDATOR: input rules. ValidationBehavior runs it automatically
//    before the handler; the handler never sees bad input.
public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
    }
}

// 3) The HANDLER: the actual use case.
public class RegisterCommandHandler(IAppDbContext db, IIdentityService identity, ITokenService tokens)
    : IRequestHandler<RegisterCommand, AuthResult>
{
    public const decimal OpeningBalance = 1_000_000m;   // ₹10,00,000 virtual cash

    public async Task<AuthResult> Handle(RegisterCommand request, CancellationToken ct)
    {
        // Transaction: user + wallet are saved together or not at all.
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var created = await identity.CreateUserAsync(request.Email, request.Password, request.FullName, ct);
        if (!created.Succeeded)
            throw new ValidationException(created.Errors.Select(e => new ValidationFailure(string.Empty, e)));

        db.Wallets.Add(Wallet.Create(created.UserId, OpeningBalance));
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        var user = await identity.GetUserAsync(created.UserId, ct)
                   ?? throw new InvalidOperationException("User not found after creation.");

        var authTokens = await tokens.CreateTokensAsync(user, ct);
        return new AuthResult(user, authTokens);
    }
}