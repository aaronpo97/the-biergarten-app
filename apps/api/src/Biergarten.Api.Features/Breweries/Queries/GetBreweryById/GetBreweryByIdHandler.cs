using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Api.Features.Breweries.Repository;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Queries.GetBreweryById;

/// <summary>
///     Handles lookup requests for individual brewery posts.
/// </summary>
public class GetBreweryByIdHandler(IBreweryRepository repository)
    : IRequestHandler<GetBreweryByIdQuery, BreweryDto?>
{
    /// <summary>
    ///     Retrieves and maps the post, if it exists, including the caller's own rating when
    ///     <see cref="GetBreweryByIdQuery.RequestingUserId" /> is set.
    /// </summary>
    public async Task<BreweryDto?> Handle(
        GetBreweryByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        BreweryPost? brewery = await repository.GetByIdAsync(
            request.BreweryPostId,
            request.RequestingUserId,
            cancellationToken
        );
        if (brewery is null)
            return null;

        return brewery.ToDto(brewery.YourRating);
    }
}
