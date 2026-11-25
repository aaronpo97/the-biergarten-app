using MediatR;

namespace Biergarten.Api.Features.Breweries.Commands.SubmitBreweryRating;

/// <summary>
///     Represents a request to submit or update a user's rating for a brewery post.
/// </summary>
/// <remarks>
///     Declared as <see cref="IRequest{Unit}" /> rather than the shorthand <see cref="IRequest" />:
///     MediatR only runs <see cref="MediatR.IPipelineBehavior{TRequest,TResponse}" />s (including
///     <c>ValidationBehavior</c>) for requests sent through its generic <c>Send&lt;TResponse&gt;</c>
///     overload, which a plain <see cref="IRequest" /> does not resolve to.
/// </remarks>
public record SubmitBreweryRatingCommand(Guid BreweryPostId, Guid RatedById, int Rating)
    : IRequest<Unit>;

/// <summary>
///     Defines the client-supplied body for submitting a brewery rating.
/// </summary>
public record SubmitBreweryRatingRequest(int Rating);
