using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Repository;
using MediatR;

namespace Biergarten.Api.Features.Beers.Queries.GetBreweryBeers;

/// <summary>
///     Handles ordered, paged queries for the beer posts of one brewery.
/// </summary>
public class GetBreweryBeersHandler(IBeerRepository repository)
    : IRequestHandler<GetBreweryBeersQuery, IEnumerable<BeerDto>>
{
    /// <summary>
    ///     Retrieves and maps the requested page of the brewery's beer posts.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the brewery does not exist.
    /// </exception>
    public async Task<IEnumerable<BeerDto>> Handle(
        GetBreweryBeersQuery request,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<BeerPost> beers = await repository.GetByBreweryAsync(
            request.BreweryPostId,
            request.Limit ?? BeerListLimits.DefaultLimit,
            request.Offset ?? 0,
            request.RequestingUserId,
            cancellationToken
        );
        // Map now, so that a mapping fault raises inside the MediatR pipeline and the exception
        // filter, not later while the response serializes.
        return beers.Select(b => b.ToDto()).ToList();
    }
}
