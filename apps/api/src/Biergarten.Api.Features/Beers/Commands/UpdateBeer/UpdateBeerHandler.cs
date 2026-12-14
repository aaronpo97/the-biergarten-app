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
    ///     Checks that the caller can change the post, then saves it with the row version that the
    ///     client read.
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
        // The client's row version guards the write, so the one that the check read is not
        // needed: a change after the check makes the client's version stale.
        await repository.AuthorizeChangeAsync(
            request.BeerPostId,
            request.RequestingUserId,
            cancellationToken
        );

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
