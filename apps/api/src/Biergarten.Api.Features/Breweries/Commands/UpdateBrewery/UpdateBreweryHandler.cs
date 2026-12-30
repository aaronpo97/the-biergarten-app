using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Api.Features.Breweries.Repository;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Commands.UpdateBrewery;

/// <summary>
///     Persists changes requested through <see cref="UpdateBreweryCommand" />.
/// </summary>
public class UpdateBreweryHandler(IBreweryRepository repository)
    : IRequestHandler<UpdateBreweryCommand, BreweryDto>
{
    /// <summary>
    ///     Checks that the caller can change the post, then saves it with the row version that the
    ///     client read.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the brewery post or its requested city cannot be found.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ForbiddenException">
    ///     Thrown if the caller did not create the brewery post.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown if the post has changed since its supplied row version was read.
    /// </exception>
    public async Task<BreweryDto> Handle(
        UpdateBreweryCommand request,
        CancellationToken cancellationToken
    )
    {
        // The client's row version guards the write, so the one that the check read is not
        // needed: a change after the check makes the client's version stale.
        await repository.AuthorizeChangeAsync(
            request.BreweryPostId,
            request.RequestingUserId,
            cancellationToken
        );

        BreweryPost entity = new()
        {
            BreweryPostId = request.BreweryPostId,
            RowVersion = request.RowVersion,
            BreweryName = request.BreweryName,
            Description = request.Description,
            FoundedYear = request.FoundedYear,
            BreweryTypeId = request.BreweryTypeId,
            Website = request.Website,
            UpdatedAt = DateTime.UtcNow,
            Location = request.Location is null
                ? null
                : new BreweryPostLocation
                {
                    BreweryPostLocationId = request.Location.BreweryPostLocationId,
                    BreweryPostId = request.BreweryPostId,
                    CityId = request.Location.CityId,
                    AddressLine1 = request.Location.AddressLine1,
                    AddressLine2 = request.Location.AddressLine2,
                    PostalCode = request.Location.PostalCode,
                    Coordinates = request.Location.Coordinates?.ToEntity(),
                },
        };

        BreweryPost updated = await repository.UpdateAsync(entity, cancellationToken);
        return updated.ToDto();
    }
}
