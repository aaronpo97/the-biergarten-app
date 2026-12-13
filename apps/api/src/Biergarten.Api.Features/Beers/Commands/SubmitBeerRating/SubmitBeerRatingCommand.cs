using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.SubmitBeerRating;

/// <summary>
///     Represents a request to submit or update a user's rating for a beer post.
/// </summary>
/// <remarks>
///     Declared as <see cref="IRequest{Unit}" />, the same as the brewery rating command.
/// </remarks>
public record SubmitBeerRatingCommand(Guid BeerPostId, Guid RatedById, int Rating) : IRequest<Unit>;

/// <summary>
///     Defines the client-supplied body for submitting a beer rating.
/// </summary>
public record SubmitBeerRatingRequest(int Rating);
