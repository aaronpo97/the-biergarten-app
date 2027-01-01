using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Api.Features.Breweries.Repository;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Commands.CreateBrewery;

/// <summary>
///     Persists brewery posts created through <see cref="CreateBreweryCommand" />.
/// </summary>
public class CreateBreweryHandler(IBreweryRepository repository)
    : IRequestHandler<CreateBreweryCommand, BreweryDto>
{
    /// <summary>
    ///     Creates the post and its associated location with new identifiers.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown when the posting user, the brewery type or the city does not exist.
    /// </exception>
    public async Task<BreweryDto> Handle(
        CreateBreweryCommand request,
        CancellationToken cancellationToken
    )
    {
        BreweryPost entity = new()
        {
            BreweryPostId = Guid.NewGuid(),
            PostedById = request.PostedById,
            BreweryName = request.BreweryName,
            Description = request.Description,
            FoundedYear = request.FoundedYear,
            BreweryTypeId = request.BreweryTypeId,
            Website = request.Website,
            CreatedAt = DateTime.UtcNow,
            Location = new BreweryPostLocation
            {
                BreweryPostLocationId = Guid.NewGuid(),
                CityId = request.Location.CityId,
                AddressLine1 = request.Location.AddressLine1,
                AddressLine2 = request.Location.AddressLine2,
                PostalCode = request.Location.PostalCode,
                Coordinates = request.Location.Coordinates?.ToEntity(),
            },
        };

        await repository.CreateAsync(entity, cancellationToken);

        BreweryPost created =
            await repository.GetByIdAsync(
                entity.BreweryPostId,
                cancellationToken: cancellationToken
            )
            ?? throw new InvariantViolationException(
                $"Brewery '{entity.BreweryPostId}' was not found after a successful creation."
            );

        return created.ToDto();
    }
}
