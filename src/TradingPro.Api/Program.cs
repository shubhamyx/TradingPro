using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using TradingPro.Api.Middleware;
using TradingPro.Application;
using TradingPro.Infrastructure;
using TradingPro.Infrastructure.Identity;
using TradingPro.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ---- Services (what the app CAN use) ----
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database");   // /health now also checks SQL Server

// Read JWT settings once; refuse to start without a signing key (fail fast).
var jwt = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>() ?? new JwtSettings();
if (string.IsNullOrWhiteSpace(jwt.SigningKey))
    throw new InvalidOperationException("Jwt:SigningKey is missing. Set it with dotnet user-secrets.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;   // keep claim names as written ("sub", "role")
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),   // default is 5 minutes, too generous
            NameClaimType = "sub",
            RoleClaimType = "role"                  // makes [Authorize(Roles = "Admin")] work
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// ---- Pipeline (what happens to each request, in this ORDER) ----
app.UseExceptionHandler();            // first, so it catches errors from everything below
if (app.Environment.IsDevelopment())
    app.MapOpenApi();                 // API description at /openapi/v1.json
app.UseAuthentication();              // who are you? (reads the JWT)
app.UseAuthorization();               // are you allowed? (checks [Authorize])
app.MapControllers();
app.MapHealthChecks("/health");

await DbSeeder.SeedAsync(app.Services, app.Configuration);
app.Run();