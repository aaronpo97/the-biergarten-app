using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.LikeBeer;

/// <summary>
///     Represents a user's request to like a beer post.
/// </summary>
/// <remarks>
///     Declared as <see cref="IRequest{Unit}" />, so that the pipeline behaviours run.
/// </remarks>
public record LikeBeerCommand(Guid BeerPostId, Guid LikedById) : IRequest<Unit>;
