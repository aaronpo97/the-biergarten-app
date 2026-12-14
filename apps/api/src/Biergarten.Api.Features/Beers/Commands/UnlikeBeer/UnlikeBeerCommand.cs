using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.UnlikeBeer;

/// <summary>
///     Represents a user's request to remove their like from a beer post.
/// </summary>
/// <remarks>
///     Declared as <see cref="IRequest{Unit}" />, so that the pipeline behaviours run.
/// </remarks>
public record UnlikeBeerCommand(Guid BeerPostId, Guid LikedById) : IRequest<Unit>;
