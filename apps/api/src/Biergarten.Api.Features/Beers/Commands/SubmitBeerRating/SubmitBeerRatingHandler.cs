using Biergarten.Api.Features.Beers.Repository;
using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.SubmitBeerRating;

/// <summary>
///     Processes <see cref="SubmitBeerRatingCommand" /> requests.
/// </summary>
public class SubmitBeerRatingHandler(IBeerRatingRepository beerRatingRepository)
    : IRequestHandler<SubmitBeerRatingCommand, Unit>
{
    /// <summary>
    ///     Records the rating. The repository checks in the same batch that the beer exists.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the beer post or the user account does not exist.
    /// </exception>
    public async Task<Unit> Handle(
        SubmitBeerRatingCommand request,
        CancellationToken cancellationToken
    )
    {
        await beerRatingRepository.UpsertAsync(
            request.BeerPostId,
            request.RatedById,
            request.Rating,
            cancellationToken
        );

        return Unit.Value;
    }
}
