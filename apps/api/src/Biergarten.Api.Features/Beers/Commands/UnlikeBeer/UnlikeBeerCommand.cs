using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.UnlikeBeer;

/// <summary>Represents a user's request to remove a like from a beer post.</summary>
/// <remarks>
///     The type is <see cref="IRequest{Unit}" />, so that the pipeline behaviors run.
/// </remarks>
public record UnlikeBeerCommand(Guid BeerPostId, Guid LikedById) : IRequest<Unit>;
