namespace MedRepTracking.Core.Behaviors;

using FluentValidation;
using MediatR;

/// <summary>
/// Runs every registered FluentValidation validator for <typeparamref name="TRequest"/>.
/// On failure it throws <see cref="FluentValidation.ValidationException"/>; the presentation
/// layer converts it to a 422 ProblemDetails. This replaces the previous reflection-based
/// Response&lt;T&gt; wiring and its InvalidOperationException.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators) => _validators = validators;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var validators = _validators as IValidator<TRequest>[] ?? _validators.ToArray();

        if (validators.Length == 0)
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            validators.Select(validator => validator.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .ToArray();

        if (failures.Length == 0)
        {
            return await next();
        }

        throw new FluentValidation.ValidationException(
            "One or more validation errors occurred.",
            failures);
    }
}