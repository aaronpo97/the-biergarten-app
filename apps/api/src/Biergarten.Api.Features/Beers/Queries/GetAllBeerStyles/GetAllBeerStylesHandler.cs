using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Repository;
using MediatR;

namespace Biergarten.Api.Features.Beers.Queries.GetAllBeerStyles;

/// <summary>
///     Handles ordered, paged beer-style queries.
/// </summary>
public class GetAllBeerStylesHandler(IBeerStyleRepository repository)
    : IRequestHandler<GetAllBeerStylesQuery, IEnumerable<BeerStyleDto>>
{
    /// <summary>
    ///     Retrieves the requested page of beer styles.
    /// </summary>
    public Task<IEnumerable<BeerStyleDto>> Handle(
        GetAllBeerStylesQuery request,
        CancellationToken cancellationToken
    ) => repository.GetAllAsync(request.Limit, request.Offset, cancellationToken);
}
