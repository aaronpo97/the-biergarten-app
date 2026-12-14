namespace Biergarten.Api.Features.Beers.Dtos;

/// <summary>
///     Identifies the brewery that brews a beer, with the place of its location.
/// </summary>
/// <param name="CityName">
///     Contains the city of the brewery location, or null when the brewery has no location.
/// </param>
/// <param name="StateProvinceName">
///     Contains the state or province of the brewery location, or null when the brewery has no
///     location.
/// </param>
/// <param name="CountryName">
///     Contains the country of the brewery location, or null when the brewery has no location.
/// </param>
public record BeerBreweryDto(
    Guid BreweryPostId,
    string BreweryName,
    string? CityName,
    string? StateProvinceName,
    string? CountryName
);

/// <summary>
///     Identifies the style of a beer.
/// </summary>
public record BeerStyleSummaryDto(Guid BeerStyleId, string StyleName);

/// <summary>
///     Represents a beer post returned by the API.
/// </summary>
/// <param name="Abv">
///     Contains the alcohol by volume, as a percentage from 0 to 67.
/// </param>
/// <param name="Ibu">
///     Contains the International Bitterness Units, from 0 to 120.
/// </param>
/// <param name="UpdatedAt">
///     Records the most recent update time, or null when the post has not been updated.
/// </param>
/// <param name="RowVersion">
///     Provides the concurrency token required for updates.
/// </param>
/// <param name="AverageRating">
///     Contains the mean of the active ratings, or null when the beer is unrated.
/// </param>
/// <param name="RatingCount">
///     Contains the number of active ratings.
/// </param>
/// <param name="YourRating">
///     Contains the requesting user's own active rating, or null when they have not rated the beer
///     or the request is anonymous.
/// </param>
/// <param name="LikeCount">
///     Contains the number of active likes.
/// </param>
/// <param name="YouLiked">
///     Indicates whether the requesting user has an active like, or null when the request is
///     anonymous.
/// </param>
public record BeerDto(
    Guid BeerPostId,
    string Name,
    string Description,
    decimal Abv,
    int Ibu,
    Guid PostedById,
    string PostedByUsername,
    BeerBreweryDto Brewery,
    BeerStyleSummaryDto Style,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    byte[]? RowVersion,
    double? AverageRating,
    int RatingCount,
    int? YourRating,
    int LikeCount,
    bool? YouLiked
);
