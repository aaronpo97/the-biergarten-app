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
    ///     Thrown when the beer post or the requested beer style cannot be found.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ForbiddenException">
    ///     Thrown when the caller did not create the beer post.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown when the post changed after the client read it.
    /// </exception>
    public async Task<BeerDto> Handle(
        UpdateBeerCommand request,
        CancellationToken cancellationToken
    )
    {
        // The write uses the row version from the client, and not the one from this check. If the
        // post changes after the check, the client's version is old and the write fails.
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
