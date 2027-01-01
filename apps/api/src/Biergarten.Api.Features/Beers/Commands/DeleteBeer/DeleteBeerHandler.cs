using Biergarten.Api.Features.Beers.Repository;
using MediatR;

namespace Biergarten.Api.Features.Beers.Commands.DeleteBeer;

/// <summary>
///     Processes <see cref="DeleteBeerCommand" /> requests.
/// </summary>
public class DeleteBeerHandler(IBeerRepository repository) : IRequestHandler<DeleteBeerCommand>
{
    /// <summary>
    ///     Checks that the caller can delete the post, then deletes the row version that the check
    ///     read.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the beer post does not exist.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ForbiddenException">
    ///     Thrown when the caller did not create the beer post.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown when the post changed after the check.
    /// </exception>
    public async Task Handle(DeleteBeerCommand request, CancellationToken cancellationToken)
    {
        BeerPostOwnership ownership = await repository.AuthorizeChangeAsync(
            request.BeerPostId,
            request.RequestingUserId,
            cancellationToken
        );

        await repository.DeleteAsync(request.BeerPostId, ownership.RowVersion, cancellationToken);
    }
}
