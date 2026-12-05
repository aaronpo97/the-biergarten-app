using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Repository;
using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.UpdateBeer;

/// <summary>
///     Persists changes requested through <see cref="UpdateBeerCommand" />.
/// </summary>
public class UpdateBeerHandler(IBeerRepository repository)
    : IRequestHandler<UpdateBeerCommand, BeerDto>
{
    /// <summary>
    ///     Updates the post. The repository checks in the same batch that the caller owns it.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the beer post or the requested beer style cannot be found.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ForbiddenException">
    ///     Thrown if the caller did not create the beer post.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown if the post has changed since its supplied row version was read.
    /// </exception>
    public async Task<BeerDto> Handle(
        UpdateBeerCommand request,
        CancellationToken cancellationToken
    )
    {
        BeerPost updated = await repository.UpdateAsync(
            new BeerPost
            {
                BeerPostId = request.BeerPostId,
                RowVersion = request.RowVersion,
                Name = request.Name,
                Description = request.Description,
                Abv = request.Abv,
                Ibu = request.Ibu,
                BeerStyleId = request.BeerStyleId,
            },
            request.RequestingUserId,
            cancellationToken
        );

        return updated.ToDto();
    }
}
