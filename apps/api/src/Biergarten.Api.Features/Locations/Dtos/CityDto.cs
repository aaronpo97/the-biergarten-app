namespace Biergarten.Api.Features.Locations.Dtos;

public record CityDto(
    int CityId,
    string CityName,
    string StateProvinceName,
    string StateProvinceCode,
    string CountryName,
    string CountryCode,
    int BreweryCount
);
