using Biergarten.Api.Features.Beers.Repository;
using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.LikeBeer;

/// <summary>
///     Processes <see cref="LikeBeerCommand" /> requests.
/// </summary>
public class LikeBeerHandler(IBeerLikeRepository beerLikeRepository)
    : IRequestHandler<LikeBeerCommand, Unit>
{
    /// <summary>Records the like.</summary>
    /// <remarks>The repository checks in the same batch that the beer exists.</remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the beer post or the user account does not exist.
    /// </exception>
    public async Task<Unit> Handle(LikeBeerCommand request, CancellationToken cancellationToken)
    {
        await beerLikeRepository.LikeAsync(
            request.BeerPostId,
            request.LikedById,
            cancellationToken
        );

        return Unit.Value;
    }
}
