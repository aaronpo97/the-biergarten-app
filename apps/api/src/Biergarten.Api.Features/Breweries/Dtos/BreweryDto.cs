namespace Biergarten.Api.Features.Breweries.Dtos;

/// <summary>
///     Represents geographic coordinates in decimal degrees.
/// </summary>
public record CoordinatesDto(double Latitude, double Longitude);

/// <summary>
///     Represents location data returned for a brewery post.
/// </summary>
/// <param name="Coordinates">The geographic coordinates, or null when they are unknown.</param>
public record BreweryLocationDto(
    Guid BreweryPostLocationId,
    Guid CityId,
    string CityName,
    string StateProvinceName,
    string StateProvinceCode,
    string CountryName,
    string CountryCode,
    string AddressLine1,
    string? AddressLine2,
    string PostalCode,
    CoordinatesDto? Coordinates
);

/// <summary>
///     Represents a brewery post returned by the API.
/// </summary>
/// <param name="UpdatedAt">
///     The time of the last update, or null when the post has no updates.
/// </param>
/// <param name="RowVersion">The concurrency token that an update requires.</param>
/// <param name="Location">The location of the post, or null when the post has none.</param>
/// <param name="AverageRating">
///     The mean of the active ratings, or null when the brewery has no ratings.
/// </param>
/// <param name="RatingCount">The number of active ratings.</param>
/// <param name="YourRating">
///     The active rating of the requesting user. The value is null when the user has no rating or
///     the request is anonymous.
/// </param>
/// <param name="FeaturedDates">
///     The UTC days on which the brewery was featured, newest first. The list is empty when there
///     are none.
/// </param>
/// <param name="FoundedYear">
///     The year in which the brewery started, or null when it is unknown.
/// </param>
/// <param name="BreweryTypeId">The ID of the brewery type, or null when it is unknown.</param>
/// <param name="BreweryType">The name of the brewery type, or null when it is unknown.</param>
/// <param name="Website">The URL of the brewery website, or null when it is unknown.</param>
/// <param name="BeerCount">The number of beer posts of the brewery.</param>
public record BreweryDto(
    Guid BreweryPostId,
    Guid PostedById,
    string BreweryName,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    byte[]? RowVersion,
    BreweryLocationDto? Location,
    double? AverageRating,
    int RatingCount,
    int? YourRating,
    IReadOnlyList<DateOnly> FeaturedDates,
    short? FoundedYear,
    int? BreweryTypeId,
    string? BreweryType,
    string? Website,
    int BeerCount
);

/// <summary>Represents one result of a brewery location search.</summary>
/// <param name="DistanceMetres">
///     The distance from the search origin in metres, or null when the search has no origin.
/// </param>
public record BreweryWithLocationDto(
    Guid BreweryPostId,
    string BreweryName,
    BreweryLocationDto? Location,
    double? DistanceMetres
);
