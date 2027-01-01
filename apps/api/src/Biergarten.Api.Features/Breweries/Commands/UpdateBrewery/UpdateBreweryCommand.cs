using Biergarten.Api.Features.Breweries.Dtos;
using MediatR;

namespace Biergarten.Api.Features.Breweries.Commands.UpdateBrewery;

/// <summary>
///     Describes the location supplied when updating a brewery.
/// </summary>
/// <param name="BreweryPostLocationId">
///     The ID for a new location. If the post already has a location, that location keeps its own
///     ID.
/// </param>
/// <param name="Coordinates">
///     Serialized geographic coordinates for the brewery.
/// </param>
public record UpdateBreweryLocation(
    Guid BreweryPostLocationId,
    Guid CityId,
    string AddressLine1,
    string? AddressLine2,
    string PostalCode,
    CoordinatesDto? Coordinates
);

/// <summary>Represents a change to an existing brewery post with optimistic concurrency.</summary>
/// <remarks>
///     If <see cref="Location" /> is <see langword="null" />, the update removes the existing
///     location.
/// </remarks>
public record UpdateBreweryCommand(
    Guid BreweryPostId,
    Guid RequestingUserId,
    byte[] RowVersion,
    string BreweryName,
    string Description,
    UpdateBreweryLocation? Location,
    short? FoundedYear = null,
    int? BreweryTypeId = null,
    string? Website = null
) : IRequest<BreweryDto>;

/// <summary>
///     Defines the client-supplied body for updating a brewery post.
/// </summary>
public record UpdateBreweryRequest(
    Guid BreweryPostId,
    byte[] RowVersion,
    string BreweryName,
    string Description,
    UpdateBreweryLocation? Location,
    short? FoundedYear = null,
    int? BreweryTypeId = null,
    string? Website = null
);
