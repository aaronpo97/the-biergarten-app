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
    ///     Thrown when the brewery does not exist.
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
        // ToList maps the rows now. Thus, a mapping fault occurs inside the MediatR pipeline and
        // the exception filter, and not during the serialization of the response.
        return beers.Select(b => b.ToDto()).ToList();
    }
}
