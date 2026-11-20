namespace Biergarten.Pipeline.Domain.Models.Cities;

/// <summary>A curated city used as the anchor location for generated breweries and users.</summary>
/// <param name="Iso31662">ISO 3166-2 subdivision code for <paramref name="StateProvince" />.</param>
/// <param name="Iso31661">ISO 3166-1 alpha-2 country code for <paramref name="Country" />, used to key forename/surname lookups.</param>
/// <param name="LocalLanguages">Languages used when generating local-language content for this city.</param>
public sealed record City(
    string CityName,
    string StateProvince,
    string Iso31662,
    string Country,
    string Iso31661,
    double Longitude,
    double Latitude,
    IReadOnlyList<string> LocalLanguages,
    PostalCodeSpec PostalCode
);
