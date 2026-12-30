using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Api.Features.Breweries.Repository;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Queries.GetAllBreweryTypes;

/// <summary>
///     Handles brewery-type queries.
/// </summary>
public class GetAllBreweryTypesHandler(IBreweryTypeRepository repository)
    : IRequestHandler<GetAllBreweryTypesQuery, IEnumerable<BreweryTypeDto>>
{
    /// <summary>
    ///     Retrieves every brewery type.
    /// </summary>
    public Task<IEnumerable<BreweryTypeDto>> Handle(
        GetAllBreweryTypesQuery request,
        CancellationToken cancellationToken
    ) => repository.GetAllAsync(cancellationToken);
}
