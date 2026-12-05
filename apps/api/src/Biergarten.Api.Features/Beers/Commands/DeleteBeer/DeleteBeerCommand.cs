using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.DeleteBeer;

/// <summary>
///     Represents a request to delete a beer post on behalf of a caller.
/// </summary>
public record DeleteBeerCommand(Guid BeerPostId, Guid RequestingUserId) : IRequest;
