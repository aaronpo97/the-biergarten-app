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
    ///     Thrown when the brewery post, the brewery type or the city does not exist.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ForbiddenException">
    ///     Thrown when the caller did not create the brewery post.
    /// </exception>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.ConflictException">
    ///     Thrown when the post changed after the client read it.
    /// </exception>
    public async Task<BreweryDto> Handle(
        UpdateBreweryCommand request,
        CancellationToken cancellationToken
    )
    {
        // The write uses the row version from the client, and not the one from this check. If the
        // post changes after the check, the client's version is old and the write fails.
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
