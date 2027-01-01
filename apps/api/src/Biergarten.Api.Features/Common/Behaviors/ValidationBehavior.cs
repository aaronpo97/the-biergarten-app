using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace Biergarten.Api.Features.Common.Behaviors;

/// <summary>Runs the FluentValidation validators of a request before its handler.</summary>
/// <remarks>
///     The behavior throws <see cref="ValidationException" /> if a validator reports a failure.
/// </remarks>
public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <inheritdoc />
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken
    )
    {
        if (!validators.Any())
            return await next(cancellationToken);

        ValidationContext<TRequest> context = new(request);

        List<ValidationFailure> failures = (
            await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, cancellationToken)))
        )
            .SelectMany(result => result.Errors)
            .Where(failure => failure != null)
            .ToList();

        if (failures.Count > 0)
            throw new ValidationException(failures);

        return await next(cancellationToken);
    }
}
