using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Api.Features.Breweries.Repository;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Queries.GetFeaturedBrewery;

/// <summary>
///     Handles requests for the featured brewery post.
/// </summary>
public class GetFeaturedBreweryHandler(
    IFeaturedBreweryRepository repository,
    TimeProvider timeProvider
) : IRequestHandler<GetFeaturedBreweryQuery, BreweryDto?>
{
    /// <summary>Returns the post that is featured now, or the fallback post.</summary>
    /// <remarks>
    ///     If the request has a user ID, the result contains the rating of that user.
    /// </remarks>
    public async Task<BreweryDto?> Handle(
        GetFeaturedBreweryQuery request,
        CancellationToken cancellationToken
    )
    {
        BreweryPost? brewery = await repository.GetFeaturedAsync(
            timeProvider.GetUtcNow().UtcDateTime,
            request.RequestingUserId,
            cancellationToken
        );

        return brewery?.ToDto(brewery.YourRating);
    }
}
