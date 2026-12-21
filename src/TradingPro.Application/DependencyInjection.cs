using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TradingPro.Application.Common.Behaviors;

namespace TradingPro.Application;

// Each layer registers its own services. Program.cs will just call
// builder.Services.AddApplication(); instead of knowing every class.
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);           // finds all handlers
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));    // plugs in validation
        });

        services.AddValidatorsFromAssembly(assembly);             // finds all validators
        return services;
    }
}