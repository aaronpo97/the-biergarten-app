using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.SubmitBeerRating;

/// <summary>
///     Represents a request to submit or update a user's rating for a beer post.
/// </summary>
/// <remarks>
///     The type is <see cref="IRequest{Unit}" />, so that the pipeline behaviors run.
/// </remarks>
public record SubmitBeerRatingCommand(Guid BeerPostId, Guid RatedById, int Rating) : IRequest<Unit>;

/// <summary>
///     Defines the client-supplied body for submitting a beer rating.
/// </summary>
public record SubmitBeerRatingRequest(int Rating);
