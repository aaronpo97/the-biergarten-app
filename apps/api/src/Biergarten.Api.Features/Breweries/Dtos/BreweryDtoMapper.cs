using Biergarten.Api.Domain.Entities;

namespace Biergarten.Api.Features.Breweries.Dtos;

/// <summary>
///     Converts brewery domain entities into API response models.
/// </summary>
public static class BreweryDtoMapper
{
    /// <summary>
    ///     Converts a brewery post into its complete API representation.
    /// </summary>
    /// <param name="yourRating">
    ///     The active rating of the requesting user. The value is <see langword="null" /> for an
    ///     anonymous request, or when the caller does not read ratings, for example on create and
    ///     update.
    /// </param>
    public static BreweryDto ToDto(this BreweryPost brewery, int? yourRating = null) =>
        new(
            brewery.BreweryPostId,
            brewery.PostedById,
            brewery.BreweryName,
            brewery.Description,
            brewery.CreatedAt,
            brewery.UpdatedAt,
            brewery.RowVersion,
            brewery.Location is null
                ? null
                : new BreweryLocationDto(
                    brewery.Location.BreweryPostLocationId,
                    brewery.Location.CityId,
                    brewery.Location.City?.CityName ?? string.Empty,
                    brewery.Location.City?.StateProvince?.StateProvinceName ?? string.Empty,
                    brewery.Location.City?.StateProvince?.Iso31662 ?? string.Empty,
                    brewery.Location.City?.StateProvince?.Country?.CountryName ?? string.Empty,
                    brewery.Location.City?.StateProvince?.Country?.Iso31661 ?? string.Empty,
                    brewery.Location.AddressLine1,
                    brewery.Location.AddressLine2,
                    brewery.Location.PostalCode,
                    brewery.Location.Coordinates?.ToDto()
                ),
            brewery.AverageRating,
            brewery.RatingCount,
            yourRating,
            brewery.FeaturedDates,
            brewery.FoundedYear,
            brewery.BreweryTypeId,
            brewery.BreweryType,
            brewery.Website,
            brewery.BeerCount
        );

    /// <summary>Converts a brewery post into its representation for location searches.</summary>
    public static BreweryWithLocationDto ToSimplifiedDto(this BreweryPost brewery) =>
        new(
            brewery.BreweryPostId,
            brewery.BreweryName,
            brewery.Location is null
                ? null
                : new BreweryLocationDto(
                    brewery.Location.BreweryPostLocationId,
                    brewery.Location.CityId,
                    brewery.Location.City?.CityName ?? string.Empty,
                    brewery.Location.City?.StateProvince?.StateProvinceName ?? string.Empty,
                    brewery.Location.City?.StateProvince?.Iso31662 ?? string.Empty,
                    brewery.Location.City?.StateProvince?.Country?.CountryName ?? string.Empty,
                    brewery.Location.City?.StateProvince?.Country?.Iso31661 ?? string.Empty,
                    brewery.Location.AddressLine1,
                    brewery.Location.AddressLine2,
                    brewery.Location.PostalCode,
                    brewery.Location.Coordinates?.ToDto()
                ),
            brewery.DistanceFromUser?.DistanceMetres
        );

    /// <summary>
    ///     Converts coordinates into their API representation.
    /// </summary>
    public static CoordinatesDto ToDto(this CoordinateData coordinates) =>
        new(coordinates.Latitude, coordinates.Longitude);

    /// <summary>
    ///     Converts client-supplied coordinates into the domain value.
    /// </summary>
    public static CoordinateData ToEntity(this CoordinatesDto coordinates) =>
        new(coordinates.Latitude, coordinates.Longitude);
}
