using Biergarten.Api.Features.Beers.Repository;
using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.UnlikeBeer;

/// <summary>
///     Processes <see cref="UnlikeBeerCommand" /> requests.
/// </summary>
public class UnlikeBeerHandler(IBeerLikeRepository beerLikeRepository)
    : IRequestHandler<UnlikeBeerCommand, Unit>
{
    /// <summary>Removes the like.</summary>
    /// <remarks>The repository checks in the same batch that the beer exists.</remarks>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the beer post does not exist.
    /// </exception>
    public async Task<Unit> Handle(UnlikeBeerCommand request, CancellationToken cancellationToken)
    {
        await beerLikeRepository.UnlikeAsync(
            request.BeerPostId,
            request.LikedById,
            cancellationToken
        );

        return Unit.Value;
    }
}
