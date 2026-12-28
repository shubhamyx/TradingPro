using MediatR;
using Microsoft.AspNetCore.Mvc;
using TradingPro.Application.Common.Models;
using TradingPro.Application.Features.Auth.Login;
using TradingPro.Application.Features.Auth.Logout;
using TradingPro.Application.Features.Auth.Refresh;
using TradingPro.Application.Features.Auth.Register;

namespace TradingPro.Api.Controllers;

[ApiController]                 // automatic 400 for malformed JSON, [FromBody] by default
[Route("api/auth")]
public class AuthController(ISender mediator) : ControllerBase
{
    private const string RefreshCookie = "refreshToken";

    // Request/response shapes for HTTP only. They're separate from the commands,
    // so the public API can stay stable while the inside changes.
    public record RegisterRequest(string Email, string Password, string FullName);
    public record LoginRequest(string Email, string Password);
    public record AuthResponse(string AccessToken, DateTime ExpiresAt, UserInfo? User);

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(new RegisterCommand(req.Email, req.Password, req.FullName), ct);
        SetRefreshCookie(result.Tokens);
        return Ok(new AuthResponse(result.Tokens.AccessToken, result.Tokens.AccessTokenExpiresAt, result.User));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest req, CancellationToken ct)
    {
        var result = await mediator.Send(new LoginCommand(req.Email, req.Password), ct);
        SetRefreshCookie(result.Tokens);
        return Ok(new AuthResponse(result.Tokens.AccessToken, result.Tokens.AccessTokenExpiresAt, result.User));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh(CancellationToken ct)
    {
        // The browser sends the cookie automatically; JavaScript never sees it.
        var token = Request.Cookies[RefreshCookie];
        if (string.IsNullOrEmpty(token)) return Unauthorized();

        var tokens = await mediator.Send(new RefreshTokenCommand(token), ct);
        SetRefreshCookie(tokens);   // rotation: the browser gets the NEW refresh token
        return Ok(new AuthResponse(tokens.AccessToken, tokens.AccessTokenExpiresAt, null));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var token = Request.Cookies[RefreshCookie];
        if (!string.IsNullOrEmpty(token))
            await mediator.Send(new LogoutCommand(token), ct);

        Response.Cookies.Delete(RefreshCookie, new CookieOptions { Path = "/api/auth" });
        return NoContent();   // 204: success, nothing to return
    }

    private void SetRefreshCookie(AuthTokens tokens) =>
        Response.Cookies.Append(RefreshCookie, tokens.RefreshToken, new CookieOptions
        {
            HttpOnly = true,                 // JavaScript can't read it, so XSS can't steal it
            Secure = true,                   // HTTPS only (browsers allow localhost)
            SameSite = SameSiteMode.Strict,  // never sent from other sites (blocks CSRF)
            Expires = tokens.RefreshTokenExpiresAt,
            Path = "/api/auth"               // only sent to auth endpoints, not every request
        });
}