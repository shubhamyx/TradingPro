using FluentValidation;
using MediatR;

namespace TradingPro.Application.Common.Behaviors;

// A MediatR "pipeline behavior" runs BEFORE every handler, like middleware.
// This one runs all validators for the request; if any rule fails it throws,
// so handlers only ever receive valid input and never repeat these checks.
public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var results = await Task.WhenAll(
                validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = results.SelectMany(r => r.Errors).ToList();
            if (failures.Count > 0)
                throw new ValidationException(failures);   // API turns this into 400
        }

        return await next();   // continue to the actual handler
    }
}
