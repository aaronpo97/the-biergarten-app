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
    ///     Confirms that the caller owns the post before deleting it.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the brewery post does not exist.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ForbiddenException">
    ///     Thrown if the caller did not create the brewery post.
    /// </exception>
    public async Task Handle(DeleteBreweryCommand request, CancellationToken cancellationToken)
    {
        await repository.EnsureCallerOwnsBreweryAsync(
            request.BreweryPostId,
            request.RequestingUserId,
            cancellationToken
        );

        await repository.DeleteAsync(request.BreweryPostId, cancellationToken);
    }
}
