namespace Biergarten.Api.Features.Beers.Dtos;

/// <summary>Identifies the brewery of a beer and the place of its location.</summary>
/// <param name="CityName">
///     The city of the brewery, or null when the brewery has no location.
/// </param>
/// <param name="StateProvinceName">
///     The state or province of the brewery, or null when the brewery has no location.
/// </param>
/// <param name="CountryName">
///     The country of the brewery, or null when the brewery has no location.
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
/// <param name="Abv">Alcohol by volume, as a percentage from 0 to 67.</param>
/// <param name="Ibu">International Bitterness Units, from 0 to 120.</param>
/// <param name="UpdatedAt">
///     The time of the last update, or null when the post has no updates.
/// </param>
/// <param name="RowVersion">The concurrency token that an update requires.</param>
/// <param name="AverageRating">
///     The mean of the active ratings, or null when the beer has no ratings.
/// </param>
/// <param name="RatingCount">The number of active ratings.</param>
/// <param name="YourRating">
///     The active rating of the requesting user. The value is null when the user has no rating or
///     the request is anonymous.
/// </param>
/// <param name="LikeCount">The number of active likes.</param>
/// <param name="YouLiked">
///     A value that shows whether the requesting user has an active like. The value is null when
///     the request is anonymous.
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
