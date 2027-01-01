using MediatR;

namespace Biergarten.Api.Features.Breweries.Commands.SubmitBreweryRating;

/// <summary>
///     Represents a request to submit or update a user's rating for a brewery post.
/// </summary>
/// <remarks>
///     The type is <see cref="IRequest{Unit}" /> and not <see cref="IRequest" />. MediatR runs each
///     <see cref="MediatR.IPipelineBehavior{TRequest,TResponse}" />, for example
///     <c>ValidationBehavior</c>, only for a request with a response type.
/// </remarks>
public record SubmitBreweryRatingCommand(Guid BreweryPostId, Guid RatedById, int Rating)
    : IRequest<Unit>;

/// <summary>
///     Defines the client-supplied body for submitting a brewery rating.
/// </summary>
public record SubmitBreweryRatingRequest(int Rating);
