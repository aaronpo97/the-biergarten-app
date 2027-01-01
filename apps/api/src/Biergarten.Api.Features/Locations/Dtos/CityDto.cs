namespace Biergarten.Api.Features.Locations.Dtos;

/// <summary>Represents a city returned by the API.</summary>
/// <param name="StateProvinceCode">
///     The ISO 3166-2 code of the state or province, for example <c>US-OR</c>.
/// </param>
/// <param name="CountryCode">
///     The ISO 3166-1 alpha-2 code of the country, for example <c>US</c>.
/// </param>
/// <param name="BreweryCount">The number of brewery posts with a location in the city.</param>
public record CityDto(
    Guid CityId,
    string CityName,
    string StateProvinceName,
    string StateProvinceCode,
    string CountryName,
    string CountryCode,
    int BreweryCount
);
