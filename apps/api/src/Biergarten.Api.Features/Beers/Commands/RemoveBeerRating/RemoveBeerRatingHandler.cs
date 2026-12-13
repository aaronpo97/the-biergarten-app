using Biergarten.Api.Features.Beers.Repository;
using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.RemoveBeerRating;

/// <summary>
///     Processes <see cref="RemoveBeerRatingCommand" /> requests.
/// </summary>
public class RemoveBeerRatingHandler(IBeerRatingRepository beerRatingRepository)
    : IRequestHandler<RemoveBeerRatingCommand>
{
    /// <summary>
    ///     Removes the rating. The repository checks in the same batch that the beer exists.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the beer post does not exist.
    /// </exception>
    public async Task Handle(
        RemoveBeerRatingCommand request,
        CancellationToken cancellationToken
    ) =>
        await beerRatingRepository.RemoveAsync(
            request.BeerPostId,
            request.RatedById,
            cancellationToken
        );
}
