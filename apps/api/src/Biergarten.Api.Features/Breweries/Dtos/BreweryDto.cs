namespace Biergarten.Api.Features.Breweries.Dtos;

/// <summary>
///     Represents geographic coordinates in decimal degrees.
/// </summary>
public record CoordinatesDto(double Latitude, double Longitude);

/// <summary>
///     Represents location data returned for a brewery post.
/// </summary>
/// <param name="Coordinates">
///     Contains the serialized geographic coordinates, when available.
/// </param>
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
///     Records the most recent update time, if the post has been updated.
/// </param>
/// <param name="RowVersion">
///     Provides the concurrency token required for updates.
/// </param>
/// <param name="Location">
///     Contains the post's location, when one is available.
/// </param>
/// <param name="AverageRating">
///     Contains the mean of the active ratings, or null when the brewery is unrated.
/// </param>
/// <param name="RatingCount">
///     Contains the number of active ratings.
/// </param>
/// <param name="YourRating">
///     Contains the requesting user's own active rating, or null when they have not rated the
///     brewery or the request is anonymous.
/// </param>
/// <param name="FeaturedDates">
///     Contains the UTC days, newest first, on which the brewery was featured. Empty when it has
///     not been featured.
/// </param>
/// <param name="FoundedYear">
///     Contains the year the brewery was founded, when known.
/// </param>
/// <param name="BreweryTypeId">
///     Identifies the brewery type, when known.
/// </param>
/// <param name="BreweryType">
///     Contains the name of the brewery type, when known.
/// </param>
/// <param name="Website">
///     Contains the address of the brewery's website, when known.
/// </param>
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
    string? Website
);

/// <summary>
///     Represents the location-focused result returned by brewery searches.
/// </summary>
/// <param name="DistanceMetres">
///     Contains the distance from the search origin in metres, when applicable.
/// </param>
public record BreweryWithLocationDto(
    Guid BreweryPostId,
    string BreweryName,
    BreweryLocationDto? Location,
    double? DistanceMetres
);
