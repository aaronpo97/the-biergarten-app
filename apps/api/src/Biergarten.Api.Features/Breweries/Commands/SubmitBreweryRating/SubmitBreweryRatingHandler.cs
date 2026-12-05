using Biergarten.Api.Features.Breweries.Repository;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Commands.SubmitBreweryRating;

/// <summary>
///     Processes <see cref="SubmitBreweryRatingCommand" /> requests.
/// </summary>
public class SubmitBreweryRatingHandler(IBreweryRatingRepository breweryRatingRepository)
    : IRequestHandler<SubmitBreweryRatingCommand, Unit>
{
    /// <summary>
    ///     Records the rating. The repository checks in the same batch that the brewery exists.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the brewery post does not exist.
    /// </exception>
    public async Task<Unit> Handle(
        SubmitBreweryRatingCommand request,
        CancellationToken cancellationToken
    )
    {
        await breweryRatingRepository.UpsertAsync(
            request.BreweryPostId,
            request.RatedById,
            request.Rating,
            cancellationToken
        );

        return Unit.Value;
    }
}
