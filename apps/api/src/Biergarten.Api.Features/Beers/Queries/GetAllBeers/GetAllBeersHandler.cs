using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Repository;
using MediatR;

namespace Biergarten.Api.Features.Beers.Queries.GetAllBeers;

/// <summary>
///     Handles ordered, paged beer-post queries.
/// </summary>
public class GetAllBeersHandler(IBeerRepository repository)
    : IRequestHandler<GetAllBeersQuery, IEnumerable<BeerDto>>
{
    /// <summary>
    ///     Retrieves and maps the requested page of beer posts.
    /// </summary>
    public async Task<IEnumerable<BeerDto>> Handle(
        GetAllBeersQuery request,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<BeerPost> beers = await repository.GetAllAsync(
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
