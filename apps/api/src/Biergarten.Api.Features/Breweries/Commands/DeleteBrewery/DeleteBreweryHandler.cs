using Biergarten.Api.Features.Breweries.Repository;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Commands.DeleteBrewery;

/// <summary>
///     Processes <see cref="DeleteBreweryCommand" /> requests.
/// </summary>
public class DeleteBreweryHandler(IBreweryRepository repository)
    : IRequestHandler<DeleteBreweryCommand>
{
    /// <summary>
    ///     Checks that the caller can delete the post, then deletes the row version that the check
    ///     read.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the brewery post does not exist.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ForbiddenException">
    ///     Thrown when the caller did not create the brewery post.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown when the post changed after the check, or if beer posts still reference the
    ///     brewery.
    /// </exception>
    public async Task Handle(DeleteBreweryCommand request, CancellationToken cancellationToken)
    {
        BreweryPostOwnership ownership = await repository.AuthorizeChangeAsync(
            request.BreweryPostId,
            request.RequestingUserId,
            cancellationToken
        );

        await repository.DeleteAsync(
            request.BreweryPostId,
            ownership.RowVersion,
            cancellationToken
        );
    }
}
