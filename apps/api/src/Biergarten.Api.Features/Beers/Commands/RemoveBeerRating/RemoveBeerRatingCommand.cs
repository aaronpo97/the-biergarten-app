using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.RemoveBeerRating;

/// <summary>
///     Represents a request to remove a user's active rating from a beer post.
/// </summary>
public record RemoveBeerRatingCommand(Guid BeerPostId, Guid RatedById) : IRequest;
