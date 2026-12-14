using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Repository;
using MediatR;

namespace Biergarten.Api.Features.Beers.Queries.GetBeerById;

/// <summary>
///     Handles lookup requests for individual beer posts.
/// </summary>
public class GetBeerByIdHandler(IBeerRepository repository)
    : IRequestHandler<GetBeerByIdQuery, BeerDto?>
{
    /// <summary>
    ///     Retrieves and maps the post, if it exists.
    /// </summary>
    public async Task<BeerDto?> Handle(
        GetBeerByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        BeerPost? beer = await repository.GetByIdAsync(
            request.BeerPostId,
            request.RequestingUserId,
            cancellationToken
        );
        return beer?.ToDto();
    }
}
